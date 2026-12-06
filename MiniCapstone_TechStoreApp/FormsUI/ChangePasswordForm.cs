using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MiniCapstone_TechStoreApp.DatabaseMongoDB;
using MiniCapstone_TechStoreApp.Helper;
using MiniCapstone_TechStoreApp.Models;
using MiniCapstone_TechStoreApp.Services;
using MongoDB.Driver;
using BCrypt.Net;

namespace MiniCapstone_TechStoreApp.FormsUI
{
    public partial class ChangePasswordForm : Form
    {
        private ServiceHelper services;
        private FormNavigator navigator;
        private string verifiedEmail;
        private bool isLoggedInChange;

        public ChangePasswordForm()
        {
            InitializeComponent();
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
    }
}