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
    public partial class AdminFeedbackContent : Form
    {
        private readonly AdminFeedbackService adminFeedbackService;
        private readonly ServiceHelper services;
        private bool isLoadingFeedbacks;
        private string searchPlaceholder = "Search customer, email, SKU, or order ID...";
        // ---> ADDED: Track closing/cleanup state and active load cancellation token
        private CancellationTokenSource loadCts;
        private bool isClosing;
        private bool isCleanedUp;

        public AdminFeedbackContent(ServiceHelper services)
        {
            InitializeComponent();

            this.services = services;
            this.adminFeedbackService = services.AdminFeedbackService;

            // ---> ADDED: Hook closing and disposal events for safe teardown
            this.FormClosing += AdminFeedbackContent_FormClosing;
            this.Disposed += AdminFeedbackContent_Disposed;

            SetupRatingFilter();
            SetupVisibilityFilter();
        }

        // ---> ADDED: Guard UI access when form is closing or already disposed
        private bool IsSafeUi()
        {
            return !this.IsDisposed && !this.Disposing && !isClosing;
        }

        private void AdminFeedbackContent_FormClosing(object sender, FormClosingEventArgs e)
        {
            isClosing = true;
            CancelPendingLoad();
        }

        private void AdminFeedbackContent_Disposed(object sender, EventArgs e)
        {
            isClosing = true;
            CleanupFeedbackResources();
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
        private void CleanupFeedbackResources()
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

        private async Task LoadFeedbacksAsync()
        {
            if (isLoadingFeedbacks || !IsSafeUi()) return; // ---> CHANGED: added !IsSafeUi()

            if (loadCts != null) // ---> ADDED
            {
                try { loadCts.Cancel(); } catch (ObjectDisposedException) { }
                loadCts.Dispose();
                loadCts = null;
            }
            loadCts = new CancellationTokenSource(); // ---> ADDED
            CancellationToken token = loadCts.Token; // ---> ADDED

            isLoadingFeedbacks = true;
            // ---> CHANGED: Guard loadingIndicator before accessing
            // loadingIndicator.Visible = true;
            if (loadingIndicator != null && !loadingIndicator.IsDisposed)
                loadingIndicator.Visible = true;
            try
            {
                List<AdminFeedbackRow> feedbackList = await adminFeedbackService.GetFeedbackListAsync();

                // ---> CHANGED: Verify cancellation, UI safety, and grid readiness before updating rows
                // dgvFeedback.Rows.Clear();
                if (token.IsCancellationRequested || !IsSafeUi() || !IsHandleCreated ||
                    dgvFeedback == null || dgvFeedback.IsDisposed || dgvFeedback.Columns.Count == 0 || feedbackList == null)
                    return;

                dgvFeedback.SuspendLayout(); // ---> ADDED
                try // ---> ADDED
                {
                    dgvFeedback.Rows.Clear();

                    foreach (AdminFeedbackRow feedback in feedbackList)
                    {
                        if (token.IsCancellationRequested || !IsSafeUi() || dgvFeedback.IsDisposed) // ---> ADDED
                            return;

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
                finally // ---> ADDED
                {
                    if (!dgvFeedback.IsDisposed)
                    {
                        dgvFeedback.ResumeLayout();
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
                //     "Unable to load customer feedbacks: " + ex.Message
                // );
                if (IsSafeUi())
                {
                    MessageBox.Show(
                        this,
                        "Unable to load customer feedbacks: " + ex.Message
                    );
                }
            }
            finally
            {
                isLoadingFeedbacks = false;
                // ---> CHANGED: Guard loadingIndicator in finally
                // loadingIndicator.Visible = false;
                if (!this.IsDisposed && !this.Disposing &&
                    loadingIndicator != null && !loadingIndicator.IsDisposed)
                    loadingIndicator.Visible = false;
            }
        }

        private async void AdminFeedbackContent_Load(object sender, EventArgs e)
        {
            if (!IsSafeUi()) return; // ---> ADDED
            await LoadFeedbacksAsync();
            if (!IsSafeUi()) return; // ---> ADDED
            await LoadFeedbackSummaryAsync();
        }

        private void dgvFeedback_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            if (!IsSafeUi() || dgvFeedback == null || dgvFeedback.IsDisposed) // ---> ADDED
                return;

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
            if (!IsSafeUi() || e.RowIndex < 0 || e.ColumnIndex < 0 || // ---> CHANGED: added IsSafeUi() and e.ColumnIndex < 0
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
                    this, // ---> ADDED: owner form
                    "Are you sure you want to hide this feedback from customers?",
                    "Confirm Hide Feedback",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.No || !IsSafeUi()) // ---> CHANGED: added !IsSafeUi()
                    return;
            }

            string feedbackId = row.Tag != null ? row.Tag.ToString() : string.Empty; // ---> CHANGED: null-safe Tag conversion
            if (string.IsNullOrWhiteSpace(feedbackId)) return; // ---> ADDED

            try
            {
                bool success = await adminFeedbackService.UpdateFeedbackVisibilityAsync(
                    feedbackId, newValue
                );

                if (!IsSafeUi()) return; // ---> ADDED

                if (success)
                {
                    if (!dgvFeedback.IsDisposed && e.RowIndex < dgvFeedback.Rows.Count) // ---> ADDED
                    {
                        DataGridViewRow targetRow = dgvFeedback.Rows[e.RowIndex];
                        targetRow.Cells["feedbackShow"].Value = newValue;
                        targetRow.Cells["feedbackShowHide"].Value = newValue
                            ? Properties.Resources.eyeShowIcon
                            : Properties.Resources.eyeHideIcon;
                    }
                    await LoadFeedbackSummaryAsync();
                }
                else
                {
                    MessageBox.Show(this, "Feedback record was not found."); // ---> CHANGED: added owner 'this'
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
                //     "Failed to update feedback visibility: " + ex.Message
                // );
                if (IsSafeUi())
                {
                    MessageBox.Show(
                        this,
                        "Failed to update feedback visibility: " + ex.Message
                    );
                }
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (!IsSafeUi()) return; // ---> ADDED
            FilterFeedback();
            if (dgvFeedback != null && !dgvFeedback.IsDisposed) // ---> ADDED
                dgvFeedback.Invalidate();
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

        private void SetupRatingFilter()
        {
            cbRating.Items.Clear();

            cbRating.Items.Add("All Ratings");

            for (int i = 5; i >= 1; i--)
            {
                cbRating.Items.Add(i + " Stars");
            }

            if (cbRating.Items.Count > 0) // ---> CHANGED: added item count guard
                cbRating.SelectedIndex = 0;

            cbRating.SelectedIndexChanged += cbRating_SelectedIndexChanged;
        }

        private void SetupVisibilityFilter()
        {
            cbVisibility.Items.Clear();

            cbVisibility.Items.Add("Show All");
            cbVisibility.Items.Add("Visible");
            cbVisibility.Items.Add("Hidden");

            if (cbVisibility.Items.Count > 0) // ---> CHANGED: added item count guard
                cbVisibility.SelectedIndex = 0;

            cbVisibility.SelectedIndexChanged += cbVisibility_SelectedIndexChanged;
        }

        private void cbRating_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!IsSafeUi()) return; // ---> ADDED
            FilterFeedback();
            if (dgvFeedback != null && !dgvFeedback.IsDisposed) // ---> ADDED
                dgvFeedback.Invalidate();
        }

        private void cbVisibility_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!IsSafeUi()) return; // ---> ADDED
            FilterFeedback();
            if (dgvFeedback != null && !dgvFeedback.IsDisposed) // ---> ADDED
                dgvFeedback.Invalidate();
        }

        private void FilterFeedback()
        {
            if (!IsSafeUi() || dgvFeedback == null || dgvFeedback.IsDisposed) return; // ---> ADDED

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

            dgvFeedback.SuspendLayout(); // ---> ADDED
            try // ---> ADDED
            {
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

                    if (row.Visible != (matchesSearch && matchesRating && matchesVisibility)) // ---> CHANGED: avoid unnecessary Visible reassignments
                        row.Visible = matchesSearch && matchesRating && matchesVisibility;
                }
            }
            finally // ---> ADDED
            {
                if (!dgvFeedback.IsDisposed)
                {
                    dgvFeedback.ResumeLayout();
                }
            }
        }
        private async Task LoadFeedbackSummaryAsync()
        {
            if (!IsSafeUi()) return; // ---> ADDED

            try // ---> ADDED
            {
                var summary = await adminFeedbackService.GetFeedbackSummaryAsync();

                if (!IsSafeUi()) return; // ---> ADDED

                if (lblVisibleFeedback != null && !lblVisibleFeedback.IsDisposed) // ---> ADDED
                    lblVisibleFeedback.Text = summary.Visible.ToString();
                if (lblHiddenFeedback != null && !lblHiddenFeedback.IsDisposed) // ---> ADDED
                    lblHiddenFeedback.Text = summary.Hidden.ToString();
            }
            catch (OperationCanceledException) // ---> ADDED
            {
                // Expected when form closes or switches away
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
                        "Unable to load feedback summary: " + ex.Message
                    );
                }
            }
        }
    }
}