using AssetTrackingPrototype.Models;
using AssetTrackingPrototype.Repositories;
using AssetTrackingPrototype.Security;
using AssetTrackingPrototype.Services;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Management;
using System.Net;
using System.Threading.Tasks;
using System.Windows.Forms;
using AssetTrackingPrototype.Validation;

namespace AssetTrackingPrototype
{
    public partial class HardwareForm : Form
    {
        private readonly HardwareService hardwareService = new HardwareService();
        private readonly HardwareRepository hardwareRepository = new HardwareRepository();
        private readonly EmployeeRepository employeeRepository = new EmployeeRepository();
        private readonly HardwareAsset editingAsset;
        private bool isEditMode => editingAsset != null;
        public HardwareForm()
        {
            AuthorisationService.RequireAdministrator();

            InitializeComponent();

            AcceptButton = button2;

            CancelButton = btnCancel;
        }

        // Open the form in edit mode
        public HardwareForm(HardwareAsset asset) : this()
        {
            editingAsset = asset ??
                throw new ArgumentNullException(nameof(asset));
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            button2.Enabled = false;

            bool loaded = await LoadEmployeesAsync();

            if (IsDisposed || Disposing)
                return;

            if (!loaded)
            {
                Close();
                return;
            }

            button2.Enabled = true;

            dtpPurchaseDate.MaxDate = DateTime.Today;

            // Match database field lengths
            txtSystemName.MaxLength = 255;
            txtModel.MaxLength = 255;
            txtManufacturer.MaxLength = 255;
            txtAssetType.MaxLength = 100;
            txtIPAddress.MaxLength = 45;
            txtComment.MaxLength = 0;

            if (isEditMode)
            {
                Text = "ScottishGlen - Edit Hardware";

                label2.Text = "Edit Hardware";

                lblInstructions.Text =
                    "Update the hardware details and save your changes.";

                button2.Text = "Save Changes";

                button1.Enabled = false;

                PopulateAssetDetails();
            }
            else
            {
                Text = "ScottishGlen - Add Hardware";

                label2.Text = "Add Hardware";

                lblInstructions.Text =
                    "Scan this computer or enter the hardware details manually.";

                button2.Text = "Save Hardware";

                button1.Enabled = true;

                dtpPurchaseDate.Checked = false;
            }
        }

