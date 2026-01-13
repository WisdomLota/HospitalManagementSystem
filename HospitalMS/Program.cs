using System;
using System.Windows.Forms;
using HospitalMS.DataAccessLayer;

namespace HospitalMS
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Initialize database
            DatabaseHelper.InitializeDatabase();

            // Run the main form
            Application.Run(new Form1());
        }
    }
}