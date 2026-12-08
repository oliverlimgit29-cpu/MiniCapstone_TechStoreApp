using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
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
        public AdminOrderContent(ServiceHelper services)
        {
            InitializeComponent();
            this.services = services;

            SendMessage(
                txtSearchOrderID.Handle,
                EM_SETCUEBANNER,
                (IntPtr)1,
                "🔍︎ Search Order ID"
            );
        }

        private async Task LoadOrdersAsync()
        {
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

                dgvOrders.Rows.Clear();

                foreach (AdminOrderRow order in orders)
                {
                    int rowIndex = dgvOrders.Rows.Add();

                    DataGridViewRow row = dgvOrders.Rows[rowIndex];

                    row.Cells["columnOrderID"].Value = order.OrderNumber;
                    row.Cells["columnOrdercustomer"].Value = order.CustomerName;
                    row.Cells["columnOrderTotal"].Value = order.TotalAmount.ToString("₱#,##0.00");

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

                lblStatus.Text = status + ": " + orders.Count.ToString("D2");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load orders: " + ex.Message,
                    "Order Loading Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                loadingIndicatorOrder.Visible = false;
            }
        }

        private async Task LoadOrderCountsAsync()
        {
            // Total orders (regardless of status)
            int totalOrders = await services.AdminOrderService
                .GetTotalOrderCountAsync();

            lblTotalOrders.Text = "Total Orders: " + totalOrders.ToString();
        }

        private async void AdminOrderContent_Load(object sender, EventArgs e)
        {
            InitializeFilters();

            await LoadOrdersAsync();
            await LoadOrderCountsAsync();
        }

        private void InitializeFilters()
        {
            cbOrderCategory.SelectedIndex = 0;
            cbOrderBrand.SelectedIndex = 0;
            cbOrderStatus.SelectedIndex = 0;
        }

        private async void dtpOrderDate_ValueChanged(object sender, EventArgs e)
        {
            //await LoadOrdersAsync();
        }

        private async void btnOrderGo_Click(object sender, EventArgs e)
        {
            await LoadOrdersAsync();
        }
        private async void dgvOrders_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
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
                    if (form.ShowDialog() == DialogResult.OK)
                        await LoadOrdersAsync();
                }
            }

            if ((dgvOrders.Columns[e.ColumnIndex].Name == "columnOrderViewReceipt"))
            {
                if (string.IsNullOrWhiteSpace(orderId)) return;
                try
                {
                    this.Cursor = Cursors.WaitCursor;

                    AdminOrderReceiptData receipt =
                        await services.AdminOrderService.GetOrderReceiptAsync(orderId);

                    if (receipt == null)
                    {
                        MessageBox.Show(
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
                    MessageBox.Show(
                        "Unable to display the order receipt:\n" + ex.Message,
                        "Receipt Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
                finally
                {
                    this.Cursor = Cursors.Default;
                }
            }
        }




        private void dgvOrders_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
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
