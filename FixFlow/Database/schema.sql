-- FixFlow schema for SQL Server (T-SQL). Safe to run more than once.
-- AmountPaid / LaborCost / PartsCost are stored as BIGINT cents.

use Lynze_db;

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
