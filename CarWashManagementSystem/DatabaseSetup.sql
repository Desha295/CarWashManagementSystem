IF DB_ID(N'DBCarWash') IS NULL
    CREATE DATABASE DBCarWash;
GO
USE DBCarWash;
GO

-- Safe, additive bootstrap: creates missing objects only; never drops or overwrites data.
IF OBJECT_ID(N'dbo.tbVehicleType', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbVehicleType (
        id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_tbVehicleType PRIMARY KEY,
        name NVARCHAR(100) NOT NULL,
        class INT NOT NULL CONSTRAINT DF_tbVehicleType_class DEFAULT (1),
        CONSTRAINT UQ_tbVehicleType_name UNIQUE (name),
        CONSTRAINT CK_tbVehicleType_class CHECK (class > 0)
    );
END;
GO
IF OBJECT_ID(N'dbo.tbCustomer', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbCustomer (
        id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_tbCustomer PRIMARY KEY,
        vid INT NOT NULL,
        name NVARCHAR(100) NOT NULL,
        phone NVARCHAR(50) NOT NULL,
        carno NVARCHAR(50) NOT NULL,
        carmodel NVARCHAR(100) NOT NULL,
        address NVARCHAR(250) NOT NULL,
        points INT NOT NULL CONSTRAINT DF_tbCustomer_points DEFAULT (0),
        email NVARCHAR(254) NULL,
        CONSTRAINT FK_tbCustomer_tbVehicleType FOREIGN KEY (vid) REFERENCES dbo.tbVehicleType(id),
        CONSTRAINT CK_tbCustomer_points CHECK (points >= 0)
    );
END;
GO
IF COL_LENGTH(N'dbo.tbCustomer', N'email') IS NULL ALTER TABLE dbo.tbCustomer ADD email NVARCHAR(254) NULL;
GO
IF OBJECT_ID(N'dbo.tbService', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbService (
        id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_tbService PRIMARY KEY,
        name NVARCHAR(100) NOT NULL CONSTRAINT UQ_tbService_name UNIQUE,
        price DECIMAL(18,2) NOT NULL,
        CONSTRAINT CK_tbService_price CHECK (price >= 0)
    );
END;
GO
IF OBJECT_ID(N'dbo.tbEmployer', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbEmployer (
        id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_tbEmployer PRIMARY KEY,
        name NVARCHAR(100) NOT NULL,
        phone NVARCHAR(50) NOT NULL,
        address NVARCHAR(250) NOT NULL,
        dob DATETIME NOT NULL,
        gender NVARCHAR(20) NOT NULL,
        role NVARCHAR(50) NOT NULL,
        salary DECIMAL(18,2) NOT NULL CONSTRAINT DF_tbEmployer_salary DEFAULT (0),
        password NVARCHAR(128) NOT NULL,
        CONSTRAINT CK_tbEmployer_salary CHECK (salary >= 0)
    );
END;
GO
IF OBJECT_ID(N'dbo.tbCostofGood', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbCostofGood (
        id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_tbCostofGood PRIMARY KEY,
        costname NVARCHAR(100) NOT NULL,
        cost DECIMAL(18,2) NOT NULL,
        date DATETIME NOT NULL,
        CONSTRAINT CK_tbCostofGood_cost CHECK (cost >= 0)
    );
END;
GO
IF OBJECT_ID(N'dbo.tbCompany', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbCompany (
        id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_tbCompany PRIMARY KEY,
        name NVARCHAR(100) NOT NULL,
        address NVARCHAR(250) NOT NULL
    );
END;
GO
IF OBJECT_ID(N'dbo.tbCash', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbCash (
        id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_tbCash PRIMARY KEY,
        transno NVARCHAR(30) NOT NULL,
        cid INT NOT NULL,
        sid INT NOT NULL,
        vid INT NOT NULL,
        price DECIMAL(18,2) NOT NULL,
        date DATETIME NOT NULL CONSTRAINT DF_tbCash_date DEFAULT (GETDATE()),
        status NVARCHAR(20) NOT NULL CONSTRAINT DF_tbCash_status DEFAULT (N'Pending'),
        washstatus NVARCHAR(20) NOT NULL CONSTRAINT DF_tbCash_washstatus DEFAULT (N'Waiting'),
        washstartedat DATETIME NULL,
        washreadyat DATETIME NULL,
        washdeliveredat DATETIME NULL,
        CONSTRAINT FK_tbCash_tbCustomer FOREIGN KEY (cid) REFERENCES dbo.tbCustomer(id),
        CONSTRAINT FK_tbCash_tbService FOREIGN KEY (sid) REFERENCES dbo.tbService(id),
        CONSTRAINT FK_tbCash_tbVehicleType FOREIGN KEY (vid) REFERENCES dbo.tbVehicleType(id),
        CONSTRAINT CK_tbCash_price CHECK (price >= 0),
        CONSTRAINT CK_tbCash_status CHECK (status IN (N'Pending', N'Sold'))
    );
    CREATE INDEX IX_tbCash_transno_status ON dbo.tbCash(transno, status);
    CREATE INDEX IX_tbCash_date_status ON dbo.tbCash(date, status);
END;
GO
IF COL_LENGTH(N'dbo.tbCash', N'washstatus') IS NULL ALTER TABLE dbo.tbCash ADD washstatus NVARCHAR(20) NOT NULL CONSTRAINT DF_tbCash_washstatus DEFAULT (N'Waiting') WITH VALUES;
IF COL_LENGTH(N'dbo.tbCash', N'washstartedat') IS NULL ALTER TABLE dbo.tbCash ADD washstartedat DATETIME NULL;
IF COL_LENGTH(N'dbo.tbCash', N'washreadyat') IS NULL ALTER TABLE dbo.tbCash ADD washreadyat DATETIME NULL;
IF COL_LENGTH(N'dbo.tbCash', N'washdeliveredat') IS NULL ALTER TABLE dbo.tbCash ADD washdeliveredat DATETIME NULL;
GO
-- Optional neutral demo catalog entries; inserts only when the catalog is empty.
IF NOT EXISTS (SELECT 1 FROM dbo.tbVehicleType)
    INSERT dbo.tbVehicleType(name,class) VALUES (N'Sedan',1),(N'SUV',2),(N'Truck',3);
IF NOT EXISTS (SELECT 1 FROM dbo.tbService)
    INSERT dbo.tbService(name,price) VALUES (N'Basic Wash',10.00),(N'Full Wash',20.00);
GO
