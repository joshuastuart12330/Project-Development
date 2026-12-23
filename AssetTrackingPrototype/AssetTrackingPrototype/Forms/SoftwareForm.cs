using AssetTrackingPrototype.Helpers;
using AssetTrackingPrototype.Models;
using AssetTrackingPrototype.Repositories;
using AssetTrackingPrototype.Security;
using AssetTrackingPrototype.Services;
using AssetTrackingPrototype.Validation;
using System;
using System.Data.SqlClient;
using System.Linq;
using System.Management;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AssetTrackingPrototype.Forms
{
    public partial class SoftwareForm : Form
    {
        private readonly SoftwareRepository softwareRepository =
            new SoftwareRepository();

        private readonly EmployeeRepository employeeRepository =
            new EmployeeRepository();

        private readonly SoftwareService softwareService =
            new SoftwareService();

        private bool isSaving;
        private bool isScanning;
        private bool employeesLoaded;
        private readonly SoftwareAsset editingSoftware;
        private bool isEditMode => editingSoftware != null;

        public SoftwareForm()
        {
            AuthorisationService.RequireAdministrator();
            InitializeComponent();

            btnSave.Enabled = false;

            AcceptButton = btnSave;
            CancelButton = btnCancel;

            Shown += SoftwareForm_Shown;

            btnScan.Click += btnScan_Click;

            btnSave.Click += btnSave_Click;

            btnCancel.Click += btnCancel_Click;

            FormClosing += SoftwareForm_FormClosing;
        }

        // Constructor for editing existing software
        public SoftwareForm(SoftwareAsset software) : this()
        {
            editingSoftware = software ??
                throw new ArgumentNullException(nameof(software));
        }

        private async void SoftwareForm_Shown(object sender, EventArgs e)
        {
            if (isEditMode)
            {
                Text = "ScottishGlen - Edit Software";

                lblTitle.Text = "Edit Software";

                lblSubtitle.Text =
                    "Update the software details below.";

                btnSave.Text = "Save Changes";

                btnScan.Enabled = false;

                txtOSName.Text =
                    editingSoftware.OperatingSystemName;

                txtVersion.Text =
                    editingSoftware.Version;

                txtManufacturer.Text =
                    editingSoftware.Manufacturer;
            }
            else
            {
                Text = "ScottishGlen - Add Software";

                lblTitle.Text = "Add Software";

                lblSubtitle.Text =
                    "Scan this computer or enter the software details manually.";

                btnSave.Text = "Save Software";

                btnScan.Enabled = true;
            }

            await LoadEmployeesAsync();
        }

        // Retrieve employees for the responsible employee dropdown
        private async Task LoadEmployeesAsync()
        {
            try
            {
                var employees =
                    await employeeRepository.GetAllEmployeesAsync();

                if (IsDisposed || Disposing)
                    return;

                if (employees.Count == 0)
                {
                    MessageBox.Show(
                        "An employee must be registered before " +
                        "software can be added.",
                        "No Employees Available",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                var employeeList = employees
                    .Select(employee => new
                    {
                        employee.EmployeeID,

                        DisplayName =
                            employee.FullName + " (" +
                            employee.EmailAddress + ")"
                    })
                    .ToList();

                cmbEmployee.DisplayMember = "DisplayName";

                cmbEmployee.ValueMember = "EmployeeID";

                cmbEmployee.DataSource = employeeList;

                if (isEditMode)
                {
                    cmbEmployee.SelectedValue =
                        editingSoftware.EmployeeID;
                }
                else
                {
                    cmbEmployee.SelectedIndex = -1;
                }

                employeesLoaded = true;

                btnSave.Enabled = !isScanning;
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
                    "Unable to load employees. " +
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
                    "loading employees.",
                    "Loading Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Automatically detect operating system information
        private async void btnScan_Click(
            object sender, EventArgs e)
        {
            if (isScanning || isSaving)
                return;

            isScanning = true;

            btnScan.Enabled = false;
            btnScan.Text = "Scanning...";

            btnSave.Enabled = false;

            txtOSName.Enabled = false;
            txtVersion.Enabled = false;
            txtManufacturer.Enabled = false;

            try
            {
                SoftwareAsset software = await Task.Run(
                    () => softwareService.GetOperatingSystem());

                if (IsDisposed || Disposing)
                    return;

                txtOSName.Text =
                    software.OperatingSystemName;

                txtVersion.Text =
                    software.Version;

                txtManufacturer.Text =
                    software.Manufacturer;

                errorProvider1.SetError(txtOSName, "");
                errorProvider1.SetError(txtVersion, "");
                errorProvider1.SetError(txtManufacturer, "");
            }
            catch (ManagementException)
            {
                if (IsDisposed || Disposing)
                    return;

                MessageBox.Show(
                    "Unable to retrieve operating system information. " +
                    "Please enter the details manually.",
                    "Software Scan Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (UnauthorizedAccessException)
            {
                if (IsDisposed || Disposing)
                    return;

                MessageBox.Show(
                    "Permission to retrieve operating system " +
                    "information was denied. " +
                    "Please enter the details manually.",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                if (IsDisposed || Disposing)
                    return;

                MessageBox.Show(
                    "Software information could not be retrieved. " +
                    "Please enter the details manually.",
                    "Software Scan Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                isScanning = false;

                if (!IsDisposed && !Disposing)
                {
                    btnScan.Enabled = true;
                    btnScan.Text = "Scan Software";

                    txtOSName.Enabled = true;
                    txtVersion.Enabled = true;
                    txtManufacturer.Enabled = true;

                    btnSave.Enabled = employeesLoaded;
                }
            }
        }

        // Validate software details before saving
        private bool ValidateSoftware()
        {
            errorProvider1.Clear();

            bool isValid = true;

            if (!SoftwareValidator.IsValidName(txtOSName.Text))
            {
                errorProvider1.SetError(
                    txtOSName,
                    "Enter an operating system name " +
                    "of up to 150 characters.");

                isValid = false;
            }

            if (!SoftwareValidator.IsValidVersion(txtVersion.Text))
            {
                errorProvider1.SetError(
                    txtVersion,
                    "Enter a version of up to 100 characters.");

                isValid = false;
            }

            if (!SoftwareValidator.IsValidManufacturer(
                txtManufacturer.Text))
            {
                errorProvider1.SetError(
                    txtManufacturer,
                    "Enter a manufacturer of up to 100 characters.");

                isValid = false;
            }

            if (cmbEmployee.SelectedValue == null ||
                !SoftwareValidator.IsValidEmployee(
                    Convert.ToInt32(cmbEmployee.SelectedValue)))
            {
                errorProvider1.SetError(
                    cmbEmployee,
                    "Select a responsible employee.");

                isValid = false;
            }

            return isValid;
        }

        // Create a software object from the form values
        // Create a software object from the form values
        private SoftwareAsset GetSoftwareDetails()
        {
            return new SoftwareAsset
            {
                SoftwareAssetID = isEditMode
                    ? editingSoftware.SoftwareAssetID
                    : 0,

                OperatingSystemName = txtOSName.Text.Trim(),

                Version = txtVersion.Text.Trim(),

                Manufacturer = txtManufacturer.Text.Trim(),

                EmployeeID =
                    Convert.ToInt32(cmbEmployee.SelectedValue)
            };
        }

        // Save software to the database
        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (isSaving || isScanning || !employeesLoaded)
                return;

            if (!ValidateSoftware())
                return;

            SoftwareAsset software = GetSoftwareDetails();

            // Warn when editing software linked to hardware
            if (isEditMode && editingSoftware.InstallationCount > 0)
            {
                DialogResult confirmation = MessageBox.Show(
                    "This software is linked to " +
                    editingSoftware.InstallationCount +
                    " hardware asset(s).\n\n" +
                    "Changes will affect the software details " +
                    "displayed for all linked hardware.\n\n" +
                    "Do you want to continue?",
                    "Confirm Software Update",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);

                if (confirmation != DialogResult.Yes)
                    return;
            }

            isSaving = true;

            SetControlsEnabled(false);

            try
            {
                bool successful;

                if (isEditMode)
                {
                    successful =
                        await softwareRepository.UpdateSoftwareAsync(
                            software);
                }
                else
                {
                    successful =
                        await softwareRepository.AddSoftwareAsync(
                            software);
                }

                if (successful)
                {
                    MessageBox.Show(
                        isEditMode
                            ? "Software asset updated successfully."
                            : "Software asset registered successfully.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    isSaving = false;

                    DialogResult = DialogResult.OK;

                    Close();
                }
                else
                {
                    MessageBox.Show(
                        "The software record could not be saved. " +
                        "Please refresh and try again.",
                        "Save Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show(
                    "The selected employee is no longer available. " +
                    "Please select another employee.",
                    "Invalid Employee",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Unable to save the software asset. " +
                    "Please check your database connection.",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "An unexpected error occurred while " +
                    "saving the software asset.",
                    "Save Error",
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

        // Prevent duplicate submissions
        private void SetControlsEnabled(bool enabled)
        {
            txtOSName.Enabled = enabled;
            txtVersion.Enabled = enabled;
            txtManufacturer.Enabled = enabled;

            cmbEmployee.Enabled = enabled;

            btnScan.Enabled = enabled && !isEditMode;
            btnSave.Enabled = enabled && employeesLoaded;
            btnCancel.Enabled = enabled;
        }

        private void SoftwareForm_FormClosing(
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