using MiniCapstone_TechStoreApp.DatabaseMongoDB;
using MiniCapstone_TechStoreApp.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniCapstone_TechStoreApp.FormsUI
{
    public partial class AdminDashboardForm : Form
    {
        private Form activeForm = null;
        private ServiceHelper services;
        private FormNavigator navigator;
        private AdminSidebarNavigationHelper sidebarNavigator = new AdminSidebarNavigationHelper();
        private CancellationTokenSource loadCts;
        private bool isLoading;
        private bool isClosing;
        public AdminDashboardForm(ServiceHelper services, FormNavigator navigator)
        {
            InitializeComponent();
            this.services = services;
            this.navigator = navigator;

            SetFormEnabled(false);
            sidebarNavigator.SetActiveButton(btnDashboard);

            OpenChildForm(new AdminDashboardContent(services));

            SetFormEnabled(true);
        }

        private void SetFormEnabled(bool enabled)
        {
            foreach (Control control in this.Controls)
            {
                control.Enabled = enabled;
            }
        }

        private void OpenChildForm(Form childForm)
        {
            // Close previous child form
            if (activeForm != null)
            {
                activeForm.Close();
                activeForm.Dispose();
            }

            activeForm = childForm;

            // Configure child form
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            childForm.StartPosition = FormStartPosition.Manual;

            // Add to content panel
            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(childForm);

            childForm.Show();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            SetFormEnabled(false);
            sidebarNavigator.SetActiveButton(btnDashboard);

            OpenChildForm(new AdminDashboardContent(services));

            
            SetFormEnabled(true);
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            SetFormEnabled(false);
            sidebarNavigator.SetActiveButton(btnInventory);

            //OpenChildForm(new AdminInventoryContent(services));

            OpenChildForm(new AdminInventoryRevised(services));

            SetFormEnabled(true);
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            SetFormEnabled(false);
            sidebarNavigator.SetActiveButton(btnOrder);

            OpenChildForm(new AdminOrderContent(services));

            SetFormEnabled(true);
        }

        private void btnDiscount_Click(object sender, EventArgs e)
        {
            SetFormEnabled(false);
            sidebarNavigator.SetActiveButton(btnDiscount);

            OpenChildForm(new AdminDiscountContent(services));

            SetFormEnabled(true);
        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
            SetFormEnabled(false);
            sidebarNavigator.SetActiveButton(btnCustomer);

            OpenChildForm(new AdminCustomerContent(services));

            SetFormEnabled(true);
        }

        private void btnFeedback_Click(object sender, EventArgs e)
        {
            SetFormEnabled(false);
            sidebarNavigator.SetActiveButton(btnFeedback);

            OpenChildForm(new AdminFeedbackContent(services));

            SetFormEnabled(true);
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                // Clear logged-in user
                UserSession.Logout();

                navigator.ShowLogin();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            UserSession.Logout();
            Close();
        }


    }
}
