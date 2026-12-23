using AssetTrackingPrototype.Helpers;
using AssetTrackingPrototype.Models;
using AssetTrackingPrototype.Repositories;
using AssetTrackingPrototype.Security;
using AssetTrackingPrototype.Validation;
using System;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AssetTrackingPrototype.Forms
{
    public partial class EmployeeForm : Form
    {
        private readonly EmployeeRepository employeeRepository =
            new EmployeeRepository();

        private readonly Employee editingEmployee;

        private bool isEditMode => editingEmployee != null;

        private bool isSaving;

        // Constructor for adding employees
        public EmployeeForm()
        {
            AuthorisationService.RequireAdministrator();
            InitializeComponent();

            btnSave.Enabled = false;

            AcceptButton = btnSave;
            CancelButton = btnCancel;

            Shown += EmployeeForm_Shown;

            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;

            FormClosing += EmployeeForm_FormClosing;
        }

        // Constructor for editing employees
        public EmployeeForm(Employee employee) : this()
        {
            editingEmployee = employee ??
                throw new ArgumentNullException(nameof(employee));
        }

        private async void EmployeeForm_Shown(
            object sender, EventArgs e)
        {
            if (isEditMode)
            {
                Text = "ScottishGlen - Edit Employee";

                lblTitle.Text = "Edit Employee";

                lblSubtitle.Text =
                    "Update the employee details below.";

                btnSave.Text = "Save Changes";
            }
            else
            {
                Text = "ScottishGlen - Add Employee";

                lblTitle.Text = "Add Employee";

                btnSave.Text = "Save Employee";
            }

            await LoadDepartmentsAsync();
        }

        // Retrieve departments from the database
        private async Task LoadDepartmentsAsync()
        {
            try
            {
                var departments =
                    await employeeRepository.GetDepartmentsAsync();

                if (IsDisposed || Disposing)
                    return;

                if (departments.Count == 0)
                {
                    MessageBox.Show(
                        "No departments are available.",
                        "Department Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                cmbDepartment.DisplayMember =
                    nameof(Department.DepartmentName);

                cmbDepartment.ValueMember =
                    nameof(Department.DepartmentID);

                cmbDepartment.DataSource = departments;

                cmbDepartment.SelectedIndex = -1;

                if (isEditMode)
                {
                    PopulateEmployeeDetails();
                }

                btnSave.Enabled = true;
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
                    "Unable to load departments. Please reopen the form.",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception)
            {
                if (IsDisposed || Disposing)
                    return;

                MessageBox.Show(
                    "An error occurred while loading employee information.",
                    "Loading Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Populate the form when editing an employee
        private void PopulateEmployeeDetails()
        {
            txtFirstName.Text = editingEmployee.FirstName;

            txtLastName.Text = editingEmployee.LastName;

            txtEmail.Text = editingEmployee.EmailAddress;

            cmbDepartment.SelectedValue =
                editingEmployee.DepartmentID;
        }

        // Validate all employee input fields
        private bool ValidateEmployee()
        {
            errorProvider1.Clear();

            bool isValid = true;

            if (!EmployeeValidator.IsValidName(
                txtFirstName.Text))
            {
                errorProvider1.SetError(
                    txtFirstName,
                    "Enter a first name of up to 100 characters.");

                isValid = false;
            }

            if (!EmployeeValidator.IsValidName(
                txtLastName.Text))
            {
                errorProvider1.SetError(
                    txtLastName,
                    "Enter a last name of up to 100 characters.");

                isValid = false;
            }

            if (!EmployeeValidator.IsValidEmail(
                txtEmail.Text))
            {
                errorProvider1.SetError(
                    txtEmail,
                    "Enter a valid email address.");

                isValid = false;
            }

            if (cmbDepartment.SelectedValue == null ||
                !EmployeeValidator.IsValidDepartment(
                    Convert.ToInt32(cmbDepartment.SelectedValue)))
            {
                errorProvider1.SetError(
                    cmbDepartment,
                    "Select a department.");

                isValid = false;
            }

            return isValid;
        }

        private async void btnSave_Click(
            object sender, EventArgs e)
        {
            if (isSaving || !ValidateEmployee())
                return;

            Employee employee = new Employee
            {
                EmployeeID = isEditMode
                    ? editingEmployee.EmployeeID
                    : 0,

                FirstName = txtFirstName.Text.Trim(),

                LastName = txtLastName.Text.Trim(),

                EmailAddress = txtEmail.Text.Trim(),

                DepartmentID =
                    Convert.ToInt32(cmbDepartment.SelectedValue)
            };

            isSaving = true;

            SetControlsEnabled(false);

            try
            {
                bool emailExists =
                    await employeeRepository.EmailExistsAsync(
                        employee.EmailAddress,
                        employee.EmployeeID);

                if (emailExists)
                {
                    errorProvider1.SetError(
                        txtEmail,
                        "This email address is already registered.");

                    return;
                }

                bool successful;

                if (isEditMode)
                {
                    successful =
                        await employeeRepository.UpdateEmployeeAsync(
                            employee);
                }
                else
                {
                    successful =
                        await employeeRepository.AddEmployeeAsync(
                            employee);
                }

                if (successful)
                {
                    MessageBox.Show(
                        isEditMode
                            ? "Employee updated successfully."
                            : "Employee added successfully.",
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
                        "The employee record could not be saved. " +
                        "Please refresh and try again.",
                        "Save Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (SqlException ex)
                when (ex.Number == 2627 || ex.Number == 2601)
            {
                errorProvider1.SetError(
                    txtEmail,
                    "This email address is already registered.");
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Unable to save the employee. " +
                    "Please check your database connection.",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "An unexpected error occurred while saving.",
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

        // Prevent changes during a database operation
        private void SetControlsEnabled(bool enabled)
        {
            btnSave.Enabled = enabled;
            btnCancel.Enabled = enabled;

            txtFirstName.Enabled = enabled;
            txtLastName.Enabled = enabled;
            txtEmail.Enabled = enabled;
            cmbDepartment.Enabled = enabled;
        }

        private void EmployeeForm_FormClosing(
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