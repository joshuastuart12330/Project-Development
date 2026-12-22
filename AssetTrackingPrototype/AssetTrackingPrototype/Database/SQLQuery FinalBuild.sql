-- =============================================
-- ScottishGlen Asset Tracking System
-- Part 3 - Database Expansion
-- =============================================

SET XACT_ABORT ON;

BEGIN TRANSACTION;

-- =============================================
-- Software Assets
-- =============================================

CREATE TABLE dbo.SoftwareAssets (
    SoftwareAssetID INT IDENTITY(1,1) PRIMARY KEY,
    OperatingSystemName NVARCHAR(150) NOT NULL,
    Version NVARCHAR(100) NOT NULL,
    Manufacturer NVARCHAR(100) NOT NULL,
    EmployeeID INT NOT NULL,

    CONSTRAINT FK_SoftwareAssets_Employees
        FOREIGN KEY (EmployeeID)
        REFERENCES dbo.Employees(EmployeeID),

    CONSTRAINT CK_SoftwareAssets_Name
        CHECK (LEN(LTRIM(RTRIM(OperatingSystemName))) > 0),

    CONSTRAINT CK_SoftwareAssets_Version
        CHECK (LEN(LTRIM(RTRIM(Version))) > 0),

    CONSTRAINT CK_SoftwareAssets_Manufacturer
        CHECK (LEN(LTRIM(RTRIM(Manufacturer))) > 0)
);

-- =============================================
-- Hardware and Software Installations
-- =============================================

CREATE TABLE dbo.Installations (
    InstallationID INT IDENTITY(1,1) PRIMARY KEY,
    AssetID INT NOT NULL,
    SoftwareAssetID INT NOT NULL,

    DateLinked DATETIME2(0) NOT NULL
        CONSTRAINT DF_Installations_DateLinked
        DEFAULT SYSUTCDATETIME(),

    CONSTRAINT FK_Installations_Assets
        FOREIGN KEY (AssetID)
        REFERENCES dbo.Assets(AssetID),

    CONSTRAINT FK_Installations_SoftwareAssets
        FOREIGN KEY (SoftwareAssetID)
        REFERENCES dbo.SoftwareAssets(SoftwareAssetID),

    CONSTRAINT UQ_Installations_HardwareSoftware
        UNIQUE (AssetID, SoftwareAssetID)
);

-- =============================================
-- User Accounts
-- =============================================

CREATE TABLE dbo.UserAccounts (
    UserAccountID INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeID INT NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,

    IsActive BIT NOT NULL
        CONSTRAINT DF_UserAccounts_IsActive
        DEFAULT 1,

    CreatedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_UserAccounts_CreatedAt
        DEFAULT SYSUTCDATETIME(),

    CONSTRAINT FK_UserAccounts_Employees
        FOREIGN KEY (EmployeeID)
        REFERENCES dbo.Employees(EmployeeID),

    CONSTRAINT CK_UserAccounts_PasswordHash
        CHECK (LEN(LTRIM(RTRIM(PasswordHash))) > 0)
);

-- =============================================
-- Indexes for improved query performance
-- =============================================

CREATE INDEX IX_SoftwareAssets_EmployeeID
    ON dbo.SoftwareAssets(EmployeeID);

CREATE INDEX IX_SoftwareAssets_OperatingSystemName
    ON dbo.SoftwareAssets(OperatingSystemName);

CREATE INDEX IX_Installations_SoftwareAssetID
    ON dbo.Installations(SoftwareAssetID);

COMMIT TRANSACTION;
GO