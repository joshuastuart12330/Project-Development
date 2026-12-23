using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using AssetTrackingPrototype.Helpers;
using AssetTrackingPrototype.Models;
using AssetTrackingPrototype.Repositories;
using AssetTrackingPrototype.Security;

namespace AssetTrackingPrototype.Forms
{
    public partial class SoftwareManagementForm : Form
    {
        private readonly SoftwareRepository softwareRepository =
            new SoftwareRepository();

        private List<SoftwareAsset> softwareAssets =
            new List<SoftwareAsset>();

        private bool isLoading;

        public SoftwareManagementForm()
        {
            AuthorisationService.RequireAdministrator();
            InitializeComponent();

            ConfigureGrid();

            Shown += SoftwareManagementForm_Shown;

            txtSearch.TextChanged += txtSearch_TextChanged;

            btnAdd.Click += btnAdd_Click;

            btnEdit.Click += btnEdit_Click;

            btnDelete.Click += btnDelete_Click;

            btnRefresh.Click += btnRefresh_Click;

            btnClose.Click += btnClose_Click;

            Button btnCheck = new Button
            {
                Name = "btnCheck",
                Text = "Check Vulnerabilities",

                Location = new System.Drawing.Point(915, 35),

                Size = new System.Drawing.Size(230, 50),

                BackColor = System.Drawing.Color.FromArgb(99, 67, 156),

                ForeColor = System.Drawing.Color.White,

                Font = new System.Drawing.Font(
        "Segoe UI", 11F,
        System.Drawing.FontStyle.Bold),

                FlatStyle = FlatStyle.Flat,

                Cursor = Cursors.Hand,

                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,

                Anchor = AnchorStyles.Top | AnchorStyles.Right,

                UseVisualStyleBackColor = false,

                TabIndex = 11
            };

            btnCheck.FlatAppearance.BorderSize = 0;

            btnCheck.FlatAppearance.MouseOverBackColor =
                System.Drawing.Color.FromArgb(119, 87, 176);

            btnCheck.FlatAppearance.MouseDownBackColor =
                System.Drawing.Color.FromArgb(75, 48, 125);
            btnCheck.Click += btnCheck_Click;
            Controls.Add(btnCheck);
        }

        private async void SoftwareManagementForm_Shown(
            object sender, EventArgs e)
        {
            await LoadSoftwareAsync();
        }

        // Configure the software table
        private void ConfigureGrid()
        {
            GridStyleHelper.ApplyStyle(dgvSoftware);

            dgvSoftware.AutoGenerateColumns = false;

            dgvSoftware.Columns.Clear();

            dgvSoftware.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvSoftware.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "OperatingSystemName",
                    HeaderText = "Operating System",
                    DataPropertyName =
                        nameof(SoftwareAsset.OperatingSystemName),
                    FillWeight = 23
                });

