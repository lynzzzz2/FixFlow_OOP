
using System;
using System.Windows.Forms;

namespace FixFlow
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                // Connect to SQL Server (creates the database and tables on first run)
                DatabaseHelper.InitializeDatabase();

                // Open the main Dashboard
                Application.Run(new DashboardForm());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "FixFlow could not start because of a database error.\n\n" +
                    ex.Message + "\n\n" +
                    "Check the server name in appsettings.json and that SQL Server is running.",
                    "FixFlow Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
