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
using MiniCapstone_TechStoreApp.Services;
using MiniCapstone_TechStoreApp.Helper;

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
        }

        private void LoadAvailableStatuses()
        {
            cmbOrderStatus.Items.Clear();

            switch (currentStatus)
            {
                case "Pending":
                    cmbOrderStatus.Items.Add("Processing");
                    //cmbOrderStatus.Items.Add("Cancellation Requested");
                    break;

                case "Processing":
                    cmbOrderStatus.Items.Add("Shipped");
                    //cmbOrderStatus.Items.Add("Cancellation Requested");
                    break;

                case "Shipped":
                    cmbOrderStatus.Items.Add("Delivered");
                    //cmbOrderStatus.Items.Add("Cancellation Requested");
                    break;

                case "Delivered":
                    cmbOrderStatus.Items.Add("Return Requested");
                    break;

                case "Cancellation Requested":
                    cmbOrderStatus.Items.Add("Cancelled");
                    cmbOrderStatus.Items.Add("Reject Cancellation Request");
                    break;

                case "Return Requested":
                    cmbOrderStatus.Items.Add("Returned");
                    cmbOrderStatus.Items.Add("Reject Return Request");
                    break;
            }

            if (cmbOrderStatus.Items.Count > 0)
                cmbOrderStatus.SelectedIndex = 0;

            btnUpdateStatus.Enabled = cmbOrderStatus.Items.Count > 0;
        }

        private void LoadAvailablePaymentStatuses()
        {
            cmbPaymentStatus.Items.Clear();

            switch (currentPaymentStatus)
            {
                case "Pending":
                    cmbPaymentStatus.Items.Add("Paid");
                    break;

                case "Paid":
                    cmbPaymentStatus.Items.Add("Refunded");
                    break;

                case "Refunded":
                    break;
            }

            cmbPaymentStatus.SelectedItem = currentPaymentStatus;
        }

        private async void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            try
            {
                btnUpdateStatus.Enabled = false;

                string orderStatus = cmbOrderStatus.SelectedItem != null
                    ? cmbOrderStatus.SelectedItem.ToString()
                    : null;

                string paymentStatus = cmbPaymentStatus.SelectedItem != null
                    ? cmbPaymentStatus.SelectedItem.ToString()
                    : null;

                bool updated = await services.AdminOrderService.UpdateOrderStatusesAsync(
                        orderId,
                        orderStatus,
                        paymentStatus);

                if (updated)
                {
                    MessageBox.Show(
                        "Order updated successfully.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Unable to Update Order",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            finally
            {
                btnUpdateStatus.Enabled = true;
            }
        }
    }
}
