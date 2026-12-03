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
    public partial class AdminFeedbackViewDetailsContent : Form
    {
        public AdminFeedbackViewDetailsContent(
           string orderId,
           string productSKU,
           string customerName,
           string emailAddress,
           string feedbackMessage,
           int rating,
           DateTime dateSubmitted)
        {
            InitializeComponent();

            lblOrderID.Text = orderId;
            lblProductSKU.Text = productSKU;
            lblCustomerName.Text = customerName;
            lblEmailAddress.Text = emailAddress;

            lblRating.Text = rating + " / 5";
            lblDateSubmitted.Text =
                dateSubmitted.ToString("MMMM dd, yyyy hh:mm tt");

            txtFeedbackMessage.Text = feedbackMessage;

            DisplayRating(rating);
        }

        private void DisplayRating(int rating)
        {
            lblRating.Text = rating + " / 5";

            if (rating >= 4)
                lblRating.ForeColor = System.Drawing.Color.FromArgb(34, 139, 94);
            else if (rating == 3)
                lblRating.ForeColor = System.Drawing.Color.FromArgb(210, 145, 40);
            else
                lblRating.ForeColor = System.Drawing.Color.FromArgb(210, 75, 75);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
