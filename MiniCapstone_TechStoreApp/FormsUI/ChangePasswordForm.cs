using BCrypt.Net;
// ADDED: Namespace for ServiceHelper and FormNavigator.
using MiniCapstone_TechStoreApp.Helper;
using MiniCapstone_TechStoreApp.Services;
using MiniCapstone_TechStoreApp.DatabaseMongoDB;
using MiniCapstone_TechStoreApp.Models;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniCapstone_TechStoreApp.FormsUI
{
    public partial class ChangePasswordForm : Form
    {
        private ServiceHelper services;
        private FormNavigator navigator;
        private string verifiedEmail;
        private bool isLoggedInChange;

        private bool newPasswordIsValid = false;
        private bool confirmPasswordIsValid = false;

        public ChangePasswordForm()
        {
            InitializeComponent();
            CenterChangePasswordPanel();

            btnChangePassword.Enabled = false;
        }

        // Keeps compatibility with ForgotPassword calls while supporting logged-in UserProfile flow.
        public void SetResetContext(ServiceHelper services, FormNavigator navigator, string email, bool isLoggedInChange = false)
        {
            this.services = services;
            this.navigator = navigator;
            this.verifiedEmail = (email ?? string.Empty).Trim().ToLowerInvariant();
            this.isLoggedInChange = isLoggedInChange;
        }

        private void NavigateAfterFlow()
        {
            bool returnToProfile = isLoggedInChange && UserSession.CurrentUser != null && navigator != null;
            ResetFormState();

            if (returnToProfile)
            {
                navigator.ShowUserProfile();
            }
            else
            {
                navigator?.ShowLogin();
            }
        }

        private void linkLblBackToLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            NavigateAfterFlow();
        }

        private async void btnChangePassword_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(verifiedEmail))
            {
                MessageBox.Show(
                    "Verified email context is missing. Please restart the password change process.",
                    "Reset Session Missing",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                NavigateAfterFlow();
                return;
            }

            string newPassword = txtNewPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (string.IsNullOrWhiteSpace(newPassword))
            {
                MessageBox.Show(
                    "Please enter a new password.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtNewPassword.Focus();
                return;
            }

            if (newPassword.Length < 8)
            {
                MessageBox.Show(
                    "Password must be at least 8 characters long.",
                    "Weak Password",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtNewPassword.Focus();
                return;
            }

            if (!string.Equals(newPassword, confirmPassword))
            {
                MessageBox.Show(
                    "Passwords do not match. Please re-enter and confirm your new password.",
                    "Password Mismatch",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtConfirmPassword.Focus();
                return;
            }

            if (services == null)
            {
                MessageBox.Show(
                    "Authentication service is not available.",
                    "Service Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            btnChangePassword.Enabled = false;
            this.Cursor = Cursors.WaitCursor;

            try
            {
                SetLoadingState(true);
                loadingIndicator.Visible = true;

                bool updated = await UpdatePasswordAsync(verifiedEmail, newPassword);

                if (!updated)
                {
                    MessageBox.Show(
                        "Unable to update password for this account. Please try again.",
                        "Update Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show(
                    "Your password has been changed successfully.",
                    "Password Changed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                NavigateAfterFlow();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error changing password: " + ex.Message,
                    "Change Password Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                SetLoadingState(false);
                loadingIndicator.Visible = false;

                btnChangePassword.Enabled = true;
                this.Cursor = Cursors.Default;
            }
        }

        private async Task<bool> UpdatePasswordAsync(string email, string newPassword)
        {
            string normalizedEmail = (email ?? string.Empty).Trim().ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(normalizedEmail))
            {
                return false;
            }

            string passwordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);

            MongoDBConnector db = new MongoDBConnector();
            var filter = Builders<UserDB>.Filter.Regex(
                u => u.Email,
                new MongoDB.Bson.BsonRegularExpression($"^{System.Text.RegularExpressions.Regex.Escape(normalizedEmail)}$", "i"));

            var update = Builders<UserDB>.Update
                .Set(u => u.PasswordHash, passwordHash);

            var result = await db.Users.UpdateOneAsync(filter, update);
            return result.MatchedCount > 0;
        }

        private void ResetFormState()
        {
            verifiedEmail = null;
            isLoggedInChange = false;

            if (txtNewPassword != null)
            {
                txtNewPassword.Text = string.Empty;
            }

            if (txtConfirmPassword != null)
            {
                txtConfirmPassword.Text = string.Empty;
            }
        }



        //added methods
        private void CenterChangePasswordPanel()
        {
            int panelWidth = pnlLogin.Width;
            int panelHeight = pnlLogin.Height;
            FormLayoutHelper.CenterPanel(this, pnlLogin, panelWidth, panelHeight);
        }

        private void ChangePasswordForm_Resize(object sender, EventArgs e)
        {
            CenterChangePasswordPanel();
        }

        bool isNewPasswordShown = false;
        bool isConfirmPasswordShown = false;
        private void picBoxNewPassword_Click(object sender, EventArgs e)
        {
            isNewPasswordShown = !isNewPasswordShown;
            txtNewPassword.UseSystemPasswordChar = !isNewPasswordShown;

            if (isNewPasswordShown)
            {
                picBoxNewPassword.Image = Properties.Resources.eyeShowIcon;
            }
            else
            {
                picBoxNewPassword.Image = Properties.Resources.eyeHideIcon;
            }

            txtNewPassword.Focus();
        }

        private void picBoxConfirmPassword_Click(object sender, EventArgs e)
        {
            isConfirmPasswordShown = !isConfirmPasswordShown;
            txtConfirmPassword.UseSystemPasswordChar = !isConfirmPasswordShown;

            if (isConfirmPasswordShown)
            {
                picBoxConfirmPassword.Image = Properties.Resources.eyeShowIcon;
            }
            else
            {
                picBoxConfirmPassword.Image = Properties.Resources.eyeHideIcon;
            }

            txtConfirmPassword.Focus();
        }

        private void txtNewPassword_TextChanged(object sender, EventArgs e)
        {
            string password = txtNewPassword.Text;
            newPasswordIsValid = false;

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

                newPasswordIsValid = true;
            }

            else
            {
                lblWarningPassword.Visible = false;

                newPasswordIsValid = true;
            }

            txtConfirmPassword_TextChanged(null, EventArgs.Empty);

            EnableChangePassword();
        }

        private void txtPassword_Enter(object sender, EventArgs e)
        {
            txtNewPassword_TextChanged(sender, e);
        }

        private void txtPassword_Leave(object sender, EventArgs e)
        {
            txtNewPassword_TextChanged(sender, e);
        }

        private void txtConfirmPassword_TextChanged(object sender, EventArgs e)
        {
            string newPassword = txtNewPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            confirmPasswordIsValid = false;

            if (string.IsNullOrEmpty(confirmPassword))
            {
                lblWarningConfirmPassword.Text = "Please confirm your password";
                lblWarningConfirmPassword.Visible = true;
            }

            else if (newPassword != confirmPassword)
            {
                lblWarningConfirmPassword.Text = "Passwords do not match";
                lblWarningConfirmPassword.Visible = true;
            }

            else
            {
                lblWarningConfirmPassword.Visible = false;

                confirmPasswordIsValid = true;
            }

            EnableChangePassword();
        }

        private void txtConfirmPassword_Leave(object sender, EventArgs e)
        {
            txtConfirmPassword_TextChanged(sender, e);
        }

        private void EnableChangePassword()
        {
            btnChangePassword.Enabled = newPasswordIsValid && confirmPasswordIsValid;
        }

        private void ChangePasswordForm_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                TextBoxHelper.DisableCopyPaste(txtNewPassword);
                TextBoxHelper.DisableCopyPaste(txtConfirmPassword);

                btnChangePassword.Enabled = false;

                txtNewPassword.Text = string.Empty;
                txtConfirmPassword.Text = string.Empty;

                txtNewPassword.UseSystemPasswordChar = true;
                txtConfirmPassword.UseSystemPasswordChar = true;

                picBoxNewPassword.Image = Properties.Resources.eyeHideIcon;
                picBoxConfirmPassword.Image = Properties.Resources.eyeHideIcon;

                lblWarningPassword.Visible = false;
                lblWarningConfirmPassword.Visible = false;

                newPasswordIsValid = false;
                confirmPasswordIsValid = false;
            }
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
    }
}