using System;
using System.Windows.Forms;
using AssetTrackingPrototype.Forms;
using System.Security.Cryptography;
using System.IO;
using AssetTrackingPrototype.Security;

namespace AssetTrackingPrototype
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();

            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                // Confirm database credentials are configured
                DatabaseConfig.GetConnectionString();
            }
            catch (Exception ex) when (
                ex is InvalidOperationException ||
                ex is CryptographicException ||
                ex is IOException ||
                ex is UnauthorizedAccessException ||
                ex is ArgumentException)
            {
                MessageBox.Show(
                    "Database credentials are missing or unavailable. " +
                    "Please contact your system administrator.",
                    "Configuration Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            Application.Run(new DashboardForm());
        }
    }
}