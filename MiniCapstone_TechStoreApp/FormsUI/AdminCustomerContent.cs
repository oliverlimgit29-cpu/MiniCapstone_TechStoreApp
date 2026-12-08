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
using System.Threading; // ---> ADDED
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniCapstone_TechStoreApp.FormsUI
{
    public partial class AdminCustomerContent : Form
    {
        private readonly AdminCustomerService adminCustomerService;
        private ServiceHelper services;
        private string searchPlaceholder = "Search username or email...";
        // ---> ADDED: Track closing/cleanup state and active load cancellation token
        private CancellationTokenSource loadCts;
        private bool isClosing;
        private bool isCleanedUp;

        public AdminCustomerContent(ServiceHelper services)
        {
            InitializeComponent();
            this.services = services;
            this.adminCustomerService = services.AdminCustomerService;

            // ---> ADDED: Hook closing and disposal events for safe teardown
            this.FormClosing += AdminCustomerContent_FormClosing;
            this.Disposed += AdminCustomerContent_Disposed;

            SetupAccountStatusFilter();
        }

        // ---> ADDED: Guard UI access when form is closing or already disposed
        private bool IsSafeUi()
        {
            return !this.IsDisposed && !this.Disposing && !isClosing;
        }

        private void AdminCustomerContent_FormClosing(object sender, FormClosingEventArgs e)
        {
            isClosing = true;
            CancelPendingLoad();
        }

        private void AdminCustomerContent_Disposed(object sender, EventArgs e)
        {
            isClosing = true;
            CleanupCustomerResources();
        }

        private void CancelPendingLoad()
        {
            if (loadCts != null)
            {
                try
                {
                    loadCts.Cancel();
                }
                catch (ObjectDisposedException)
                {
                    // Already disposed
                }
            }
        }

        // ---> ADDED: Clean up CancellationTokenSource without colliding with Designer.cs Dispose(bool)
        private void CleanupCustomerResources()
        {
            if (isCleanedUp)
            {
                return;
            }
            isCleanedUp = true;

            CancelPendingLoad();
            if (loadCts != null)
            {
                loadCts.Dispose();
                loadCts = null;
            }
        }

        private async Task LoadCustomerStatisticsAsync()
        {
            if (!IsSafeUi()) return; // ---> ADDED

            try
            {
                Dictionary<string, int> stats =
                    await adminCustomerService.GetCustomerStatisticsAsync();

                if (!IsSafeUi()) return; // ---> ADDED

                if (lblTotalRegistered != null && !lblTotalRegistered.IsDisposed) // ---> ADDED
                    lblTotalRegistered.Text = stats["TotalRegistered"].ToString();

                if (lblTotalActive != null && !lblTotalActive.IsDisposed) // ---> ADDED
                    lblTotalActive.Text = stats["TotalActive"].ToString();

                if (lblTemporaryDeactivated != null && !lblTemporaryDeactivated.IsDisposed) // ---> ADDED
                    lblTemporaryDeactivated.Text = stats["TotalTemporaryDeactivated"].ToString();

                if (lblPermanentDeactivated != null && !lblPermanentDeactivated.IsDisposed) // ---> ADDED
                    lblPermanentDeactivated.Text = stats["TotalPermanentDeactivated"].ToString();
            }
            catch (OperationCanceledException) // ---> ADDED
            {
                // Expected when form closes or switches away
            }
            catch (ObjectDisposedException) // ---> ADDED
            {
                // Form or controls were disposed
            }
            catch (Exception ex)
            {
                // ---> CHANGED: Guard and pass owner 'this' before showing MessageBox
                // MessageBox.Show(
                //     "Failed to load customer statistics: " + ex.Message);
                if (IsSafeUi())
                {
                    MessageBox.Show(
                        this,
                        "Failed to load customer statistics: " + ex.Message);
                }
            }
        }

        private async Task LoadCustomersAsync()
        {
            if (!IsSafeUi()) return; // ---> ADDED

            if (loadCts != null) // ---> ADDED
            {
                try { loadCts.Cancel(); } catch (ObjectDisposedException) { }
                loadCts.Dispose();
                loadCts = null;
            }
            loadCts = new CancellationTokenSource(); // ---> ADDED
            CancellationToken token = loadCts.Token; // ---> ADDED

            // ---> CHANGED: Guard loadingIndicator before accessing
            // loadingIndicator.Visible = true;
            if (loadingIndicator != null && !loadingIndicator.IsDisposed)
                loadingIndicator.Visible = true;
            try
            {
                List<UserDB> customers =
                    await adminCustomerService.GetAllCustomersAsync();

                // ---> CHANGED: Verify cancellation, UI safety, and grid readiness before updating rows
                // dgvCustomers.Rows.Clear();
                if (token.IsCancellationRequested || !IsSafeUi() || !IsHandleCreated ||
                    dgvCustomers == null || dgvCustomers.IsDisposed || dgvCustomers.Columns.Count == 0 || customers == null)
                    return;

                dgvCustomers.SuspendLayout(); // ---> ADDED
                try // ---> ADDED
                {
                    dgvCustomers.Rows.Clear();

                    foreach (UserDB customer in customers)
                    {
                        if (token.IsCancellationRequested || !IsSafeUi() || dgvCustomers.IsDisposed) // ---> ADDED
                            return;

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
                finally // ---> ADDED
                {
                    if (!dgvCustomers.IsDisposed)
                    {
                        dgvCustomers.ResumeLayout();
                    }
                }
            }
            catch (OperationCanceledException) // ---> ADDED
            {
                // Expected when form closes or switches away
            }
            catch (ObjectDisposedException) // ---> ADDED
            {
                // Form or controls were disposed
            }
            catch (Exception ex)
            {
                // ---> CHANGED: Guard and pass owner 'this' before showing MessageBox
                // MessageBox.Show(
                //     "Failed to load customer accounts: " + ex.Message,
                //     "Error",
                //     MessageBoxButtons.OK,
                //     MessageBoxIcon.Error
                // );
                if (IsSafeUi())
                {
                    MessageBox.Show(
                        this,
                        "Failed to load customer accounts: " + ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            finally
            {
                // ---> CHANGED: Guard loadingIndicator in finally
                // loadingIndicator.Visible = false;
                if (!this.IsDisposed && !this.Disposing &&
                    loadingIndicator != null && !loadingIndicator.IsDisposed)
                    loadingIndicator.Visible = false;
            }
        }
        private async void AdminCustomerContent_Load(object sender, EventArgs e)
        {
            if (!IsSafeUi()) return; // ---> ADDED
            await LoadCustomersAsync();
            if (!IsSafeUi()) return; // ---> ADDED
            await LoadCustomerStatisticsAsync();
        }

        private async void dgvCustomers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (!IsSafeUi() || e.RowIndex < 0 || e.ColumnIndex < 0) // ---> CHANGED: added IsSafeUi() and e.ColumnIndex < 0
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
                string status = Convert.ToString(dgvCustomers.Rows[e.RowIndex].Cells["customerStatus"].Value);

                bool isActive = status == "Active";

                using (AdminCustomerManageStatus form = new AdminCustomerManageStatus(customerId, services, isActive))
                {
                    if (form.ShowDialog(this) == DialogResult.OK && IsSafeUi()) // ---> CHANGED: added IsSafeUi()
                    {
                        await LoadCustomersAsync();
                        if (!IsSafeUi()) return; // ---> ADDED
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

            if (cbAccountStatus.Items.Count > 0) // ---> CHANGED: added item count guard
                cbAccountStatus.SelectedIndex = 0;

            cbAccountStatus.SelectedIndexChanged += cbAccountStatus_SelectedIndexChanged;
        }


        private void FilterCustomers()
        {
            if (!IsSafeUi() || dgvCustomers == null || dgvCustomers.IsDisposed) return; // ---> ADDED

            string keyword = txtSearch.Text.Trim().ToLower();

            if (keyword == searchPlaceholder.ToLower())
                keyword = "";

            int selectedAccountStatus = 0;

            if (cbAccountStatus.SelectedIndex > 0)
            {
                selectedAccountStatus = cbAccountStatus.SelectedIndex;
            }

            dgvCustomers.SuspendLayout(); // ---> ADDED
            try // ---> ADDED
            {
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

                    if (row.Visible != (matchesSearch && matchesStatus)) // ---> CHANGED: avoid unnecessary Visible reassignments
                        row.Visible = matchesSearch && matchesStatus;
                }
            }
            finally // ---> ADDED
            {
                if (!dgvCustomers.IsDisposed)
                {
                    dgvCustomers.ResumeLayout();
                }
            }
        }

        private void cbAccountStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!IsSafeUi()) return; // ---> ADDED
            FilterCustomers();
            if (dgvCustomers != null && !dgvCustomers.IsDisposed) // ---> ADDED
                dgvCustomers.Invalidate();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (!IsSafeUi()) return; // ---> ADDED
            FilterCustomers();
            if (dgvCustomers != null && !dgvCustomers.IsDisposed) // ---> ADDED
                dgvCustomers.Invalidate();
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            if (!IsSafeUi()) return; // ---> ADDED
            if (txtSearch.Text == searchPlaceholder)
            {
                txtSearch.Text = "";
                txtSearch.ForeColor = Color.Black;
            }
        }

        private void txtSearch_Leave(object sender, EventArgs e)
        {
            if (!IsSafeUi()) return; // ---> ADDED
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                txtSearch.Text = searchPlaceholder;
                txtSearch.ForeColor = Color.Gray;
            }
        }

        private void dgvCustomers_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (!IsSafeUi() || e.RowIndex < 0 || e.ColumnIndex < 0) // ---> CHANGED: added IsSafeUi() and e.ColumnIndex < 0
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
            if (!IsSafeUi() || dgvCustomers == null || dgvCustomers.IsDisposed) // ---> ADDED
                return;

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