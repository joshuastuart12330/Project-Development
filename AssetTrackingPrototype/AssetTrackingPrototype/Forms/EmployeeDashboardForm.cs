using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;
using AssetTrackingPrototype.Helpers;
using AssetTrackingPrototype.Repositories;
using AssetTrackingPrototype.Security;

namespace AssetTrackingPrototype.Forms
{
    public partial class EmployeeDashboardForm : Form
    {
        private readonly UserSession currentUser;

        private readonly EmployeeAssetRepository assetRepository;

        private bool isLoading;

        public EmployeeDashboardForm(UserSession session)
        {
            if (session == null)
                throw new ArgumentNullException(nameof(session));

            InitializeComponent();

            currentUser = session;

            assetRepository =
                new EmployeeAssetRepository(currentUser);

            ConfigureGrids();

            Shown += EmployeeDashboardForm_Shown;

            btnMyAssets.Click += btnMyAssets_Click;

            btnRefresh.Click += btnRefresh_Click;

            btnExit.Click += btnExit_Click;
        }

        // Display authenticated employee information
        private async void EmployeeDashboardForm_Shown(
            object sender, EventArgs e)
        {
            lblWelcome.Text =
                "Welcome, " + currentUser.FullName;

            string loginTime = SessionManager.LoginTime?
    .ToLocalTime()
    .ToString("HH:mm") ?? "";

            lblDepartment.Text =
                "Department: " +
                currentUser.DepartmentName +
                " | Login: " +
                loginTime;

            await LoadMyAssetsAsync();
        }

        // Apply shared grid styling
        private void ConfigureGrids()
        {
            GridStyleHelper.ApplyStyle(dgvMyHardware);

            GridStyleHelper.ApplyStyle(dgvMySoftware);

            dgvMyHardware.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.DisplayedCells;

            dgvMySoftware.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }

        // Retrieve only assets assigned to the logged-in employee
        private async Task LoadMyAssetsAsync()
        {
            if (isLoading)
                return;

            isLoading = true;

            btnRefresh.Enabled = false;
            btnMyAssets.Enabled = false;

            lblStatus.Text = "Loading your assets...";

            // Clear previously displayed information
            dgvMyHardware.DataSource = null;
            dgvMySoftware.DataSource = null;

            lblHardwareCount.Text = "—";
            lblSoftwareCount.Text = "—";

            try
            {
                Task<DataTable> hardwareTask =
                    assetRepository.GetMyHardwareAsync();

                Task<DataTable> softwareTask =
                    assetRepository.GetMySoftwareAsync();

                await Task.WhenAll(hardwareTask, softwareTask);

                if (IsDisposed || Disposing)
                    return;

                DataTable hardware = await hardwareTask;

                DataTable software = await softwareTask;

                dgvMyHardware.DataSource = hardware;

                dgvMySoftware.DataSource = software;

                ConfigureHardwareColumns();

                ConfigureSoftwareColumns();

                lblHardwareCount.Text =
                    hardware.Rows.Count.ToString();

                lblSoftwareCount.Text =
                    software.Rows.Count.ToString();

                dgvMyHardware.ClearSelection();

                dgvMySoftware.ClearSelection();

                if (hardware.Rows.Count == 0 &&
                    software.Rows.Count == 0)
                {
                    lblStatus.Text =
                        "No assets are currently available " +
                        "for your account.";
                }
                else
                {
                    lblStatus.Text =
                        "Last updated: " +
                        DateTime.Now.ToString(
                            "dd/MM/yyyy HH:mm:ss");
                }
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
            catch (SqlException ex) when (ex.Number == 51002)
            {
                if (!IsDisposed && !Disposing)
                {
                    MessageBox.Show(
                        "Your account is no longer active. " +
                        "Please contact IT.",
                        "Account Disabled",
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
                        "Unable to retrieve your assets. " +
                        "Click Refresh to retry.";
                }
            }
            catch (Exception)
            {
                if (!IsDisposed && !Disposing)
                {
                    lblStatus.Text =
                        "An unexpected error occurred " +
                        "while loading your assets.";
                }
            }
            finally
            {
                isLoading = false;

                if (!IsDisposed && !Disposing)
                {
                    btnRefresh.Enabled = true;
                    btnMyAssets.Enabled = true;
                }
            }
        }

        // Configure hardware column headings
        private void ConfigureHardwareColumns()
        {
            dgvMyHardware.Columns["SystemName"].HeaderText =
                "System Name";

            dgvMyHardware.Columns["Model"].HeaderText =
                "Model";

            dgvMyHardware.Columns["Manufacturer"].HeaderText =
                "Manufacturer";

            dgvMyHardware.Columns["AssetType"].HeaderText =
                "System Type";

            dgvMyHardware.Columns["IPAddress"].HeaderText =
                "IP Address";

            dgvMyHardware.Columns["PurchaseDate"].HeaderText =
                "Purchase Date";

            dgvMyHardware.Columns["PurchaseDate"]
                .DefaultCellStyle.Format = "dd/MM/yyyy";

            dgvMyHardware.Columns["PurchaseDate"]
                .DefaultCellStyle.NullValue = "Not recorded";
        }

        // Configure software column headings
        private void ConfigureSoftwareColumns()
        {
            dgvMySoftware.Columns["OperatingSystemName"]
                .HeaderText = "Operating System";

            dgvMySoftware.Columns["Version"]
                .HeaderText = "Version";

            dgvMySoftware.Columns["Manufacturer"]
                .HeaderText = "Manufacturer";
        }

        private async void btnMyAssets_Click(
            object sender, EventArgs e)
        {
            await LoadMyAssetsAsync();
        }

        private async void btnRefresh_Click(
            object sender, EventArgs e)
        {
            await LoadMyAssetsAsync();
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
    }
}    