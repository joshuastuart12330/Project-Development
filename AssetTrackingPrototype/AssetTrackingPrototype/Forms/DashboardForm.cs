using System;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;
using AssetTrackingPrototype.Models;
using AssetTrackingPrototype.Repositories;
using AssetTrackingPrototype.Security;

namespace AssetTrackingPrototype.Forms
{
    public partial class DashboardForm : Form
    {
        private readonly UserSession currentUser;
        private readonly DashboardRepository dashboardRepository =
            new DashboardRepository();

        private bool isLoading;

        public DashboardForm(UserSession session)
        {
            if (session == null)
                throw new ArgumentNullException(nameof(session));

            if (!session.IsAdministrator)
            {
                throw new UnauthorizedAccessException(
                    "Administrator access is required.");
            }
            AuthorisationService.RequireAdministrator();
            InitializeComponent();

            currentUser = session;

            Shown += DashboardForm_Shown;

            btnDashboard.Click += btnDashboard_Click;

            btnHardware.Click += btnHardware_Click;

            btnSoftware.Click += btnSoftware_Click;

            btnEmployees.Click += btnEmployees_Click;

            btnInstallations.Click += btnInstallations_Click;

            btnAddHardware.Click += btnAddHardware_Click;

            btnRefresh.Click += btnRefresh_Click;

            btnExit.Click += btnExit_Click;
        }

        private async void btnEmployees_Click(object sender, EventArgs e)
        {
            using (EmployeeManagementForm employeeForm =
                new EmployeeManagementForm())
            {
                employeeForm.ShowDialog(this);
            }

            await LoadDashboardAsync();
        }

        private async void btnInstallations_Click(object sender, EventArgs e)
        {
            using (InstallationManagementForm installationForm =
                new InstallationManagementForm())
            {
                installationForm.StartPosition =
                    FormStartPosition.CenterParent;

                installationForm.ShowDialog(this);
            }

            await LoadDashboardAsync();
        }

        private async void DashboardForm_Shown(object sender, EventArgs e)
        {
            string loginTime = SessionManager.LoginTime?
    .ToLocalTime()
    .ToString("HH:mm") ?? "";

            lblSubtitle.Text =
                "Signed in as " +
                currentUser.FullName +
                " | IT Administrator | Login: " +
                loginTime;

            await LoadDashboardAsync();
        }

        private async Task LoadDashboardAsync()
        {
            if (!SessionManager.IsAuthenticated ||
                !ReferenceEquals(
                    SessionManager.CurrentUser, currentUser))
            {
                DialogResult = DialogResult.Retry;

                Close();

                return;
            }

            if (isLoading)
                return;

            isLoading = true;

            SetNavigationEnabled(false);

            lblStatus.Text = "Loading dashboard...";

            try
            {
                DashboardStatistics statistics =
                    await dashboardRepository.GetStatisticsAsync();

                if (IsDisposed || Disposing)
                    return;

                lblHardwareCount.Text =
                    statistics.HardwareCount.ToString();

                lblSoftwareCount.Text =
                    statistics.SoftwareCount.ToString();

                lblEmployeeCount.Text =
                    statistics.EmployeeCount.ToString();

                lblInstallationCount.Text =
                    statistics.InstallationCount.ToString();

                lblStatus.Text =
                    "Last updated: " +
                    DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            }
            catch (UnauthorizedAccessException)
            {
                if (!IsDisposed && !Disposing)
                {
                    MessageBox.Show(
                        "Your session is no longer valid. " +
                        "Please sign in again.",
                        "Session Expired",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    DialogResult = DialogResult.Retry;

                    Close();
                }
            }
            catch (SqlException ex) when (ex.Number == 51001)
            {
                if (!IsDisposed && !Disposing)
                {
                    MessageBox.Show(
                        "Your administrator permissions are no longer valid. " +
                        "Please sign in again.",
                        "Access Denied",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    DialogResult = DialogResult.Retry;

                    Close();
                }
            }
            catch (SqlException)
            {
                if (!IsDisposed && !Disposing)
                {
                    lblStatus.Text =
                        "Database unavailable. Click Refresh to retry.";
                }
            }
            catch (Exception)
            {
                if (!IsDisposed && !Disposing)
                {
                    lblStatus.Text =
                        "Unable to load dashboard statistics.";
                }
            }
            finally
            {
                isLoading = false;

                if (!IsDisposed && !Disposing &&
                    SessionManager.IsAuthenticated)
                {
                    SetNavigationEnabled(true);
                }
            }
        }

        private void SetNavigationEnabled(bool enabled)
        {
            btnDashboard.Enabled = enabled;

            btnHardware.Enabled = enabled;

            btnSoftware.Enabled = enabled;

            btnEmployees.Enabled = enabled;

            btnInstallations.Enabled = enabled;

            btnAddHardware.Enabled = enabled;

            btnRefresh.Enabled = enabled;
        }
        private async void btnHardware_Click(object sender, EventArgs e)
        {
            using (HardwareManagementForm hardwareManagementForm =
                new HardwareManagementForm())
            {
                hardwareManagementForm.ShowDialog(this);
            }

            await LoadDashboardAsync();
        }

        private async void btnSoftware_Click(object sender, EventArgs e)
        {
            using (SoftwareManagementForm softwareForm =
                new SoftwareManagementForm())
            {
                softwareForm.StartPosition =
                    FormStartPosition.CenterParent;

                softwareForm.ShowDialog(this);
            }

            await LoadDashboardAsync();
        }

        private async void btnDashboard_Click(
            object sender, EventArgs e)
        {
            await LoadDashboardAsync();
        }

        private async void btnRefresh_Click(
            object sender, EventArgs e)
        {
            await LoadDashboardAsync();
        }

        private async void btnAddHardware_Click(
            object sender, EventArgs e)
        {
            using (HardwareForm hardwareForm = new HardwareForm())
            {
                hardwareForm.Text = "Add Hardware Asset";

                hardwareForm.StartPosition =
                    FormStartPosition.CenterParent;

                hardwareForm.ShowDialog(this);
            }

            // Refresh statistics after closing the hardware form
            await LoadDashboardAsync();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult confirmation = MessageBox.Show(
                "Are you sure you want to log out?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (confirmation == DialogResult.Yes)
            {
                DialogResult = DialogResult.Retry;

                Close();
            }
        }

        private void lblHardwareCount_Click(object sender, EventArgs e)
        {

        }
    }
}