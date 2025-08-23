/**************************************************************
   Pharmacy Management System - Database Script
   Author: Augustine Niyung
   Date:   2025-08-23
   Purpose: Creates all necessary tables, constraints, 
            sample data, views, and stored procedures 
            for the Pharmacy Management System
**************************************************************/

--==============================================================
-- Drop existing tables if re-running script
--==============================================================
IF OBJECT_ID('dbo.Sales','U') IS NOT NULL DROP TABLE dbo.Sales;
IF OBJECT_ID('dbo.Customers','U') IS NOT NULL DROP TABLE dbo.Customers;
IF OBJECT_ID('dbo.Medicines','U') IS NOT NULL DROP TABLE dbo.Medicines;
GO

--==============================================================
-- Tables
--==============================================================

-- Medicines table: stores pharmacy inventory
CREATE TABLE dbo.Medicines (
    MedicineID INT IDENTITY(1,1) PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Category VARCHAR(100) NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    Quantity INT NOT NULL CHECK (Quantity >= 0)
);
GO

-- Sales table: medicine purchases
CREATE TABLE dbo.Sales (
    SaleID INT IDENTITY(1,1) PRIMARY KEY,
    MedicineID INT NOT NULL,
    Quantity INT NOT NULL CHECK (Quantity > 0),
    SaleDate DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Sales_Medicine FOREIGN KEY (MedicineID) REFERENCES dbo.Medicines(MedicineID)
);
GO

--==============================================================
-- Sample Data
--==============================================================

-- Medicines
INSERT INTO dbo.Medicines (Name, Category, Price, Quantity) VALUES
('Paracetamol 500mg', 'Pain Relief', 2.50, 100),
('Amoxicillin 250mg', 'Antibiotics', 5.00, 50),
('Ibuprofen 200mg', 'Pain Relief', 3.20, 75),
('Cough Syrup', 'Cough', 7.50, 40),
('Vitamin C 1000mg', 'Vitamin', 10.00, 60);

GO

-- Sales (example purchases)
INSERT INTO dbo.Sales (MedicineID, Quantity) VALUES
(1, 2),   -- Sold 2 Paracetamol
(3, 1),   -- Sold 1 Ibuprofen
(5, 3),   -- Sold 3 Vitamin C
(2, 1);   -- Sold 1 Amoxicillin
GO

--==============================================================
-- Indexes
--==============================================================

-- Index to quickly find medicines by name
CREATE INDEX IX_Medicines_Name ON dbo.Medicines(Name);
GO

-- Index to optimize sales search by date
CREATE INDEX IX_Sales_Date ON dbo.Sales(SaleDate);
GO

--==============================================================
-- Views
--==============================================================

-- View to show detailed sales with total amount
IF OBJECT_ID('dbo.SalesView', 'V') IS NOT NULL
    DROP VIEW dbo.SalesView;
GO

CREATE VIEW dbo.SalesView AS
SELECT 
    s.SaleID,
    s.MedicineID,
    m.Name AS MedicineName,
    s.Quantity,
    s.SaleDate,
    (s.Quantity * m.Price) AS TotalAmount
FROM dbo.Sales s
JOIN dbo.Medicines m ON s.MedicineID = m.MedicineID
GO

--==============================================================
-- Stored Procedures
--==============================================================

-- Drop stored procedures if they exist
IF OBJECT_ID('dbo.AddMedicine', 'P') IS NOT NULL
    DROP PROCEDURE dbo.AddMedicine;
GO

IF OBJECT_ID('dbo.SearchMedicine', 'P') IS NOT NULL
    DROP PROCEDURE dbo.SearchMedicine;
GO

IF OBJECT_ID('dbo.UpdateStock', 'P') IS NOT NULL
    DROP PROCEDURE dbo.UpdateStock;
GO

IF OBJECT_ID('dbo.RecordSale', 'P') IS NOT NULL
    DROP PROCEDURE dbo.RecordSale;
GO

IF OBJECT_ID('dbo.GetAllMedicines', 'P') IS NOT NULL
    DROP PROCEDURE dbo.GetAllMedicines;
GO


-- AddMedicine
CREATE PROCEDURE dbo.AddMedicine
    @Name VARCHAR(100),
    @Category VARCHAR(100),
    @Price DECIMAL(10,2),
    @Quantity INT
AS
BEGIN
    INSERT INTO dbo.Medicines (Name, Category, Price, Quantity)
    VALUES (@Name, @Category, @Price, @Quantity);
END;
GO

-- SearchMedicine
CREATE PROCEDURE dbo.SearchMedicine
    @SearchTerm VARCHAR(100)
AS
BEGIN
    SELECT * FROM dbo.Medicines
    WHERE Name LIKE '%' + @SearchTerm + '%'
       OR Category LIKE '%' + @SearchTerm + '%';
END;
GO

-- UpdateStock
CREATE PROCEDURE dbo.UpdateStock
    @MedicineID INT,
    @Quantity INT
AS
BEGIN
    UPDATE dbo.Medicines
    SET Quantity = @Quantity
    WHERE MedicineID = @MedicineID;
END;
GO

-- RecordSale
CREATE PROCEDURE dbo.RecordSale
    @MedicineID INT,
    @QuantitySold INT
AS
BEGIN
    -- Insert sale record
    INSERT INTO dbo.Sales (MedicineID, Quantity)
    VALUES (@MedicineID, @QuantitySold);

    -- Update stock
    UPDATE dbo.Medicines
    SET Quantity = Quantity - @QuantitySold
    WHERE MedicineID = @MedicineID;
END;
GO

-- GetAllMedicines
CREATE PROCEDURE dbo.GetAllMedicines
AS
BEGIN
    SELECT * FROM dbo.Medicines;
END;
GO
