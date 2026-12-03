using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace FixFlow
{
    // All SQL for the Customers table. Forms call these methods; they never write SQL.
    public class CustomerRepository
    {
        private const string SelectColumns = "CustomerID, FullName, Phone, Email, Address";

        public int Add(Customer customer)
        {
            using var connection = DatabaseHelper.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"INSERT INTO Customers (FullName, Phone, Email, Address)
                                    VALUES (@name, @phone, @email, @address);
                                    SELECT SCOPE_IDENTITY();";
            AddFields(command, customer);
            customer.CustomerID = Convert.ToInt32(command.ExecuteScalar());
            return customer.CustomerID;
        }

        public void Update(Customer customer)
        {
            if (customer.CustomerID <= 0) throw new ArgumentException("Select a customer to update.");

            using var connection = DatabaseHelper.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"UPDATE Customers
                                    SET FullName = @name, Phone = @phone, Email = @email, Address = @address
                                    WHERE CustomerID = @id;";
            AddFields(command, customer);
            command.Parameters.AddWithValue("@id", customer.CustomerID);

            if (command.ExecuteNonQuery() == 0)
                throw new InvalidOperationException("That customer no longer exists.");
        }

        // Blocked when the customer still owns devices (keeps repair history intact).
        public void Delete(int customerId)
        {
            if (customerId <= 0) throw new ArgumentException("Select a customer to delete.");

            using var connection = DatabaseHelper.GetConnection();

            using (var check = connection.CreateCommand())
            {
                check.CommandText = "SELECT COUNT(*) FROM Devices WHERE CustomerID = @id;";
                check.Parameters.AddWithValue("@id", customerId);
                if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                    throw new InvalidOperationException(
                        "This customer cannot be deleted because they have registered devices.");
            }

            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Customers WHERE CustomerID = @id;";
            command.Parameters.AddWithValue("@id", customerId);

            try
            {
                command.ExecuteNonQuery();
            }
            catch (SqlException ex) when (DatabaseHelper.IsConstraintError(ex))
            {
                throw new InvalidOperationException(
                    "This customer cannot be deleted because other records depend on them.");
            }

            DatabaseHelper.ResyncIdentities(connection);
        }

        // Deletes a customer AND all of their devices in one transaction.
        // Also deletes the repair jobs, repair details and payments of those devices.
        public void DeleteWithDevices(int customerId)
        {
            if (customerId <= 0) throw new ArgumentException("Select a customer to delete.");

            using var connection = DatabaseHelper.GetConnection();
            using var transaction = connection.BeginTransaction();

            try
            {
                // Remove the repair history of every device this customer owns
                // (payments -> repair details -> repair jobs), then the devices.
                string[] historySql =
                {
                    @"DELETE FROM Payments WHERE RepairID IN
                        (SELECT r.RepairID FROM RepairJobs r JOIN Devices d ON d.DeviceID = r.DeviceID
                         WHERE d.CustomerID = @id);",
                    @"DELETE FROM RepairDetails WHERE RepairID IN
                        (SELECT r.RepairID FROM RepairJobs r JOIN Devices d ON d.DeviceID = r.DeviceID
                         WHERE d.CustomerID = @id);",
                    @"DELETE FROM RepairJobs WHERE DeviceID IN
                        (SELECT DeviceID FROM Devices WHERE CustomerID = @id);"
                };

                foreach (string sql in historySql)
                {
                    using var history = connection.CreateCommand();
                    history.Transaction = transaction;
                    history.CommandText = sql;
                    history.Parameters.AddWithValue("@id", customerId);
                    history.ExecuteNonQuery();
                }

                using (var devices = connection.CreateCommand())
                {
                    devices.Transaction = transaction;
                    devices.CommandText = "DELETE FROM Devices WHERE CustomerID = @id;";
                    devices.Parameters.AddWithValue("@id", customerId);
                    devices.ExecuteNonQuery();
                }

                using (var customer = connection.CreateCommand())
                {
                    customer.Transaction = transaction;
                    customer.CommandText = "DELETE FROM Customers WHERE CustomerID = @id;";
                    customer.Parameters.AddWithValue("@id", customerId);
                    customer.ExecuteNonQuery();
                }

                transaction.Commit();
                DatabaseHelper.ResyncIdentities(connection);
            }
            catch (SqlException ex) when (DatabaseHelper.IsConstraintError(ex))
            {
                throw new InvalidOperationException(
                    "This customer cannot be deleted because other records depend on them.");
            }
        }

        public Customer? GetById(int customerId)
        {
            using var connection = DatabaseHelper.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = $"SELECT {SelectColumns} FROM Customers WHERE CustomerID = @id;";
            command.Parameters.AddWithValue("@id", customerId);
            using var reader = command.ExecuteReader();
            return reader.Read() ? ReadCustomer(reader) : null;
        }

        public List<Customer> GetAll()
        {
            using var connection = DatabaseHelper.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = $"SELECT {SelectColumns} FROM Customers ORDER BY FullName;";
            return ReadList(command);
        }

        // Searches name, phone, email, and address.
        public List<Customer> Search(string? keyword)
        {
            using var connection = DatabaseHelper.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = $@"SELECT {SelectColumns} FROM Customers
                                     WHERE FullName LIKE @kw OR Phone LIKE @kw
                                        OR ISNULL(Email, '') LIKE @kw OR ISNULL(Address, '') LIKE @kw
                                     ORDER BY FullName;";
            command.Parameters.AddWithValue("@kw", DatabaseHelper.Like(keyword));
            return ReadList(command);
        }

        // ---------- helpers ----------

        private static void AddFields(SqlCommand command, Customer customer)
        {
            command.Parameters.AddWithValue("@name", customer.FullName);
            command.Parameters.AddWithValue("@phone", customer.Phone);
            command.Parameters.AddWithValue("@email", (object?)NullIfBlank(customer.Email) ?? DBNull.Value);
            command.Parameters.AddWithValue("@address", (object?)NullIfBlank(customer.Address) ?? DBNull.Value);
        }

        private static string? NullIfBlank(string? text) =>
            string.IsNullOrWhiteSpace(text) ? null : text.Trim();

        private static List<Customer> ReadList(SqlCommand command)
        {
            var items = new List<Customer>();
            using var reader = command.ExecuteReader();
            while (reader.Read()) items.Add(ReadCustomer(reader));
            return items;
        }

        private static Customer ReadCustomer(SqlDataReader reader)
        {
            var customer = new Customer(
                reader.GetString(1),
                reader.GetString(2),
                reader.IsDBNull(3) ? null : reader.GetString(3),
                reader.IsDBNull(4) ? null : reader.GetString(4));
            customer.CustomerID = reader.GetInt32(0);
            return customer;
        }
    }
}