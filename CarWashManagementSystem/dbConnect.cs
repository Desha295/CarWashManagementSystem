using System;
using Microsoft.Data.SqlClient;
using System.Configuration;

namespace CarWashManagementSystem
{
    //to get connection string between application and database   
    class dbConnect : IDisposable
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["CarWashDb"].ConnectionString;
        private SqlConnection cn;
        public SqlConnection connect()
        {
            if (cn == null) cn = new SqlConnection(connectionString);
            return cn;
        }

        public void open()
        {
            connect();
            if (cn.State == System.Data.ConnectionState.Closed)
                cn.Open();
        }

        public void close()
        {
            if (cn == null) return;
            try
            {
                if (cn.State != System.Data.ConnectionState.Closed)
                    cn.Close();
            }
            finally
            {
                cn.Dispose();
                cn = null;
            }
        }

        public void Dispose() { close(); }

    }
}

