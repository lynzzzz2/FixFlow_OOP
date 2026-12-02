using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.Sqlite;

namespace FixFlow
{
    // All SQL for the Devices table. Rows are turned into Laptop or Desktop objects.
    public class DeviceRepository
    {
        private const string SelectColumns =
            "DeviceID, CustomerID, DeviceType, Brand, Model, SerialNumber, ConditionNote";

        // Factory: picks the right subclass from the DeviceType text (polymorphism).
        public static Device CreateDevice(string deviceType, int customerId, string brand,
            string model, string? serialNumber, string? conditionNote)
        {
            return deviceType switch
            {
                "Laptop" => new Laptop(customerId, brand, model, serialNumber, conditionNote),
                "Desktop" => new Desktop(customerId, brand, model, serialNumber, conditionNote),
                _ => throw new ArgumentException("Device type must be Laptop or Desktop.")
            };
        }

        public int Add(Device device)
        {
            using var connection = DatabaseHelper.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"INSERT INTO Devices
                                        (CustomerID, DeviceType, Brand, Model, SerialNumber, ConditionNote)
                                    VALUES (@customer, @type, @brand, @model, @serial, @note);
                                    SELECT last_insert_rowid();";
            AddFields(command, device);
            device.DeviceID = Convert.ToInt32(command.ExecuteScalar());
            return device.DeviceID;
        }

        public void Update(Device device)
        {
            if (device.DeviceID <= 0) throw new ArgumentException("Select a device to update.");

            using var connection = DatabaseHelper.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"UPDATE Devices
                                    SET CustomerID = @customer, DeviceType = @type, Brand = @brand,
                                        Model = @model, SerialNumber = @serial, ConditionNote = @note
                                    WHERE DeviceID = @id;";
            AddFields(command, device);
            command.Parameters.AddWithValue("@id", device.DeviceID);

            if (command.ExecuteNonQuery() == 0)
                throw new InvalidOperationException("That device no longer exists.");
        }

        // Blocked when the device has repair jobs.
        public void Delete(int deviceId)
        {
            if (deviceId <= 0) throw new ArgumentException("Select a device to delete.");

            using var connection = DatabaseHelper.GetConnection();

            using (var check = connection.CreateCommand())
            {
                check.CommandText = "SELECT COUNT(*) FROM RepairJobs WHERE DeviceID = @id;";
                check.Parameters.AddWithValue("@id", deviceId);
                if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                    throw new InvalidOperationException(
                        "This device cannot be deleted because it has repair jobs.");
            }

            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Devices WHERE DeviceID = @id;";
            command.Parameters.AddWithValue("@id", deviceId);

            try
            {
                command.ExecuteNonQuery();
            }
            catch (SqliteException ex) when (DatabaseHelper.IsConstraintError(ex))
            {
                throw new InvalidOperationException(
                    "This device cannot be deleted because other records depend on it.");
            }
        }

        public Device? GetById(int deviceId)
        {
            using var connection = DatabaseHelper.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = $"SELECT {SelectColumns} FROM Devices WHERE DeviceID = @id;";
            command.Parameters.AddWithValue("@id", deviceId);
            using var reader = command.ExecuteReader();
            return reader.Read() ? ReadDevice(reader) : null;
        }

        public List<Device> GetAll()
        {
            using var connection = DatabaseHelper.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = $"SELECT {SelectColumns} FROM Devices ORDER BY Brand, Model;";
            return ReadList(command);
        }

        public List<Device> GetByCustomer(int customerId)
        {
            using var connection = DatabaseHelper.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = $@"SELECT {SelectColumns} FROM Devices
                                     WHERE CustomerID = @customer ORDER BY Brand, Model;";
            command.Parameters.AddWithValue("@customer", customerId);
            return ReadList(command);
        }

        // Searches brand, model, serial number, type, and the owner's name.
        public List<Device> Search(string? keyword)
        {
            using var connection = DatabaseHelper.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"SELECT d.DeviceID, d.CustomerID, d.DeviceType, d.Brand, d.Model,
                                           d.SerialNumber, d.ConditionNote
                                    FROM Devices d
                                    JOIN Customers c ON c.CustomerID = d.CustomerID
                                    WHERE d.Brand LIKE @kw OR d.Model LIKE @kw
                                       OR IFNULL(d.SerialNumber, '') LIKE @kw
                                       OR d.DeviceType LIKE @kw OR c.FullName LIKE @kw
                                    ORDER BY d.Brand, d.Model;";
            command.Parameters.AddWithValue("@kw", DatabaseHelper.Like(keyword));
            return ReadList(command);
        }

        // Ready-to-bind table for the grid (includes the owner's name).
        // Pass null or "" to list everything.
        public DataTable GetTable(string? keyword = null)
        {
            using var connection = DatabaseHelper.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"SELECT d.DeviceID, c.FullName AS Owner, d.DeviceType AS Type,
                                           (d.Brand || ' ' || d.Model) AS BrandModel,
                                           d.SerialNumber AS Serial,
                                           d.ConditionNote AS Condition
                                    FROM Devices d
                                    JOIN Customers c ON c.CustomerID = d.CustomerID
                                    WHERE d.Brand LIKE @kw OR d.Model LIKE @kw
                                       OR IFNULL(d.SerialNumber, '') LIKE @kw
                                       OR d.DeviceType LIKE @kw OR c.FullName LIKE @kw
                                    ORDER BY d.DeviceID DESC;";
            command.Parameters.AddWithValue("@kw", DatabaseHelper.Like(keyword));

            var table = new DataTable();
            using var reader = command.ExecuteReader();
            table.Load(reader);
            return table;
        }

        // ---------- helpers ----------

        private static void AddFields(SqliteCommand command, Device device)
        {
            command.Parameters.AddWithValue("@customer", device.CustomerID);
            command.Parameters.AddWithValue("@type", device.GetDeviceType());
            command.Parameters.AddWithValue("@brand", device.Brand);
            command.Parameters.AddWithValue("@model", device.Model);
            command.Parameters.AddWithValue("@serial", (object?)BlankToNull(device.SerialNumber) ?? DBNull.Value);
            command.Parameters.AddWithValue("@note", (object?)BlankToNull(device.ConditionNote) ?? DBNull.Value);
        }

        private static string? BlankToNull(string? text) =>
            string.IsNullOrWhiteSpace(text) ? null : text.Trim();

        private static List<Device> ReadList(SqliteCommand command)
        {
            var items = new List<Device>();
            using var reader = command.ExecuteReader();
            while (reader.Read()) items.Add(ReadDevice(reader));
            return items;
        }

        private static Device ReadDevice(SqliteDataReader reader)
        {
            Device device = CreateDevice(
                reader.GetString(2),
                reader.GetInt32(1),
                reader.GetString(3),
                reader.GetString(4),
                reader.IsDBNull(5) ? null : reader.GetString(5),
                reader.IsDBNull(6) ? null : reader.GetString(6));
            device.DeviceID = reader.GetInt32(0);
            return device;
        }
    }
}
