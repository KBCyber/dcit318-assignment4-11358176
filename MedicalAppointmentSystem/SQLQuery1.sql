-- Create Database
IF DB_ID('MedicalDB') IS NULL
BEGIN
CREATE DATABASE MedicalDB;
END
GO
USE MedicalDB;
GO


-- Drop existing tables 
IF OBJECT_ID('dbo.Appointments','U') IS NOT NULL DROP TABLE dbo.Appointments;
IF OBJECT_ID('dbo.Doctors','U') IS NOT NULL DROP TABLE dbo.Doctors;
IF OBJECT_ID('dbo.Patients','U') IS NOT NULL DROP TABLE dbo.Patients;
GO


-- Tables
CREATE TABLE dbo.Doctors (
DoctorID INT IDENTITY(1,1) PRIMARY KEY,
FullName VARCHAR(100) NOT NULL,
Specialty VARCHAR(100) NOT NULL,
Availability BIT NOT NULL DEFAULT 1
);


CREATE TABLE dbo.Patients (
PatientID INT IDENTITY(1,1) PRIMARY KEY,
FullName VARCHAR(100) NOT NULL,
Email VARCHAR(150) NOT NULL
);


CREATE TABLE dbo.Appointments (
AppointmentID INT IDENTITY(1,1) PRIMARY KEY,
DoctorID INT NOT NULL,
PatientID INT NOT NULL,
AppointmentDate DATETIME NOT NULL,
Notes VARCHAR(500) NULL,
CONSTRAINT FK_Appointments_Doctor FOREIGN KEY (DoctorID) REFERENCES dbo.Doctors(DoctorID),
CONSTRAINT FK_Appointments_Patient FOREIGN KEY (PatientID) REFERENCES dbo.Patients(PatientID)
);


INSERT INTO dbo.Doctors (FullName, Specialty, Availability) VALUES
('Dr. Ama Boateng', 'General Medicine', 1),
('Dr. Kwesi Mensah', 'Cardiology', 1),
('Dr. Abena Serwaa', 'Dermatology', 0),
('Dr. Kojo Owusu', 'Pediatrics', 1),
('Dr. Linda Asare', 'Neurology', 1);


INSERT INTO dbo.Patients (FullName, Email) VALUES
('Augustine Ninyung', 'augustine@example.com'),
('Emmanuel Kofi', 'ekofi@example.com'),
('Akua Badu', 'akua.badu@example.com'),
('Yaw Antwi', 'yaw.antwi@example.com');


CREATE INDEX IX_Appointments_DoctorDate ON dbo.Appointments(DoctorID, AppointmentDate);