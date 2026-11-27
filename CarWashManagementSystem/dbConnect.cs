using System;
using Microsoft.Data.SqlClient;
using System.Configuration;

namespace CarWashManagementSystem
{
    //to get connection string between application and database   
    class dbConnect
    {
        private readonly SqlConnection cn = new SqlConnection(ConfigurationManager.ConnectionStrings["CarWashDb"].ConnectionString);
        public SqlConnection connect()
        {
            return cn;
        }

        public void open()
        {
            if (cn.State == System.Data.ConnectionState.Closed)
                cn.Open();
        }

        public void close()
        {
            if (cn.State == System.Data.ConnectionState.Open)
                cn.Close();
        }

    }
}

