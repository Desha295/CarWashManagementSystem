# Car Wash Management System

Windows Forms application targeting **.NET Framework 4.8**. The application connects to a SQL Server LocalDB database using the `CarWashDb` connection string in `CarWashManagementSystem/App.config` and the existing `DBCarWash.mdf` file.

## Database setup

1. Install .NET Framework 4.8 and SQL Server Express LocalDB.
2. Open `CarWashManagementSystem.sln` in Visual Studio and restore the NuGet packages listed in `CarWashManagementSystem/packages.config`.
3. The checked-in MDF is the application's current database. Keep a backup before manual database maintenance. The application attaches it using `|DataDirectory|` and initializes the optional customer email and wash workflow columns without dropping tables or rows.
4. For a fresh SQL Server database, execute `CarWashManagementSystem/DatabaseSetup.sql` in SQL Server Management Studio or sqlcmd. It creates missing tables and neutral catalog examples only; it does not drop or overwrite existing data. If you choose a database name other than `DBCarWash`, update the script's `USE` statement and configure the connection string accordingly. Do not run this script against a production database without reviewing its additive table definitions first.
5. Build and run the solution. Keep local connection strings, account passwords, and API credentials private; no live credentials are included in this repository.

## SQL client provider

The project uses `Microsoft.Data.SqlClient` consistently. Microsoft supports this provider on .NET Framework 4.6.2 and later, so it is compatible with this project's .NET Framework 4.8 target. NuGet package version 6.1.8 is selected from the supported LTS line. The connection string declares `Microsoft.Data.SqlClient` as its provider; Visual Studio should restore the package and its dependencies from `packages.config` before building.


## Database behavior

Customer registration, service check-in, service requests, and payment settlement use real database operations. Multi-step registration, check-in, and payment flows share one connection and transaction and commit on success or roll back on failure. Payment updates each pending service by its primary key and grants the customer point in the same transaction. CRUD screens reload their lists after writes; date-range reports and dashboard totals are read from SQL queries. Search, date filters, and deletion values are SQL parameters. Customer vehicle types are loaded through a `DataTable` and a `BindingSource`; the receipt report uses its typed `DataSet`.
