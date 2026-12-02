using MiniCapstone_TechStoreApp.Helper;
using MiniCapstone_TechStoreApp.Services;
using System;
using System.Windows.Forms;

namespace MiniCapstone_TechStoreApp.FormsUI
{
    public partial class ForgotPassword : Form
    {
        private readonly AuthenticatorService authService;
        private ServiceHelper services;
        private FormNavigator navigator;

        public ForgotPassword(ServiceHelper services, FormNavigator navigator)
        {
            InitializeComponent();
            this.services = services;
            this.authService = services.AuthService;
            this.navigator = navigator;
        }

        private async void lblSendCode_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show(
                    "Please enter your email address first.",
                    "Forgot Password",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtEmail.Focus();
                return;
            }

            try
            {
                lblSendCode.Enabled = false;

                await authService.SendForgotPasswordCodeAsync(email);

                MessageBox.Show(
                    "Verification code has been successfully sent to your email.",
                    "Verification Code Sent",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                txtVerify.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Forgot Password Error");
            }
            finally
            {
                lblSendCode.Enabled = true;
            }
        }
    }
}