        // Populate the form with the selected hardware record
        private void PopulateAssetDetails()
        {
            txtSystemName.Text = editingAsset.SystemName;

            txtModel.Text = editingAsset.Model;

            txtManufacturer.Text = editingAsset.Manufacturer;

            txtAssetType.Text = editingAsset.AssetType;

            txtIPAddress.Text = editingAsset.IPAddress;

            txtComment.Text = editingAsset.Notes;

            cmbEmployee.SelectedValue = editingAsset.EmployeeID;

            if (editingAsset.PurchaseDate.HasValue)
            {
                DateTime purchaseDate =
                    editingAsset.PurchaseDate.Value.Date;

                if (purchaseDate < dtpPurchaseDate.MinDate ||
                    purchaseDate > dtpPurchaseDate.MaxDate)
                {
                    MessageBox.Show(
                        "The stored purchase date is outside the supported range. " +
                        "Please correct it before saving.",
                        "Invalid Purchase Date",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    dtpPurchaseDate.Checked = false;
                }
                else
                {
                    dtpPurchaseDate.Value = purchaseDate;
                    dtpPurchaseDate.Checked = true;
                }
            }
            else
            {
                dtpPurchaseDate.Checked = false;
            }
        }

        private async Task<bool> LoadEmployeesAsync()
        {
            try
            {
                var employees =
                    await employeeRepository.GetAllEmployeesAsync();

                if (IsDisposed || Disposing)
                    return false;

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

                cmbEmployee.SelectedIndex = -1;

                if (employeeList.Count == 0)
                {
                    MessageBox.Show(
                        "Please register an employee first.",
                        "No Employees Available",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return false;
                }

                return true;
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show(
                    "Administrator access is required.",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }
            catch (SqlException ex) when (ex.Number == 51001)
            {
                MessageBox.Show(
                    "Your administrator permissions are no longer valid.",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Unable to load employee information.",
                    "Loading Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        private async Task AddAssetAsync()
        {
            button2.Enabled = false;

            try
            {
                HardwareAsset asset = new HardwareAsset
                {
                    SystemName = txtSystemName.Text.Trim(),

                    Model = txtModel.Text.Trim(),

                    Manufacturer = txtManufacturer.Text.Trim(),

                    AssetType = txtAssetType.Text.Trim(),

                    IPAddress = txtIPAddress.Text.Trim(),

                    Notes = txtComment.Text.Trim(),

                    EmployeeID =
                        Convert.ToInt32(cmbEmployee.SelectedValue),

                    PurchaseDate = dtpPurchaseDate.Checked
                        ? dtpPurchaseDate.Value.Date
                        : (DateTime?)null
                };

                bool successful =
                    await hardwareRepository.AddHardwareAsync(asset);

                if (IsDisposed || Disposing)
                    return;

                if (successful)
                {
                    MessageBox.Show(
                        "Hardware asset registered successfully.",
                        "Registration Successful",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    DialogResult = DialogResult.OK;

                    Close();
                }
                else
                {
                    MessageBox.Show(
                        "The hardware asset could not be saved.",
                        "Registration Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show(
                    "Administrator access is required.",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (SqlException ex) when (ex.Number == 51001)
            {
                MessageBox.Show(
                    "Your administrator permissions are no longer valid.",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Unable to save the hardware asset. " +
                    "Please check your database connection.",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "An unexpected error occurred while saving.",
                    "Registration Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed && !Disposing)
                {
                    button2.Enabled = true;
                }
            }
        }

        private async Task UpdateAssetAsync()
        {
            button2.Enabled = false;

            try
            {
                HardwareAsset updatedAsset = new HardwareAsset
                {
                    AssetID = editingAsset.AssetID,

                    SystemName = txtSystemName.Text.Trim(),

                    Model = txtModel.Text.Trim(),

                    Manufacturer = txtManufacturer.Text.Trim(),

                    AssetType = txtAssetType.Text.Trim(),

                    IPAddress = txtIPAddress.Text.Trim(),

                    Notes = txtComment.Text.Trim(),

                    EmployeeID = (int)cmbEmployee.SelectedValue,

                    PurchaseDate = dtpPurchaseDate.Checked
                        ? dtpPurchaseDate.Value.Date
                        : (DateTime?)null
                };

                bool updated =
                    await hardwareRepository.UpdateHardwareAsync(
                        updatedAsset);

                if (IsDisposed || Disposing)
                    return;

                if (updated)
                {
                    MessageBox.Show(
                        "Hardware asset updated successfully.",
                        "Update Successful",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    DialogResult = DialogResult.OK;

                    Close();
                }
                else
                {
                    MessageBox.Show(
                        "The asset could not be updated. " +
                        "It may have been removed by another user.",
                        "Update Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (SqlException)
            {
                if (!IsDisposed && !Disposing)
                {
                    MessageBox.Show(
                        "Unable to update the asset. " +
                        "Please check the employee details and database connection.",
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
                        "An unexpected error occurred while updating the asset.",
                        "Update Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            finally
            {
                if (!IsDisposed && !Disposing)
                {
                    button2.Enabled = true;
                }
            }
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            button1.Enabled = false;
            button1.Text = "Scanning...";

            try
            {
                HardwareAsset asset = await Task.Run(
                    () => hardwareService.GetHardwareInformation());

                txtSystemName.Text = asset.SystemName;
                txtModel.Text = asset.Model;
                txtManufacturer.Text = asset.Manufacturer;
                txtAssetType.Text = asset.AssetType;
                txtIPAddress.Text = asset.IPAddress;
            }
            catch (ManagementException)
            {
                MessageBox.Show(
                    "Unable to retrieve hardware information. " +
                    "Please enter the details manually.",
                    "Hardware Scan Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show(
                    "Permission to retrieve hardware information was denied.",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "An unexpected error occurred during the hardware scan.",
                    "Hardware Scan Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                button1.Enabled = true;
                button1.Text = "Scan Hardware";
            }
        }

        private bool ValidateAsset()
        {
            errorProvider1.Clear();

            bool isValid = true;

            if (!HardwareValidator.IsValidSystemName(
                txtSystemName.Text))
            {
                errorProvider1.SetError(
                    txtSystemName,
                    "Enter a system name of up to 255 characters.");

                isValid = false;
            }

            if (!HardwareValidator.IsValidAssetType(
                txtAssetType.Text))
            {
                errorProvider1.SetError(
                    txtAssetType,
                    "Enter a valid system type.");

                isValid = false;
            }

            if (!HardwareValidator.IsValidModel(txtModel.Text))
            {
                errorProvider1.SetError(
                    txtModel,
                    "Model cannot exceed 255 characters.");

                isValid = false;
            }

            if (!HardwareValidator.IsValidManufacturer(
                txtManufacturer.Text))
            {
                errorProvider1.SetError(
                    txtManufacturer,
                    "Manufacturer cannot exceed 255 characters.");

                isValid = false;
            }

            if (!HardwareValidator.IsValidIPAddress(
                txtIPAddress.Text))
            {
                errorProvider1.SetError(
                    txtIPAddress,
                    "Enter a valid IPv4 or IPv6 address.");

                isValid = false;
            }

            if (cmbEmployee.SelectedValue == null ||
                !HardwareValidator.IsValidEmployee(
                    Convert.ToInt32(cmbEmployee.SelectedValue)))
            {
                errorProvider1.SetError(
                    cmbEmployee,
                    "Select a responsible employee.");

                isValid = false;
            }

            DateTime? purchaseDate = dtpPurchaseDate.Checked
                ? dtpPurchaseDate.Value.Date
                : (DateTime?)null;

            if (!HardwareValidator.IsValidPurchaseDate(purchaseDate))
            {
                errorProvider1.SetError(
                    dtpPurchaseDate,
                    "Purchase date cannot be in the future.");

                isValid = false;
            }

            return isValid;
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            if (!ValidateAsset())
                return;

            if (isEditMode)
            {
                await UpdateAssetAsync();
            }
            else
            {
                await AddAssetAsync();
            }
        }
    }
}
