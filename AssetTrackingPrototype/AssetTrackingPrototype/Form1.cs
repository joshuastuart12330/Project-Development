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

namespace AssetTrackingPrototype
{
    public partial class Form1 : Form
    {
        private readonly HardwareService hardwareService = new HardwareService();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadEmployees();
            dtpPurchaseDate.MaxDate = DateTime.Today;
        }

        private void LoadEmployees()
        {
            try
            {
                using (EmployeesTableAdapter adapter =
                    new EmployeesTableAdapter())
                {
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

        private void button2_Click(object sender, EventArgs e)
        {
            if (ValidateAsset())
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
