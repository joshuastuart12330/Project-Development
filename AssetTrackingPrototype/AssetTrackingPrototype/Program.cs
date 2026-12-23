using System;
using System.IO;
using System.Security.Cryptography;
using System.Windows.Forms;
using AssetTrackingPrototype.Forms;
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
                // Check local database credential configuration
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

            UserSession session;

            // Require successful authentication
            using (LoginForm loginForm = new LoginForm())
            {
                if (loginForm.ShowDialog() != DialogResult.OK)
                    return;

                session = loginForm.AuthenticatedUser;
            }

            if (session == null)
                return;

            // Allow IT employees to access the administrator dashboard
            if (session.IsAdministrator)
            {
                Application.Run(new DashboardForm(session));
            }
            else
            {
                MessageBox.Show(
                    "Authentication successful.\n\n" +
                    "Welcome, " + session.FullName + ".\n\n" +
                    "Employee asset access is currently unavailable.",
                    "Employee Login",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
    }
}