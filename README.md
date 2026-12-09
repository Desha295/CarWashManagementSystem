# Car Wash Management System

A Windows Forms car wash management application for **.NET Framework 4.8**. It uses `Microsoft.Data.SqlClient` and SQL Server Express LocalDB. No developer MDF/LDF file is needed: on first launch, the app creates a per-user LocalDB database, prepares the schema, and inserts demo records.

## Requirements

- Windows 10 or 11.
- Visual Studio 2022 with the **.NET desktop development** workload.
- .NET Framework 4.8 Developer Pack/Targeting Pack.
- SQL Server Express LocalDB. Install it through Visual Studio Installer (Data storage and processing workload or the SQL Server Express LocalDB individual component), or through SQL Server Express setup. Microsoft installation guide: [SQL Server Express LocalDB](https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb).
- Internet access for the first NuGet package restore.

> Installing `Microsoft.Data.SqlClient` restores the client library only; it does not install the LocalDB database engine.

The project restores its dependencies from `PackageReference` entries in the project file. ReportViewer 15.0.0 assemblies come from `Microsoft.ReportingServices.ReportViewerControl.Winforms` **150.1484.0**; `Microsoft.SqlServer.Types` **14.0.314.76** is also referenced for ReportViewer's SQL types dependency. These packages target .NET Framework 4.0 or higher and are compatible with this .NET Framework 4.8 project.

## Clone, build, and run

1. Clone or download this repository.
2. Open `CarWashManagementSystem.sln` in Visual Studio.
3. Allow NuGet restore to complete, then build the solution. The project targets .NET Framework 4.8 and supports both Debug and Release.
4. Start the application. On first launch it connects to `(LocalDB)\MSSQLLocalDB`, creates `CarWashManagementSystemDb` if needed, applies the embedded `DatabaseSetup.sql` and `DatabaseSeed.sql` scripts, then opens the login screen.
5. Sign in using one of the demo accounts below.

Database initialization is automatic and safe to repeat. It adds missing schema objects and inserts records only when their keys/names are absent; it does not drop tables or replace existing account passwords. Debug and Release connect to the same named LocalDB database, so switching build configuration does not create or attach a different MDF copy. The database files are stored by LocalDB under the current Windows user profile, outside the repository.

## Demo login accounts

The current authentication code checks `tbEmployer.name` and compares the submitted password directly with `tbEmployer.password`. The legacy schema stores this password as plain text in `VARCHAR(50)`, so these demonstration values use that same format. They are public sample credentials and must never be reused for a real business or production system.

| Username | Password | Role | Purpose |
| --- | --- | --- | --- |
| `DemoManager` | `WashManager2026!` | Manager | Full management access, including staff and system settings. |
| `DemoSupervisor` | `WashSupervisor2026!` | Supervisor | Customer, service, report, cashier, and dashboard access. |
| `DemoCashier` | `WashCashier2026!` | Cashier | Cashier/payment screen access. |
| `DemoWorker` | `WashWorker2026!` | Worker | Work queue access. |

These are the four role strings recognized by the application: `Manager`, `Supervisor`, `Cashier`, and `Worker`. The seed script inserts each demo username only if it is absent; it never changes the password or role of an existing account with that username. The manager account is therefore ready to sign in on a fresh database. From the manager account, staff can also be created in the existing Staff Management screen.

Customer registration on the login screen creates a **customer/car wash record**, not a staff login. Staff self-registration is separate: when no Manager exists, the first staff account becomes Manager; later self-registered staff receive the Worker role.

## Database scripts

- `CarWashManagementSystem/DatabaseSetup.sql` creates the LocalDB database and all application tables, primary keys, relationships, and constraints. It also adds the vehicle/service catalog examples needed by a new installation. Existing tables and rows are not dropped or replaced.
- `CarWashManagementSystem/DatabaseSeed.sql` inserts the four documented demo staff accounts and neutral company details. It does not overwrite an existing account or password.
- Both scripts are embedded in the application and run automatically in that order. For manual setup, connect SQL Server Management Studio or `sqlcmd` to `(localdb)\MSSQLLocalDB` using Windows authentication, then run `DatabaseSetup.sql` followed by `DatabaseSeed.sql`.

The application database name is `CarWashManagementSystemDb`. It is intentionally distinct from the old MDF database name so the app will not silently attach or use an old Debug/Release file copy. Existing local `DBCarWash.mdf`/`.ldf` files are not used by this portable setup and are excluded from Git; this repository relies on the SQL scripts instead.

## Network Center (TCP)

The **Network Center** entry in the left navigation contains both the TCP server controls and a TCP client. On the station that will host notifications, enter port `5055` and select **Start server**. On each other station, enter the host computer's LAN IPv4 address and the same port, then select **Connect client**. `127.0.0.1` is only for connecting to a server on the same computer. Allow the application through Windows Firewall for private networks when prompted.

When a worker advances a paid order's wash status, the running server broadcasts a UTF-8, newline-framed `ORDER|order|status|car` notification to connected clients. The Network Center also supports client messages which the server logs and broadcasts to all connected clients; it shows connection counts, connection activity, communication, and errors. Multiple clients are handled independently, and stopping the server closes its active client connections. Closing the Network Center window leaves a started server running while you use other parts of the app; exiting the application stops the server and releases active connections. The server can be restarted and clients can reconnect from the Network Center. The server and client are parts of the main application, not separate projects.

The Work Queue's **Export queue** action writes the currently loaded active orders to CSV on a background task, reports row-based progress, and supports cooperative cancellation. Customer phone and email columns are excluded from the export.

## Troubleshooting

- **LocalDB connection or database creation fails:** install SQL Server Express LocalDB, then check that the current Windows account can start the `MSSQLLocalDB` instance. LocalDB starts on demand for the current user. See Microsoft's [LocalDB overview and troubleshooting guide](https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb).
- **NuGet restore fails:** confirm internet access and restore the project `PackageReference` dependencies from Visual Studio's NuGet prompt or Package Manager. This includes `Microsoft.Data.SqlClient` 6.1.8, ReportViewer 150.1484.0, and SQL Server Types 14.0.314.76; the project does not rely on manually installed DLLs or `packages.config`.
- **A demo login fails:** confirm the app is connecting to `CarWashManagementSystemDb` and that `DatabaseSeed.sql` has run. The seed intentionally does not reset an existing account's password. On a fresh database, all four documented logins are inserted automatically.
- **SQL setup reports a missing table or relationship:** run `DatabaseSetup.sql` before `DatabaseSeed.sql`; do not run the seed against a database with a different schema.

## Notes

- WhatsApp/Brevo integration settings are optional and remain blank/placeholders in `App.config`; no service credentials are required to log in or use the core system.
- The demo accounts are for coursework demonstration only. The existing plain-text password mechanism is retained for compatibility with the project; do not deploy this application with real user accounts or credentials.
