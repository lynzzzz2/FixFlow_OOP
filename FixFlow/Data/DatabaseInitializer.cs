using System;
using System.IO;
using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace FixFlow
{
    // Base class for anything that talks to SQL Server and needs the database to exist.
    // It knows the server + database name and can create the (empty) database on demand.
    public abstract class SqlServerServiceBase
    {
        private readonly string _serverName;
        private readonly string _databaseName;

        protected SqlServerServiceBase(string serverName, string databaseName)
        {
            _serverName = serverName;
            _databaseName = databaseName;
        }

        public string DatabaseName => _databaseName;

        // Subclasses can override this to keep extra settings (SQL login, encryption, ...)
        // from appsettings.json. The default is Windows authentication.
        protected virtual SqlConnectionStringBuilder CreateConnectionStringBuilder(string database) =>
            new SqlConnectionStringBuilder
            {
                DataSource = _serverName,
                InitialCatalog = database,
                IntegratedSecurity = true,
                TrustServerCertificate = true
            };

        // "master" always exists, so it is used to create the app database.
        protected string MasterConnectionString =>
            CreateConnectionStringBuilder("master").ConnectionString;

        public string ConnectionString =>
            CreateConnectionStringBuilder(_databaseName).ConnectionString;

        protected void EnsureDatabaseExists()
        {
            using var connection = new SqlConnection(MasterConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = @"IF DB_ID(@name) IS NULL
                                    BEGIN
                                        DECLARE @sql NVARCHAR(300) = N'CREATE DATABASE ' + QUOTENAME(@name);
                                        EXEC (@sql);
                                    END";
            command.Parameters.AddWithValue("@name", _databaseName);
            command.ExecuteNonQuery();
        }

        public virtual void EnsureSchemaReady()
        {
            EnsureDatabaseExists();
        }
    }

    // The automatic database. On the first call it creates the database, every table,
    // the indexes and the default technicians. After that every call is a quick no-op.
    // The tables, columns and data are exactly the same as the old Database\schema.sql.
    public sealed class DatabaseInitializer : SqlServerServiceBase
    {
        private const string DefaultServerName = @"(localdb)\MSSQLLocalDB";
        private const string DefaultDatabaseName = "Lynze_db";

        private static readonly object SyncRoot = new object();
        private static readonly SqlConnectionStringBuilder? Configured = LoadConfiguredBuilder();
        private static readonly DatabaseInitializer Instance = new DatabaseInitializer();

        private bool _schemaReady;

        // True when this run created the tables (a brand-new database). The demo data
        // is only added in that case, never to a database users already emptied.
        public static bool TablesWereCreated { get; private set; }

        public DatabaseInitializer()
            : base(
                Configured?.DataSource is { Length: > 0 } server ? server : DefaultServerName,
                Configured?.InitialCatalog is { Length: > 0 } db ? db : DefaultDatabaseName)
        {
        }

        public static string AppDbConnectionString => Instance.ConnectionString;

        protected override SqlConnectionStringBuilder CreateConnectionStringBuilder(string database)
        {
            // Start from appsettings.json so a SQL login / other options are kept.
            var builder = Configured != null
                ? new SqlConnectionStringBuilder(Configured.ConnectionString)
                : base.CreateConnectionStringBuilder(database);
            builder.InitialCatalog = database;
            return builder;
        }

        public override void EnsureSchemaReady()
        {
            lock (SyncRoot)
            {
                if (_schemaReady) return;

                EnsureDatabaseExists();

                using var connection = new SqlConnection(ConnectionString);
                connection.Open();

                using (var check = connection.CreateCommand())
                {
                    check.CommandText = "SELECT CASE WHEN OBJECT_ID(N'dbo.Customers', N'U') IS NULL THEN 0 ELSE 1 END;";
                    bool existed = Convert.ToInt32(check.ExecuteScalar()) == 1;
                    if (!existed) TablesWereCreated = true;
                }

                using var transaction = connection.BeginTransaction();
                using (var command = connection.CreateCommand())
                {
                    command.Transaction = transaction;
                    command.CommandText = SchemaSql;
                    command.ExecuteNonQuery();
                }
                transaction.Commit();

                _schemaReady = true;
            }
        }

        public static void EnsureDatabaseReady()
        {
            Instance.EnsureSchemaReady();
        }

        // Used by DatabaseHelper.ResetDatabase after the tables were dropped.
        public static void MarkSchemaStale()
        {
            lock (SyncRoot)
            {
                Instance._schemaReady = false;
            }
        }

        // ---------- appsettings.json ----------

        // appsettings.local.json (not committed to git) overrides appsettings.json
        // so each teammate can use their own server name. Returns null when neither
        // file has a connection string; the LocalDB defaults are used then.
        private static SqlConnectionStringBuilder? LoadConfiguredBuilder()
        {
            string? text =
                ReadConnectionString(Path.Combine(AppContext.BaseDirectory, "appsettings.local.json"))
                ?? ReadConnectionString(Path.Combine(AppContext.BaseDirectory, "appsettings.json"));

            if (string.IsNullOrWhiteSpace(text)) return null;

            if (text.Contains("YOUR_SERVER_NAME", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException(
                    "Open appsettings.json and replace YOUR_SERVER_NAME with your SQL Server name.");

            return new SqlConnectionStringBuilder(text);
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

        // ---------- Schema (same as the old Database\schema.sql, safe to run many times) ----------
        // AmountPaid / LaborCost / PartsCost are stored as BIGINT cents.

        private const string SchemaSql = """
            IF OBJECT_ID(N'dbo.Customers', N'U') IS NULL
            CREATE TABLE dbo.Customers (
                CustomerID INT IDENTITY(1,1) PRIMARY KEY,
                FullName   NVARCHAR(150) NOT NULL,
                Phone      NVARCHAR(50)  NOT NULL,
                Email      NVARCHAR(150) NULL,
                Address    NVARCHAR(300) NULL
            );

            IF OBJECT_ID(N'dbo.Devices', N'U') IS NULL
            CREATE TABLE dbo.Devices (
                DeviceID      INT IDENTITY(1,1) PRIMARY KEY,
                CustomerID    INT NOT NULL,
                DeviceType    NVARCHAR(20)  NOT NULL CHECK (DeviceType IN (N'Laptop', N'Desktop')),
                Brand         NVARCHAR(100) NOT NULL,
                Model         NVARCHAR(100) NOT NULL,
                SerialNumber  NVARCHAR(100) NULL,
                ConditionNote NVARCHAR(500) NULL,
                FOREIGN KEY (CustomerID) REFERENCES dbo.Customers(CustomerID) ON DELETE NO ACTION
            );

            IF OBJECT_ID(N'dbo.Technicians', N'U') IS NULL
            CREATE TABLE dbo.Technicians (
                TechnicianID   INT IDENTITY(1,1) PRIMARY KEY,
                FullName       NVARCHAR(150) NOT NULL,
                Specialization NVARCHAR(100) NOT NULL,
                Phone          NVARCHAR(50)  NULL
            );

            IF OBJECT_ID(N'dbo.RepairJobs', N'U') IS NULL
            CREATE TABLE dbo.RepairJobs (
                RepairID           INT IDENTITY(1,1) PRIMARY KEY,
                DeviceID           INT NOT NULL,
                TechnicianID       INT NOT NULL,
                DateReceived       DATE NOT NULL,
                ProblemDescription NVARCHAR(1000) NOT NULL,
                Status             NVARCHAR(30) NOT NULL CHECK (Status IN
                  (N'Received', N'Diagnosing', N'In Progress', N'Waiting for Parts', N'Completed', N'Released')),
                FOREIGN KEY (DeviceID)     REFERENCES dbo.Devices(DeviceID)         ON DELETE NO ACTION,
                FOREIGN KEY (TechnicianID) REFERENCES dbo.Technicians(TechnicianID) ON DELETE NO ACTION
            );

            IF OBJECT_ID(N'dbo.RepairDetails', N'U') IS NULL
            CREATE TABLE dbo.RepairDetails (
                DetailID    INT IDENTITY(1,1) PRIMARY KEY,
                RepairID    INT NOT NULL UNIQUE,
                Diagnosis   NVARCHAR(1000) NULL,
                RepairNotes NVARCHAR(1000) NULL,
                LaborCost   BIGINT NOT NULL DEFAULT 0,
                PartsCost   BIGINT NOT NULL DEFAULT 0,
                FOREIGN KEY (RepairID) REFERENCES dbo.RepairJobs(RepairID) ON DELETE NO ACTION
            );

            IF OBJECT_ID(N'dbo.Payments', N'U') IS NULL
            CREATE TABLE dbo.Payments (
                PaymentID     INT IDENTITY(1,1) PRIMARY KEY,
                RepairID      INT NOT NULL,
                AmountPaid    BIGINT NOT NULL CHECK (AmountPaid > 0),
                PaymentDate   DATE NOT NULL,
                PaymentMethod NVARCHAR(50) NOT NULL,
                FOREIGN KEY (RepairID) REFERENCES dbo.RepairJobs(RepairID) ON DELETE NO ACTION
            );

            IF OBJECT_ID(N'dbo.AppMetadata', N'U') IS NULL
            CREATE TABLE dbo.AppMetadata (
                [Key]   NVARCHAR(100) NOT NULL PRIMARY KEY,
                [Value] NVARCHAR(200) NOT NULL
            );

            -- Indexes: speed up the joins and searches used by the repositories.
            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'idx_devices_customer' AND object_id = OBJECT_ID(N'dbo.Devices'))
                CREATE INDEX idx_devices_customer ON dbo.Devices(CustomerID);
            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'idx_repairs_device' AND object_id = OBJECT_ID(N'dbo.RepairJobs'))
                CREATE INDEX idx_repairs_device ON dbo.RepairJobs(DeviceID);
            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'idx_repairs_tech' AND object_id = OBJECT_ID(N'dbo.RepairJobs'))
                CREATE INDEX idx_repairs_tech ON dbo.RepairJobs(TechnicianID);
            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'idx_repairs_status' AND object_id = OBJECT_ID(N'dbo.RepairJobs'))
                CREATE INDEX idx_repairs_status ON dbo.RepairJobs(Status);
            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'idx_payments_repair' AND object_id = OBJECT_ID(N'dbo.Payments'))
                CREATE INDEX idx_payments_repair ON dbo.Payments(RepairID);

            -- Default technicians (inserted only once).
            IF NOT EXISTS (SELECT 1 FROM dbo.Technicians WHERE FullName = N'Juan Dela Cruz')
                INSERT INTO dbo.Technicians (FullName, Specialization, Phone)
                VALUES (N'Juan Dela Cruz', N'General Repair', N'09170000001');

            IF NOT EXISTS (SELECT 1 FROM dbo.Technicians WHERE FullName = N'Maria Reyes')
                INSERT INTO dbo.Technicians (FullName, Specialization, Phone)
                VALUES (N'Maria Reyes', N'Laptop Repair', N'09170000002');

            IF NOT EXISTS (SELECT 1 FROM dbo.Technicians WHERE FullName = N'Pedro Santos')
                INSERT INTO dbo.Technicians (FullName, Specialization, Phone)
                VALUES (N'Pedro Santos', N'Desktop Repair', N'09170000003');
            """;
    }
}
