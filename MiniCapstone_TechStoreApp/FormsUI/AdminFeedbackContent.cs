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
    public partial class AdminFeedbackContent : Form
    {
        private readonly AdminFeedbackService adminFeedbackService;
        private readonly ServiceHelper services;
        private bool isLoadingFeedbacks;
        private string searchPlaceholder = "Search customer, email, SKU, or order ID...";

        public AdminFeedbackContent(ServiceHelper services)
        {
            InitializeComponent();

            this.services = services;
            this.adminFeedbackService = services.AdminFeedbackService;
            SetupRatingFilter();
            SetupVisibilityFilter();
        }

        private async Task LoadFeedbacksAsync()
        {
            isLoadingFeedbacks = true;
            loadingIndicator.Visible = true;
            try
            {
                List<AdminFeedbackRow> feedbackList = await adminFeedbackService.GetFeedbackListAsync();
                dgvFeedback.Rows.Clear();

                foreach (AdminFeedbackRow feedback in feedbackList)
                {
                    int rowIndex = dgvFeedback.Rows.Add();
                    DataGridViewRow row = dgvFeedback.Rows[rowIndex];

                    row.Cells["feedbackOrder"].Value = feedback.OrderNumber;
                    row.Cells["feedbackSKU"].Value = feedback.ProductSKU;
                    row.Cells["feedbackCustomer"].Value = feedback.Customer;
                    row.Cells["feedbackEmail"].Value = feedback.EmailAddress;
                    row.Cells["feedbackMessage"].Value = feedback.Comment;
                    row.Cells["feedbackRating"].Value = feedback.Rating;
                    row.Cells["feedbackDate"].Value = feedback.DateSubmitted.ToLocalTime().ToString("MMM dd, yyyy");
                    row.Cells["feedbackView"].Value = Properties.Resources.infoIcon;
                    row.Cells["feedbackShowHide"].Value = feedback.IsVisible
                        ? Properties.Resources.eyeShowIcon
                        : Properties.Resources.eyeHideIcon;
                    row.Cells["feedbackShow"].Value = feedback.IsVisible;

                    row.Tag = feedback.FeedbackId;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load customer feedbacks: " + ex.Message
                );
            }
            finally
            {
                isLoadingFeedbacks = false;
                loadingIndicator.Visible = false;
            }
        }

        private async void AdminFeedbackContent_Load(object sender, EventArgs e)
        {
            await LoadFeedbacksAsync();
            await LoadFeedbackSummaryAsync();
        }

        private void dgvFeedback_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            dgvFeedback.TopLeftHeaderCell.Value = "No.";

            dgvFeedback.TopLeftHeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            int visibleRowNumber = 0;

            for (int i = 0; i <= e.RowIndex; i++)
            {
                if (dgvFeedback.Rows[i].Visible)
                {
                    visibleRowNumber++;
                }
            }

            if (!dgvFeedback.Rows[e.RowIndex].Visible)
                return;

            string rowNumber = visibleRowNumber.ToString();

            using (SolidBrush brush = new SolidBrush(
                dgvFeedback.RowHeadersDefaultCellStyle.ForeColor))
            {
                e.Graphics.DrawString(
                    rowNumber,
                    dgvFeedback.RowHeadersDefaultCellStyle.Font,
                    brush,
                    e.RowBounds.Left + 13,
                    e.RowBounds.Top + 4
                );
            }
        }



        private async void dgvFeedback_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 ||
                dgvFeedback.Columns[e.ColumnIndex].Name != "feedbackView" &&
                dgvFeedback.Columns[e.ColumnIndex].Name != "feedbackShowHide")
                return;

            DataGridViewRow row = dgvFeedback.Rows[e.RowIndex];

            if (dgvFeedback.Columns[e.ColumnIndex].Name == "feedbackView")
            {
                using (AdminFeedbackViewDetailsContent details =
                    new AdminFeedbackViewDetailsContent(
                        Convert.ToString(row.Cells["feedbackOrder"].Value),
                        Convert.ToString(row.Cells["feedbackSKU"].Value),
                        Convert.ToString(row.Cells["feedbackCustomer"].Value),
                        Convert.ToString(row.Cells["feedbackEmail"].Value),
                        Convert.ToString(row.Cells["feedbackMessage"].Value),
                        Convert.ToInt32(row.Cells["feedbackRating"].Value),
                        Convert.ToDateTime(row.Cells["feedbackDate"].Value)))
                {
                    details.ShowDialog(this);
                    return;
                }
            }



            bool currentValue = Convert.ToBoolean(row.Cells["feedbackShow"].Value ?? false); //if null false

            // Determine the value after the click
            bool newValue = !currentValue;

            // Confirm only when hiding feedback
            if (!newValue)
            {
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to hide this feedback from customers?",
                    "Confirm Hide Feedback",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.No)
                    return;
            }

            string feedbackId = row.Tag.ToString();

            try
            {
                bool success = await adminFeedbackService.UpdateFeedbackVisibilityAsync(
                    feedbackId, newValue
                );

                if (success)
                {
                    row.Cells["feedbackShow"].Value = newValue;
                    row.Cells["feedbackShowHide"].Value = newValue
                        ? Properties.Resources.eyeShowIcon
                        : Properties.Resources.eyeHideIcon;
                    await LoadFeedbackSummaryAsync();
                }
                else
                {
                    MessageBox.Show("Feedback record was not found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to update feedback visibility: " + ex.Message
                );
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            FilterFeedback();
            dgvFeedback.Invalidate();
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

        private void SetupRatingFilter()
        {
            cbRating.Items.Clear();

            cbRating.Items.Add("All Ratings");

            for (int i = 5; i >= 1; i--)
            {
                cbRating.Items.Add(i + " Stars");
            }

            cbRating.SelectedIndex = 0;

            cbRating.SelectedIndexChanged += cbRating_SelectedIndexChanged;
        }

        private void SetupVisibilityFilter()
        {
            cbVisibility.Items.Clear();

            cbVisibility.Items.Add("Show All");
            cbVisibility.Items.Add("Visible");
            cbVisibility.Items.Add("Hidden");

            cbVisibility.SelectedIndex = 0;

            cbVisibility.SelectedIndexChanged += cbVisibility_SelectedIndexChanged;
        }

        private void cbRating_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterFeedback();
            dgvFeedback.Invalidate();
        }

        private void cbVisibility_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterFeedback();
            dgvFeedback.Invalidate();
        }

        private void FilterFeedback()
        {
            string keyword = txtSearch.Text.Trim().ToLower();

            if (keyword == searchPlaceholder.ToLower())
                keyword = "";

            int selectedRating = 0;

            if (cbRating.SelectedIndex > 0)
            {
                selectedRating = 6 - cbRating.SelectedIndex;
            }

            int selectedVisibility = 0;

            if (cbVisibility.SelectedIndex > 0)
            {
                selectedVisibility = 3 - cbVisibility.SelectedIndex;
            }

            foreach (DataGridViewRow row in dgvFeedback.Rows)
            {
                if (row.IsNewRow)
                    continue;

                string email = Convert.ToString(
                    row.Cells["feedbackEmail"].Value).ToLower();

                string customer = Convert.ToString(
                    row.Cells["feedbackCustomer"].Value).ToLower();

                string sku = Convert.ToString(
                    row.Cells["feedbackSKU"].Value).ToLower();

                string orderId = Convert.ToString(
                    row.Cells["feedbackOrder"].Value).ToLower();

                int rating = Convert.ToInt32(
                    row.Cells["feedbackRating"].Value ?? 0);

                int isVisible = Convert.ToBoolean(
                    row.Cells["feedbackShow"].Value) ? 2 : 1;//2 is visible, 1 is hidden

                bool matchesSearch =
                    string.IsNullOrEmpty(keyword) ||
                    email.Contains(keyword) ||
                    customer.Contains(keyword) ||
                    sku.Contains(keyword) ||
                    orderId.Contains(keyword);

                bool matchesRating = selectedRating == 0 || rating == selectedRating;
                bool matchesVisibility = selectedVisibility == 0 || isVisible == selectedVisibility;

                row.Visible = matchesSearch && matchesRating && matchesVisibility;
            }
        }
        private async Task LoadFeedbackSummaryAsync()
        {
            var summary = await adminFeedbackService.GetFeedbackSummaryAsync();

            lblVisibleFeedback.Text = summary.Visible.ToString();
            lblHiddenFeedback.Text = summary.Hidden.ToString();
        }
    }
}
