using AssetTrackingPrototype.Helpers;
using AssetTrackingPrototype.Repositories;
using AssetTrackingPrototype.Security;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AssetTrackingPrototype.Forms
{
    public partial class InstallationForm : Form
    {
        private readonly HardwareRepository hardwareRepository =
            new HardwareRepository();

        private readonly SoftwareRepository softwareRepository =
            new SoftwareRepository();

        private readonly InstallationRepository installationRepository =
            new InstallationRepository();

        private bool isSaving;

        public InstallationForm()
        {
            AuthorisationService.RequireAdministrator();
            InitializeComponent();

            btnLink.Enabled = false;

            AcceptButton = btnLink;
            CancelButton = btnCancel;

            Shown += InstallationForm_Shown;

            btnLink.Click += btnLink_Click;
            btnCancel.Click += btnCancel_Click;

            FormClosing += InstallationForm_FormClosing;
        }

        private async void InstallationForm_Shown(
            object sender, EventArgs e)
        {
            await LoadAssetsAsync();
        }

        // Retrieve hardware and software for selection
        private async Task LoadAssetsAsync()
        {
            try
            {
                var hardwareTask =
                    hardwareRepository.GetAllHardwareAsync();

                var softwareTask =
                    softwareRepository.GetAllSoftwareAsync();

                await Task.WhenAll(hardwareTask, softwareTask);

                if (IsDisposed || Disposing)
                    return;

                DataTable hardwareTable = await hardwareTask;

                var softwareAssets = await softwareTask;

                if (hardwareTable.Rows.Count == 0 ||
                    softwareAssets.Count == 0)
                {
                    MessageBox.Show(
                        "At least one hardware asset and one " +
                        "software asset must be registered " +
                        "before creating a link.",
                        "Assets Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

                // Display descriptive hardware information
                var hardwareList = hardwareTable.Rows
                    .Cast<DataRow>()
                    .Select(row => new
                    {
                        AssetID =
                            Convert.ToInt32(row["AssetID"]),

                        DisplayName =
                            row["SystemName"].ToString() +
                            " - " +
                            row["Model"].ToString() +
                            " - " +
                            row["ResponsibleEmployee"].ToString() +
                            " (" +
                            row["IPAddress"].ToString() + ")"
                    })
                    .OrderBy(hardware => hardware.DisplayName)
                    .ToList();

                cmbHardware.DisplayMember = "DisplayName";

                cmbHardware.ValueMember = "AssetID";

                cmbHardware.DataSource = hardwareList;

                cmbHardware.SelectedIndex = -1;

                // Display descriptive software information
                var softwareList = softwareAssets
                    .Select(software => new
                    {
                        software.SoftwareAssetID,

                        DisplayName =
                            software.OperatingSystemName +
                            " - " +
                            software.Version +
                            " - " +
                            software.ResponsibleEmployee
                    })
                    .OrderBy(software => software.DisplayName)
                    .ToList();

                cmbSoftware.DisplayMember = "DisplayName";

                cmbSoftware.ValueMember = "SoftwareAssetID";

                cmbSoftware.DataSource = softwareList;

                cmbSoftware.SelectedIndex = -1;

                btnLink.Enabled = true;
            }
            catch (SqlException ex) when (ex.Number == 51001)
            {
                isSaving = false;

                AccessDeniedHelper.Handle(this);

                return;
            }
            catch (SqlException)
            {
                if (IsDisposed || Disposing)
                    return;

                MessageBox.Show(
                    "Unable to retrieve assets. " +
                    "Please check your database connection.",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception)
            {
                if (IsDisposed || Disposing)
                    return;

                MessageBox.Show(
                    "An unexpected error occurred while " +
                    "loading assets.",
                    "Loading Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Ensure both assets have been selected
        private bool ValidateInstallation()
        {
            errorProvider1.Clear();

            bool isValid = true;

            if (cmbHardware.SelectedValue == null)
            {
                errorProvider1.SetError(
                    cmbHardware,
                    "Select a hardware asset.");

                isValid = false;
            }

            if (cmbSoftware.SelectedValue == null)
            {
                errorProvider1.SetError(
                    cmbSoftware,
                    "Select a software asset.");

                isValid = false;
            }

            return isValid;
        }

        private async void btnLink_Click(
            object sender, EventArgs e)
        {
            if (isSaving || !ValidateInstallation())
                return;

            int assetID =
                Convert.ToInt32(cmbHardware.SelectedValue);

            int softwareAssetID =
                Convert.ToInt32(cmbSoftware.SelectedValue);

            isSaving = true;

            SetControlsEnabled(false);

            try
            {
                // Prevent duplicate installation relationships
                bool alreadyExists =
                    await installationRepository
                        .InstallationExistsAsync(
                            assetID, softwareAssetID);

                if (alreadyExists)
                {
                    ShowDuplicateWarning();

                    return;
                }

                bool successful =
                    await installationRepository
                        .AddInstallationAsync(
                            assetID, softwareAssetID);

                if (successful)
                {
                    MessageBox.Show(
                        "Software linked to hardware successfully.",
                        "Installation Created",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    isSaving = false;

                    DialogResult = DialogResult.OK;

                    Close();
                }
                else
                {
                    MessageBox.Show(
                        "The installation link could not be created.",
                        "Installation Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (SqlException ex)
                when (ex.Number == 2627 || ex.Number == 2601)
            {
                ShowDuplicateWarning();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show(
                    "One of the selected assets is no longer " +
                    "available. Please reopen the form.",
                    "Invalid Asset",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Unable to create the installation link. " +
                    "Please check your database connection.",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "An unexpected error occurred while " +
                    "creating the installation link.",
                    "Installation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                isSaving = false;

                if (!IsDisposed && !Disposing)
                {
                    SetControlsEnabled(true);
                }
            }
        }

        private void ShowDuplicateWarning()
        {
            MessageBox.Show(
                "The selected software is already linked " +
                "to this hardware asset.",
                "Duplicate Installation",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private void SetControlsEnabled(bool enabled)
        {
            cmbHardware.Enabled = enabled;
            cmbSoftware.Enabled = enabled;

            btnLink.Enabled = enabled;
            btnCancel.Enabled = enabled;
        }

        private void InstallationForm_FormClosing(
            object sender, FormClosingEventArgs e)
        {
            if (isSaving)
            {
                e.Cancel = true;
            }
        }

        private void btnCancel_Click(
            object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;

            Close();
        }
    }
}