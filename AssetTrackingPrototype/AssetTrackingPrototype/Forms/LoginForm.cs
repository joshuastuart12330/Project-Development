using System;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;
using AssetTrackingPrototype.Security;
using AssetTrackingPrototype.Services;
using AssetTrackingPrototype.Validation;

namespace AssetTrackingPrototype.Forms
{
    public partial class LoginForm : Form
    {
        private readonly AuthenticationService authenticationService =
            new AuthenticationService();

        public UserSession AuthenticatedUser { get; private set; }

        private bool isLoggingIn;

        private int failedAttempts;

        private const int MaximumAttempts = 5;

        public LoginForm()
        {
            InitializeComponent();

            AcceptButton = btnLogin;

            txtPassword.UseSystemPasswordChar = true;

            btnLogin.Click += btnLogin_Click;

            btnExit.Click += btnExit_Click;

            chkShowPassword.CheckedChanged +=
                chkShowPassword_CheckedChanged;

            Shown += LoginForm_Shown;
        }

        private void LoginForm_Shown(
            object sender, EventArgs e)
        {
            txtEmail.Focus();

            lblStatus.Text = "";
        }

        // Allow the user to reveal or hide their password
        private void chkShowPassword_CheckedChanged(
            object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar =
                !chkShowPassword.Checked;
        }

        // Validate login fields before contacting the database
        private bool ValidateLogin()
        {
            errorProvider1.Clear();

            lblStatus.Text = "";

            bool isValid = true;

            if (!EmployeeValidator.IsValidEmail(txtEmail.Text))
            {
                errorProvider1.SetError(
                    txtEmail,
                    "Enter a valid email address.");

                isValid = false;
            }

            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                errorProvider1.SetError(
                    txtPassword,
                    "Enter your password.");

                isValid = false;
            }

            return isValid;
        }

        // Authenticate the employee
        private async void btnLogin_Click(
            object sender, EventArgs e)
        {
            if (isLoggingIn || !ValidateLogin())
                return;

            isLoggingIn = true;

            SetControlsEnabled(false);

            btnLogin.Text = "Signing in...";

            lblStatus.Text = "";

            try
            {
                UserSession session =
                    await authenticationService.LoginAsync(
                        txtEmail.Text.Trim(),
                        txtPassword.Text);

                if (IsDisposed || Disposing)
                    return;

                txtPassword.Clear();

                chkShowPassword.Checked = false;

                if (session != null)
                {
                    failedAttempts = 0;

                    AuthenticatedUser = session;

                    DialogResult = DialogResult.OK;

                    Close();

                    return;
                }

                failedAttempts++;

                lblStatus.Text =
                    "Invalid email address or password.";

                if (failedAttempts >= MaximumAttempts)
                {
                    await ApplyLoginDelayAsync();

                    failedAttempts = 0;
                }
            }
            catch (SqlException)
            {
                if (!IsDisposed && !Disposing)
                {
                    lblStatus.Text =
                        "Unable to connect to the database. " +
                        "Please try again.";
                }
            }
            catch (Exception)
            {
                if (!IsDisposed && !Disposing)
                {
                    lblStatus.Text =
                        "Unable to complete sign in. " +
                        "Please contact IT.";
                }
            }
            finally
            {
                isLoggingIn = false;

                if (!IsDisposed && !Disposing)
                {
                    SetControlsEnabled(true);

                    btnLogin.Text = "Sign In";

                    txtPassword.Clear();

                    txtPassword.Focus();
                }
            }
        }

        // Introduce a temporary delay after repeated failures
        private async Task ApplyLoginDelayAsync()
        {
            for (int seconds = 30; seconds > 0; seconds--)
            {
                if (IsDisposed || Disposing)
                    return;

                lblStatus.Text =
                    $"Too many failed attempts. " +
                    $"Try again in {seconds} seconds.";

                await Task.Delay(1000);
            }

            if (!IsDisposed && !Disposing)
            {
                lblStatus.Text =
                    "You may now try signing in again.";
            }
        }

        private void SetControlsEnabled(bool enabled)
        {
            txtEmail.Enabled = enabled;

            txtPassword.Enabled = enabled;

            chkShowPassword.Enabled = enabled;

            btnLogin.Enabled = enabled;
        }

        private void btnExit_Click(
            object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;

            Close();
        }
    }
}