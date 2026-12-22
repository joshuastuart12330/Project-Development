using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using AssetTrackingPrototype.Helpers;
using AssetTrackingPrototype.Models;
using AssetTrackingPrototype.Repositories;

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
            InitializeComponent();

            ConfigureGrid();

            Shown += EmployeeManagementForm_Shown;

            txtSearch.TextChanged += txtSearch_TextChanged;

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