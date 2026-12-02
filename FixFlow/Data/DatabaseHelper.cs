using System;
using System.IO;
using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace FixFlow
{
    // Handles the SQL Server connection, database creation, and small shared helpers.
    // All SQL for the actual features lives in the repository classes.
    public static class DatabaseHelper
    {
        private static readonly string SchemaPath =
            Path.Combine(AppContext.BaseDirectory, "Database", "schema.sql");

        // Read once from appsettings.json (or appsettings.local.json if it exists).
        private static readonly string ConnectionString = LoadConnectionString();

        public static SqlConnection GetConnection()
        {
            var connection = new SqlConnection(ConnectionString);
            connection.Open();
            return connection;
        }

        // Finds the connection string. appsettings.local.json (not committed to git)
        // overrides appsettings.json so each teammate can use their own server name.
        private static string LoadConnectionString()
        {
            string? text =
                ReadConnectionString(Path.Combine(AppContext.BaseDirectory, "appsettings.local.json"))
                ?? ReadConnectionString(Path.Combine(AppContext.BaseDirectory, "appsettings.json"));

            if (string.IsNullOrWhiteSpace(text))
                throw new InvalidOperationException(
                    "No connection string found. Add ConnectionStrings:FixFlow to appsettings.json.");

            if (text.Contains("YOUR_SERVER_NAME", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException(
                    "Open appsettings.json and replace YOUR_SERVER_NAME with your SQL Server name.");

            return text;
        }

        private static string? ReadConnectionString(string path)
        {
            if (!File.Exists(path)) return null;
            using var doc = JsonDocument.Parse(File.ReadAllText(path));
            if (doc.RootElement.TryGetProperty("ConnectionStrings", out var section) &&
                section.TryGetProperty("FixFlow", out var value))
                return value.GetString();
            return null;
        }

        // Creates the database itself if it does not exist yet (connects to "master" first).
        private static void EnsureDatabaseExists()
        {
            var builder = new SqlConnectionStringBuilder(ConnectionString);
            string databaseName = builder.InitialCatalog;
            if (string.IsNullOrWhiteSpace(databaseName))
                throw new InvalidOperationException("The connection string needs a Database= name.");

            builder.InitialCatalog = "master";
            using var connection = new SqlConnection(builder.ToString());
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = @"IF DB_ID(@name) IS NULL
                                    BEGIN
                                        DECLARE @sql NVARCHAR(300) = N'CREATE DATABASE ' + QUOTENAME(@name);
                                        EXEC (@sql);
                                    END";
            command.Parameters.AddWithValue("@name", databaseName);
            command.ExecuteNonQuery();
        }

        // Creates the database and tables (if missing) and adds demo data the very first time.
        public static void InitializeDatabase()
        {
            EnsureDatabaseExists();

            // Tables that already exist may contain user data that was intentionally deleted.
            // Only a brand-new set of tables should receive the initial demo records.
            bool tablesAlreadyExisted;
            using (var connection = GetConnection())
            using (var check = connection.CreateCommand())
            {
                check.CommandText = "SELECT CASE WHEN OBJECT_ID(N'dbo.Customers', N'U') IS NULL THEN 0 ELSE 1 END;";
                tablesAlreadyExisted = Convert.ToInt32(check.ExecuteScalar()) == 1;
            }

            if (!File.Exists(SchemaPath))
                throw new FileNotFoundException("schema.sql was not found.", SchemaPath);

            using (var connection = GetConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = File.ReadAllText(SchemaPath);
                command.ExecuteNonQuery();
            }

            SeedSampleData(allowInitialSeed: !tablesAlreadyExisted);
        }

        // Drops every table so they are rebuilt (with demo data) by InitializeDatabase.
        public static void ResetDatabase()
        {
            using (var connection = GetConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"DROP TABLE IF EXISTS dbo.Payments;
                                        DROP TABLE IF EXISTS dbo.RepairDetails;
                                        DROP TABLE IF EXISTS dbo.RepairJobs;
                                        DROP TABLE IF EXISTS dbo.Devices;
                                        DROP TABLE IF EXISTS dbo.Technicians;
                                        DROP TABLE IF EXISTS dbo.Customers;
                                        DROP TABLE IF EXISTS dbo.AppMetadata;";
                command.ExecuteNonQuery();
            }
            InitializeDatabase();
        }

        // ---------- Shared helpers used by the repositories ----------

        // Dates are DATE columns, so only the date part is sent.
        public static DateTime ToDbDate(DateTime date) => date.Date;

        // "[" is a wildcard in SQL Server LIKE, so it is escaped.
        public static string Like(string? keyword) =>
            "%" + (keyword ?? "").Trim().Replace("[", "[[]") + "%";

        // 547 = foreign key / check violation, 2627 and 2601 = duplicate key.
        public static bool IsConstraintError(SqlException ex) =>
            ex.Number == 547 || ex.Number == 2627 || ex.Number == 2601;

        // Returns the bill (labor + parts) and total payments of a repair job, in cents.
        public static (long TotalCents, long PaidCents) GetBillCents(
            SqlConnection connection, int repairId, SqlTransaction? transaction = null)
        {
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = @"
                SELECT
                    ISNULL((SELECT LaborCost + PartsCost FROM RepairDetails WHERE RepairID = @id), 0),
                    ISNULL((SELECT SUM(AmountPaid) FROM Payments WHERE RepairID = @id), 0);";
            command.Parameters.AddWithValue("@id", repairId);

            using var reader = command.ExecuteReader();
            reader.Read();
            return (reader.GetInt64(0), reader.GetInt64(1));
        }

        // ---------- Demo data (only when the database is empty) ----------

        private static void SeedSampleData(bool allowInitialSeed)
        {
            // This marker survives even if users delete every customer later.
            using (var connection = GetConnection())
            using (var check = connection.CreateCommand())
            {
                check.CommandText = "SELECT COUNT(*) FROM AppMetadata WHERE [Key] = N'SampleDataSeeded';";
                if (Convert.ToInt32(check.ExecuteScalar()) > 0) return;
            }

            var customers = new CustomerRepository();
            // Existing user data means this is an older database; do not mix demo data into it.
            // An existing but empty database may mean the user intentionally deleted all records.
            if (!allowInitialSeed || customers.GetAll().Count > 0)
            {
                MarkSampleDataSeeded();
                return;
            }

            var devices = new DeviceRepository();
            var repairs = new RepairRepository();
            var payments = new PaymentRepository();

            int c1 = customers.Add(new Customer("Ana Villanueva", "0917 123 4567", "ana.v@example.com", "Quezon City"));
            int c2 = customers.Add(new Customer("Mark Santiago", "0928 123 4567", null, "Makati City"));
            int c3 = customers.Add(new Customer("Liza Mendoza", "0939 123 4567", "liza.m@example.com", "Pasig City"));

            int d1 = devices.Add(new Laptop(c1, "Lenovo", "IdeaPad 3", "LN-1001", "Battery drains quickly"));
            int d2 = devices.Add(new Desktop(c2, "Dell", "OptiPlex 3080", "DL-2002", "Power supply is noisy"));
            int d3 = devices.Add(new Laptop(c3, "Asus", "VivoBook 15", "AS-3003", "Battery swollen"));

            var techs = repairs.GetTechnicians();
            if (techs.Count == 0) return;
            int tech(int i) => techs[i % techs.Count].TechnicianID;

            // Job 1: completed, partially paid
            int j1 = repairs.CreateJob(new RepairJob(d1, tech(0), DateTime.Today.AddDays(-5), "Battery drains in under an hour"));
            repairs.UpdateDetails(new RepairDetails { RepairID = j1, Diagnosis = "Worn-out battery", RepairNotes = "Battery replaced", LaborCost = 500m, PartsCost = 1800m });
            repairs.UpdateStatus(j1, "Diagnosing");
            repairs.UpdateStatus(j1, "In Progress");
            repairs.UpdateStatus(j1, "Completed");
            payments.Add(new Payment(j1, 1000m, DateTime.Today.AddDays(-1), "Cash"));

            // Job 2: still being repaired, no payment yet
            int j2 = repairs.CreateJob(new RepairJob(d2, tech(2), DateTime.Today.AddDays(-2), "Computer shuts down randomly"));
            repairs.UpdateDetails(new RepairDetails { RepairID = j2, Diagnosis = "Failing power supply", LaborCost = 400m, PartsCost = 0m });
            repairs.UpdateStatus(j2, "Diagnosing");
            repairs.UpdateStatus(j2, "In Progress");

            // Job 3: fully paid and released
            int j3 = repairs.CreateJob(new RepairJob(d3, tech(1), DateTime.Today.AddDays(-10), "Laptop will not charge"));
            repairs.UpdateDetails(new RepairDetails { RepairID = j3, Diagnosis = "Bad charging port", RepairNotes = "Port replaced", LaborCost = 800m, PartsCost = 3500m });
            repairs.UpdateStatus(j3, "In Progress");
            repairs.UpdateStatus(j3, "Completed");
            payments.Add(new Payment(j3, 4300m, DateTime.Today.AddDays(-3), "GCash"));
            repairs.UpdateStatus(j3, "Released");

            MarkSampleDataSeeded();
        }

        private static void MarkSampleDataSeeded()
        {
            using var connection = GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"IF NOT EXISTS (SELECT 1 FROM AppMetadata WHERE [Key] = N'SampleDataSeeded')
                                        INSERT INTO AppMetadata ([Key], [Value]) VALUES (N'SampleDataSeeded', N'1');";
            command.ExecuteNonQuery();
        }
    }
}
