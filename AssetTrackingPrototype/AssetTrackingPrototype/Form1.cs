using AssetTrackingPrototype.mssql2500520DataSetTableAdapters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Management;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AssetTrackingPrototype.Models;
using AssetTrackingPrototype.Services;
using AssetTrackingPrototype.Repositories;
using AssetTrackingPrototype.Security;

namespace AssetTrackingPrototype
{
    public partial class Form1 : Form
    {
        private readonly HardwareService hardwareService = new HardwareService();
        private readonly HardwareRepository hardwareRepository =new HardwareRepository();
        private readonly HardwareAsset editingAsset;
        private bool isEditMode => editingAsset != null;
        public Form1()
        {
            InitializeComponent();
        }

        // Open the form in edit mode
        public Form1(HardwareAsset asset) : this()
        {
            editingAsset = asset ??
                throw new ArgumentNullException(nameof(asset));
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadEmployees();

            dtpPurchaseDate.MaxDate = DateTime.Today;

            // Match database field lengths
            txtSystemName.MaxLength = 255;
            txtModel.MaxLength = 255;
            txtManufacturer.MaxLength = 255;
            txtAssetType.MaxLength = 100;
            txtIPAddress.MaxLength = 45;
            txtComment.MaxLength = 0;
            txtSystemName.Width = 220;
            txtModel.Width = 220;
            txtManufacturer.Width = 220;
            txtAssetType.Width = 220;
            txtIPAddress.Width = 220;

            if (isEditMode)
            {
                Text = "ScottishGlen - Edit Hardware Asset";

                label2.Text = "Edit Asset Details";

                button2.Text = "Save";

                button1.Enabled = false;

                PopulateAssetDetails();
            }
            else
            {
                Text = "ScottishGlen - Add Hardware Asset";

                label2.Text = "Add Asset Details";

                button2.Text = "Add";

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

        private void LoadEmployees()
        {
            try
            {
                using (EmployeesTableAdapter adapter =new EmployeesTableAdapter())
                {
                    adapter.Connection.ConnectionString =
                        DatabaseConfig.GetConnectionString();

                    var employees = adapter.GetData()
                                        .OrderBy(employee => employee.LastName)
                        .ThenBy(employee => employee.FirstName)
                        .Select(employee => new
                        {
                            employee.EmployeeID,
                            FullName = employee.FirstName + " " +
                                       employee.LastName + " (" +
                                       employee.EmailAddress + ")"
                        })
                        .ToList();

                    cmbEmployee.DisplayMember = "FullName";
                    cmbEmployee.ValueMember = "EmployeeID";
                    cmbEmployee.DataSource = employees;
                    cmbEmployee.SelectedIndex = -1;
                }
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Unable to load employees. Please try again.",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void AddAsset()
        {
            try
            {
                mssql2500520DataSet myDB = new mssql2500520DataSet();
                mssql2500520DataSetTableAdapters.AssetsTableAdapter assetTableAdapter = new mssql2500520DataSetTableAdapters.AssetsTableAdapter();
                assetTableAdapter.Connection.ConnectionString =DatabaseConfig.GetConnectionString();
                if (cmbEmployee.SelectedValue == null)
                {
                    MessageBox.Show("Please select a responsible employee.");
                    return;
                }

                mssql2500520DataSet.AssetsRow newRow = myDB.Assets.NewAssetsRow();

                // Read values from the form
                newRow.SystemName = txtSystemName.Text.Trim();

                newRow.Model = txtModel.Text.Trim();

                newRow.Manufacturer = txtManufacturer.Text.Trim();

                newRow.AssetType = txtAssetType.Text.Trim();

                newRow.IPAddress = txtIPAddress.Text.Trim();

                if (dtpPurchaseDate.Checked)
                {
                    newRow.PurchaseDate = dtpPurchaseDate.Value.Date;
                }
                else
                {
                    newRow.SetPurchaseDateNull();
                }

                newRow.Notes = txtComment.Text.Trim();

                newRow.EmployeeID = (int)cmbEmployee.SelectedValue;

                // Add the new row to the DataTable
                myDB.Assets.AddAssetsRow(newRow);

                // Save changes to the database
                assetTableAdapter.Update(myDB.Assets);

                MessageBox.Show(
                    "Asset successfully added!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error adding asset: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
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

            if (string.IsNullOrWhiteSpace(txtSystemName.Text))
            {
                errorProvider1.SetError(
                    txtSystemName, "System name is required.");

                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(txtAssetType.Text))
            {
                errorProvider1.SetError(
                    txtAssetType, "Asset type is required.");

                isValid = false;
            }

            if (cmbEmployee.SelectedValue == null)
            {
                errorProvider1.SetError(
                    cmbEmployee, "Select a responsible employee.");

                isValid = false;
            }

            if (!string.IsNullOrWhiteSpace(txtIPAddress.Text) &&
                !IPAddress.TryParse(txtIPAddress.Text.Trim(), out _))
            {
                errorProvider1.SetError(
                    txtIPAddress, "Enter a valid IP address.");

                isValid = false;
            }

            if (dtpPurchaseDate.Checked &&
                dtpPurchaseDate.Value.Date > DateTime.Today)
            {
                errorProvider1.SetError(
                    dtpPurchaseDate, "Purchase date cannot be in the future.");

                isValid = false;
            }

            return isValid;
        }

        private async void button2_Click(
    object sender, EventArgs e)
        {
            if (!ValidateAsset())
                return;

            if (isEditMode)
            {
                await UpdateAssetAsync();
            }
            else
            {
                AddAsset();
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}
