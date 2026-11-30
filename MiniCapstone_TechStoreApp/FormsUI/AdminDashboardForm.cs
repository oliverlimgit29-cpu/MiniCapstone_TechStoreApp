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

namespace MiniCapstone_TechStoreApp.FormsUI
{
    public partial class AdminDashboardForm : Form
    {
        private MongoDBConnector db;
        private ServiceHelper services;
        private FormNavigator navigator;
        public AdminDashboardForm(ServiceHelper services, FormNavigator navigator)
        {
            InitializeComponent();
            this.services = services;
            this.navigator = navigator;

            OpenChildForm(new AdminInventoryContent(services));
        }

        private Form activeForm = null;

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
            OpenChildForm(new AdminDashboardContent());
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            OpenChildForm(new AdminInventoryContent(services));
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            OpenChildForm(new AdminOrderContent());
        }

        private void btnDiscount_Click(object sender, EventArgs e)
        {
            OpenChildForm(new AdminDiscountContent());
        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
            OpenChildForm(new AdminCustomerContent());
        }

        private void btnFeedback_Click(object sender, EventArgs e)
        {
            OpenChildForm(new AdminFeedbackContent());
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