            dgvSoftware.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "Version",
                    HeaderText = "Version",
                    DataPropertyName =
                        nameof(SoftwareAsset.Version),
                    FillWeight = 15
                });

            dgvSoftware.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "Manufacturer",
                    HeaderText = "Manufacturer",
                    DataPropertyName =
                        nameof(SoftwareAsset.Manufacturer),
                    FillWeight = 19
                });

            dgvSoftware.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "ResponsibleEmployee",
                    HeaderText = "Responsible Employee",
                    DataPropertyName =
                        nameof(SoftwareAsset.ResponsibleEmployee),
                    FillWeight = 18
                });

            dgvSoftware.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "DepartmentName",
                    HeaderText = "Department",
                    DataPropertyName =
                        nameof(SoftwareAsset.DepartmentName),
                    FillWeight = 15
                });

            dgvSoftware.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "InstallationCount",
                    HeaderText = "Installations",
                    DataPropertyName =
                        nameof(SoftwareAsset.InstallationCount),
                    FillWeight = 10
                });

            dgvSoftware.Columns["InstallationCount"]
                .DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
        }

        // Retrieve software records from SQL Server
        private async Task LoadSoftwareAsync()
        {
            if (!SessionManager.IsAuthenticated)
            {
                Close();

                return;
            }
            if (isLoading)
                return;

            isLoading = true;

            btnRefresh.Enabled = false;
            btnAdd.Enabled = false;
            btnEdit.Enabled = false;
            btnDelete.Enabled = false;
            txtSearch.Enabled = false;

            lblStatus.Text = "Loading software assets...";

            try
            {
                List<SoftwareAsset> results =
                    await softwareRepository.GetAllSoftwareAsync();

                if (IsDisposed || Disposing)
                    return;

                softwareAssets = results;

                ApplySearchFilter();
            }
            catch (SqlException ex) when (ex.Number == 51001)
            {
                AccessDeniedHelper.Handle(this);

                return;
            }
            catch (SqlException)
            {
                if (!IsDisposed && !Disposing)
                {
                    lblStatus.Text =
                        "Unable to retrieve software assets. " +
                        "Click Refresh to retry.";
                }
            }
            catch (Exception)
            {
                if (!IsDisposed && !Disposing)
                {
                    lblStatus.Text =
                        "An unexpected error occurred.";
                }
            }
            finally
            {
                isLoading = false;

                if (!IsDisposed && !Disposing)
                {
                    btnRefresh.Enabled = true;
                    btnAdd.Enabled = true;
                    btnEdit.Enabled = softwareAssets.Count > 0;
                    btnDelete.Enabled = softwareAssets.Count > 0;
                    txtSearch.Enabled = true;
                }
            }
        }

        private void txtSearch_TextChanged(
            object sender, EventArgs e)
        {
            ApplySearchFilter();
        }

        // Search existing records without another database request
        private void ApplySearchFilter()
        {
            string search = txtSearch.Text.Trim();

            List<SoftwareAsset> filteredSoftware;

            if (string.IsNullOrWhiteSpace(search))
            {
                filteredSoftware = softwareAssets;
            }
            else
            {
                filteredSoftware = softwareAssets
                    .Where(software =>
                        ContainsSearch(
                            software.OperatingSystemName, search) ||

                        ContainsSearch(
                            software.Version, search) ||

                        ContainsSearch(
                            software.Manufacturer, search) ||

                        ContainsSearch(
                            software.ResponsibleEmployee, search) ||

                        ContainsSearch(
                            software.DepartmentName, search))
                    .ToList();
            }

            dgvSoftware.DataSource = null;

            dgvSoftware.DataSource = filteredSoftware;

            dgvSoftware.ClearSelection();

            if (softwareAssets.Count == 0)
            {
                lblStatus.Text =
                    "No software assets have been registered.";
            }
            else
            {
                lblStatus.Text =
                    $"Showing {filteredSoftware.Count} " +
                    $"of {softwareAssets.Count} software assets.";
            }
        }

        // Perform a case-insensitive search
        private bool ContainsSearch(string value, string search)
        {
            return !string.IsNullOrEmpty(value) &&
                value.IndexOf(
                    search,
                    StringComparison.OrdinalIgnoreCase) >= 0;
        }

        // Retrieve the selected software object
        private SoftwareAsset GetSelectedSoftware()
        {
            if (dgvSoftware.SelectedRows.Count == 0)
                return null;

            return dgvSoftware.SelectedRows[0]
                .DataBoundItem as SoftwareAsset;
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            using (SoftwareForm softwareForm = new SoftwareForm())
            {
                softwareForm.StartPosition =
                    FormStartPosition.CenterParent;

                if (softwareForm.ShowDialog(this) == DialogResult.OK)
                {
                    txtSearch.Clear();

                    await LoadSoftwareAsync();
                }
            }
        }

        private async void btnEdit_Click(object sender, EventArgs e)
        {
            SoftwareAsset selectedSoftware = GetSelectedSoftware();

            if (selectedSoftware == null)
            {
                MessageBox.Show(
                    "Please select a software asset to edit.",
                    "No Software Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            using (SoftwareForm softwareForm =
                new SoftwareForm(selectedSoftware))
            {
                softwareForm.StartPosition =
                    FormStartPosition.CenterParent;

                if (softwareForm.ShowDialog(this) == DialogResult.OK)
                {
                    await LoadSoftwareAsync();
                }
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            SoftwareAsset selectedSoftware = GetSelectedSoftware();

            if (selectedSoftware == null)
            {
                MessageBox.Show(
                    "Please select a software asset to delete.",
                    "No Software Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Prevent deletion of installed software
            if (selectedSoftware.InstallationCount > 0)
            {
                MessageBox.Show(
                    "This software is currently linked to " +
                    selectedSoftware.InstallationCount +
                    " hardware asset(s).\n\n" +
                    "Remove the associated installation links " +
                    "before deleting this software.",
                    "Deletion Restricted",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult confirmation = MessageBox.Show(
                "Are you sure you want to delete this software asset?\n\n" +
                "Operating System: " +
                selectedSoftware.OperatingSystemName + "\n" +
                "Version: " +
                selectedSoftware.Version + "\n" +
                "Manufacturer: " +
                selectedSoftware.Manufacturer + "\n" +
                "Responsible Employee: " +
                selectedSoftware.ResponsibleEmployee +
                "\n\nThis action cannot be undone.",
                "Confirm Software Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (confirmation != DialogResult.Yes)
                return;

            btnAdd.Enabled = false;
            btnEdit.Enabled = false;
            btnDelete.Enabled = false;
            btnRefresh.Enabled = false;
            txtSearch.Enabled = false;

            try
            {
                bool deleted =
                    await softwareRepository.DeleteSoftwareAsync(
                        selectedSoftware.SoftwareAssetID);

                if (IsDisposed || Disposing)
                    return;

                if (deleted)
                {
                    MessageBox.Show(
                        "Software asset deleted successfully.",
                        "Deletion Successful",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        "The software could not be deleted. " +
                        "It may have been removed or linked to " +
                        "hardware by another user.",
                        "Deletion Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

                await LoadSoftwareAsync();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                if (!IsDisposed && !Disposing)
                {
                    MessageBox.Show(
                        "This software has associated installation " +
                        "records and cannot be deleted.",
                        "Deletion Restricted",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (SqlException)
            {
                if (!IsDisposed && !Disposing)
                {
                    MessageBox.Show(
                        "Unable to delete the software asset. " +
                        "Please check your database connection.",
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception)
            {
                if (!IsDisposed && !Disposing)
                {
                    MessageBox.Show(
                        "An unexpected error occurred while " +
                        "deleting the software asset.",
                        "Deletion Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            finally
            {
                if (!IsDisposed && !Disposing)
                {
                    btnAdd.Enabled = true;
                    btnEdit.Enabled = softwareAssets.Count > 0;
                    btnDelete.Enabled = softwareAssets.Count > 0;
                    btnRefresh.Enabled = true;
                    txtSearch.Enabled = true;
                }
            }
        }

        private async void btnRefresh_Click(
            object sender, EventArgs e)
        {
            await LoadSoftwareAsync();
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            SoftwareAsset selected = GetSelectedSoftware();

            if (selected == null)
            {
                MessageBox.Show("Please select a software asset to check.");
                return;
            }

            using (VulnerabilityForm form = new VulnerabilityForm(selected))
            {
                form.ShowDialog(this);
            }
        }

        private void btnClose_Click(
            object sender, EventArgs e)
        {
            Close();
        }

        private void SoftwareManagementForm_Load(object sender, EventArgs e)
        {

        }
    }
}