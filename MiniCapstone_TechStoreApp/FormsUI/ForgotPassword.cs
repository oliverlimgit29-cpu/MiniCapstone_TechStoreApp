using MiniCapstone_TechStoreApp.Helper;
using MiniCapstone_TechStoreApp.Services;
using ReaLTaiizor.Controls;
using System;
using System.Linq;
using System.Text;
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

                btnVerify.Enabled = false;
                SetLoadingState(true);
                loadingIndicator.Visible = true;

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

                btnVerify.Enabled = true;
                SetLoadingState(false);
                loadingIndicator.Visible = false;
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
                SetLoadingState(true);
                loadingIndicator.Visible = true;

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

                SetLoadingState(false);
                loadingIndicator.Visible = false;

                txtVerify.Text = string.Empty;
                txtEmail.Text = string.Empty;
            }
        }

        private void linkLblBackToLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            navigator.ShowLogin();
        }

        private void VerificationCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;

            // Allow digits only.
            if (!char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                return;
            }

            string currentText = txtVerify.Text;

            //string newText = currentText.Remove(
            //    txtVerify.SelectionStart,
            //    txtVerify.SelectionLength
            //).Insert(
            //    txtVerify.SelectionStart,
            //    e.KeyChar.ToString()
            //);

            //int value;

            //if (!int.TryParse(newText, out value) || value > 999999)
            //{
            //    e.Handled = true;
            //}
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

        private bool isFilteringVerify = false;

        private void txtVerify_TextChanged(object sender, EventArgs e)
        {
            if (isFilteringVerify) return;

            DungeonTextBox txt = sender as DungeonTextBox;
            if (txt == null) return;

            StringBuilder numbersOnly = new StringBuilder();

            foreach (char c in txt.Text)
            {
                if (c >= '0' && c <= '9')
                    numbersOnly.Append(c);
            }

            string result = numbersOnly.ToString();

            if (txt.Text != result)
            {
                isFilteringVerify = true;
                txt.Text = result;
                isFilteringVerify = false;
            }
        }
    }
}