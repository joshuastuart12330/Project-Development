using System.Windows.Forms;
using AssetTrackingPrototype.Security;

namespace AssetTrackingPrototype.Helpers
{
    public static class AccessDeniedHelper
    {
        public static void Handle(Form form)
        {
            if (form == null ||
                form.IsDisposed ||
                form.Disposing)
            {
                return;
            }

            if (SessionManager.IsAuthenticated)
            {
                MessageBox.Show(
                    "Your administrator permissions are no longer valid. " +
                    "Please sign in again.",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            SessionManager.EndSession();

            form.Close();
        }
    }
}