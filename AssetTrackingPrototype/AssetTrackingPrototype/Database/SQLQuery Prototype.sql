CREATE DATABASE ScottishGlenAssetTracking;
GO

USE ScottishGlenAssetTracking;
GO

CREATE TABLE Departments (
    DepartmentID INT IDENTITY(1,1) PRIMARY KEY,
    DepartmentName NVARCHAR(50) NOT NULL UNIQUE,

    CONSTRAINT CK_Departments_DepartmentName
        CHECK (DepartmentName IN (
            N'Finance',
            N'Human Resources',
            N'Operations',
            N'Sales',
            N'Information Technology'
        ))
);
GO

INSERT INTO Departments (DepartmentName)
VALUES
    (N'Finance'),
    (N'Human Resources'),
    (N'Operations'),
    (N'Sales'),
    (N'Information Technology');
GO

CREATE TABLE Employees (
    EmployeeID INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    EmailAddress NVARCHAR(254) NOT NULL UNIQUE,
    DepartmentID INT NOT NULL,

    CONSTRAINT FK_Employees_Departments
        FOREIGN KEY (DepartmentID)
        REFERENCES Departments(DepartmentID)
);
GO

CREATE TABLE Assets (
    AssetID INT IDENTITY(1,1) PRIMARY KEY,
    SystemName NVARCHAR(255) NOT NULL,
    Model NVARCHAR(255) NULL,
    Manufacturer NVARCHAR(255) NULL,
    AssetType NVARCHAR(100) NOT NULL,
    IPAddress VARCHAR(45) NULL,
    PurchaseDate DATE NULL,
    Notes NVARCHAR(MAX) NULL,
    EmployeeID INT NOT NULL,

    CONSTRAINT FK_Assets_Employees
        FOREIGN KEY (EmployeeID)
        REFERENCES Employees(EmployeeID)
);
GO

CREATE INDEX IX_Assets_EmployeeID
    ON Assets(EmployeeID);
GO

CREATE INDEX IX_Assets_SystemName
    ON Assets(SystemName);
GO

CREATE INDEX IX_Employees_DepartmentID
    ON Employees(DepartmentID);
GO