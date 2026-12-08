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
using MiniCapstone_TechStoreApp.Helper;
using MiniCapstone_TechStoreApp.Services;
using System.Runtime.InteropServices;

namespace MiniCapstone_TechStoreApp.FormsUI
{
    public partial class AdminOrderContent : Form
    {
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr SendMessage(
            IntPtr hWnd,
            int msg,
            IntPtr wParam,
            string lParam
        );
        private const int EM_SETCUEBANNER = 0x1501;



        private ServiceHelper services;
        // ---> ADDED: Track closing state, cleanup state, and active load cancellation token
        private CancellationTokenSource loadCts;
        private bool isClosing;
        private bool isCleanedUp;

        public AdminOrderContent(ServiceHelper services)
        {
            InitializeComponent();
            this.services = services;

            // ---> ADDED: Hook closing and disposal events for safe teardown
            this.FormClosing += AdminOrderContent_FormClosing;
            this.Disposed += AdminOrderContent_Disposed;

            SendMessage(
                txtSearchOrderID.Handle,
                EM_SETCUEBANNER,
                (IntPtr)1,
                "🔍︎ Search Order ID"
            );
        }

        // ---> ADDED: Guard UI access when form is closing or already disposed
        private bool IsSafeUi()
        {
            return !this.IsDisposed && !this.Disposing && !isClosing;
        }

        private void AdminOrderContent_FormClosing(object sender, FormClosingEventArgs e)
        {
            isClosing = true;
            CancelPendingLoad();
        }

