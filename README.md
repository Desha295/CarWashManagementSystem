# Car Wash Management System

Windows Forms desktop application targeting **.NET Framework 4.8**. It uses SQL Server LocalDB and the existing `DBCarWash.mdf` through the `CarWashDb` connection entry in `CarWashManagementSystem/App.config`.

## Setup and run

1. Install .NET Framework 4.8 and SQL Server Express LocalDB.
2. Open `CarWashManagementSystem.sln` in Visual Studio 2022 or later. Restore the legacy packages in `CarWashManagementSystem/packages.config` and the `Microsoft.Data.SqlClient` `PackageReference` in the project file, then build the solution.
3. The repository's MDF is the current application database. Back it up before manual maintenance. At startup, the application performs additive schema preparation only: it adds the optional customer email and wash workflow columns if missing, and adds an identity primary key to `tbCompany` if that legacy table has no key. It does not delete rows or drop tables.
4. To create a fresh SQL Server database, run `CarWashManagementSystem/DatabaseSetup.sql`. It creates the application's tables, keys, relationships, checks, and optional neutral catalog examples. Existing tables are left in place; it does not drop or replace data. The supplied MDF already contains the legacy schema, so keep using it unless you intentionally configure a separate database for a fresh setup.
5. Build and run the solution. The checked-in LocalDB connection string and service credentials remain placeholders/local settings; do not commit live credentials or API tokens.

## Database schema notes

The checked-in MDF uses legacy SQL types and sizes: most names and status columns are `VARCHAR(50)`, `tbCustomer.address` and `tbEmployer.address` are `TEXT`, vehicle class is stored as `VARCHAR(50)`, and date-only columns use `DATE`. The code and setup script match these definitions. The database originally had no key on `tbCompany`; startup adds an identity `id` column and primary key without replacing the existing company row, allowing updates by key.

## SQL client

All database code uses `Microsoft.Data.SqlClient` 6.1.8. Microsoft supports the driver on .NET Framework 4.6.2 and later, so it is compatible with this project's .NET Framework 4.8 target. Version 6.1.8 belongs to the supported LTS release line. Its dependencies are restored through the project `PackageReference`; the ReportViewer and SQL Server Types packages remain in `packages.config`.

## Database behavior

Customer registration, customer check-in, service creation, and payment settlement use database operations. Multi-step registration, service requests, and settlement share one connection and transaction and commit on success or roll back on failure. Searches, date filters, updates, and deletes use SQL parameters. Reports and dashboard totals are queried from database records. The customer form binds its vehicle type `DataTable` through a `BindingSource`; custom action grids remain manually populated to preserve their existing layout. The receipt uses the typed `DataSet` and a disposed `SqlDataAdapter`.
