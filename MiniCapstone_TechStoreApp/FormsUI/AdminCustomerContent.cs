using MiniCapstone_TechStoreApp.Helper;
using MiniCapstone_TechStoreApp.Models;
using MiniCapstone_TechStoreApp.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniCapstone_TechStoreApp.FormsUI
{
    public partial class AdminCustomerContent : Form
    {
        private readonly AdminCustomerService adminCustomerService;
        private ServiceHelper services;
        private string searchPlaceholder = "Search username or email...";

        public AdminCustomerContent(ServiceHelper services)
        {
            InitializeComponent();
            this.services = services;
            this.adminCustomerService = services.AdminCustomerService;

            SetupAccountStatusFilter();
        }

        private async Task LoadCustomerStatisticsAsync()
        {
            try
            {
                Dictionary<string, int> stats =
                    await adminCustomerService.GetCustomerStatisticsAsync();

                lblTotalRegistered.Text =
                    stats["TotalRegistered"].ToString();

                lblTotalActive.Text =
                    stats["TotalActive"].ToString();

                lblTemporaryDeactivated.Text =
                    stats["TotalTemporaryDeactivated"].ToString();

                lblPermanentDeactivated.Text =
                    stats["TotalPermanentDeactivated"].ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to load customer statistics: " + ex.Message);
            }
        }

        private async Task LoadCustomersAsync()
        {
            loadingIndicator.Visible = true;
            try
            {
                dgvCustomers.Rows.Clear();

                List<UserDB> customers =
                    await adminCustomerService.GetAllCustomersAsync();

                foreach (UserDB customer in customers)
                {
                    int rowIndex = dgvCustomers.Rows.Add();

                    DataGridViewRow row = dgvCustomers.Rows[rowIndex];

                    row.Cells["customerName"].Value = customer.Username;
                    row.Cells["customerEmail"].Value = customer.Email;
                    if (string.IsNullOrWhiteSpace(customer.Address))
                    {
                        row.Cells["customerAddress"].Value = "N/A";
                    } 
                    else
                    {
                        row.Cells["customerAddress"].Value = customer.Address;
                    }

                    // Account status
                    row.Cells["customerStatus"].Value =
                        customer.IsActive ? "Active" : "Deactivated";

                    // Deactivation expiration
                    if (customer.IsActive)
                    {
                        row.Cells["customerDeactivatedUntil"].Value = "N/A";
                    }
                    else if (customer.DeactivationExpiresAt.HasValue)
                    {
                        row.Cells["customerDeactivatedUntil"].Value =
                            customer.DeactivationExpiresAt.Value.ToLocalTime()
                            .ToString("MMM dd, yyyy hh:mm tt");
                    }
                    else
                    {
                        row.Cells["customerDeactivatedUntil"].Value = "Permanent";
                    }

                    row.Cells["customerViewDetails"].Value = Properties.Resources.infoIcon;
                    row.Cells["customerChangeStatus"].Value = Properties.Resources.customerChangeStatus;

                    // Store customer ID for the manage button
                    row.Tag = customer.Id;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to load customer accounts: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                loadingIndicator.Visible = false;
            }
        }
        private async void AdminCustomerContent_Load(object sender, EventArgs e)
        {
            await LoadCustomersAsync();
            await LoadCustomerStatisticsAsync();
        }

        private async void dgvCustomers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            string columnName = dgvCustomers.Columns[e.ColumnIndex].Name;

            if (columnName == "customerViewDetails")
            {
                string customerId = Convert.ToString(dgvCustomers.Rows[e.RowIndex].Tag);

                using (AdminCustomerViewDetailsContent form = new AdminCustomerViewDetailsContent(customerId, services))
                {
                    form.ShowDialog(this);
                }
            }

            if (columnName == "customerChangeStatus")
            {
                string customerId = Convert.ToString(dgvCustomers.Rows[e.RowIndex].Tag);
                string status = Convert.ToString( dgvCustomers.Rows[e.RowIndex].Cells["customerStatus"].Value);

                bool isActive = status == "Active";

                using (AdminCustomerManageStatus form = new AdminCustomerManageStatus(customerId, services, isActive))
                {
                    if (form.ShowDialog(this) == DialogResult.OK)
                    {
                        await LoadCustomersAsync();
                        await LoadCustomerStatisticsAsync();
                    }
                }
            }
        }

        private void SetupAccountStatusFilter()
        {
            cbAccountStatus.Items.Clear();

            cbAccountStatus.Items.Add("Show All");
            cbAccountStatus.Items.Add("Active");
            cbAccountStatus.Items.Add("Temporarily Deactivated");
            cbAccountStatus.Items.Add("Permanently Deactivated");

            cbAccountStatus.SelectedIndex = 0;

            cbAccountStatus.SelectedIndexChanged += cbAccountStatus_SelectedIndexChanged;
        }


        private void FilterCustomers()
        {
            string keyword = txtSearch.Text.Trim().ToLower();

            if (keyword == searchPlaceholder.ToLower())
                keyword = "";

            int selectedAccountStatus = 0;

            if (cbAccountStatus.SelectedIndex > 0)
            {
                selectedAccountStatus = cbAccountStatus.SelectedIndex;
            }

            foreach (DataGridViewRow row in dgvCustomers.Rows)
            {
                if (row.IsNewRow)
                    continue;

                string username = Convert.ToString(
                    row.Cells["customerName"].Value).ToLower();

                string email = Convert.ToString(
                    row.Cells["customerEmail"].Value).ToLower();

                string status = Convert.ToString(
                    row.Cells["customerStatus"].Value);

                string deactivatedUntil = Convert.ToString(
                    row.Cells["customerDeactivatedUntil"].Value);

                int accountStatus = 0;
                if (status == "Active") //active account
                {
                    accountStatus = 1;
                }
                else if (deactivatedUntil != "Permanent") //temporary deactivated account
                {
                    accountStatus = 2;
                }
                else //permanently deactivated account
                {
                    accountStatus = 3;
                }

                bool matchesSearch =
                    string.IsNullOrEmpty(keyword) ||
                    username.Contains(keyword) ||
                    email.Contains(keyword);

                bool matchesStatus = selectedAccountStatus == 0 || accountStatus == selectedAccountStatus;

                row.Visible = matchesSearch && matchesStatus;
            }
        }

        private void cbAccountStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterCustomers();
            dgvCustomers.Invalidate();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            FilterCustomers();
            dgvCustomers.Invalidate();
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            if (txtSearch.Text == searchPlaceholder)
            {
                txtSearch.Text = "";
                txtSearch.ForeColor = Color.Black;
            }
        }

        private void txtSearch_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                txtSearch.Text = searchPlaceholder;
                txtSearch.ForeColor = Color.Gray;
            }
        }

        private void dgvCustomers_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvCustomers.Columns[e.ColumnIndex].Name == "customerStatus")
            {
                string status = Convert.ToString(e.Value);

                if (status == "Active")
                {
                    e.CellStyle.ForeColor = Color.Green;
                    e.CellStyle.SelectionForeColor = Color.Green;
                }
                else if (status == "Deactivated")
                {
                    e.CellStyle.ForeColor = Color.Red;
                    e.CellStyle.SelectionForeColor = Color.Red;
                }

                e.CellStyle.Font = new Font(
                    dgvCustomers.Font,
                    FontStyle.Bold
                );
            }
        }

        private void dgvCustomers_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            dgvCustomers.TopLeftHeaderCell.Value = "No.";

            dgvCustomers.TopLeftHeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            int visibleRowNumber = 0;

            for (int i = 0; i <= e.RowIndex; i++)
            {
                if (dgvCustomers.Rows[i].Visible)
                {
                    visibleRowNumber++;
                }
            }

            if (!dgvCustomers.Rows[e.RowIndex].Visible)
                return;

            string rowNumber = visibleRowNumber.ToString();

            using (SolidBrush brush = new SolidBrush(
                dgvCustomers.RowHeadersDefaultCellStyle.ForeColor))
            {
                e.Graphics.DrawString(
                    rowNumber,
                    dgvCustomers.RowHeadersDefaultCellStyle.Font,
                    brush,
                    e.RowBounds.Left + 13,
                    e.RowBounds.Top + 4
                );
            }
        }
    }
}