        private void AdminOrderContent_Disposed(object sender, EventArgs e)
        {
            isClosing = true;
            CleanupOrderResources();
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
        private void CleanupOrderResources()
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

        private async Task LoadOrdersAsync()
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

            // ---> CHANGED: Guard loadingIndicatorOrder before accessing
            // loadingIndicatorOrder.Visible = true;
            if (loadingIndicatorOrder != null && !loadingIndicatorOrder.IsDisposed)
                loadingIndicatorOrder.Visible = true;
            try
            {
                string brand = cbOrderBrand.SelectedItem != null
                    ? cbOrderBrand.SelectedItem.ToString()
                    : "All Brands";

                string category = cbOrderCategory.SelectedItem != null
                    ? cbOrderCategory.SelectedItem.ToString()
                    : "All Categories";

                string status = cbOrderStatus.SelectedItem != null
                    ? cbOrderStatus.SelectedItem.ToString()
                    : "All Status";

                string search = txtSearchOrderID.Text.Trim();

                DateTime selectedDate = dtpOrderDate.Value.Date;

                List<AdminOrderRow> orders =
                    await services.AdminOrderService.GetOrdersAsync(
                        selectedDate,
                        brand,
                        category,
                        status,
                        search
                    );

                // ---> CHANGED: Check cancellation and UI safety before updating grid/labels
                // dgvOrders.Rows.Clear();
                if (token.IsCancellationRequested || !IsSafeUi() || !IsHandleCreated ||
                    dgvOrders == null || dgvOrders.IsDisposed || dgvOrders.Columns.Count == 0 || orders == null)
                    return;

                dgvOrders.SuspendLayout(); // ---> ADDED
                try // ---> ADDED
                {
                    dgvOrders.Rows.Clear();

                    foreach (AdminOrderRow order in orders)
                    {
                        if (token.IsCancellationRequested || !IsSafeUi() || dgvOrders.IsDisposed) // ---> ADDED
                            return;

                        int rowIndex = dgvOrders.Rows.Add();

                        DataGridViewRow row = dgvOrders.Rows[rowIndex];

                        row.Cells["columnOrderID"].Value = order.OrderNumber;
                        row.Cells["columnOrdercustomer"].Value = order.CustomerName;
                        row.Cells["columnOrderTotal"].Value = order.TotalAmount.ToString("C2");

                        if (order.PaymentStatus.Contains("Paid"))
                        {
                            row.Cells["columnOrderPaymentStatus"].Value = "Paid";
                        }
                        else
                        {
                            row.Cells["columnOrderPaymentStatus"].Value = order.PaymentStatus;
                        }

                        if (order.PaymentMethod.Contains("Credit"))
                        {
                            row.Cells["columnOrderPaymentMethod"].Value = "Credit Card";
                        }
                        else
                        {
                            row.Cells["columnOrderPaymentMethod"].Value = order.PaymentMethod;
                        }

                        row.Cells["columnOrderStatus"].Value = order.OrderStatus;
                        row.Cells["columnOrderDate"].Value = order.CreatedAt.ToString("MMM dd, yyyy");
                        row.Cells["columnOrderViewReceipt"].Value = Properties.Resources.infoIcon;
                        row.Cells["columnOrderUpdateStatus"].Value = "🖉";

                        row.Tag = order.Id;
                    }
                }
                finally // ---> ADDED
                {
                    if (!dgvOrders.IsDisposed)
                    {
                        dgvOrders.ResumeLayout();
                    }
                }

                if (lblStatus != null && !lblStatus.IsDisposed) // ---> ADDED
                    lblStatus.Text = status + ": " + orders.Count.ToString("D2");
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
                //     "Unable to load orders: " + ex.Message,
                //     "Order Loading Error",
                //     MessageBoxButtons.OK,
                //     MessageBoxIcon.Error
                // );
                if (IsSafeUi())
                {
                    MessageBox.Show(
                        this,
                        "Unable to load orders: " + ex.Message,
                        "Order Loading Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            finally
            {
                // ---> CHANGED: Guard loadingIndicatorOrder in finally
                // loadingIndicatorOrder.Visible = false;
                if (!this.IsDisposed && !this.Disposing &&
                    loadingIndicatorOrder != null && !loadingIndicatorOrder.IsDisposed)
                    loadingIndicatorOrder.Visible = false;
            }
        }

        private async Task LoadOrderCountsAsync()
        {
            if (!IsSafeUi()) return; // ---> ADDED

            try // ---> ADDED
            {
                // Total orders (regardless of status)
                int totalOrders = await services.AdminOrderService
                    .GetTotalOrderCountAsync();

                if (!IsSafeUi()) return; // ---> ADDED

                if (lblTotalOrders != null && !lblTotalOrders.IsDisposed) // ---> ADDED
                    lblTotalOrders.Text = "Total Orders: " + totalOrders.ToString();
            }
            catch (OperationCanceledException) // ---> ADDED
            {
                // Expected when form closes
            }
            catch (ObjectDisposedException) // ---> ADDED
            {
                // Form or controls were disposed
            }
            catch (Exception ex) // ---> ADDED
            {
                if (IsSafeUi())
                {
                    MessageBox.Show(
                        this,
                        "Unable to load order counts: " + ex.Message,
                        "Order Count Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        private async void AdminOrderContent_Load(object sender, EventArgs e)
        {
            if (!IsSafeUi()) return; // ---> ADDED
            InitializeFilters();

            await LoadOrdersAsync();
            if (!IsSafeUi()) return; // ---> ADDED
            await LoadOrderCountsAsync();
        }

        private void InitializeFilters()
        {
            if (cbOrderCategory.Items.Count > 0) cbOrderCategory.SelectedIndex = 0; // ---> CHANGED: added item count guard
            if (cbOrderBrand.Items.Count > 0) cbOrderBrand.SelectedIndex = 0; // ---> CHANGED: added item count guard
            if (cbOrderStatus.Items.Count > 0) cbOrderStatus.SelectedIndex = 0; // ---> CHANGED: added item count guard
        }

        private async void dtpOrderDate_ValueChanged(object sender, EventArgs e)
        {
            //await LoadOrdersAsync();
        }

        private async void btnOrderGo_Click(object sender, EventArgs e)
        {
            if (!IsSafeUi()) return; // ---> ADDED
            await LoadOrdersAsync();
        }
        private async void dgvOrders_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (!IsSafeUi() || e.RowIndex < 0 || e.ColumnIndex < 0) // ---> CHANGED: added IsSafeUi() and e.ColumnIndex < 0
                return;

            DataGridViewRow row = dgvOrders.Rows[e.RowIndex];

            string orderId = row.Tag != null
                ? row.Tag.ToString()
                : null;

            if (dgvOrders.Columns[e.ColumnIndex].Name == "columnOrderUpdateStatus")
            {
                if (string.IsNullOrWhiteSpace(orderId))
                    return;

                string orderNumber = Convert.ToString(
                    row.Cells["columnOrderID"].Value);

                string orderStatus = Convert.ToString(
                    row.Cells["columnOrderStatus"].Value);

                string paymentStatus = Convert.ToString(
                    row.Cells["columnOrderPaymentStatus"].Value);

                using (AdminOrderManageStatus form =
                    new AdminOrderManageStatus(
                        services,
                        orderId,
                        orderNumber,
                        orderStatus,
                        paymentStatus))
                {
                    if (form.ShowDialog(this) == DialogResult.OK && IsSafeUi()) // ---> CHANGED: passed owner 'this' and added IsSafeUi()
                        await LoadOrdersAsync();
                }
            }

            if ((dgvOrders.Columns[e.ColumnIndex].Name == "columnOrderViewReceipt"))
            {
                if (string.IsNullOrWhiteSpace(orderId)) return;
                try
                {
                    if (!this.IsDisposed && !this.Disposing) // ---> ADDED
                        this.Cursor = Cursors.WaitCursor;

                    AdminOrderReceiptData receipt =
                        await services.AdminOrderService.GetOrderReceiptAsync(orderId);

                    if (!IsSafeUi()) return; // ---> ADDED

                    if (receipt == null)
                    {
                        MessageBox.Show(
                            this, // ---> ADDED: owner form
                            "The order receipt could not be found.",
                            "Receipt Not Found",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }

                    using (AdminOrderViewReceipt receiptForm =
                        new AdminOrderViewReceipt(
                            receipt.Order,
                            receipt.CustomerUsername,
                            receipt.CustomerEmail))
                    {
                        receiptForm.ShowDialog(this);
                    }
                }
                catch (Exception ex)
                {
                    // ---> CHANGED: Guard before showing MessageBox
                    // MessageBox.Show(
                    //     "Unable to display the order receipt:\n" + ex.Message,
                    //     "Receipt Error",
                    //     MessageBoxButtons.OK,
                    //     MessageBoxIcon.Error);
                    if (IsSafeUi())
                    {
                        MessageBox.Show(
                            this,
                            "Unable to display the order receipt:\n" + ex.Message,
                            "Receipt Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
                finally
                {
                    if (!this.IsDisposed && !this.Disposing) // ---> ADDED
                        this.Cursor = Cursors.Default;
                }
            }
        }




        private void dgvOrders_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            if (!IsSafeUi() || dgvOrders == null || dgvOrders.IsDisposed) // ---> ADDED
                return;

            dgvOrders.TopLeftHeaderCell.Value = "No.";

            dgvOrders.TopLeftHeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            int visibleRowNumber = 0;

            for (int i = 0; i <= e.RowIndex; i++)
            {
                if (dgvOrders.Rows[i].Visible)
                {
                    visibleRowNumber++;
                }
            }

            if (!dgvOrders.Rows[e.RowIndex].Visible)
                return;

            string rowNumber = visibleRowNumber.ToString();

            using (SolidBrush brush = new SolidBrush(
                dgvOrders.RowHeadersDefaultCellStyle.ForeColor))
            {
                e.Graphics.DrawString(
                    rowNumber,
                    dgvOrders.RowHeadersDefaultCellStyle.Font,
                    brush,
                    e.RowBounds.Left + 13,
                    e.RowBounds.Top + 4
                );
            }
        }
    }
}