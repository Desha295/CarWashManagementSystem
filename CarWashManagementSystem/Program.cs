using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarWashManagementSystem
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                DatabaseInitializer.EnsureDatabaseReady();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("The local database could not be created or prepared. Install SQL Server Express LocalDB and confirm the MSSQLLocalDB instance can start.\n\n" + ex.Message,
                    "Car Wash Management System", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Application.Idle += UiTheme.StyleOpenForms;
            Application.ApplicationExit += (sender, e) => NetworkRuntime.Shutdown();
            Application.Run(new Splash());
        }
    }
}
