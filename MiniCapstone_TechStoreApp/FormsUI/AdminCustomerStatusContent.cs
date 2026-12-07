using System;
using System.Drawing;
using System.Windows.Forms;
using MiniCapstone_TechStoreApp.Helper;

namespace MiniCapstone_TechStoreApp.FormsUI
{
    public class AdminCustomerManageStatus : Form
    {
        private const int ActionButtonY = 248;
        private const int ActionButtonHeight = 35;

        private readonly string customerId;
        private readonly ServiceHelper services;
        private readonly DateTime? currentExpiryDate;

        private Label lblTitle;
        private Label lblDescription;
        private Label lblExpiry;
        private RadioButton rbTemporary;
        private RadioButton rbPermanent;
        private DateTimePicker dtpExpiry;
        private Button btnSave;
        private Button btnUpdateStatus;
        private Button btnCancel;
        private Button btnReactivate;

        private bool customerIsActive;

        public AdminCustomerManageStatus(
            string customerId,
            ServiceHelper services)
        {
            this.customerId = customerId;
            this.services = services;

            InitializeStatusForm();
            LoadCustomerStatus();
        }

        public AdminCustomerManageStatus(
            string customerId,
            ServiceHelper services,
            bool isActive,
            DateTime? currentExpiryDate = null)
            : this(customerId, services)
        {
            customerIsActive = isActive;
            this.currentExpiryDate = currentExpiryDate;
            ApplyCurrentStatus();
        }

        private void InitializeStatusForm()
        {
            this.Text = "Manage Customer Status";
            this.ClientSize = new Size(520, 315);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;

            lblTitle = new Label();
            lblTitle.Text = "Manage Account Status";
            lblTitle.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            lblTitle.Location = new Point(25, 20);
            lblTitle.Size = new Size(470, 30);

            lblDescription = new Label();
            lblDescription.Location = new Point(25, 56);
            lblDescription.Size = new Size(470, 40);
            lblDescription.Font = new Font("Segoe UI", 9);

            rbTemporary = new RadioButton();
            rbTemporary.Text = "Temporary deactivation";
            rbTemporary.Location = new Point(30, 110);
            rbTemporary.AutoSize = true;
            rbTemporary.Checked = true;
            rbTemporary.CheckedChanged += DeactivationOption_CheckedChanged;

            rbPermanent = new RadioButton();
            rbPermanent.Text = "Permanent deactivation";
            rbPermanent.Location = new Point(30, 140);
            rbPermanent.AutoSize = true;
            rbPermanent.CheckedChanged += DeactivationOption_CheckedChanged;

            lblExpiry = new Label();
            lblExpiry.Text = "Account expiry date:";
            lblExpiry.Location = new Point(30, 180);
            lblExpiry.Size = new Size(150, 25);

            dtpExpiry = new DateTimePicker();
            dtpExpiry.Location = new Point(190, 176);
            dtpExpiry.Size = new Size(210, 25);
            dtpExpiry.Format = DateTimePickerFormat.Custom;
            dtpExpiry.CustomFormat = "MMMM dd, yyyy";
            dtpExpiry.MinDate = DateTime.Today;
            dtpExpiry.Value = DateTime.Today.AddDays(7);

            // Active account -> Deactivate action
            btnSave = new Button();
            btnSave.Text = "Deactivate Account";
            btnSave.Location = new Point(315, ActionButtonY);
            btnSave.Size = new Size(180, ActionButtonHeight);
            btnSave.BackColor = Color.FromArgb(220, 53, 69);
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Click += btnSave_Click;

            // Already deactivated account -> Update expiry or switch to permanent
            btnUpdateStatus = new Button();
            btnUpdateStatus.Text = "Update Deactivation";
            btnUpdateStatus.Location = new Point(25, ActionButtonY);
            btnUpdateStatus.Size = new Size(165, ActionButtonHeight);
            btnUpdateStatus.BackColor = Color.FromArgb(220, 53, 69);
            btnUpdateStatus.ForeColor = Color.White;
            btnUpdateStatus.FlatStyle = FlatStyle.Flat;
            btnUpdateStatus.Click += btnUpdateStatus_Click;

            // Already deactivated account -> Reactivate
            btnReactivate = new Button();
            btnReactivate.Text = "Reactivate Account";
            btnReactivate.Location = new Point(200, ActionButtonY);
            btnReactivate.Size = new Size(185, ActionButtonHeight);
            btnReactivate.BackColor = Color.FromArgb(40, 167, 69);
            btnReactivate.ForeColor = Color.White;
            btnReactivate.FlatStyle = FlatStyle.Flat;
            btnReactivate.Click += btnReactivate_Click;

            btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Location = new Point(395, ActionButtonY);
            btnCancel.Size = new Size(100, ActionButtonHeight);
            btnCancel.DialogResult = DialogResult.Cancel;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblDescription);
            this.Controls.Add(rbTemporary);
            this.Controls.Add(rbPermanent);
            this.Controls.Add(lblExpiry);
            this.Controls.Add(dtpExpiry);
            this.Controls.Add(btnSave);
            this.Controls.Add(btnUpdateStatus);
            this.Controls.Add(btnReactivate);
            this.Controls.Add(btnCancel);

            this.CancelButton = btnCancel;
        }

        private void LoadCustomerStatus()
        {
            // The current status is passed in by the parent form
            // through the constructor overload below.
        }

