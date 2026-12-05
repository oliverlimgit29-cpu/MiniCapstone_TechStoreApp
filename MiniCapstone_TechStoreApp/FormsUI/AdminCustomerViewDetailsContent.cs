using MiniCapstone_TechStoreApp.Helper;
using MiniCapstone_TechStoreApp.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniCapstone_TechStoreApp.FormsUI
{
    public partial class AdminCustomerViewDetailsContent : Form
    {
        private readonly string customerId;
        private readonly ServiceHelper services;

        public AdminCustomerViewDetailsContent(string customerId, ServiceHelper services)
        {
            InitializeComponent();

            this.customerId = customerId;
            this.services = services;
        }

        private async Task LoadCustomerDetailsAsync()
        {
            try
            {
                UserDB customer =
                    await services.AdminCustomerService
                        .GetCustomerByIdAsync(customerId);

                if (customer == null)
                {
                    MessageBox.Show("Customer not found.");
                    Close();
                    return;
                }

                lblUsername.Text = customer.Username;
                lblEmail.Text = customer.Email;

                if (string.IsNullOrWhiteSpace(customer.Address))
                {
                    lblAddress.Text = "N/A";
                }
                else
                {
                    lblAddress.Text = customer.Address;
                }

                lblDateRegistered.Text =
                    customer.CreatedAt.ToLocalTime().ToString("MMM dd, yyyy");

                if (customer.IsActive && customer.DeactivationExpiresAt == null)
                {
                    lblAccountStatus.Text = "Active";
                    lblAccountStatus.ForeColor = Color.Green;
                }
                else if (!customer.IsActive && customer.DeactivationExpiresAt != null)
                {
                    string deactivatedUntil = customer.DeactivationExpiresAt.Value.ToLocalTime().ToString("MM/dd/yyyy");
                    lblAccountStatus.Text = "Deactivated (until " + deactivatedUntil + ")";
                    lblAccountStatus.ForeColor = Color.Red;
                }
                else
                {
                    lblAccountStatus.Text = "Deactivated (Permanent)";
                    lblAccountStatus.ForeColor = Color.Red;
                }



                List<FeedbackDB> feedbacks =
                    await services.AdminFeedbackService
                        .GetCustomerFeedbackAsync(customerId);

                List<OrderDB> orders =
                    await services.AdminOrderService
                        .GetCustomerOrdersAsync(customerId);

                lblTotalFeedback.Text = feedbacks.Count.ToString();
                lblTotalOrders.Text = orders.Count.ToString();

                await LoadFeedbackHistory(feedbacks);
                LoadOrderHistory(orders);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to load customer details: " + ex.Message);
            }
        }

        private async Task LoadFeedbackHistory(List<FeedbackDB> feedbacks)
        {
            dgvCustomerFeedback.Rows.Clear();

            if (feedbacks == null || feedbacks.Count == 0)
                return;

            // Get unique Product IDs
            List<string> productIds = feedbacks
                .Where(x => !string.IsNullOrEmpty(x.ProductId))
                .Select(x => x.ProductId)
                .Distinct()
                .ToList();

            // Retrieve all related products
            List<ProductDB> products = await services.AdminCustomerService
                .GetProductsByIdsAsync(productIds);

            // Create ProductId lookup dictionary
            Dictionary<string, ProductDB> productLookup = products
                .ToDictionary(x => x.Id, x => x);

            foreach (FeedbackDB feedback in feedbacks)
            {
                ProductDB product = null;

                if (!string.IsNullOrEmpty(feedback.ProductId))
                {
                    productLookup.TryGetValue(feedback.ProductId, out product);
                }

                int rowIndex = dgvCustomerFeedback.Rows.Add();

                DataGridViewRow row = dgvCustomerFeedback.Rows[rowIndex];

                row.Cells["feedbackSKU"].Value =
                    product != null ? product.SKU : "N/A";

                row.Cells["feedbackProductName"].Value =
                    product != null ? product.ProductName : "Product unavailable";

                row.Cells["feedbackRating"].Value =
                    feedback.Rating + "/5";

                row.Cells["feedbackComment"].Value =
                    feedback.Comment;

                row.Cells["feedbackDate"].Value =
                    feedback.CreatedAt.ToLocalTime().ToString("MMM dd, yyyy");

                row.Cells["feedbackVisibility"].Value =
                    feedback.IsVisible ? "Visible" : "Hidden";

                row.Tag = feedback.Id;
            }
        }

        private void LoadOrderHistory(List<OrderDB> orders)
        {
            dgvCustomerOrders.Rows.Clear();

            foreach (OrderDB order in orders)
            {
                int rowIndex = dgvCustomerOrders.Rows.Add();

                DataGridViewRow row = dgvCustomerOrders.Rows[rowIndex];

                row.Cells["orderNumber"].Value = order.OrderNumber;

                row.Cells["orderItems"].Value =
                    order.Items != null
                        ? order.Items.Sum(x => x.Quantity) + " items"
                        : "0 items";

                row.Cells["orderTotal"].Value =
                    order.TotalAmount.ToString("₱#,##0.00");

                row.Cells["orderPaymentStatus"].Value =
                    order.PaymentStatus;

                row.Cells["orderStatus"].Value =
                    order.OrderStatus;

                row.Cells["orderDate"].Value =
                    order.CreatedAt.ToLocalTime().ToString("MMM dd, yyyy");

                row.Tag = order.Id;
            }
        }

        private async void AdminCustomerViewDetailsContent_Load(object sender, EventArgs e)
        {
            await LoadCustomerDetailsAsync();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
