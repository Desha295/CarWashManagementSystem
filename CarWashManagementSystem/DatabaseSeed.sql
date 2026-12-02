USE [CarWashManagementSystemDb];
GO

-- Demonstration credentials are intentionally compatible with the current app,
-- which compares tbEmployer.password as plain text. Never use these accounts in production.
-- The existence check makes this script safe to run repeatedly and never resets a password.
IF NOT EXISTS (SELECT 1 FROM dbo.tbEmployer WHERE name = 'DemoManager')
    INSERT dbo.tbEmployer(name, phone, address, dob, gender, role, salary, password)
    VALUES ('DemoManager', '0000000000', 'Demo account', '1990-01-01', 'Male', 'Manager', 0, 'WashManager2026!');
GO
IF NOT EXISTS (SELECT 1 FROM dbo.tbEmployer WHERE name = 'DemoSupervisor')
    INSERT dbo.tbEmployer(name, phone, address, dob, gender, role, salary, password)
    VALUES ('DemoSupervisor', '0000000000', 'Demo account', '1990-01-01', 'Male', 'Supervisor', 0, 'WashSupervisor2026!');
GO
IF NOT EXISTS (SELECT 1 FROM dbo.tbEmployer WHERE name = 'DemoCashier')
    INSERT dbo.tbEmployer(name, phone, address, dob, gender, role, salary, password)
    VALUES ('DemoCashier', '0000000000', 'Demo account', '1990-01-01', 'Male', 'Cashier', 0, 'WashCashier2026!');
GO
IF NOT EXISTS (SELECT 1 FROM dbo.tbEmployer WHERE name = 'DemoWorker')
    INSERT dbo.tbEmployer(name, phone, address, dob, gender, role, salary, password)
    VALUES ('DemoWorker', '0000000000', 'Demo account', '1990-01-01', 'Male', 'Worker', 0, 'WashWorker2026!');
GO

-- Add neutral company details only if the company table has no row.
IF NOT EXISTS (SELECT 1 FROM dbo.tbCompany)
    INSERT dbo.tbCompany(name, address) VALUES ('Car Wash Demo', 'Local Demo Location');
GO
