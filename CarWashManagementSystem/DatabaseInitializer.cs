using Microsoft.Data.SqlClient;

namespace CarWashManagementSystem
{
    internal static class DatabaseInitializer
    {
        public static void EnsureCustomerEmailColumn()
        {
            dbConnect db = new dbConnect();
            try
            {
                db.open();
                using (SqlCommand command = new SqlCommand(
                    "IF COL_LENGTH('dbo.tbCustomer', 'email') IS NULL " +
                    "ALTER TABLE dbo.tbCustomer ADD email NVARCHAR(254) NULL;",
                    db.connect()))
                {
                    command.ExecuteNonQuery();
                }
            }
            finally
            {
                db.close();
            }
        }

        public static void EnsureWashWorkflowColumns()
        {
            dbConnect db = new dbConnect();
            try
            {
                db.open();
                using (SqlCommand command = new SqlCommand(
                    "IF COL_LENGTH('dbo.tbCash', 'washstatus') IS NULL " +
                    "ALTER TABLE dbo.tbCash ADD washstatus NVARCHAR(20) NOT NULL " +
                    "CONSTRAINT DF_tbCash_washstatus DEFAULT ('Waiting') WITH VALUES; " +
                    "IF COL_LENGTH('dbo.tbCash', 'washstartedat') IS NULL " +
                    "ALTER TABLE dbo.tbCash ADD washstartedat DATETIME NULL; " +
                    "IF COL_LENGTH('dbo.tbCash', 'washreadyat') IS NULL " +
                    "ALTER TABLE dbo.tbCash ADD washreadyat DATETIME NULL; " +
                    "IF COL_LENGTH('dbo.tbCash', 'washdeliveredat') IS NULL " +
                    "ALTER TABLE dbo.tbCash ADD washdeliveredat DATETIME NULL;",
                    db.connect()))
                {
                    command.ExecuteNonQuery();
                }
            }
            finally
            {
                db.close();
            }
        }

        public static void EnsureCompanyPrimaryKey()
        {
            dbConnect db = new dbConnect();
            try
            {
                db.open();
                using (SqlCommand command = new SqlCommand(
                    "IF COL_LENGTH('dbo.tbCompany', 'id') IS NULL " +
                    "ALTER TABLE dbo.tbCompany ADD id INT IDENTITY(1,1) NOT NULL; " +
                    "IF NOT EXISTS (SELECT 1 FROM sys.key_constraints WHERE parent_object_id=OBJECT_ID('dbo.tbCompany') AND type='PK') " +
                    "ALTER TABLE dbo.tbCompany ADD CONSTRAINT PK_tbCompany PRIMARY KEY (id);",
                    db.connect()))
                {
                    command.ExecuteNonQuery();
                }
            }
            finally
            {
                db.close();
            }
        }
    }
}

