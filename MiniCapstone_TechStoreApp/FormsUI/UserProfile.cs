using MiniCapstone_TechStoreApp.DatabaseMongoDB;
using MiniCapstone_TechStoreApp.Helper;
using MiniCapstone_TechStoreApp.Models;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BCrypt.Net;

namespace MiniCapstone_TechStoreApp.FormsUI
{
    public partial class UserProfile : Form
    {
        private readonly MongoDBConnector _db = new MongoDBConnector();

        public UserProfile()
        {
            InitializeComponent();
            PopulateAccountInformation(null);
            txtAddress.Text = UserSession.CurrentUser?.Address ?? string.Empty;

            // Only keep this line if btnChangePassword.Click is NOT already wired in UserProfile.Designer.cs
            btnChangePassword.Click += btnChangePassword_Click;
        }

        private void btnReturn_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSelectAddress_Click(object sender, EventArgs e)
        {
            using (UserAddress popup = new UserAddress())
            {
                if (popup.ShowDialog(this) == DialogResult.OK)
                {
                    // You can also access popup.SelectedRegion, popup.SelectedProvince,
                    // popup.SelectedCity, and popup.Barangay individually if needed
                    txtAddress.Text = popup.FormattedAddress;
                }
            }
        }

        private async void btnSaveAddress_Click(object sender, EventArgs e)
        {
            try
            {
                string userId = UserSession.CurrentUser?.Id;
                if (string.IsNullOrWhiteSpace(userId))
                {
                    MessageBox.Show(
                        "Please log in again to save your address.",
                        "Session Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                string addressToSave = txtAddress.Text?.Trim() ?? string.Empty;
                if (string.IsNullOrWhiteSpace(addressToSave))
                {
                    MessageBox.Show(
                        "Please select or enter an address before saving.",
                        "Address Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                FilterDefinition<UserDB> filter = Builders<UserDB>.Filter.Eq(u => u.Id, userId);
                UpdateDefinition<UserDB> update = Builders<UserDB>.Update.Set(u => u.Address, addressToSave);

                UpdateResult result = await _db.Users.UpdateOneAsync(filter, update);

                if (result.MatchedCount == 0)
                {
                    MessageBox.Show(
                        "User account could not be found in the database.",
                        "Save Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                UserSession.CurrentUser.Address = addressToSave;

                MessageBox.Show(
                    "Address saved successfully!",
                    "Saved",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error saving address: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnChangePassword_Click(object sender, EventArgs e)
        {
            try
            {
                string userId = UserSession.CurrentUser?.Id;
                if (string.IsNullOrWhiteSpace(userId))
                {
                    MessageBox.Show(
                        "Please log in again to change your password.",
                        "Session Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                string oldPassword = txtOldPassword.Text ?? string.Empty;
                string newPassword = txtNewPassword.Text ?? string.Empty;
                string confirmPassword = txtConfirmPassword.Text ?? string.Empty;

                if (string.IsNullOrWhiteSpace(oldPassword) ||
                    string.IsNullOrWhiteSpace(newPassword) ||
                    string.IsNullOrWhiteSpace(confirmPassword))
                {
                    MessageBox.Show(
                        "Please fill in Old Password, New Password, and Confirm Password.",
                        "Fields Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                if (newPassword.Length < 6)
                {
                    MessageBox.Show(
                        "New password must be at least 6 characters long.",
                        "Weak Password",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtNewPassword.Focus();
                    return;
                }

                if (newPassword != confirmPassword)
                {
                    MessageBox.Show(
                        "New Password and Confirm Password do not match.",
                        "Password Mismatch",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtConfirmPassword.Focus();
                    return;
                }

                if (oldPassword == newPassword)
                {
                    MessageBox.Show(
                        "New password must be different from your old password.",
                        "Same Password",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    txtNewPassword.Focus();
                    return;
                }

                UserDB userDoc = await _db.Users
                    .Find(u => u.Id == userId)
                    .FirstOrDefaultAsync();

                if (userDoc == null || string.IsNullOrWhiteSpace(userDoc.PasswordHash))
                {
                    MessageBox.Show(
                        "User account or password record could not be found.",
                        "Account Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                bool isOldPasswordValid = false;
                try
                {
                    isOldPasswordValid = BCrypt.Net.BCrypt.Verify(oldPassword, userDoc.PasswordHash);
                }
                catch (SaltParseException)
                {
                    isOldPasswordValid = false;
                }

                if (!isOldPasswordValid)
                {
                    MessageBox.Show(
                        "Old password is incorrect.",
                        "Verification Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtOldPassword.Focus();
                    return;
                }

                string newPasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);

                FilterDefinition<UserDB> filter = Builders<UserDB>.Filter.Eq(u => u.Id, userId);
                UpdateDefinition<UserDB> update = Builders<UserDB>.Update.Set(u => u.PasswordHash, newPasswordHash);

                await _db.Users.UpdateOneAsync(filter, update);

                UserSession.CurrentUser.PasswordHash = newPasswordHash;

                txtOldPassword.Clear();
                txtNewPassword.Clear();
                txtConfirmPassword.Clear();

                MessageBox.Show(
                    "Password updated successfully!",
                    "Password Changed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error changing password: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void PopulateAccountInformation(UserDB user)
        {
            UserDB current = user ?? UserSession.CurrentUser;
            if (current == null)
            {
                return;
            }

            lblUserName.Text = string.IsNullOrWhiteSpace(current.Username) ? "N/A" : current.Username;
            lblEmail.Text = string.IsNullOrWhiteSpace(current.Email) ? "N/A" : current.Email;
        }
    }
}