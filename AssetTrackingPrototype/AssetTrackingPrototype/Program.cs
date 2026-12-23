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

            if (!ValidateDatabaseConfiguration())
                return;

            RunApplication();
        }

        // Verify database configuration before showing login
        private static bool ValidateDatabaseConfiguration()
        {
            try
            {
                DatabaseConfig.GetConnectionString();

                return true;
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

                return false;
            }
        }

        // Manage login, dashboard navigation and logout
        private static void RunApplication()
        {
            while (true)
            {
                UserSession session;

                // Create a fresh login form for every session
                using (LoginForm loginForm = new LoginForm())
                {
                    if (loginForm.ShowDialog() != DialogResult.OK)
                    {
                        return;
                    }

                    session = loginForm.AuthenticatedUser;
                }

                if (session == null)
                    return;

                SessionManager.StartSession(session);

                DialogResult dashboardResult;

                try
                {
                    if (session.IsAdministrator)
                    {
                        using (DashboardForm dashboard =
                            new DashboardForm(session))
                        {
                            dashboardResult =
                                dashboard.ShowDialog();
                        }
                    }
                    else
                    {
                        using (EmployeeDashboardForm dashboard =
                            new EmployeeDashboardForm(session))
                        {
                            dashboardResult =
                                dashboard.ShowDialog();
                        }
                    }
                }
                finally
                {
                    // Always clear the previous user session
                    SessionManager.EndSession();
                }

                // Return to login only when logout was requested
                if (dashboardResult != DialogResult.Retry)
                {
                    return;
                }
            }
        }
    }
}