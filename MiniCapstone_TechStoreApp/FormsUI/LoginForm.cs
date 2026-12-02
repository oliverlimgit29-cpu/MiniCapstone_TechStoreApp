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

            btnLogin.Enabled = false;

            try
            {
                // Authenticate username and password
                UserDB user = await authService.LoginAsync(username, password);

                // Store the logged-in user
                UserSession.Login(user);

                navigator.ShowDashboard(user.Role);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Login Error");
            }
            finally
            {
                btnLogin.Enabled = true;
                txtPassword.Text = string.Empty;
                txtUsername.Text = string.Empty;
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
    }
}
