using System;
using System.Globalization;
using System.IO;
using Microsoft.Data.Sqlite;

namespace FixFlow
{
    // Handles the SQLite connection, database creation, and small shared helpers.
    // All SQL for the actual features lives in the repository classes.
    public static class DatabaseHelper
    {
        private static readonly string DatabaseFolder =
            Path.Combine(AppContext.BaseDirectory, "Database");

        // The database file sits next to schema.sql, inside the app's Database folder.
        public static readonly string DatabasePath =
            Path.Combine(DatabaseFolder, "FixFlow_DB.db");

        private const string DateFormat = "yyyy-MM-dd";

        public static SqliteConnection GetConnection()
        {
            var builder = new SqliteConnectionStringBuilder
            {
                DataSource = DatabasePath,
                Mode = SqliteOpenMode.ReadWriteCreate
            };

            var connection = new SqliteConnection(builder.ToString());
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = "PRAGMA foreign_keys = ON;";
            command.ExecuteNonQuery();

            return connection;
        }

        // Creates the tables (if missing) and adds demo data the very first time.
        public static void InitializeDatabase()
        {
            // A database file that already exists may contain user data that was intentionally deleted.
            // Only a brand-new database should receive the initial demo records.
            bool databaseAlreadyExisted = File.Exists(DatabasePath);
            Directory.CreateDirectory(DatabaseFolder);

            string schemaPath = Path.Combine(DatabaseFolder, "schema.sql");
            if (!File.Exists(schemaPath))
                throw new FileNotFoundException("schema.sql was not found.", schemaPath);

            using (var connection = GetConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = File.ReadAllText(schemaPath) + @"
                    CREATE TABLE IF NOT EXISTS AppMetadata (
                        [Key] TEXT PRIMARY KEY,
                        [Value] TEXT NOT NULL
                    );";
                command.ExecuteNonQuery();
            }

            SeedSampleData(allowInitialSeed: !databaseAlreadyExisted);
        }

        // Deletes the database file so it is rebuilt (with demo data) on next start.
        // Call this only before the app opens any forms, or restart the app after.
        public static void ResetDatabase()
        {
            SqliteConnection.ClearAllPools();
            if (File.Exists(DatabasePath)) File.Delete(DatabasePath);
            InitializeDatabase();
        }

        // ---------- Shared helpers used by the repositories ----------

        public static string ToDbDate(DateTime date) =>
            date.ToString(DateFormat, CultureInfo.InvariantCulture);

        public static DateTime FromDbDate(string text) =>
            DateTime.Parse(text, CultureInfo.InvariantCulture);

        public static string Like(string? keyword) => "%" + (keyword ?? "").Trim() + "%";

        // SQLite error code 19 = constraint violation (foreign key, unique, check).
        public static bool IsConstraintError(SqliteException ex) => ex.SqliteErrorCode == 19;

        // Returns the bill (labor + parts) and total payments of a repair job, in cents.
        public static (long TotalCents, long PaidCents) GetBillCents(
            SqliteConnection connection, int repairId, SqliteTransaction? transaction = null)
        {
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = @"
                SELECT
                    IFNULL((SELECT LaborCost + PartsCost FROM RepairDetails WHERE RepairID = @id), 0),
                    IFNULL((SELECT SUM(AmountPaid) FROM Payments WHERE RepairID = @id), 0);";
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
                check.CommandText = "SELECT COUNT(*) FROM AppMetadata WHERE [Key] = 'SampleDataSeeded';";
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
            command.CommandText = @"INSERT OR REPLACE INTO AppMetadata ([Key], [Value])
                                    VALUES ('SampleDataSeeded', '1');";
            command.ExecuteNonQuery();
        }
    }
}
