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
    public partial class EmployeeManagementForm : Form
    {
        private readonly EmployeeRepository employeeRepository =
            new EmployeeRepository();

        private List<Employee> employees =
            new List<Employee>();

        private bool isLoading;

        public EmployeeManagementForm()
        {
            AuthorisationService.RequireAdministrator();
            InitializeComponent();

            ConfigureGrid();

            Shown += EmployeeManagementForm_Shown;

            txtSearch.TextChanged += txtSearch_TextChanged;

            btnAdd.Click += btnAdd_Click;

            btnEdit.Click += btnEdit_Click;

            btnDelete.Click += btnDelete_Click;

            btnRefresh.Click += btnRefresh_Click;

            btnClose.Click += btnClose_Click;
        }

        private async void EmployeeManagementForm_Shown(
            object sender, EventArgs e)
        {
            await LoadEmployeesAsync();
        }

        // Configure the employee table and visible columns
        private void ConfigureGrid()
        {
            GridStyleHelper.ApplyStyle(dgvEmployees);

            dgvEmployees.AutoGenerateColumns = false;

            dgvEmployees.Columns.Clear();

            dgvEmployees.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvEmployees.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "FirstName",
                    HeaderText = "First Name",
                    DataPropertyName = nameof(Employee.FirstName),
                    FillWeight = 20
                });

            dgvEmployees.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "LastName",
                    HeaderText = "Last Name",
                    DataPropertyName = nameof(Employee.LastName),
                    FillWeight = 20
                });

            dgvEmployees.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "EmailAddress",
                    HeaderText = "Email Address",
                    DataPropertyName = nameof(Employee.EmailAddress),
                    FillWeight = 35
                });

            dgvEmployees.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "DepartmentName",
                    HeaderText = "Department",
                    DataPropertyName = nameof(Employee.DepartmentName),
                    FillWeight = 25
                });
        }

        // Retrieve employee records from SQL Server
        private async Task LoadEmployeesAsync()
        {
            if (isLoading)
                return;

            isLoading = true;

            btnRefresh.Enabled = false;
            btnAdd.Enabled = false;
            btnEdit.Enabled = false;
            btnDelete.Enabled = false;
            txtSearch.Enabled = false;

            lblStatus.Text = "Loading employees...";

            try
            {
                List<Employee> results =
                    await employeeRepository.GetAllEmployeesAsync();

                if (IsDisposed || Disposing)
                    return;

                employees = results;

                ApplySearchFilter();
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
                    lblStatus.Text =
                        "Unable to retrieve employees. " +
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
                    btnEdit.Enabled = employees.Count > 0;
                    btnDelete.Enabled = employees.Count > 0;
                    txtSearch.Enabled = true;
                }
            }
        }

        private void txtSearch_TextChanged(
            object sender, EventArgs e)
        {
            ApplySearchFilter();
        }

        // Search employee records already held in memory
        private void ApplySearchFilter()
        {
            string search = txtSearch.Text.Trim();

            List<Employee> filteredEmployees;

            if (string.IsNullOrWhiteSpace(search))
            {
                filteredEmployees = employees;
            }
            else
            {
                filteredEmployees = employees
                    .Where(employee =>
                        employee.FullName.IndexOf(
                            search,
                            StringComparison.OrdinalIgnoreCase) >= 0 ||

                        employee.EmailAddress.IndexOf(
                            search,
                            StringComparison.OrdinalIgnoreCase) >= 0 ||

                        employee.DepartmentName.IndexOf(
                            search,
                            StringComparison.OrdinalIgnoreCase) >= 0)
                    .ToList();
            }

            dgvEmployees.DataSource = null;

            dgvEmployees.DataSource = filteredEmployees;

            dgvEmployees.ClearSelection();

            lblStatus.Text =
                $"Showing {filteredEmployees.Count} " +
                $"of {employees.Count} employees.";
        }

        // Retrieve the selected employee for editing or deletion
        private Employee GetSelectedEmployee()
        {
            if (dgvEmployees.SelectedRows.Count == 0)
                return null;

            return dgvEmployees.SelectedRows[0]
                .DataBoundItem as Employee;
        }

        // Explain why an employee cannot currently be deleted
        private void ShowDependencyWarning(
            Employee employee,
            EmployeeDependencies dependencies)
        {
            string message =
                "Cannot delete " + employee.FullName +
                " because they have associated records.\n\n";

            if (dependencies.HardwareCount > 0)
            {
                message +=
                    "Hardware assets: " +
                    dependencies.HardwareCount + "\n";
            }

            if (dependencies.SoftwareCount > 0)
            {
                message +=
                    "Software assets: " +
                    dependencies.SoftwareCount + "\n";
            }

            if (dependencies.AccountCount > 0)
            {
                message +=
                    "User accounts: " +
                    dependencies.AccountCount + "\n";
            }

            message += "\n";

            if (dependencies.HardwareCount > 0 ||
                dependencies.SoftwareCount > 0)
            {
                message +=
                    "Reassign all associated assets to another " +
                    "employee before deleting this record.\n";
            }

            if (dependencies.AccountCount > 0)
            {
                message +=
                    "The associated user account must also be removed " +
                    "before deleting this record.";
            }

            MessageBox.Show(
                message,
                "Employee Deletion Restricted",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            using (EmployeeForm employeeForm = new EmployeeForm())
            {
                employeeForm.StartPosition =
                    FormStartPosition.CenterParent;

                if (employeeForm.ShowDialog(this) == DialogResult.OK)
                {
                    txtSearch.Clear();

                    await LoadEmployeesAsync();
                }
            }
        }

        private async void btnEdit_Click(object sender, EventArgs e)
        {
            Employee selectedEmployee = GetSelectedEmployee();

            if (selectedEmployee == null)
            {
                MessageBox.Show(
                    "Please select an employee to edit.",
                    "No Employee Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            using (EmployeeForm employeeForm =
                new EmployeeForm(selectedEmployee))
            {
                employeeForm.StartPosition =
                    FormStartPosition.CenterParent;

                if (employeeForm.ShowDialog(this) == DialogResult.OK)
                {
                    await LoadEmployeesAsync();
                }
            }
        }

        private async void btnDelete_Click(
    object sender, EventArgs e)
        {
            Employee selectedEmployee = GetSelectedEmployee();

            if (selectedEmployee == null)
            {
                MessageBox.Show(
                    "Please select an employee to delete.",
                    "No Employee Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            btnDelete.Enabled = false;
            btnEdit.Enabled = false;
            btnAdd.Enabled = false;
            btnRefresh.Enabled = false;
            txtSearch.Enabled = false;

            try
            {
                // Check for associated assets and user accounts
                EmployeeDependencies dependencies =
                    await employeeRepository
                        .GetEmployeeDependenciesAsync(
                            selectedEmployee.EmployeeID);

                if (IsDisposed || Disposing)
                    return;

                if (dependencies.HasDependencies)
                {
                    ShowDependencyWarning(
                        selectedEmployee, dependencies);

                    return;
                }

                // Confirm deletion with the administrator
                DialogResult confirmation = MessageBox.Show(
                    "Are you sure you want to delete this employee?\n\n" +
                    "Name: " + selectedEmployee.FullName + "\n" +
                    "Email: " + selectedEmployee.EmailAddress + "\n" +
                    "Department: " + selectedEmployee.DepartmentName +
                    "\n\nThis action cannot be undone.",
                    "Confirm Employee Deletion",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);

                if (confirmation != DialogResult.Yes)
                    return;

                bool deleted =
                    await employeeRepository.DeleteEmployeeAsync(
                        selectedEmployee.EmployeeID);

                if (IsDisposed || Disposing)
                    return;

                if (deleted)
                {
                    MessageBox.Show(
                        "Employee deleted successfully.",
                        "Deletion Successful",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        "The employee could not be deleted. " +
                        "They may have been removed or assigned " +
                        "new records by another user.",
                        "Deletion Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

                await LoadEmployeesAsync();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                if (!IsDisposed && !Disposing)
                {
                    MessageBox.Show(
                        "This employee has associated records " +
                        "and cannot be deleted.",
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
                        "Unable to delete the employee. " +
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
                        "deleting the employee.",
                        "Deletion Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            finally
            {
                if (!IsDisposed && !Disposing)
                {
                    btnDelete.Enabled = employees.Count > 0;
                    btnEdit.Enabled = employees.Count > 0;
                    btnAdd.Enabled = true;
                    btnRefresh.Enabled = true;
                    txtSearch.Enabled = true;
                }
            }
        }

        private async void btnRefresh_Click(
            object sender, EventArgs e)
        {
            await LoadEmployeesAsync();
        }

        private void btnClose_Click(
            object sender, EventArgs e)
        {
            Close();
        }
    }
}