        private void ApplyCurrentStatus()
        {
            if (currentExpiryDate.HasValue)
            {
                DateTime candidateDate = currentExpiryDate.Value.ToLocalTime().Date;
                dtpExpiry.Value = candidateDate >= dtpExpiry.MinDate
                    ? candidateDate
                    : DateTime.Today.AddDays(7);
            }

            if (customerIsActive)
            {
                lblDescription.Text =
                    "Choose how this customer account should be deactivated.";

                rbTemporary.Checked = true;
                rbTemporary.Visible = true;
                rbPermanent.Visible = true;
                lblExpiry.Visible = true;
                dtpExpiry.Visible = true;

                btnSave.Visible = true;
                btnUpdateStatus.Visible = false;
                btnReactivate.Visible = false;

                btnSave.Location = new Point(315, ActionButtonY);
                btnCancel.Location = new Point(205, ActionButtonY);

                UpdateExpiryControls();
            }
            else
            {
                lblDescription.Text =
                    "This customer account is currently deactivated. Extend its expiry date, make it permanent, or reactivate it.";

                if (currentExpiryDate.HasValue)
                {
                    rbTemporary.Checked = true;
                }
                else
                {
                    rbPermanent.Checked = true;
                }

                rbTemporary.Visible = true;
                rbPermanent.Visible = true;
                lblExpiry.Visible = true;
                dtpExpiry.Visible = true;

                btnSave.Visible = false;
                btnUpdateStatus.Visible = true;
                btnReactivate.Visible = true;

                btnUpdateStatus.Location = new Point(25, ActionButtonY);
                btnReactivate.Location = new Point(200, ActionButtonY);
                btnCancel.Location = new Point(395, ActionButtonY);

                UpdateExpiryControls();
            }
        }

        private void DeactivationOption_CheckedChanged(
            object sender,
            EventArgs e)
        {
            UpdateExpiryControls();
        }

        private void UpdateExpiryControls()
        {
            bool temporary = rbTemporary.Checked;

            lblExpiry.Enabled = temporary;
            dtpExpiry.Enabled = temporary;
        }

        private bool TryBuildDeactivationExpiry(out DateTime? expiryDate)
        {
            expiryDate = null;

            if (!rbTemporary.Checked)
            {
                return true;
            }

            if (dtpExpiry.Value.Date < DateTime.Today)
            {
                MessageBox.Show(
                    "Please select a valid expiry date.",
                    "Invalid Date",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            // Keep the account deactivated through the selected date.
            expiryDate = dtpExpiry.Value.Date
                .AddDays(1)
                .AddTicks(-1);

            return true;
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!customerIsActive)
                return;

            if (!TryBuildDeactivationExpiry(out DateTime? expiryDate))
                return;

            string message = rbTemporary.Checked
                ? "Temporarily deactivate this customer account?"
                : "Permanently deactivate this customer account?";

            DialogResult confirmation = MessageBox.Show(
                message,
                "Confirm Deactivation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmation != DialogResult.Yes)
                return;

            try
            {
                btnSave.Enabled = false;

                bool success = await services.AdminCustomerService
                    .SetCustomerStatusAsync(
                        customerId,
                        false,
                        expiryDate);

                if (!success)
                {
                    MessageBox.Show("Unable to update customer status.");
                    return;
                }

                MessageBox.Show(
                    "Customer account deactivated successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to update account status: " + ex.Message);
            }
            finally
            {
                btnSave.Enabled = true;
            }
        }

        private async void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            if (customerIsActive)
                return;

            if (!TryBuildDeactivationExpiry(out DateTime? expiryDate))
                return;

            string message = rbTemporary.Checked
                ? $"Update temporary deactivation expiry to {dtpExpiry.Value:MMMM dd, yyyy}?"
                : "Change this customer account to permanent deactivation?";

            DialogResult confirmation = MessageBox.Show(
                message,
                "Confirm Status Update",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmation != DialogResult.Yes)
                return;

            try
            {
                btnUpdateStatus.Enabled = false;
                btnReactivate.Enabled = false;

                bool success = await services.AdminCustomerService
                    .SetCustomerStatusAsync(
                        customerId,
                        false,
                        expiryDate);

                if (!success)
                {
                    MessageBox.Show("Unable to update customer deactivation status.");
                    return;
                }

                string successMessage = rbTemporary.Checked
                    ? "Temporary deactivation date updated successfully."
                    : "Customer account changed to permanent deactivation.";

                MessageBox.Show(
                    successMessage,
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to update deactivation status: " + ex.Message);
            }
            finally
            {
                btnUpdateStatus.Enabled = true;
                btnReactivate.Enabled = true;
            }
        }

        private async void btnReactivate_Click(object sender, EventArgs e)
        {
            DialogResult confirmation = MessageBox.Show(
                "Reactivate this customer account?",
                "Confirm Reactivation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmation != DialogResult.Yes)
                return;

            try
            {
                btnReactivate.Enabled = false;
                btnUpdateStatus.Enabled = false;

                bool success = await services.AdminCustomerService
                    .SetCustomerStatusAsync(
                        customerId,
                        true,
                        null);

                if (!success)
                {
                    MessageBox.Show("Unable to reactivate customer account.");
                    return;
                }

                MessageBox.Show(
                    "Customer account reactivated successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to reactivate account: " + ex.Message);
            }
            finally
            {
                btnReactivate.Enabled = true;
                btnUpdateStatus.Enabled = true;
            }
        }
    }
}