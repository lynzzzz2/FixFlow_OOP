using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace FixFlow
{
    // All SQL for RepairJobs, RepairDetails, and Technicians.
    // Money is stored as INTEGER cents and converted with BillingService.
    public class RepairRepository
    {
        // ---------- Repair jobs ----------

        // Creates the job AND its one RepairDetails row in a single transaction.
        public int CreateJob(RepairJob job)
        {
            using var connection = DatabaseHelper.GetConnection();
            using var transaction = connection.BeginTransaction();

            int repairId;
            using (var command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = @"INSERT INTO RepairJobs
                                            (DeviceID, TechnicianID, DateReceived, ProblemDescription, Status)
                                        VALUES (@device, @tech, @date, @problem, @status);
                                        SELECT SCOPE_IDENTITY();";
                command.Parameters.AddWithValue("@device", job.DeviceID);
                command.Parameters.AddWithValue("@tech", job.TechnicianID);
                command.Parameters.AddWithValue("@date", DatabaseHelper.ToDbDate(job.DateReceived));
                command.Parameters.AddWithValue("@problem", job.ProblemDescription);
                command.Parameters.AddWithValue("@status", job.Status);
                repairId = Convert.ToInt32(command.ExecuteScalar());
            }

            using (var command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = "INSERT INTO RepairDetails (RepairID) VALUES (@id);";
                command.Parameters.AddWithValue("@id", repairId);
                command.ExecuteNonQuery();
            }

            transaction.Commit();
            job.RepairID = repairId;
            return repairId;
        }

        // Edits device, technician, date, and problem. Status is changed with UpdateStatus.
        public void UpdateJob(RepairJob job)
        {
            if (job.RepairID <= 0) throw new ArgumentException("Select a repair job to update.");

            using var connection = DatabaseHelper.GetConnection();
            if (GetStatus(connection, job.RepairID) == "Released")
                throw new InvalidOperationException("Released jobs cannot be edited.");

            using var command = connection.CreateCommand();
            command.CommandText = @"UPDATE RepairJobs
                                    SET DeviceID = @device, TechnicianID = @tech,
                                        DateReceived = @date, ProblemDescription = @problem
                                    WHERE RepairID = @id;";
            command.Parameters.AddWithValue("@device", job.DeviceID);
            command.Parameters.AddWithValue("@tech", job.TechnicianID);
            command.Parameters.AddWithValue("@date", DatabaseHelper.ToDbDate(job.DateReceived));
            command.Parameters.AddWithValue("@problem", job.ProblemDescription);
            command.Parameters.AddWithValue("@id", job.RepairID);
            command.ExecuteNonQuery();
        }

        // Checks the allowed status flow (RepairStatusService) and the
        // "no balance before release" rule before saving.
        public void UpdateStatus(int repairId, string newStatus)
        {
            using var connection = DatabaseHelper.GetConnection();

            string current = GetStatus(connection, repairId)
                ?? throw new InvalidOperationException("That repair job no longer exists.");

            if (!RepairStatusService.CanChangeStatus(current, newStatus))
                throw new InvalidOperationException(
                    $"A job that is '{current}' cannot be changed to '{newStatus}'.");

            if (newStatus == "Released")
            {
                var (total, paid) = DatabaseHelper.GetBillCents(connection, repairId);
                decimal balance = BillingService.CalculateBalance(
                    BillingService.FromCents(total), BillingService.FromCents(paid));
                RepairStatusService.EnsureCanRelease(current, balance);
            }

            using var command = connection.CreateCommand();
            command.CommandText = "UPDATE RepairJobs SET Status = @status WHERE RepairID = @id;";
            command.Parameters.AddWithValue("@status", newStatus);
            command.Parameters.AddWithValue("@id", repairId);
            command.ExecuteNonQuery();
        }

        // Deletes a job and its details. Blocked when payments exist or the job was released.
        public void DeleteJob(int repairId)
        {
            if (repairId <= 0) throw new ArgumentException("Select a repair job to delete.");

            using var connection = DatabaseHelper.GetConnection();

            string status = GetStatus(connection, repairId)
                ?? throw new InvalidOperationException("That repair job no longer exists.");
            if (status == "Released")
                throw new InvalidOperationException("Released jobs are kept as repair history.");

            using (var check = connection.CreateCommand())
            {
                check.CommandText = "SELECT COUNT(*) FROM Payments WHERE RepairID = @id;";
                check.Parameters.AddWithValue("@id", repairId);
                if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                    throw new InvalidOperationException(
                        "This job cannot be deleted because it already has payments.");
            }

            using var transaction = connection.BeginTransaction();

            using (var command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = "DELETE FROM RepairDetails WHERE RepairID = @id;";
                command.Parameters.AddWithValue("@id", repairId);
                command.ExecuteNonQuery();
            }

            using (var command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = "DELETE FROM RepairJobs WHERE RepairID = @id;";
                command.Parameters.AddWithValue("@id", repairId);
                command.ExecuteNonQuery();
            }

            transaction.Commit();
            DatabaseHelper.ResyncIdentities(connection);
        }

        public RepairJob? GetById(int repairId)
        {
            using var connection = DatabaseHelper.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"SELECT RepairID, DeviceID, TechnicianID, DateReceived,
                                           ProblemDescription, Status
                                    FROM RepairJobs WHERE RepairID = @id;";
            command.Parameters.AddWithValue("@id", repairId);

            using var reader = command.ExecuteReader();
            if (!reader.Read()) return null;

            var job = new RepairJob(
                reader.GetInt32(1),
                reader.GetInt32(2),
                reader.GetDateTime(3),
                reader.GetString(4));
            job.RepairID = reader.GetInt32(0);
            job.LoadPersistedStatus(reader.GetString(5));
            return job;
        }

        // ---------- Repair history (search) ----------

        // Ready-to-bind table: one row per job with customer, device, technician,
        // total cost, amount paid, balance, and payment status.
        // keyword searches customer, device, serial, technician, problem, and status.
        // status filters to one status; pass null or "All" for every status.
        public DataTable SearchHistory(string? keyword = null, string? status = null)
        {
            using var connection = DatabaseHelper.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT r.RepairID,
                       c.FullName AS Customer,
                       dv.DeviceType + ' - ' + dv.Brand + ' ' + dv.Model AS Device,
                       t.FullName AS Technician,
                       CONVERT(varchar(10), r.DateReceived, 23) AS DateReceived,
                       r.Status,
                       r.ProblemDescription,
                       ISNULL(d.LaborCost + d.PartsCost, 0) AS TotalCents,
                       ISNULL((SELECT SUM(p.AmountPaid) FROM Payments p
                               WHERE p.RepairID = r.RepairID), 0) AS PaidCents
                FROM RepairJobs r
                JOIN Devices dv     ON dv.DeviceID = r.DeviceID
                JOIN Customers c    ON c.CustomerID = dv.CustomerID
                JOIN Technicians t  ON t.TechnicianID = r.TechnicianID
                LEFT JOIN RepairDetails d ON d.RepairID = r.RepairID
                WHERE (c.FullName LIKE @kw OR dv.Brand LIKE @kw OR dv.Model LIKE @kw
                       OR ISNULL(dv.SerialNumber, '') LIKE @kw OR t.FullName LIKE @kw
                       OR r.ProblemDescription LIKE @kw OR r.Status LIKE @kw)
                  AND (@status = '' OR r.Status = @status)
                ORDER BY r.RepairID DESC;";
            command.Parameters.AddWithValue("@kw", DatabaseHelper.Like(keyword));
            command.Parameters.AddWithValue("@status",
                string.IsNullOrWhiteSpace(status) || status == "All" ? "" : status);

            var table = new DataTable();
            table.Columns.Add("RepairID", typeof(int));
            table.Columns.Add("Customer", typeof(string));
            table.Columns.Add("Device", typeof(string));
            table.Columns.Add("Technician", typeof(string));
            table.Columns.Add("DateReceived", typeof(string));
            table.Columns.Add("Status", typeof(string));
            table.Columns.Add("Problem", typeof(string));
            table.Columns.Add("TotalCost", typeof(decimal));
            table.Columns.Add("Paid", typeof(decimal));
            table.Columns.Add("Balance", typeof(decimal));
            table.Columns.Add("PaymentStatus", typeof(string));

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                decimal total = BillingService.FromCents(reader.GetInt64(7));
                decimal paid = BillingService.FromCents(reader.GetInt64(8));

                table.Rows.Add(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.GetString(3),
                    reader.GetString(4),
                    reader.GetString(5),
                    reader.GetString(6),
                    total,
                    paid,
                    BillingService.CalculateBalance(total, paid),
                    BillingService.GetPaymentStatus(total, paid));
            }
            return table;
        }

        // Number of jobs per status (handy for dashboard counters).
        public Dictionary<string, int> GetStatusCounts()
        {
            var counts = new Dictionary<string, int>();
            foreach (string status in RepairStatusService.AllStatuses) counts[status] = 0;

            using var connection = DatabaseHelper.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Status, COUNT(*) FROM RepairJobs GROUP BY Status;";
            using var reader = command.ExecuteReader();
            while (reader.Read()) counts[reader.GetString(0)] = reader.GetInt32(1);
            return counts;
        }

        // ---------- Repair details (diagnosis, notes, costs) ----------

        public RepairDetails? GetDetails(int repairId)
        {
            using var connection = DatabaseHelper.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"SELECT DetailID, RepairID, Diagnosis, RepairNotes, LaborCost, PartsCost
                                    FROM RepairDetails WHERE RepairID = @id;";
            command.Parameters.AddWithValue("@id", repairId);

            using var reader = command.ExecuteReader();
            if (!reader.Read()) return null;

            return new RepairDetails
            {
                DetailID = reader.GetInt32(0),
                RepairID = reader.GetInt32(1),
                Diagnosis = reader.IsDBNull(2) ? null : reader.GetString(2),
                RepairNotes = reader.IsDBNull(3) ? null : reader.GetString(3),
                LaborCost = BillingService.FromCents(reader.GetInt64(4)),
                PartsCost = BillingService.FromCents(reader.GetInt64(5))
            };
        }

        public void UpdateDetails(RepairDetails details)
        {
            if (details.RepairID <= 0) throw new ArgumentException("Select a repair job first.");
            BillingService.CalculateTotal(details.LaborCost, details.PartsCost); // rejects negatives

            using var connection = DatabaseHelper.GetConnection();
            if (GetStatus(connection, details.RepairID) == "Released")
                throw new InvalidOperationException("Released jobs cannot be edited.");

            // Do not let an edited bill become smaller than payments already recorded.
            var bill = DatabaseHelper.GetBillCents(connection, details.RepairID);
            long newTotalCents = BillingService.ToCents(
                BillingService.CalculateTotal(details.LaborCost, details.PartsCost));
            if (newTotalCents < bill.PaidCents)
            {
                decimal alreadyPaid = BillingService.FromCents(bill.PaidCents);
                throw new InvalidOperationException(
                    $"The new repair total cannot be lower than the amount already paid ({alreadyPaid:C2}). " +
                    "Increase the repair cost or review the recorded payments.");
            }

            using var command = connection.CreateCommand();
            command.CommandText = @"UPDATE RepairDetails
                                    SET Diagnosis = @diagnosis, RepairNotes = @notes,
                                        LaborCost = @labor, PartsCost = @parts
                                    WHERE RepairID = @id;";
            command.Parameters.AddWithValue("@diagnosis", (object?)BlankToNull(details.Diagnosis) ?? DBNull.Value);
            command.Parameters.AddWithValue("@notes", (object?)BlankToNull(details.RepairNotes) ?? DBNull.Value);
            command.Parameters.AddWithValue("@labor", BillingService.ToCents(details.LaborCost));
            command.Parameters.AddWithValue("@parts", BillingService.ToCents(details.PartsCost));
            command.Parameters.AddWithValue("@id", details.RepairID);

            if (command.ExecuteNonQuery() == 0)
                throw new InvalidOperationException("That repair job no longer exists.");
        }

        // ---------- Technicians ----------

        public List<Technician> GetTechnicians()
        {
            var items = new List<Technician>();
            using var connection = DatabaseHelper.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"SELECT TechnicianID, FullName, Specialization, Phone
                                    FROM Technicians ORDER BY FullName;";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var tech = new Technician(
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.IsDBNull(3) ? null : reader.GetString(3));
                tech.TechnicianID = reader.GetInt32(0);
                items.Add(tech);
            }
            return items;
        }

        // ---------- helpers ----------

        private static string? GetStatus(SqlConnection connection, int repairId)
        {
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Status FROM RepairJobs WHERE RepairID = @id;";
            command.Parameters.AddWithValue("@id", repairId);
            return command.ExecuteScalar() as string;
        }

        private static string? BlankToNull(string? text) =>
            string.IsNullOrWhiteSpace(text) ? null : text.Trim();
    }
}
