using MiniCapstone_TechStoreApp.Helper;
using MiniCapstone_TechStoreApp.Services;
using ReaLTaiizor.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace MiniCapstone_TechStoreApp.FormsUI
{
    public partial class RegistrationForm : Form
    {
        private readonly AuthenticatorService authService;
        private ServiceHelper services;
        private FormNavigator navigator;

        private Timer usernameTimer;
        private Timer emailTimer;

        bool usernameIsValid = false;
        bool passwordIsValid = false;
        bool confirmPasswordIsValid = false;
        bool emailIsValid = false;


        public RegistrationForm(ServiceHelper services, FormNavigator navigator)
        {
            InitializeComponent();
            this.services = services;
            this.authService = services.AuthService;
            this.navigator = navigator;

            CenterRegisterPanel();
            btnRegister.Enabled = false;

            usernameTimer = new Timer();
            usernameTimer.Interval = 500;
            usernameTimer.Tick += ValidateUsername;

            emailTimer = new Timer();
            emailTimer.Interval = 500;
            emailTimer.Tick += ValidateEmail;
        }

        private void CenterRegisterPanel()
        {
            int panelWidth = pnlRegister.Width;
            int panelHeight = pnlRegister.Height;
            FormLayoutHelper.CenterPanel(this, pnlRegister, panelWidth, panelHeight);
        }

        private void RegistrationForm_Resize(object sender, EventArgs e)
        {
            CenterRegisterPanel();
        }

        private async void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please complete all fields.");
                return;
            }

            if (password.Length < 8 || password.Length > 20 ||
                Regex.IsMatch(password, @"\s") ||
                !Regex.IsMatch(password, @"[A-Z]") ||
                !Regex.IsMatch(password, @"[a-z]") ||
                !Regex.IsMatch(password, @"\d") ||
                !Regex.IsMatch(password, @"[^a-zA-Z0-9]"))
            {
                MessageBox.Show("Please enter a valid password.");
                return;
            }

            if (await authService.UsernameExistsAsync(username))
            {
                MessageBox.Show(
                    "Username is already taken. Please choose another.",
                    "Registration",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtUsername.Focus();
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.");
                txtConfirmPassword.Focus();
                return;
            }

            if (!IsValidEmail(email))
            {
                MessageBox.Show("Please enter a valid email address.");
                txtEmail.Focus();
                return;
            }

            if (!usernameIsValid || 
                !passwordIsValid ||
                !confirmPasswordIsValid || 
                !emailIsValid)
            {
                MessageBox.Show("Please wait for all fields to finish validating.");
                return;
            }

            try
            {
                btnRegister.Enabled = false;

                SetLoadingState(true);
                loadingIndicator.Visible = true;

                await authService.SendRegistrationCodeAsync(email);

                MessageBox.Show("Verification code has been succesfully sent to your email.");

                navigator.ShowVerification(username, email, password);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Registration Error");
            }
            finally
            {
                SetLoadingState(false);
                loadingIndicator.Visible = false;
                EnableRegister();
            }
        }

        private void linkLblLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            navigator.ShowLogin();
        }


        bool isPasswordShown = false;
        bool isConfirmPasswordShown = false;
        private void picBoxShowPassword_Click(object sender, EventArgs e)
        {
            isPasswordShown = !isPasswordShown;
            txtPassword.UseSystemPasswordChar = !isPasswordShown;

            if (isPasswordShown)
            {
                picBoxShowPassword.Image = Properties.Resources.eyeShowIcon;
            }
            else
            {
                picBoxShowPassword.Image = Properties.Resources.eyeHideIcon;
            }

        }

        private void picBoxShowConfirmPassword_Click(object sender, EventArgs e)
        {
            isConfirmPasswordShown = !isConfirmPasswordShown;
            txtConfirmPassword.UseSystemPasswordChar = !isConfirmPasswordShown;

            if (isConfirmPasswordShown)
            {
                picBoxShowConfirmPassword.Image = Properties.Resources.eyeShowIcon;
            }
            else
            {
                picBoxShowConfirmPassword.Image = Properties.Resources.eyeHideIcon;
            }
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
            usernameTimer.Stop();
            usernameTimer.Start();
        }

        private async void ValidateUsername(object sender, EventArgs e)
        {
            usernameTimer.Stop();
            string username = txtUsername.Text.Trim();

            usernameIsValid = false;

            if (string.IsNullOrWhiteSpace(username))
            {
                lblWarningUsername.Text = "Username is required";
                lblWarningUsername.Visible = true;
            }

            //Underscore allowed for username
            else if (!Regex.IsMatch(username, @"^[a-zA-Z0-9_]+$"))
            {
                lblWarningUsername.Text = "Username must not contain spaces and special characters";
                lblWarningUsername.Visible = true;
            }

            else if (username.Length < 3)
            {
                lblWarningUsername.Text = "Username must be between 3-20 characters only";
                lblWarningUsername.Visible = true;
            }

            else if (await authService.UsernameExistsAsync(username) == true)
            {
                lblWarningUsername.Text = "Username is already taken";
                lblWarningUsername.Visible = true;
            }

            else if (username.Length == 20)
            {
                lblWarningUsername.Text = "Maximum limit of 20 characters reached";
                lblWarningUsername.Visible = true;

                usernameIsValid = true;
            }

            else
            {
                lblWarningUsername.Visible = false;

                usernameIsValid = true;
            }

            EnableRegister();
        }

        private void txtUsername_Enter(object sender, EventArgs e)
        {
            txtUsername_TextChanged(sender, e);
            //if (txtUsername.Text.Trim().Length == 20)
            //{
            //    lblWarningUsername.Text = "Maximum limit of 20 characters reached";
            //    lblWarningUsername.Visible = true;
            //}
        }
        private void txtUsername_Leave(object sender, EventArgs e)
        {
            txtUsername_TextChanged(sender, e);
            //if (lblWarningUsername.Text.Trim() == "Maximum limit of 20 characters reached")
            //{
            //    lblWarningUsername.Visible = false;
            //}
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            string password = txtPassword.Text;
            passwordIsValid = false;

            if (string.IsNullOrWhiteSpace(password))
            {
                lblWarningPassword.Text = "Password is required";
                lblWarningPassword.Visible = true;
            }

            else if (Regex.IsMatch(password, @"\s"))
            {
                lblWarningPassword.Text = "Password must not contain spaces";
                lblWarningPassword.Visible = true;
            }

            else if (password.Length < 8 || password.Length > 20)
            {
                lblWarningPassword.Text = "Password must be between 8-20 characters only";
                lblWarningPassword.Visible = true;
            }

            else if (!Regex.IsMatch(password, @"[A-Z]") ||
                     !Regex.IsMatch(password, @"[a-z]") ||
                     !Regex.IsMatch(password, @"\d") ||
                     !Regex.IsMatch(password, @"[^a-zA-Z0-9]"))
            {
                lblWarningPassword.Text = "Password must contain at least 1 uppercase, lowercase, number, and special character";
                lblWarningPassword.Visible = true;
            }

            else if (password.Length == 20)
            {
                lblWarningPassword.Text = "Maximum limit of 20 characters reached";
                lblWarningPassword.Visible = true;

                passwordIsValid = true;
            }

            else
            {
                lblWarningPassword.Visible = false;

                passwordIsValid = true;
            }

            txtConfirmPassword_TextChanged(null, EventArgs.Empty);

            EnableRegister();
        }

        private void txtPassword_Enter(object sender, EventArgs e)
        {
            txtPassword_TextChanged(sender, e);
            //if (lblWarningPassword.Text.Length == 20)
            //{
            //    lblWarningPassword.Text = "Maximum limit of 20 characters reached";
            //    lblWarningPassword.Visible = true;
            //}
        }

        private void txtPassword_Leave(object sender, EventArgs e)
        {
            txtPassword_TextChanged(sender, e);
            //if (string.IsNullOrWhiteSpace(lblWarningPassword.Text))
            //{
            //    lblWarningPassword.Text = "Password is required";
            //    lblWarningPassword.Visible = true;
            //}

            //if (lblWarningPassword.Text == "Maximum limit of 20 characters reached")
            //{
            //    lblWarningPassword.Visible = false;
            //}
        }

        private void txtConfirmPassword_TextChanged(object sender, EventArgs e)
        {
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            confirmPasswordIsValid = false;

            if (string.IsNullOrEmpty(confirmPassword))
            {
                lblWarningConfirmPassword.Text = "Please confirm your password";
                lblWarningConfirmPassword.Visible = true;
            }

            else if (password != confirmPassword)
            {
                lblWarningConfirmPassword.Text = "Passwords do not match";
                lblWarningConfirmPassword.Visible = true;
            }

            else
            {
                lblWarningConfirmPassword.Visible = false;

                confirmPasswordIsValid = true;
            }

            EnableRegister();
        }

        private void txtConfirmPassword_Leave(object sender, EventArgs e)
        {
            txtConfirmPassword_TextChanged(sender, e);
        }


        private void txtEmail_TextChanged(object sender, EventArgs e)
        {
            emailTimer.Stop();
            emailTimer.Start();
        }

        private void ValidateEmail(object sender, EventArgs e)
        {
            emailTimer.Stop();

            emailIsValid = false;

            string email = txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(email))
            {
                lblWarningEmail.Text = "Email is required.";
                lblWarningEmail.Visible = true;
            }
            else if (!IsValidEmail(email))
            {
                lblWarningEmail.Text = "Invalid email address.";
                lblWarningEmail.Visible = true;
            }
            else
            {
                lblWarningEmail.Visible = false;

                emailIsValid = true;
            }

            EnableRegister();
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                MailAddress address = new MailAddress(email);

                if (address.Address != email)
                    return false;

                // Require a domain extension
                string domain = email.Substring(email.LastIndexOf('@') + 1);

                if (!domain.Contains("."))
                    return false;

                // Ensure the extension has at least 2 characters
                string extension = domain.Substring(domain.LastIndexOf('.') + 1);

                if (extension.Length < 2)
                    return false;

                return true;
            }
            catch
            {
                return false;
            }
        }

        private void RegistrationForm_VisibleChanged(object sender, EventArgs e)
        {
            usernameTimer.Stop();
            emailTimer.Stop();

            if (this.Visible)
            {
                TextBoxHelper.DisableCopyPaste(txtPassword);
                TextBoxHelper.DisableCopyPaste(txtConfirmPassword);

                txtUsername.Text = string.Empty;
                txtPassword.Text = string.Empty;
                txtConfirmPassword.Text = string.Empty;
                txtEmail.Text = string.Empty;

                isConfirmPasswordShown = false;
                isPasswordShown = false;
                txtPassword.UseSystemPasswordChar = true;
                txtConfirmPassword.UseSystemPasswordChar = true;
                picBoxShowPassword.Image = Properties.Resources.eyeHideIcon;
                picBoxShowConfirmPassword.Image = Properties.Resources.eyeHideIcon;

                usernameIsValid = false;
                passwordIsValid = false;
                confirmPasswordIsValid = false;
                emailIsValid = false;

                lblWarningUsername.Visible = false;
                lblWarningPassword.Visible = false;
                lblWarningConfirmPassword.Visible = false;
                lblWarningEmail.Visible = false;

                EnableRegister();
            }
        }

        private void EnableRegister()
        {

            btnRegister.Enabled =
                usernameIsValid &&
                passwordIsValid &&
                confirmPasswordIsValid &&
                emailIsValid;
        }

        private void SetLoadingState(bool loading)
        {
            SetControlsEnabledRecursive(this, !loading);
        }

        private void SetControlsEnabledRecursive(Control parent, bool enabled)
        {
            foreach (Control control in parent.Controls)
            {
                if (control == loadingIndicator)
                {
                    control.Enabled = true;
                    continue;
                }

                // Keep parent containers of the progress indicator enabled.
                if (control.Contains(loadingIndicator))
                {
                    control.Enabled = true;
                    SetControlsEnabledRecursive(control, enabled);
                }
                else
                {
                    control.Enabled = enabled;
                }
            }
        }

        private void btnRegister_EnabledChanged(object sender, EventArgs e)
        {
            //if (!btnRegister.Enabled)
            //{
            //    btnRegister.InactiveColorA = Color.Red;
            //    btnRegister.InactiveColorB = Color.Red;
            //}
            //else
            //{
            //    btnRegister.InactiveColorA = Color.Blue;
            //    btnRegister.InactiveColorB = Color.Blue;
            //}
        }
    }
}
