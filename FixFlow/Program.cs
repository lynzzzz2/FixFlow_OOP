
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
                // Initialize the SQLite database
                DatabaseHelper.InitializeDatabase();

                // Open the main Dashboard
                Application.Run(new DashboardForm());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "FixFlow could not start because of a database error.\n\n" +
                    ex.Message,
                    "FixFlow Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
