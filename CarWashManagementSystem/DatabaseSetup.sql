IF DB_ID(N'CarWashManagementSystemDb') IS NULL
    CREATE DATABASE [CarWashManagementSystemDb];
GO
USE [CarWashManagementSystemDb];
GO

-- Additive bootstrap only. Existing tables and rows are never dropped or replaced.
IF OBJECT_ID(N'dbo.tbVehicleType', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbVehicleType (
        id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_tbVehicleType PRIMARY KEY,
        name VARCHAR(50) NOT NULL,
        class VARCHAR(50) NOT NULL,
        CONSTRAINT UQ_tbVehicleType_name UNIQUE (name)
    );
END;
GO
IF OBJECT_ID(N'dbo.tbCustomer', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbCustomer (
        id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_tbCustomer PRIMARY KEY,
        vid INT NOT NULL,
        name VARCHAR(50) NOT NULL,
        phone VARCHAR(50) NOT NULL,
        carno VARCHAR(50) NOT NULL,
        carmodel VARCHAR(50) NOT NULL,
        address TEXT NULL,
        points INT NOT NULL CONSTRAINT DF_tbCustomer_points DEFAULT (0),
        email NVARCHAR(254) NULL,
        CONSTRAINT FK_tbCustomer_tbVehicleType FOREIGN KEY (vid) REFERENCES dbo.tbVehicleType(id),
        CONSTRAINT CK_tbCustomer_points CHECK (points >= 0)
    );
END;
GO
IF COL_LENGTH(N'dbo.tbCustomer', N'email') IS NULL
    ALTER TABLE dbo.tbCustomer ADD email NVARCHAR(254) NULL;
GO
IF OBJECT_ID(N'dbo.tbService', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbService (
        id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_tbService PRIMARY KEY,
        name VARCHAR(50) NOT NULL CONSTRAINT UQ_tbService_name UNIQUE,
        price DECIMAL(18,2) NOT NULL,
        CONSTRAINT CK_tbService_price CHECK (price >= 0)
    );
END;
GO
IF OBJECT_ID(N'dbo.tbEmployer', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbEmployer (
        id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_tbEmployer PRIMARY KEY,
        name VARCHAR(50) NOT NULL,
        phone VARCHAR(50) NOT NULL,
        address TEXT NULL,
        dob DATE NOT NULL,
        gender VARCHAR(50) NOT NULL,
        role VARCHAR(50) NOT NULL,
        salary DECIMAL(18,2) NOT NULL CONSTRAINT DF_tbEmployer_salary DEFAULT (0),
        password VARCHAR(50) NOT NULL,
        CONSTRAINT CK_tbEmployer_salary CHECK (salary >= 0)
    );
END;
GO
IF OBJECT_ID(N'dbo.tbCostofGood', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbCostofGood (
        id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_tbCostofGood PRIMARY KEY,
        costname VARCHAR(50) NOT NULL,
        cost DECIMAL(18,2) NOT NULL,
        date DATE NOT NULL,
        CONSTRAINT CK_tbCostofGood_cost CHECK (cost >= 0)
    );
END;
GO
IF OBJECT_ID(N'dbo.tbCompany', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbCompany (
        id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_tbCompany PRIMARY KEY,
        name VARCHAR(50) NOT NULL,
        address VARCHAR(50) NOT NULL
    );
END
ELSE
BEGIN
    -- The supplied MDF has no company key. Add one without changing existing company rows.
    IF COL_LENGTH(N'dbo.tbCompany', N'id') IS NULL
        ALTER TABLE dbo.tbCompany ADD id INT IDENTITY(1,1) NOT NULL;
    IF NOT EXISTS (SELECT 1 FROM sys.key_constraints WHERE parent_object_id=OBJECT_ID(N'dbo.tbCompany') AND type='PK')
        ALTER TABLE dbo.tbCompany ADD CONSTRAINT PK_tbCompany PRIMARY KEY (id);
END;
GO
IF OBJECT_ID(N'dbo.tbCash', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbCash (
        id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_tbCash PRIMARY KEY,
        transno VARCHAR(50) NOT NULL,
        cid INT NOT NULL,
        sid INT NOT NULL,
        vid INT NOT NULL,
        price DECIMAL(18,2) NOT NULL,
        date DATE NOT NULL CONSTRAINT DF_tbCash_date DEFAULT (GETDATE()),
        status VARCHAR(50) NOT NULL CONSTRAINT DF_tbCash_status DEFAULT ('Pending'),
        washstatus NVARCHAR(20) NOT NULL CONSTRAINT DF_tbCash_washstatus DEFAULT (N'Waiting'),
        washstartedat DATETIME NULL,
        washreadyat DATETIME NULL,
        washdeliveredat DATETIME NULL,
        CONSTRAINT FK_tbCash_tbCustomer FOREIGN KEY (cid) REFERENCES dbo.tbCustomer(id),
        CONSTRAINT FK_tbCash_tbService FOREIGN KEY (sid) REFERENCES dbo.tbService(id),
        CONSTRAINT FK_tbCash_tbVehicleType FOREIGN KEY (vid) REFERENCES dbo.tbVehicleType(id),
        CONSTRAINT CK_tbCash_price CHECK (price >= 0),
        CONSTRAINT CK_tbCash_status CHECK (status IN ('Pending', 'Sold'))
    );
    CREATE INDEX IX_tbCash_transno_status ON dbo.tbCash(transno, status);
    CREATE INDEX IX_tbCash_date_status ON dbo.tbCash(date, status);
END;
GO
IF COL_LENGTH(N'dbo.tbCash', N'washstatus') IS NULL
    ALTER TABLE dbo.tbCash ADD washstatus NVARCHAR(20) NOT NULL CONSTRAINT DF_tbCash_washstatus DEFAULT (N'Waiting') WITH VALUES;
IF COL_LENGTH(N'dbo.tbCash', N'washstartedat') IS NULL ALTER TABLE dbo.tbCash ADD washstartedat DATETIME NULL;
IF COL_LENGTH(N'dbo.tbCash', N'washreadyat') IS NULL ALTER TABLE dbo.tbCash ADD washreadyat DATETIME NULL;
IF COL_LENGTH(N'dbo.tbCash', N'washdeliveredat') IS NULL ALTER TABLE dbo.tbCash ADD washdeliveredat DATETIME NULL;
GO
-- Optional neutral catalog examples, added only when a catalog is empty.
IF NOT EXISTS (SELECT 1 FROM dbo.tbVehicleType)
    INSERT dbo.tbVehicleType(name,class) VALUES ('Sedan','1'),('SUV','2'),('Truck','3');
IF NOT EXISTS (SELECT 1 FROM dbo.tbService)
    INSERT dbo.tbService(name,price) VALUES ('Basic Wash',10.00),('Full Wash',20.00);
GO
