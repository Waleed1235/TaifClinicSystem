-- Clinic Management System Database (SQL Server)
-- Two linked tables: Doctors (PK) -> Appointments (FK)

IF DB_ID(N'ClinicDB') IS NULL
BEGIN
    CREATE DATABASE ClinicDB;
END
GO

USE ClinicDB;
GO

-- Disable identity cache so IDs do not jump by 1000 after restarts
ALTER DATABASE SCOPED CONFIGURATION SET IDENTITY_CACHE = OFF;
GO

-- Drop existing tables in FK order
IF OBJECT_ID(N'dbo.Appointments', N'U') IS NOT NULL
    DROP TABLE dbo.Appointments;
IF OBJECT_ID(N'dbo.Doctors', N'U') IS NOT NULL
    DROP TABLE dbo.Doctors;
GO

-- Doctors table (Primary Key)
CREATE TABLE Doctors (
    DoctorID INT PRIMARY KEY IDENTITY(1,1),
    DoctorName NVARCHAR(100) NOT NULL,
    Specialty NVARCHAR(100) NOT NULL,
    ConsultationFee DECIMAL(10, 2) NOT NULL
);
GO

-- Appointments table (Foreign Key -> Doctors)
CREATE TABLE Appointments (
    AppointmentID INT PRIMARY KEY IDENTITY(1,1),
    PatientName NVARCHAR(150) NOT NULL,
    Phone NVARCHAR(20) NOT NULL,
    AppointmentDate DATE NOT NULL,
    Fee DECIMAL(10, 2) NOT NULL,
    Status NVARCHAR(30) NOT NULL DEFAULT N'مؤكد',
    DoctorID INT NOT NULL FOREIGN KEY REFERENCES Doctors(DoctorID)
);
GO

-- Seed sample doctors
INSERT INTO Doctors (DoctorName, Specialty, ConsultationFee) VALUES
    (N'د. أحمد الغامدي', N'طب عام', 150.00),
    (N'د. سارة العتيبي', N'طب أطفال', 200.00),
    (N'د. خالد الزهراني', N'طب أسنان', 250.00),
    (N'د. نورة الحربي', N'الجلدية', 220.00);
GO

-- Seed sample appointments
INSERT INTO Appointments (PatientName, Phone, AppointmentDate, Fee, Status, DoctorID) VALUES
    (N'محمد عبدالله القحطاني', N'0501234567', '2026-12-12', 150.00, N'مكتمل', 1),
    (N'فهد سعيد الشهري', N'0559876543', '2026-12-12', 200.00, N'مؤكد', 2),
    (N'ريم ناصر السبيعي', N'0543217890', '2026-12-13', 250.00, N'مؤكد', 3),
    (N'سلطان علي المطيري', N'0561122334', '2026-12-13', 220.00, N'مكتمل', 4),
    (N'هند فهد العنزي', N'0534455667', '2026-12-14', 150.00, N'مؤكد', 1);
GO

-- Verify joined data
SELECT
    a.AppointmentID,
    a.PatientName,
    a.Phone,
    a.AppointmentDate,
    d.DoctorName,
    d.Specialty,
    a.Fee,
    a.Status
FROM Appointments a
INNER JOIN Doctors d ON a.DoctorID = d.DoctorID
ORDER BY a.AppointmentDate, a.AppointmentID;
GO
