using MiniCapstone_TechStoreApp.FormsUI;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniCapstone_TechStoreApp.Helper
{
    public class FormNavigator
    {
        public RegistrationForm RegistrationForm { get; private set; }
        public VerifyEmailForm VerifyEmailForm { get; private set; }
        public LoginForm LoginForm { get; private set; }
        public AdminDashboardForm AdminDashboard { get; private set; }
        public UserDashboardForm UserDashboard { get; private set; }
        public ForgotPassword ForgotPasswordForm { get; private set; }
        public ChangePasswordForm ChangePasswordForm { get; private set; }
        public UserProfile UserProfileForm { get; private set; }
        public UserCart UserCartForm { get; private set; }

        private Form[] allForms;
        private bool exitRequested = false;

        public FormNavigator(ServiceHelper services)
        {
            RegistrationForm = new RegistrationForm(services, this);
            VerifyEmailForm = new VerifyEmailForm(services, this);
            LoginForm = new LoginForm(services, this);
            AdminDashboard = new AdminDashboardForm(services, this);
            UserDashboard = new UserDashboardForm(services, this);
            ForgotPasswordForm = new ForgotPassword(services, this);
            ChangePasswordForm = new ChangePasswordForm();
            UserProfileForm = new UserProfile(services, this);
            UserCartForm = new UserCart(this);

            allForms = new Form[]
            {
                RegistrationForm,
                VerifyEmailForm,
                LoginForm,
                AdminDashboard,
                UserDashboard,
                ForgotPasswordForm,
                ChangePasswordForm,
                UserProfileForm,
                UserCartForm
            };

            foreach (Form form in allForms)
            {
                form.WindowState = FormWindowState.Maximized;
                form.StartPosition = FormStartPosition.CenterScreen;
                form.FormClosing += Form_FormClosing;
            }
        }

        private void ShowOnly(Form target)
        {
            foreach (Form form in allForms)
            {
                if (form != target)
                    form.Hide();
            }

            target.WindowState = FormWindowState.Maximized;
            target.StartPosition = FormStartPosition.CenterScreen;

            target.Show();
            target.BringToFront();
            target.Activate();
        }

        public void ShowRegistration()
        {
            ShowOnly(RegistrationForm);
        }

        public void ShowVerification(string username, string email, string password)
        {
            VerifyEmailForm.SetRegistrationData(username, email, password);

            ShowOnly(VerifyEmailForm);
        }

        public void ShowLogin()
        {
            ShowOnly(LoginForm);
        }

        public void ShowDashboard(string role)
        {
            if (role == "Admin")
                ShowOnly(AdminDashboard);
            else
                ShowOnly(UserDashboard);
        }

        public void ForgotPassword()
        {
            ShowOnly(ForgotPasswordForm);
        }

        // ADDED: Passes verified email context and shows ChangePasswordForm using ShowOnly.
        public void ShowChangePassword(ServiceHelper services, string verifiedEmail, bool isLoggedInChange = false)
        {
            ChangePasswordForm.SetResetContext(services, this, verifiedEmail, isLoggedInChange);
            ShowOnly(ChangePasswordForm);
        }

        public void ShowUserProfile()
        {
            ShowOnly(UserProfileForm);
        }

        public void ShowUserCart()
        {
            ShowOnly(UserCartForm);
        }

        private void Form_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (exitRequested)
                return;

            // Prevent an individual form from closing.
            e.Cancel = true;

            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit the application?",
                "Exit Application",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                exitRequested = true;
                Application.Exit();
            }
        }
    }
}