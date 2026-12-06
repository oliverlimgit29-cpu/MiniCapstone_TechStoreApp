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

            CenterForgotPasswordPanel();
        }

        private void CenterForgotPasswordPanel()
        {
            int panelWidth = pnlLogin.Width;
            int panelHeight = pnlLogin.Height;
            FormLayoutHelper.CenterPanel(this, pnlLogin, panelWidth, panelHeight);
        }

        private void ForgotPasswordForm_Resize(object sender, EventArgs e)
        {
            CenterForgotPasswordPanel();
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

        // ADDED: Verifies the code and navigates to ChangePasswordForm via FormNavigator.
        private async void btnVerify_Click_1(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string code = txtVerify.Text.Trim();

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

            if (string.IsNullOrWhiteSpace(code))
            {
                MessageBox.Show(
                    "Please enter the verification code.",
                    "Forgot Password",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtVerify.Focus();
                return;
            }

            btnVerify.Enabled = false;
            lblSendCode.Enabled = false;

            try
            {
                await authService.VerifyForgotPasswordCodeAsync(email, code);

                MessageBox.Show(
                    "Verification code verified.",
                    "Forgot Password",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                navigator.ShowChangePassword(services, email);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Verification Error");
            }
            finally
            {
                btnVerify.Enabled = true;
                lblSendCode.Enabled = true;
                txtVerify.Text = string.Empty;
                txtEmail.Text = string.Empty;
            }
        }

        private void linkLblBackToLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            navigator.ShowLogin();
        }
    }
}