
using System;
using System.ComponentModel.Design;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using MiniCapstone_TechStoreApp.Helper;
using MiniCapstone_TechStoreApp.Services;

namespace MiniCapstone_TechStoreApp.FormsUI
{
    public class AdminCustomerManageStatus : Form
    {
        private readonly string customerId;
        private readonly ServiceHelper services;

        private Label lblTitle;
        private Label lblDescription;
        private Label lblExpiry;
        private RadioButton rbTemporary;
        private RadioButton rbPermanent;
        private DateTimePicker dtpExpiry;
        private Button btnSave;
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

        private void InitializeStatusForm()
        {
            this.Text = "Manage Customer Status";
            this.Size = new Size(430, 340);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;

            lblTitle = new Label();
            lblTitle.Text = "Manage Account Status";
            lblTitle.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            lblTitle.Location = new Point(25, 20);
            lblTitle.Size = new Size(360, 30);

            lblDescription = new Label();
            lblDescription.Location = new Point(25, 60);
            lblDescription.Size = new Size(360, 40);
            lblDescription.Font = new Font("Segoe UI", 9);

            rbTemporary = new RadioButton();
            rbTemporary.Text = "Temporary deactivation";
            rbTemporary.Location = new Point(30, 115);
            rbTemporary.AutoSize = true;
            rbTemporary.Checked = true;
            rbTemporary.CheckedChanged += DeactivationOption_CheckedChanged;

            rbPermanent = new RadioButton();
            rbPermanent.Text = "Permanent deactivation";
            rbPermanent.Location = new Point(30, 145);
            rbPermanent.AutoSize = true;
            rbPermanent.CheckedChanged += DeactivationOption_CheckedChanged;

            lblExpiry = new Label();
            lblExpiry.Text = "Account expiry date:";
            lblExpiry.Location = new Point(30, 185);
            lblExpiry.Size = new Size(150, 25);

            dtpExpiry = new DateTimePicker();
            dtpExpiry.Location = new Point(185, 181);
            dtpExpiry.Size = new Size(190, 25);
            dtpExpiry.Format = DateTimePickerFormat.Custom;
            dtpExpiry.CustomFormat = "MMMM dd, yyyy";
            dtpExpiry.MinDate = DateTime.Today;
            dtpExpiry.Value = DateTime.Today.AddDays(7);

            btnSave = new Button();
            btnSave.Text = "Deactivate Account";
            btnSave.Location = new Point(185, 245);
            btnSave.Size = new Size(190, 35);
            btnSave.BackColor = Color.FromArgb(220, 53, 69);
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Click += btnSave_Click;

            btnReactivate = new Button();
            btnReactivate.Text = "Reactivate Account";
            btnReactivate.Location = new Point(185, 245);
            btnReactivate.Size = new Size(190, 35);
            btnReactivate.BackColor = Color.FromArgb(40, 167, 69);
            btnReactivate.ForeColor = Color.White;
            btnReactivate.FlatStyle = FlatStyle.Flat;
            btnReactivate.Click += btnReactivate_Click;

            btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Location = new Point(75, 245);
            btnCancel.Size = new Size(100, 35);
            btnCancel.DialogResult = DialogResult.Cancel;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblDescription);
            this.Controls.Add(rbTemporary);
            this.Controls.Add(rbPermanent);
            this.Controls.Add(lblExpiry);
            this.Controls.Add(dtpExpiry);
            this.Controls.Add(btnSave);
            this.Controls.Add(btnReactivate);
            this.Controls.Add(btnCancel);

            this.CancelButton = btnCancel;
        }

        private void LoadCustomerStatus()
        {
            // The current status is passed in by the parent form
            // through the constructor overload below.
        }

        public AdminCustomerManageStatus(
            string customerId,
            ServiceHelper services,
            bool isActive)
            : this(customerId, services)
        {
            customerIsActive = isActive;
            ApplyCurrentStatus();
        }

        private void ApplyCurrentStatus()
        {
            if (customerIsActive)
            {
                lblDescription.Text =
                    "Choose how this customer account should be deactivated.";

                rbTemporary.Visible = true;
                rbPermanent.Visible = true;
                lblExpiry.Visible = true;
                dtpExpiry.Visible = true;
                btnSave.Visible = true;
                btnReactivate.Visible = false;

                UpdateExpiryControls();
            }
            else
            {
                lblDescription.Text =
                    "This customer account is currently deactivated.";

                rbTemporary.Visible = false;
                rbPermanent.Visible = false;
                lblExpiry.Visible = false;
                dtpExpiry.Visible = false;
                btnSave.Visible = false;
                btnReactivate.Visible = true;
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

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!customerIsActive)
                return;

            DateTime? expiryDate = null;

            if (rbTemporary.Checked)
            {
                if (dtpExpiry.Value.Date < DateTime.Today)
                {
                    MessageBox.Show(
                        "Please select a valid expiry date.",
                        "Invalid Date",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // Keep the account deactivated through the selected date.
                expiryDate = dtpExpiry.Value.Date
                    .AddDays(1)
                    .AddTicks(-1);
            }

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
            }
        }
    }
}
