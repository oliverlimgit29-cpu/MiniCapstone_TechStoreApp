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

        public AdminFeedbackContent(ServiceHelper services)
        {
            InitializeComponent();

            this.services = services;
            this.adminFeedbackService = services.AdminFeedbackService;
        }

        private async Task LoadFeedbacksAsync()
        {
            try
            {
                isLoadingFeedbacks = true;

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
            }
        }

        private async void AdminFeedbackContent_Load(object sender, EventArgs e)
        {
            await LoadFeedbacksAsync();
        }

        private void dgvFeedback_RowPostPaint(
            object sender,
            DataGridViewRowPostPaintEventArgs e)
        {
            dgvFeedback.TopLeftHeaderCell.Value = "No.";
            dgvFeedback.TopLeftHeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            string rowNumber = (e.RowIndex + 1).ToString();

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
    }
}
