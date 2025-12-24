using System;
using System.Windows.Forms;
using CinemaAutomation.Forms;

namespace CinemaAutomation
{
    static class Program
    {
        
        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetCompatibleTextRenderingDefault(false);
            
            
            try {
                CinemaAutomation.Data.DatabaseHelper.EnsureDatabaseMigration();
            } catch (Exception ex) {
                MessageBox.Show("Database Migration Error: " + ex.Message);
            }

            Application.Run(new LoginForm());
        }
    }
}
