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
    public partial class InstallationManagementForm : Form
    {
        private readonly InstallationRepository installationRepository =
            new InstallationRepository();

        private List<Installation> installations =
            new List<Installation>();

        private bool isLoading;

        public InstallationManagementForm()
        {
            AuthorisationService.RequireAdministrator();
            InitializeComponent();

            ConfigureGrid();

            Shown += InstallationManagementForm_Shown;

            txtSearch.TextChanged += txtSearch_TextChanged;

            btnRefresh.Click += btnRefresh_Click;

            btnClose.Click += btnClose_Click;

            btnAdd.Click += btnAdd_Click;

            btnRemove.Click += btnRemove_Click;
        }

        private async void InstallationManagementForm_Shown(
            object sender, EventArgs e)
        {
            await LoadInstallationsAsync();
        }

        // Configure installation table columns
        private void ConfigureGrid()
        {
            GridStyleHelper.ApplyStyle(dgvInstallations);

            dgvInstallations.AutoGenerateColumns = false;

            dgvInstallations.Columns.Clear();

            dgvInstallations.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            AddColumn(
                nameof(Installation.SystemName),
                "Hardware",
                17);

            AddColumn(
                nameof(Installation.OperatingSystemName),
                "Operating System",
                23);

            AddColumn(
                nameof(Installation.Version),
                "Version",
                13);

            AddColumn(
                nameof(Installation.Manufacturer),
                "Manufacturer",
                16);

            AddColumn(
                nameof(Installation.ResponsibleEmployee),
                "Hardware Owner",
                16);

            AddColumn(
                nameof(Installation.DateLinked),
                "Date Linked",
                15);

            dgvInstallations.Columns["DateLinked"]
                .DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
        }

        // Create a consistently formatted grid column
        private void AddColumn(
            string propertyName,
            string heading,
            float width)
        {
            dgvInstallations.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = propertyName,
                    HeaderText = heading,
                    DataPropertyName = propertyName,
                    FillWeight = width
                });
        }

        // Retrieve installation relationships
        private async Task LoadInstallationsAsync()
        {
            if (isLoading)
                return;

            isLoading = true;

            btnRefresh.Enabled = false;
            btnAdd.Enabled = false;
            btnRemove.Enabled = false;
            txtSearch.Enabled = false;

            lblStatus.Text = "Loading installations...";

            try
            {
                List<Installation> results =
                    await installationRepository
                        .GetAllInstallationsAsync();

                if (IsDisposed || Disposing)
                    return;

                installations = results;

                ApplySearchFilter();
            }
            catch (SqlException)
            {
                if (!IsDisposed && !Disposing)
                {
                    lblStatus.Text =
                        "Unable to retrieve installations. " +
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
                    btnRemove.Enabled = installations.Count > 0;
                    txtSearch.Enabled = true;
                }
            }
        }

        private void txtSearch_TextChanged(
            object sender, EventArgs e)
        {
            ApplySearchFilter();
        }

        // Search installation records held in memory
        private void ApplySearchFilter()
        {
            string search = txtSearch.Text.Trim();

            List<Installation> filteredInstallations;

            if (string.IsNullOrWhiteSpace(search))
            {
                filteredInstallations = installations;
            }
            else
            {
                filteredInstallations = installations
                    .Where(installation =>
                        ContainsSearch(
                            installation.SystemName, search) ||

                        ContainsSearch(
                            installation.OperatingSystemName,
                            search) ||

                        ContainsSearch(
                            installation.Version, search) ||

                        ContainsSearch(
                            installation.Manufacturer, search) ||

                        ContainsSearch(
                            installation.ResponsibleEmployee,
                            search) ||

                        ContainsSearch(
                            installation.DateLinked.ToString(
                                "dd/MM/yyyy HH:mm"), search))
                    .ToList();
            }

            dgvInstallations.DataSource = null;

            dgvInstallations.DataSource =
                filteredInstallations;

            dgvInstallations.ClearSelection();

            if (installations.Count == 0)
            {
                lblStatus.Text =
                    "No installation links have been created.";
            }
            else
            {
                lblStatus.Text =
                    $"Showing {filteredInstallations.Count} " +
                    $"of {installations.Count} installations.";
            }
        }

        private bool ContainsSearch(string value, string search)
        {
            return !string.IsNullOrEmpty(value) &&
                value.IndexOf(
                    search,
                    StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private Installation GetSelectedInstallation()
        {
            if (dgvInstallations.SelectedRows.Count == 0)
                return null;

            return dgvInstallations.SelectedRows[0]
                .DataBoundItem as Installation;
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            using (InstallationForm installationForm =
                new InstallationForm())
            {
                installationForm.StartPosition =
                    FormStartPosition.CenterParent;

                if (installationForm.ShowDialog(this) == DialogResult.OK)
                {
                    txtSearch.Clear();

                    await LoadInstallationsAsync();
                }
            }
        }

        private async void btnRemove_Click(object sender, EventArgs e)
        {
            Installation selectedInstallation =
                GetSelectedInstallation();

            if (selectedInstallation == null)
            {
                MessageBox.Show(
                    "Please select an installation link to remove.",
                    "No Installation Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Confirm removal of the selected relationship
            DialogResult confirmation = MessageBox.Show(
                "Are you sure you want to remove this installation link?\n\n" +

                "Hardware: " +
                selectedInstallation.SystemName + "\n" +

                "Software: " +
                selectedInstallation.OperatingSystemName + "\n" +

                "Version: " +
                selectedInstallation.Version + "\n" +

                "Responsible Employee: " +
                selectedInstallation.ResponsibleEmployee + "\n" +

                "Date Linked: " +
                selectedInstallation.DateLinked.ToString(
                    "dd/MM/yyyy HH:mm") +

                "\n\nThe hardware and software records will be preserved." +

                "\nOnly the installation link will be removed.",

                "Confirm Installation Removal",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (confirmation != DialogResult.Yes)
                return;

            btnRemove.Enabled = false;
            btnAdd.Enabled = false;
            btnRefresh.Enabled = false;

            txtSearch.Enabled = false;

            try
            {
                bool removed =
                    await installationRepository
                        .RemoveInstallationAsync(
                            selectedInstallation.InstallationID);

                if (IsDisposed || Disposing)
                    return;

                if (removed)
                {
                    MessageBox.Show(
                        "Installation link removed successfully.",
                        "Removal Successful",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        "The installation link no longer exists. " +
                        "It may have been removed by another user.",
                        "Installation Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

                await LoadInstallationsAsync();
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

                    SessionManager.EndSession();

                    Close();
                }
            }
            catch (SqlException)
            {
                if (!IsDisposed && !Disposing)
                {
                    MessageBox.Show(
                        "Unable to remove the installation link. " +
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
                        "removing the installation link.",
                        "Removal Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            finally
            {
                if (!IsDisposed && !Disposing)
                {
                    btnRemove.Enabled = installations.Count > 0;
                    btnAdd.Enabled = true;
                    btnRefresh.Enabled = true;

                    txtSearch.Enabled = true;
                }
            }
        }

        private async void btnRefresh_Click(
            object sender, EventArgs e)
        {
            await LoadInstallationsAsync();
        }

        private void btnClose_Click(
            object sender, EventArgs e)
        {
            Close();
        }
    }
}