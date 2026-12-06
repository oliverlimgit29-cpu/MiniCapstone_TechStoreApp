using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
// ADDED: Namespace for ServiceHelper and FormNavigator.
using MiniCapstone_TechStoreApp.Helper;
using MiniCapstone_TechStoreApp.Services;
using MongoDB.Driver;
using BCrypt.Net;

namespace MiniCapstone_TechStoreApp.FormsUI
{
    public partial class ChangePasswordForm : Form
    {
        // ADDED: Fields to store services, navigator, and the verified user email.
        private ServiceHelper services;
        private FormNavigator navigator;
        private string verifiedEmail;

        public ChangePasswordForm()
        {
            InitializeComponent();
            CenterChangePasswordPanel();
        }

        // ADDED: Sets context and verified email when navigated from ForgotPassword via FormNavigator.
        public void SetResetContext(ServiceHelper services, FormNavigator navigator, string email)
        {
            this.services = services;
            this.navigator = navigator;
            this.verifiedEmail = (email ?? string.Empty).Trim().ToLowerInvariant();
        }

        private void linkLblBackToLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // ADDED: Clear sensitive reset fields/state when returning to login.
            ResetFormState();
            navigator?.ShowLogin();
        }

        // ADDED: Validates new password inputs, updates the user's password, and redirects to Login.
        private async void btnChangePassword_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(verifiedEmail))
            {
                MessageBox.Show(
                    "Verified email context is missing. Please restart the password reset process.",
                    "Reset Session Missing",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                navigator?.ShowLogin();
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

            // ---> CHANGED: Enforced an 8-character minimum password length.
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

                ResetFormState();

                MessageBox.Show(
                    "Your password has been changed successfully. Please log in with your new password.",
                    "Password Changed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                navigator?.ShowLogin();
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
                btnChangePassword.Enabled = true;
                this.Cursor = Cursors.Default;
            }
        }

        // ---> CHANGED: Supports both void and bool service methods cleanly without CS0029.
        // ---> CHANGED: Hashes newPassword with BCrypt and updates the user's password in MongoDB.
        private async Task<bool> UpdatePasswordAsync(string email, string newPassword)
        {
            string normalizedEmail = (email ?? string.Empty).Trim().ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(normalizedEmail))
            {
                return false;
            }

            string passwordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);

            // Connect via your ServiceHelper / MongoDBConnector to your users collection.
            // Adjust "PasswordHash" if your UserDB model names the field differently (e.g., Password).
            var db = new MiniCapstone_TechStoreApp.DatabaseMongoDB.MongoDBConnector();
            var filter = Builders<MiniCapstone_TechStoreApp.Models.UserDB>.Filter.Regex(
                u => u.Email,
                new MongoDB.Bson.BsonRegularExpression($"^{System.Text.RegularExpressions.Regex.Escape(normalizedEmail)}$", "i"));

            var update = Builders<MiniCapstone_TechStoreApp.Models.UserDB>.Update
                .Set(u => u.PasswordHash, passwordHash);

            var result = await db.Users.UpdateOneAsync(filter, update);
            return result.MatchedCount > 0;
        }

        // ---> CHANGED: Uses .Text = string.Empty because DungeonTextBox does not expose .Clear().
        private void ResetFormState()
        {
            verifiedEmail = null;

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
        }

        private void picBoxConfirmPassword_Click(object sender, EventArgs e)
        {
            isConfirmPasswordShown = !isConfirmPasswordShown;
            txtConfirmPassword.UseSystemPasswordChar = !isConfirmPasswordShown;

            if (isConfirmPasswordShown)
            {
                picBoxNewPassword.Image = Properties.Resources.eyeShowIcon;
            }
            else
            {
                picBoxNewPassword.Image = Properties.Resources.eyeHideIcon;
            }
        }


    }
}