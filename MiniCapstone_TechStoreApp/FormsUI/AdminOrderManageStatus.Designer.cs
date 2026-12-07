
namespace MiniCapstone_TechStoreApp.FormsUI
{
    partial class AdminOrderManageStatus
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;

        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Label lblOrderNumberTitle;
        private System.Windows.Forms.Label lblOrderNumber;

        private System.Windows.Forms.Label lblCurrentOrderStatusTitle;
        private System.Windows.Forms.Label lblCurrentStatus;
        private System.Windows.Forms.Label lblNewOrderStatusTitle;
        private System.Windows.Forms.ComboBox cmbOrderStatus;

        private System.Windows.Forms.Panel pnlDivider;

        private System.Windows.Forms.Label lblCurrentPaymentStatusTitle;
        private System.Windows.Forms.Label lblCurrentPaymentStatus;
        private System.Windows.Forms.Label lblNewPaymentStatusTitle;
        private System.Windows.Forms.ComboBox cmbPaymentStatus;

        private System.Windows.Forms.Label lblNotice;
        private System.Windows.Forms.Button btnUpdateStatus;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.lblOrderNumberTitle = new System.Windows.Forms.Label();
            this.lblOrderNumber = new System.Windows.Forms.Label();
            this.lblCurrentOrderStatusTitle = new System.Windows.Forms.Label();
            this.lblCurrentStatus = new System.Windows.Forms.Label();
            this.lblNewOrderStatusTitle = new System.Windows.Forms.Label();
            this.cmbOrderStatus = new System.Windows.Forms.ComboBox();
            this.pnlDivider = new System.Windows.Forms.Panel();
            this.lblCurrentPaymentStatusTitle = new System.Windows.Forms.Label();
            this.lblCurrentPaymentStatus = new System.Windows.Forms.Label();
            this.lblNewPaymentStatusTitle = new System.Windows.Forms.Label();
            this.cmbPaymentStatus = new System.Windows.Forms.ComboBox();
            this.lblNotice = new System.Windows.Forms.Label();
            this.btnUpdateStatus = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(65)))));
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(520, 90);
            this.pnlHeader.TabIndex = 1;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(25, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(164, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Manage Order";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.LightGray;
            this.lblSubtitle.Location = new System.Drawing.Point(28, 52);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(215, 15);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Update order and payment information";
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.lblOrderNumberTitle);
            this.pnlMain.Controls.Add(this.lblOrderNumber);
            this.pnlMain.Controls.Add(this.lblCurrentOrderStatusTitle);
            this.pnlMain.Controls.Add(this.lblCurrentStatus);
            this.pnlMain.Controls.Add(this.lblNewOrderStatusTitle);
            this.pnlMain.Controls.Add(this.cmbOrderStatus);
            this.pnlMain.Controls.Add(this.pnlDivider);
            this.pnlMain.Controls.Add(this.lblCurrentPaymentStatusTitle);
            this.pnlMain.Controls.Add(this.lblCurrentPaymentStatus);
            this.pnlMain.Controls.Add(this.lblNewPaymentStatusTitle);
            this.pnlMain.Controls.Add(this.cmbPaymentStatus);
            this.pnlMain.Controls.Add(this.lblNotice);
            this.pnlMain.Controls.Add(this.btnUpdateStatus);
            this.pnlMain.Controls.Add(this.btnCancel);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 90);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Padding = new System.Windows.Forms.Padding(25);
            this.pnlMain.Size = new System.Drawing.Size(520, 500);
            this.pnlMain.TabIndex = 0;
            // 
            // lblOrderNumberTitle
            // 
            this.lblOrderNumberTitle.AutoSize = true;
            this.lblOrderNumberTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblOrderNumberTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblOrderNumberTitle.Location = new System.Drawing.Point(28, 20);
            this.lblOrderNumberTitle.Name = "lblOrderNumberTitle";
            this.lblOrderNumberTitle.Size = new System.Drawing.Size(101, 15);
            this.lblOrderNumberTitle.TabIndex = 0;
            this.lblOrderNumberTitle.Text = "ORDER NUMBER";
            // 
            // lblOrderNumber
            // 
            this.lblOrderNumber.AutoSize = true;
            this.lblOrderNumber.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblOrderNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(65)))));
            this.lblOrderNumber.Location = new System.Drawing.Point(28, 43);
            this.lblOrderNumber.Name = "lblOrderNumber";
            this.lblOrderNumber.Size = new System.Drawing.Size(104, 21);
            this.lblOrderNumber.TabIndex = 1;
            this.lblOrderNumber.Text = "ORD-000000";
            // 
            // lblCurrentOrderStatusTitle
            // 
            this.lblCurrentOrderStatusTitle.AutoSize = true;
            this.lblCurrentOrderStatusTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCurrentOrderStatusTitle.Location = new System.Drawing.Point(28, 95);
            this.lblCurrentOrderStatusTitle.Name = "lblCurrentOrderStatusTitle";
            this.lblCurrentOrderStatusTitle.Size = new System.Drawing.Size(150, 15);
            this.lblCurrentOrderStatusTitle.TabIndex = 2;
            this.lblCurrentOrderStatusTitle.Text = "CURRENT ORDER STATUS";
            // 
            // lblCurrentStatus
            // 
            this.lblCurrentStatus.AutoSize = true;
            this.lblCurrentStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCurrentStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(145)))), ((int)(((byte)(35)))));
            this.lblCurrentStatus.Location = new System.Drawing.Point(28, 119);
            this.lblCurrentStatus.Name = "lblCurrentStatus";
            this.lblCurrentStatus.Size = new System.Drawing.Size(64, 19);
            this.lblCurrentStatus.TabIndex = 3;
            this.lblCurrentStatus.Text = "Pending";
            // 
            // lblNewOrderStatusTitle
            // 
            this.lblNewOrderStatusTitle.AutoSize = true;
            this.lblNewOrderStatusTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNewOrderStatusTitle.Location = new System.Drawing.Point(28, 155);
            this.lblNewOrderStatusTitle.Name = "lblNewOrderStatusTitle";
            this.lblNewOrderStatusTitle.Size = new System.Drawing.Size(123, 15);
            this.lblNewOrderStatusTitle.TabIndex = 4;
            this.lblNewOrderStatusTitle.Text = "NEW ORDER STATUS";
            // 
            // cmbOrderStatus
            // 
            this.cmbOrderStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOrderStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbOrderStatus.FormattingEnabled = true;
            this.cmbOrderStatus.Location = new System.Drawing.Point(28, 180);
            this.cmbOrderStatus.Name = "cmbOrderStatus";
            this.cmbOrderStatus.Size = new System.Drawing.Size(438, 25);
            this.cmbOrderStatus.TabIndex = 5;
            // 
            // pnlDivider
            // 
            this.pnlDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(228)))), ((int)(((byte)(233)))));
            this.pnlDivider.Location = new System.Drawing.Point(28, 230);
            this.pnlDivider.Name = "pnlDivider";
            this.pnlDivider.Size = new System.Drawing.Size(438, 1);
            this.pnlDivider.TabIndex = 6;
            // 
            // lblCurrentPaymentStatusTitle
            // 
            this.lblCurrentPaymentStatusTitle.AutoSize = true;
            this.lblCurrentPaymentStatusTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCurrentPaymentStatusTitle.Location = new System.Drawing.Point(28, 255);
            this.lblCurrentPaymentStatusTitle.Name = "lblCurrentPaymentStatusTitle";
            this.lblCurrentPaymentStatusTitle.Size = new System.Drawing.Size(163, 15);
            this.lblCurrentPaymentStatusTitle.TabIndex = 7;
            this.lblCurrentPaymentStatusTitle.Text = "CURRENT PAYMENT STATUS";
            // 
            // lblCurrentPaymentStatus
            // 
            this.lblCurrentPaymentStatus.AutoSize = true;
            this.lblCurrentPaymentStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCurrentPaymentStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(140)))), ((int)(((byte)(90)))));
            this.lblCurrentPaymentStatus.Location = new System.Drawing.Point(28, 279);
            this.lblCurrentPaymentStatus.Name = "lblCurrentPaymentStatus";
            this.lblCurrentPaymentStatus.Size = new System.Drawing.Size(64, 19);
            this.lblCurrentPaymentStatus.TabIndex = 8;
            this.lblCurrentPaymentStatus.Text = "Pending";
            // 
            // lblNewPaymentStatusTitle
            // 
            this.lblNewPaymentStatusTitle.AutoSize = true;
            this.lblNewPaymentStatusTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNewPaymentStatusTitle.Location = new System.Drawing.Point(28, 315);
            this.lblNewPaymentStatusTitle.Name = "lblNewPaymentStatusTitle";
            this.lblNewPaymentStatusTitle.Size = new System.Drawing.Size(136, 15);
            this.lblNewPaymentStatusTitle.TabIndex = 9;
            this.lblNewPaymentStatusTitle.Text = "NEW PAYMENT STATUS";
            // 
            // cmbPaymentStatus
            // 
            this.cmbPaymentStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaymentStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbPaymentStatus.FormattingEnabled = true;
            this.cmbPaymentStatus.Items.AddRange(new object[] {
            "Pending",
            "Paid (Simulated)",
            "Failed",
            "Refunded"});
            this.cmbPaymentStatus.Location = new System.Drawing.Point(28, 340);
            this.cmbPaymentStatus.Name = "cmbPaymentStatus";
            this.cmbPaymentStatus.Size = new System.Drawing.Size(438, 25);
            this.cmbPaymentStatus.TabIndex = 10;
            // 
            // lblNotice
            // 
            this.lblNotice.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblNotice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.lblNotice.Location = new System.Drawing.Point(28, 390);
            this.lblNotice.Name = "lblNotice";
            this.lblNotice.Size = new System.Drawing.Size(438, 42);
            this.lblNotice.TabIndex = 11;
            this.lblNotice.Text = "Changes will be saved to the order record. Ensure payment and order information i" +
    "s accurate.";
            // 
            // btnUpdateStatus
            // 
            this.btnUpdateStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(120)))), ((int)(((byte)(210)))));
            this.btnUpdateStatus.FlatAppearance.BorderSize = 0;
            this.btnUpdateStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnUpdateStatus.ForeColor = System.Drawing.Color.White;
            this.btnUpdateStatus.Location = new System.Drawing.Point(246, 448);
            this.btnUpdateStatus.Name = "btnUpdateStatus";
            this.btnUpdateStatus.Size = new System.Drawing.Size(135, 40);
            this.btnUpdateStatus.TabIndex = 12;
            this.btnUpdateStatus.Text = "Update Status";
            this.btnUpdateStatus.UseVisualStyleBackColor = false;
            this.btnUpdateStatus.Click += new System.EventHandler(this.btnUpdateStatus_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.White;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.btnCancel.Location = new System.Drawing.Point(391, 448);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(76, 40);
            this.btnCancel.TabIndex = 13;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            // 
            // AdminOrderManageStatus
            // 
            this.AcceptButton = this.btnUpdateStatus;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(520, 590);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AdminOrderManageStatus";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Manage Order Status";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}
