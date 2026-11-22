PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS Customers (
    CustomerID INTEGER PRIMARY KEY AUTOINCREMENT,
    FullName TEXT NOT NULL,
    Phone TEXT NOT NULL,
    Email TEXT,
    Address TEXT
);

CREATE TABLE IF NOT EXISTS Devices (
    DeviceID INTEGER PRIMARY KEY AUTOINCREMENT,
    CustomerID INTEGER NOT NULL,
    DeviceType TEXT NOT NULL CHECK (DeviceType IN ('Laptop', 'Desktop')),
    Brand TEXT NOT NULL,
    Model TEXT NOT NULL,
    SerialNumber TEXT,
    ConditionNote TEXT,
    FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID) ON DELETE RESTRICT
);

CREATE TABLE IF NOT EXISTS Technicians (
    TechnicianID INTEGER PRIMARY KEY AUTOINCREMENT,
    FullName TEXT NOT NULL,
    Specialization TEXT NOT NULL,
    Phone TEXT
);

CREATE TABLE IF NOT EXISTS RepairJobs (
    RepairID INTEGER PRIMARY KEY AUTOINCREMENT,
    DeviceID INTEGER NOT NULL,
    TechnicianID INTEGER NOT NULL,
    DateReceived TEXT NOT NULL,
    ProblemDescription TEXT NOT NULL,
    Status TEXT NOT NULL CHECK (Status IN
      ('Received', 'Diagnosing', 'In Progress', 'Waiting for Parts', 'Completed', 'Released')),
    FOREIGN KEY (DeviceID) REFERENCES Devices(DeviceID) ON DELETE RESTRICT,
    FOREIGN KEY (TechnicianID) REFERENCES Technicians(TechnicianID) ON DELETE RESTRICT
);

CREATE TABLE IF NOT EXISTS RepairDetails (
    DetailID INTEGER PRIMARY KEY AUTOINCREMENT,
    RepairID INTEGER NOT NULL UNIQUE,
    Diagnosis TEXT,
    RepairNotes TEXT,
    LaborCost INTEGER NOT NULL DEFAULT 0,
    PartsCost INTEGER NOT NULL DEFAULT 0,
    FOREIGN KEY (RepairID) REFERENCES RepairJobs(RepairID) ON DELETE RESTRICT
);

CREATE TABLE IF NOT EXISTS Payments (
    PaymentID INTEGER PRIMARY KEY AUTOINCREMENT,
    RepairID INTEGER NOT NULL,
    AmountPaid INTEGER NOT NULL CHECK (AmountPaid > 0),
    PaymentDate TEXT NOT NULL,
    PaymentMethod TEXT NOT NULL,
    FOREIGN KEY (RepairID) REFERENCES RepairJobs(RepairID) ON DELETE RESTRICT
);

-- Indexes: speed up the joins and searches used by the repositories.
CREATE INDEX IF NOT EXISTS idx_devices_customer  ON Devices(CustomerID);
CREATE INDEX IF NOT EXISTS idx_repairs_device    ON RepairJobs(DeviceID);
CREATE INDEX IF NOT EXISTS idx_repairs_tech      ON RepairJobs(TechnicianID);
CREATE INDEX IF NOT EXISTS idx_repairs_status    ON RepairJobs(Status);
CREATE INDEX IF NOT EXISTS idx_payments_repair   ON Payments(RepairID);

-- Default technicians (inserted only once).
INSERT INTO Technicians (FullName, Specialization, Phone)
SELECT 'Juan Dela Cruz', 'General Repair', '09170000001'
WHERE NOT EXISTS (
    SELECT 1 FROM Technicians
    WHERE FullName = 'Juan Dela Cruz'
);

INSERT INTO Technicians (FullName, Specialization, Phone)
SELECT 'Maria Reyes', 'Laptop Repair', '09170000002'
WHERE NOT EXISTS (
    SELECT 1 FROM Technicians
     WHERE FullName = 'Maria Reyes'
);

INSERT INTO Technicians (FullName, Specialization, Phone)
SELECT 'Pedro Santos', 'Desktop Repair', '09170000003'
WHERE NOT EXISTS (
    SELECT 1 FROM Technicians
    WHERE FullName = 'Pedro Santos'
);
