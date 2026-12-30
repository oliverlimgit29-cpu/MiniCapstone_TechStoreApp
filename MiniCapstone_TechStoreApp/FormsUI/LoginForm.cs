using MiniCapstone_TechStoreApp.DatabaseMongoDB;
using MiniCapstone_TechStoreApp.FormsUI;
using MiniCapstone_TechStoreApp.Helper;
using MiniCapstone_TechStoreApp.Models;
using MiniCapstone_TechStoreApp.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace MiniCapstone_TechStoreApp
{
    public partial class LoginForm : Form
    {
        //Login Test Credentials:
        //admin - 12345678
        //lim - 12345678
        private AuthenticatorService authService;
        private ServiceHelper services;
        private FormNavigator navigator;
        public LoginForm(ServiceHelper services, FormNavigator navigator)
        {
            InitializeComponent();
            this.services = services;
            this.authService = services.AuthService;
            this.navigator = navigator;

            CenterLoginPanel();
        }

        private void CenterLoginPanel()
        {
            int panelWidth = pnlLogin.Width;
            int panelHeight = pnlLogin.Height;
            FormLayoutHelper.CenterPanel(this, pnlLogin, panelWidth, panelHeight);
        }

        private void LoginForm_Resize(object sender, EventArgs e)
        {
            CenterLoginPanel();
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username))
            {
                lblWarningUsername.Text = "Username is required";
                lblWarningUsername.Visible = true;
                txtUsername.Focus();
                return;
            }
            else if (string.IsNullOrWhiteSpace(password))
            {
                lblWarningPassword.Text = "Password is required";
                lblWarningPassword.Visible = true;
                txtPassword.Focus();
                return;
            }

            btnLogin.Enabled = false;

            try
            {
                // Authenticate username and password
                SetLoadingState(true);
                loadingIndicator.Visible = true;
                
                UserDB user = await authService.LoginAsync(username, password);

                // Store the logged-in user
                UserSession.Login(user);

                navigator.ShowDashboard(user.Role);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Login Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtPassword.Text = string.Empty;
                txtPassword.Focus();
            }
            finally
            {
                SetLoadingState(false);
                loadingIndicator.Visible = false;

                btnLogin.Enabled = true;
                //txtPassword.Text = string.Empty;
                //txtUsername.Text = string.Empty;
            }
        }

        private void linkLblRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            navigator.ShowRegistration();
        }

        private void linkLblForgotPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            navigator.ForgotPassword();
        }


        bool isPasswordShown = false;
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

            txtPassword.Focus();
        }

        private void LoginForm_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                TextBoxHelper.DisableCopyPaste(txtPassword);

                txtPassword.Text = string.Empty;
                txtUsername.Text = string.Empty;

                isPasswordShown = false;
                txtPassword.UseSystemPasswordChar = true;
                picBoxShowPassword.Image = Properties.Resources.eyeHideIcon;

                lblWarningUsername.Visible = false;
                lblWarningPassword.Visible = false;
            }
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblWarningPassword.Text = "Password is required";
                lblWarningPassword.Visible = true;
            }

            else if (txtPassword.Text.Length == 20)
            {
                lblWarningPassword.Text = "Maximum limit of 20 characters reached";
                lblWarningPassword.Visible = true;
            }

            else
            {
                lblWarningPassword.Visible = false;
            }
        }

        private void txtPassword_Leave(object sender, EventArgs e)
        {
            if (lblWarningPassword.Text.Trim() == "Maximum limit of 20 characters reached")
            {
                lblWarningPassword.Visible = false;
            }
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                lblWarningUsername.Text = "Username is required";
                lblWarningUsername.Visible = true;
            }
            else if (txtUsername.Text.Length == 20)
            {
                lblWarningUsername.Text = "Maximum limit of 20 characters reached";
                lblWarningUsername.Visible = true;
            }

            else
            {
                lblWarningUsername.Visible = false;
            }
        }

        private void txtUsername_Leave(object sender, EventArgs e)
        {
            if (lblWarningUsername.Text.Trim() == "Maximum limit of 20 characters reached")
            {
                lblWarningUsername.Visible = false;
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
