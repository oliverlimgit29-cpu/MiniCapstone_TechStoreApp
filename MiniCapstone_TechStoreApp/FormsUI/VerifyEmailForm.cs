using MiniCapstone_TechStoreApp.Helper;
using MiniCapstone_TechStoreApp.Models;
using MiniCapstone_TechStoreApp.Services;
using System;
using System.Windows.Forms;

namespace MiniCapstone_TechStoreApp.FormsUI
{
    public partial class VerifyEmailForm : Form
    {
        private readonly AuthenticatorService authService;
        private ServiceHelper services;
        private string username;
        private string email;
        private string password;
        private FormNavigator navigator;

        private Control[] codeBoxes;


        public VerifyEmailForm(ServiceHelper services, FormNavigator navigator)
        {
            InitializeComponent();
            this.services = services;
            this.authService = services.AuthService;
            this.navigator = navigator;

            CenterVerifyEmailPanel();
            this.Resize += VerifyEmailForm_Resize;
            this.Shown += VerifyEmailForm_Shown;

            InitializeCodeBoxes();
        }

        public void SetRegistrationData(string username, string email, string password)
        {
            this.username = username;
            this.email = email;
            this.password = password;

        }

        private void CenterVerifyEmailPanel()
        {
            int panelWidth = pnlVerifyEmail.Width;
            int panelHeight = pnlVerifyEmail.Height;
            FormLayoutHelper.CenterPanel(this, pnlVerifyEmail, panelWidth, panelHeight);
        }

        private void VerifyEmailForm_Resize(object sender, EventArgs e)
        {
            CenterVerifyEmailPanel();
        }

        private void InitializeCodeBoxes()
        {
            codeBoxes = new TextBox[]
            {
                txtCode1,
                txtCode2,
                txtCode3,
                txtCode4,
                txtCode5,
                txtCode6
            };

            for (int i = 0; i < codeBoxes.Length; i++)
            {
                codeBoxes[i].Enabled = (i == 0);
            }
        }


        private async void btnVerify_Click(object sender, EventArgs e)
        {
            string code = GetVerificationCode();

            if (code.Length != 6 || !System.Text.RegularExpressions.Regex.IsMatch(code, @"^\d{6}$"))
            {
                lblWarningVerificationCode.Text = "Please enter a valid six-digit verification code.";
                lblWarningVerificationCode.Visible = true;
                return;
            }

            try
            {
                SetLoadingState(true);
                loadingIndicator.Visible = true;

                btnVerify.Enabled = false;

                await authService.RegisterVerifiedBuyerAsync(username, email, password, code);

                UserDB user = await authService.LoginAsync(username, password);

                MessageBox.Show("Your account has been created successfully!");

                this.DialogResult = DialogResult.OK;

                UserSession.Login(user);

                navigator.ShowDashboard(user.Role);
            }
            catch (Exception ex)
            {
                lblWarningVerificationCode.Text = "Invalid verification code";
                lblWarningVerificationCode.Visible = true;
                //MessageBox.Show(ex.Message, "Verification Error");
            }
            finally
            {
                SetLoadingState(false);
                loadingIndicator.Visible = false;

                btnVerify.Enabled = true;
            }
        }

        private string GetVerificationCode()
        {
            return string.Concat(
                txtCode1.Text,
                txtCode2.Text,
                txtCode3.Text,
                txtCode4.Text,
                txtCode5.Text,
                txtCode6.Text
            );
        }

        private void VerifyEmailForm_Shown(object sender, EventArgs e)
        {
            txtCode1.Focus();
        }

        private void linkLblRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            navigator.ShowRegistration();
        }

        private void VerifyEmailForm_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                lblWarningVerificationCode.Visible = false;

                foreach (Control box in codeBoxes)
                {
                    box.Text = string.Empty;
                }

                for (int i = 0; i < codeBoxes.Length; i++)
                {
                    codeBoxes[i].Enabled = (i == 0);
                }

                txtCode1.Focus();
            }
        }

        private void VerificationCode_TextChanged(object sender, EventArgs e)
        {
            lblWarningVerificationCode.Visible = false;

            TextBox current = sender as TextBox;

            if (current == null)
                return;

            int index = Array.IndexOf(codeBoxes, current);

            if (index < 0)
                return;

            // Enable next textbox only if current contains a digit
            if (index < codeBoxes.Length - 1)
            {
                codeBoxes[index + 1].Enabled = current.Text.Length == 1;

                if (current.Text.Length == 1)
                    codeBoxes[index + 1].Focus();
                else
                {
                    // Clear and disable all subsequent boxes
                    for (int i = index + 1; i < codeBoxes.Length; i++)
                    {
                        codeBoxes[i].Text = "";
                        codeBoxes[i].Enabled = false;
                    }
                }
            }
        }

        private void VerificationCode_KeyDown(object sender, KeyEventArgs e)
        {
            Control current = sender as Control;

            if (current == null)
                return;

            int index = Array.IndexOf(codeBoxes, current);

            if (e.KeyCode == Keys.Back)
            {
                if (string.IsNullOrEmpty(current.Text) && index > 0)
                {
                    codeBoxes[index - 1].Text = string.Empty;
                    codeBoxes[index - 1].Focus();
                }

                e.SuppressKeyPress = false;
            }
        }

        private void VerificationCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private async void linkLblResendCode_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                linkLblResendCode.Enabled = false;

                await authService.SendRegistrationCodeAsync(email);

                MessageBox.Show(
                    "A new verification code has been sent to your email.",
                    "Verification Code",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Resend Code",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            finally
            {
                linkLblResendCode.Enabled = true;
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