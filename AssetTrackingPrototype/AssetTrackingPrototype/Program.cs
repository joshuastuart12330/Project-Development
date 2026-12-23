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

            // Establish the authenticated session
            SessionManager.StartSession(session);

            try
            {
                if (session.IsAdministrator)
                {
                    Application.Run(
                        new DashboardForm(session));
                }
                else
                {
                    Application.Run(
                        new EmployeeDashboardForm(session));
                }
            }
            finally
            {
                // Clear session information when the application closes
                SessionManager.EndSession();
            }
        }
    }
}