using MiniCapstone_TechStoreApp.Helper;
using MiniCapstone_TechStoreApp.Services;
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
    public partial class AdminOrderManageStatus : Form
    {
        private readonly ServiceHelper services;
        private readonly string orderId;
        private readonly string currentStatus;
        private readonly string currentPaymentStatus;

        public AdminOrderManageStatus(
            ServiceHelper services,
            string orderId,
            string orderNumber,
            string currentStatus,
            string currentPaymentStatus)
        {
            InitializeComponent();

            this.services = services;
            this.orderId = orderId;
            this.currentStatus = currentStatus;
            this.currentPaymentStatus = currentPaymentStatus;

            lblOrderNumber.Text = orderNumber;
            lblCurrentStatus.Text = currentStatus;
            lblCurrentPaymentStatus.Text = currentPaymentStatus;

            LoadAvailableStatuses();
            LoadAvailablePaymentStatuses();
            WireComboBoxEvents();
            UpdateSaveButtonState();
        }

        private void WireComboBoxEvents()
        {
            cmbOrderStatus.SelectedIndexChanged += (s, e) => UpdateSaveButtonState();
            cmbPaymentStatus.SelectedIndexChanged += (s, e) => UpdateSaveButtonState();

            cmbOrderStatus.KeyDown += ComboBox_EscapeToReset;
            cmbPaymentStatus.KeyDown += ComboBox_EscapeToReset;
        }

        private void ComboBox_EscapeToReset(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape && sender is ComboBox comboBox && comboBox.Items.Count > 0)
            {
                comboBox.SelectedIndex = 0;
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void LoadAvailableStatuses()
        {
            cmbOrderStatus.Items.Clear();

            switch (currentStatus)
            {
                case "Pending":
                    cmbOrderStatus.Items.Add("Keep Pending");
                    cmbOrderStatus.Items.Add("Processing");
                    cmbOrderStatus.Items.Add("Cancelled");
                    break;

                case "Processing":
                    cmbOrderStatus.Items.Add("Keep Processing");
                    cmbOrderStatus.Items.Add("Shipped");
                    cmbOrderStatus.Items.Add("Cancelled");
                    break;

                case "Shipped":
                    cmbOrderStatus.Items.Add("Keep Shipped");
                    cmbOrderStatus.Items.Add("Delivered");
                    break;

                case "Delivered":
                    cmbOrderStatus.Items.Add("Keep Delivered");
                    cmbOrderStatus.Items.Add("Return Requested");
                    break;

                case "Cancellation Requested":
                    cmbOrderStatus.Items.Add("Keep Cancellation Requested");
                    cmbOrderStatus.Items.Add("Cancelled");
                    cmbOrderStatus.Items.Add("Reject Cancellation Request");
                    break;

                case "Return Requested":
                    cmbOrderStatus.Items.Add("Keep Return Requested");
                    cmbOrderStatus.Items.Add("Returned");
                    cmbOrderStatus.Items.Add("Reject Return Request");
                    break;
            }

            if (cmbOrderStatus.Items.Count > 0)
            {
                cmbOrderStatus.SelectedIndex = 0;
            }
        }

        private void LoadAvailablePaymentStatuses()
        {
            cmbPaymentStatus.Items.Clear();

            switch (currentPaymentStatus)
            {
                case "Pending":
                    cmbPaymentStatus.Items.Add("Keep Pending");
                    cmbPaymentStatus.Items.Add("Paid");
                    break;

                case "Paid":
                    cmbPaymentStatus.Items.Add("Keep Paid");
                    cmbPaymentStatus.Items.Add("Refunded");
                    break;

                case "Refunded":
                    break;
            }

            if (cmbPaymentStatus.Items.Count > 0)
            {
                cmbPaymentStatus.SelectedIndex = 0;
            }
        }

        private string GetSelectedOrderStatus()
        {
            string selected = cmbOrderStatus.SelectedItem?.ToString();

            if (string.IsNullOrWhiteSpace(selected) ||
                selected.StartsWith("Keep ", StringComparison.Ordinal))
            {
                return null;
            }

            return selected;
        }

        private string GetSelectedPaymentStatus()
        {
            string selected = cmbPaymentStatus.SelectedItem?.ToString();

            if (string.IsNullOrWhiteSpace(selected) ||
                selected.StartsWith("Keep ", StringComparison.Ordinal))
            {
                return null;
            }

            return selected;
        }

        private void UpdateSaveButtonState()
        {
            if (IsDisposed || Disposing)
                return;

            bool hasOrderChange = GetSelectedOrderStatus() != null;
            bool hasPaymentChange = GetSelectedPaymentStatus() != null;

            btnUpdateStatus.Enabled = hasOrderChange || hasPaymentChange;
        }

        private bool ConfirmSensitiveUpdate(string orderStatus, string paymentStatus)
        {
            List<string> warnings = new List<string>();

            if (string.Equals(orderStatus, "Cancelled", StringComparison.Ordinal))
            {
                warnings.Add("cancel this order");
            }

            if (string.Equals(orderStatus, "Returned", StringComparison.Ordinal))
            {
                warnings.Add("approve the return and restore item stock");
            }

            bool willRefund =
                string.Equals(paymentStatus, "Refunded", StringComparison.Ordinal) ||
                (string.Equals(orderStatus, "Returned", StringComparison.Ordinal) &&
                 string.Equals(currentPaymentStatus, "Paid", StringComparison.Ordinal));

            if (willRefund)
            {
                warnings.Add("mark the payment as Refunded");
            }

            if (warnings.Count == 0)
                return true;

            string actionSummary = string.Join(" and ", warnings);
            string message =
                $"Are you sure you want to {actionSummary} for Order {lblOrderNumber.Text}?\n\n" +
                $"Current Order Status: {currentStatus}\n" +
                $"Current Payment Status: {currentPaymentStatus}";

            DialogResult result = MessageBox.Show(
                message,
                "Confirm Order Action",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            return result == DialogResult.Yes;
        }

        private async void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            if (services?.AdminOrderService == null || IsDisposed || Disposing)
                return;

            string orderStatus = GetSelectedOrderStatus();
            string paymentStatus = GetSelectedPaymentStatus();

            if (string.IsNullOrWhiteSpace(orderStatus) && string.IsNullOrWhiteSpace(paymentStatus))
            {
                MessageBox.Show(
                    "Select a new order status or payment status to update.",
                    "Nothing to Update",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            if (paymentStatus == "Refunded" &&
                currentPaymentStatus != "Paid" &&
                !(currentStatus == "Return Requested" && orderStatus == "Returned"))
            {
                MessageBox.Show(
                    "Only paid orders can be marked as Refunded.",
                    "Invalid Payment Transition",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!ConfirmSensitiveUpdate(orderStatus, paymentStatus))
                return;

            try
            {
                btnUpdateStatus.Enabled = false;

                bool updated = await services.AdminOrderService.UpdateOrderStatusesAsync(
                    orderId,
                    orderStatus,
                    paymentStatus);

                if (IsDisposed || Disposing)
                    return;

                if (updated)
                {
                    MessageBox.Show(
                        "Order updated successfully.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                    return;
                }

                MessageBox.Show(
                    "Order was not updated.",
                    "Update Incomplete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                if (IsDisposed || Disposing)
                    return;

                MessageBox.Show(
                    ex.Message,
                    "Unable to Update Order",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            finally
            {
                UpdateSaveButtonState();
            }
        }
    }
}