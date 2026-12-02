using System;
using System.Configuration;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace CarWashManagementSystem
{
    internal static class DatabaseInitializer
    {
        private const string DatabaseName = "CarWashManagementSystemDb";
        private const string ResourcePrefix = "CarWashManagementSystem.";

        public static void EnsureDatabaseReady()
        {
            ConnectionStringSettings configured = ConfigurationManager.ConnectionStrings["CarWashDb"];
            if (configured == null || String.IsNullOrWhiteSpace(configured.ConnectionString))
                throw new InvalidOperationException("The CarWashDb connection string is missing from App.config.");

            SqlConnectionStringBuilder applicationConnection = new SqlConnectionStringBuilder(configured.ConnectionString)
            {
                InitialCatalog = DatabaseName
            };
            applicationConnection.Remove("AttachDBFilename");
            SqlConnectionStringBuilder masterConnection = new SqlConnectionStringBuilder(applicationConnection.ConnectionString)
            {
                InitialCatalog = "master"
            };

            using (SqlConnection connection = new SqlConnection(masterConnection.ConnectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(
                    "IF DB_ID(N'CarWashManagementSystemDb') IS NULL CREATE DATABASE [CarWashManagementSystemDb];",
                    connection))
                {
                    command.CommandTimeout = 120;
                    command.ExecuteNonQuery();
                }
            }

            using (SqlConnection connection = new SqlConnection(applicationConnection.ConnectionString))
            {
                connection.Open();
                ExecuteEmbeddedScript(connection, "DatabaseSetup.sql");
                ExecuteEmbeddedScript(connection, "DatabaseSeed.sql");
            }
        }

        private static void ExecuteEmbeddedScript(SqlConnection connection, string fileName)
        {
            string resourceName = ResourcePrefix + fileName;
            Assembly assembly = Assembly.GetExecutingAssembly();
            using (Stream stream = assembly.GetManifestResourceStream(resourceName))
            {
                if (stream == null)
                    throw new InvalidOperationException("The embedded database script is missing: " + fileName);

                using (StreamReader reader = new StreamReader(stream))
                {
                    string script = reader.ReadToEnd();
                    string[] batches = Regex.Split(script, @"^[ \t]*GO[ \t]*(?:--.*)?\r?$", RegexOptions.Multiline | RegexOptions.IgnoreCase);
                    foreach (string batch in batches)
                    {
                        if (String.IsNullOrWhiteSpace(batch)) continue;
                        using (SqlCommand command = new SqlCommand(batch, connection))
                        {
                            command.CommandTimeout = 120;
                            command.ExecuteNonQuery();
                        }
                    }
                }
            }
        }
    }
}
