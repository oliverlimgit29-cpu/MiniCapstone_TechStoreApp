
namespace MiniCapstone_TechStoreApp.FormsUI
{
    partial class AdminFeedbackViewDetailsContent
    {
        private System.ComponentModel.IContainer components = null;

        private ReaLTaiizor.Forms.HopeForm hopeForm1;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;

        private System.Windows.Forms.Panel pnlOrder;
        private System.Windows.Forms.Panel pnlCustomer;
        private System.Windows.Forms.Panel pnlFeedback;

        private System.Windows.Forms.Label lblOrderHeader;
        private System.Windows.Forms.Label lblOrderTitle;
        private System.Windows.Forms.Label lblOrderID;

        private System.Windows.Forms.Label lblCustomerHeader;
        private System.Windows.Forms.Label lblCustomerTitle;
        private System.Windows.Forms.Label lblCustomerName;
        private System.Windows.Forms.Label lblEmailTitle;
        private System.Windows.Forms.Label lblEmailAddress;

        private System.Windows.Forms.Label lblFeedbackHeader;
        private System.Windows.Forms.Label lblProductTitle;
        private System.Windows.Forms.Label lblProductSKU;
        private System.Windows.Forms.Label lblRatingTitle;
        private System.Windows.Forms.Label lblRating;
        private System.Windows.Forms.Label lblDateTitle;
        private System.Windows.Forms.Label lblDateSubmitted;

        private System.Windows.Forms.TextBox txtFeedbackMessage;
        private ReaLTaiizor.Controls.HopeButton btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pnlOrder = new System.Windows.Forms.Panel();
            this.lblOrderHeader = new System.Windows.Forms.Label();
            this.lblOrderTitle = new System.Windows.Forms.Label();
            this.lblOrderID = new System.Windows.Forms.Label();
            this.pnlCustomer = new System.Windows.Forms.Panel();
            this.lblCustomerHeader = new System.Windows.Forms.Label();
            this.lblCustomerTitle = new System.Windows.Forms.Label();
            this.lblCustomerName = new System.Windows.Forms.Label();
            this.lblEmailTitle = new System.Windows.Forms.Label();
            this.lblEmailAddress = new System.Windows.Forms.Label();
            this.pnlFeedback = new System.Windows.Forms.Panel();
            this.lblFeedbackHeader = new System.Windows.Forms.Label();
            this.lblProductTitle = new System.Windows.Forms.Label();
            this.lblProductSKU = new System.Windows.Forms.Label();
            this.lblRatingTitle = new System.Windows.Forms.Label();
            this.lblRating = new System.Windows.Forms.Label();
            this.lblDateTitle = new System.Windows.Forms.Label();
            this.lblDateSubmitted = new System.Windows.Forms.Label();
            this.txtFeedbackMessage = new System.Windows.Forms.TextBox();
            this.btnClose = new ReaLTaiizor.Controls.HopeButton();
            this.hopeForm1 = new ReaLTaiizor.Forms.HopeForm();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlOrder.SuspendLayout();
            this.pnlCustomer.SuspendLayout();
            this.pnlFeedback.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.lblTitle.Location = new System.Drawing.Point(28, 58);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(194, 31);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Feedback Details";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.Gray;
            this.lblSubtitle.Location = new System.Drawing.Point(30, 94);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(281, 15);
            this.lblSubtitle.TabIndex = 2;
            this.lblSubtitle.Text = "Review the customer\'s submitted product feedback.";
            // 
            // pnlOrder
            // 
            this.pnlOrder.BackColor = System.Drawing.Color.White;
            this.pnlOrder.Controls.Add(this.lblOrderHeader);
            this.pnlOrder.Controls.Add(this.lblOrderTitle);
            this.pnlOrder.Controls.Add(this.lblOrderID);
            this.pnlOrder.Location = new System.Drawing.Point(30, 130);
            this.pnlOrder.Name = "pnlOrder";
            this.pnlOrder.Padding = new System.Windows.Forms.Padding(15);
            this.pnlOrder.Size = new System.Drawing.Size(590, 85);
            this.pnlOrder.TabIndex = 3;
            // 
            // lblOrderHeader
            // 
            this.lblOrderHeader.AutoSize = true;
            this.lblOrderHeader.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblOrderHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(70)))));
            this.lblOrderHeader.Location = new System.Drawing.Point(15, 12);
            this.lblOrderHeader.Name = "lblOrderHeader";
            this.lblOrderHeader.Size = new System.Drawing.Size(112, 19);
            this.lblOrderHeader.TabIndex = 0;
            this.lblOrderHeader.Text = "ORDER DETAILS";
            // 
            // lblOrderTitle
            // 
            this.lblOrderTitle.AutoSize = true;
            this.lblOrderTitle.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblOrderTitle.ForeColor = System.Drawing.Color.DimGray;
            this.lblOrderTitle.Location = new System.Drawing.Point(16, 43);
            this.lblOrderTitle.Name = "lblOrderTitle";
            this.lblOrderTitle.Size = new System.Drawing.Size(58, 13);
            this.lblOrderTitle.TabIndex = 1;
            this.lblOrderTitle.Text = "ORDER ID";
            // 
            // lblOrderID
            // 
            this.lblOrderID.AutoEllipsis = true;
            this.lblOrderID.AutoSize = true;
            this.lblOrderID.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblOrderID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.lblOrderID.Location = new System.Drawing.Point(150, 40);
            this.lblOrderID.MaximumSize = new System.Drawing.Size(405, 0);
            this.lblOrderID.Name = "lblOrderID";
            this.lblOrderID.Size = new System.Drawing.Size(15, 19);
            this.lblOrderID.TabIndex = 2;
            this.lblOrderID.Text = "-";
            // 
            // pnlCustomer
            // 
            this.pnlCustomer.BackColor = System.Drawing.Color.White;
            this.pnlCustomer.Controls.Add(this.lblCustomerHeader);
            this.pnlCustomer.Controls.Add(this.lblCustomerTitle);
            this.pnlCustomer.Controls.Add(this.lblCustomerName);
            this.pnlCustomer.Controls.Add(this.lblEmailTitle);
            this.pnlCustomer.Controls.Add(this.lblEmailAddress);
            this.pnlCustomer.Location = new System.Drawing.Point(30, 230);
            this.pnlCustomer.Name = "pnlCustomer";
            this.pnlCustomer.Padding = new System.Windows.Forms.Padding(15);
            this.pnlCustomer.Size = new System.Drawing.Size(590, 120);
            this.pnlCustomer.TabIndex = 4;
            // 
            // lblCustomerHeader
            // 
            this.lblCustomerHeader.AutoSize = true;
            this.lblCustomerHeader.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCustomerHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(70)))));
            this.lblCustomerHeader.Location = new System.Drawing.Point(15, 12);
            this.lblCustomerHeader.Name = "lblCustomerHeader";
            this.lblCustomerHeader.Size = new System.Drawing.Size(140, 19);
            this.lblCustomerHeader.TabIndex = 0;
            this.lblCustomerHeader.Text = "CUSTOMER DETAILS";
            // 
            // lblCustomerTitle
            // 
            this.lblCustomerTitle.AutoSize = true;
            this.lblCustomerTitle.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblCustomerTitle.ForeColor = System.Drawing.Color.DimGray;
            this.lblCustomerTitle.Location = new System.Drawing.Point(16, 48);
            this.lblCustomerTitle.Name = "lblCustomerTitle";
            this.lblCustomerTitle.Size = new System.Drawing.Size(98, 13);
            this.lblCustomerTitle.TabIndex = 1;
            this.lblCustomerTitle.Text = "CUSTOMER NAME";
            // 
            // lblCustomerName
            // 
            this.lblCustomerName.AutoEllipsis = true;
            this.lblCustomerName.AutoSize = true;
            this.lblCustomerName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCustomerName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.lblCustomerName.Location = new System.Drawing.Point(180, 45);
            this.lblCustomerName.MaximumSize = new System.Drawing.Size(405, 0);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(15, 19);
            this.lblCustomerName.TabIndex = 2;
            this.lblCustomerName.Text = "-";
            // 
            // lblEmailTitle
            // 
            this.lblEmailTitle.AutoSize = true;
            this.lblEmailTitle.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblEmailTitle.ForeColor = System.Drawing.Color.DimGray;
            this.lblEmailTitle.Location = new System.Drawing.Point(16, 82);
            this.lblEmailTitle.Name = "lblEmailTitle";
            this.lblEmailTitle.Size = new System.Drawing.Size(89, 13);
            this.lblEmailTitle.TabIndex = 3;
            this.lblEmailTitle.Text = "EMAIL ADDRESS";
            // 
            // lblEmailAddress
            // 
            this.lblEmailAddress.AutoEllipsis = true;
            this.lblEmailAddress.AutoSize = true;
            this.lblEmailAddress.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEmailAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.lblEmailAddress.Location = new System.Drawing.Point(180, 79);
            this.lblEmailAddress.MaximumSize = new System.Drawing.Size(405, 0);
            this.lblEmailAddress.Name = "lblEmailAddress";
            this.lblEmailAddress.Size = new System.Drawing.Size(12, 15);
            this.lblEmailAddress.TabIndex = 4;
            this.lblEmailAddress.Text = "-";
            // 
            // pnlFeedback
            // 
            this.pnlFeedback.BackColor = System.Drawing.Color.White;
            this.pnlFeedback.Controls.Add(this.label1);
            this.pnlFeedback.Controls.Add(this.lblFeedbackHeader);
            this.pnlFeedback.Controls.Add(this.lblProductTitle);
            this.pnlFeedback.Controls.Add(this.lblProductSKU);
            this.pnlFeedback.Controls.Add(this.lblRatingTitle);
            this.pnlFeedback.Controls.Add(this.lblRating);
            this.pnlFeedback.Controls.Add(this.lblDateTitle);
            this.pnlFeedback.Controls.Add(this.lblDateSubmitted);
            this.pnlFeedback.Controls.Add(this.txtFeedbackMessage);
            this.pnlFeedback.Location = new System.Drawing.Point(30, 365);
            this.pnlFeedback.Name = "pnlFeedback";
            this.pnlFeedback.Padding = new System.Windows.Forms.Padding(15);
            this.pnlFeedback.Size = new System.Drawing.Size(590, 255);
            this.pnlFeedback.TabIndex = 5;
            // 
            // lblFeedbackHeader
            // 
            this.lblFeedbackHeader.AutoSize = true;
            this.lblFeedbackHeader.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblFeedbackHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(70)))));
            this.lblFeedbackHeader.Location = new System.Drawing.Point(15, 12);
            this.lblFeedbackHeader.Name = "lblFeedbackHeader";
            this.lblFeedbackHeader.Size = new System.Drawing.Size(134, 19);
            this.lblFeedbackHeader.TabIndex = 0;
            this.lblFeedbackHeader.Text = "FEEDBACK DETAILS";
            // 
            // lblProductTitle
            // 
            this.lblProductTitle.AutoSize = true;
            this.lblProductTitle.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblProductTitle.ForeColor = System.Drawing.Color.DimGray;
            this.lblProductTitle.Location = new System.Drawing.Point(16, 48);
            this.lblProductTitle.Name = "lblProductTitle";
            this.lblProductTitle.Size = new System.Drawing.Size(80, 13);
            this.lblProductTitle.TabIndex = 1;
            this.lblProductTitle.Text = "PRODUCT SKU";
            // 
            // lblProductSKU
            // 
            this.lblProductSKU.AutoEllipsis = true;
            this.lblProductSKU.AutoSize = true;
            this.lblProductSKU.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblProductSKU.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.lblProductSKU.Location = new System.Drawing.Point(150, 45);
            this.lblProductSKU.MaximumSize = new System.Drawing.Size(405, 0);
            this.lblProductSKU.Name = "lblProductSKU";
            this.lblProductSKU.Size = new System.Drawing.Size(12, 15);
            this.lblProductSKU.TabIndex = 2;
            this.lblProductSKU.Text = "-";
            // 
            // lblRatingTitle
            // 
            this.lblRatingTitle.AutoSize = true;
            this.lblRatingTitle.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblRatingTitle.ForeColor = System.Drawing.Color.DimGray;
            this.lblRatingTitle.Location = new System.Drawing.Point(16, 80);
            this.lblRatingTitle.Name = "lblRatingTitle";
            this.lblRatingTitle.Size = new System.Drawing.Size(44, 13);
            this.lblRatingTitle.TabIndex = 3;
            this.lblRatingTitle.Text = "RATING";
            // 
            // lblRating
            // 
            this.lblRating.AutoSize = true;
            this.lblRating.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblRating.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(94)))));
            this.lblRating.Location = new System.Drawing.Point(150, 76);
            this.lblRating.Name = "lblRating";
            this.lblRating.Size = new System.Drawing.Size(42, 20);
            this.lblRating.TabIndex = 4;
            this.lblRating.Text = "0 / 5";
            // 
            // lblDateTitle
            // 
            this.lblDateTitle.AutoSize = true;
            this.lblDateTitle.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblDateTitle.ForeColor = System.Drawing.Color.DimGray;
            this.lblDateTitle.Location = new System.Drawing.Point(16, 112);
            this.lblDateTitle.Name = "lblDateTitle";
            this.lblDateTitle.Size = new System.Drawing.Size(93, 13);
            this.lblDateTitle.TabIndex = 5;
            this.lblDateTitle.Text = "DATE SUBMITTED";
            // 
            // lblDateSubmitted
            // 
            this.lblDateSubmitted.AutoEllipsis = true;
            this.lblDateSubmitted.AutoSize = true;
            this.lblDateSubmitted.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDateSubmitted.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.lblDateSubmitted.Location = new System.Drawing.Point(150, 109);
            this.lblDateSubmitted.MaximumSize = new System.Drawing.Size(405, 0);
            this.lblDateSubmitted.Name = "lblDateSubmitted";
            this.lblDateSubmitted.Size = new System.Drawing.Size(12, 15);
            this.lblDateSubmitted.TabIndex = 6;
            this.lblDateSubmitted.Text = "-";
            // 
            // txtFeedbackMessage
            // 
            this.txtFeedbackMessage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.txtFeedbackMessage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFeedbackMessage.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtFeedbackMessage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(65)))));
            this.txtFeedbackMessage.Location = new System.Drawing.Point(18, 162);
            this.txtFeedbackMessage.Multiline = true;
            this.txtFeedbackMessage.Name = "txtFeedbackMessage";
            this.txtFeedbackMessage.ReadOnly = true;
            this.txtFeedbackMessage.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtFeedbackMessage.Size = new System.Drawing.Size(550, 80);
            this.txtFeedbackMessage.TabIndex = 7;
            // 
            // btnClose
            // 
            this.btnClose.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(70)))));
            this.btnClose.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.DangerColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(108)))), ((int)(((byte)(108)))));
            this.btnClose.DefaultColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.HoverTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.btnClose.InfoColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(147)))), ((int)(((byte)(153)))));
            this.btnClose.Location = new System.Drawing.Point(495, 635);
            this.btnClose.Name = "btnClose";
            this.btnClose.PrimaryColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(158)))), ((int)(((byte)(255)))));
            this.btnClose.Size = new System.Drawing.Size(125, 38);
            this.btnClose.SuccessColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(194)))), ((int)(((byte)(58)))));
            this.btnClose.TabIndex = 0;
            this.btnClose.Text = "Close";
            this.btnClose.TextColor = System.Drawing.Color.White;
            this.btnClose.WarningColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(162)))), ((int)(((byte)(60)))));
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // hopeForm1
            // 
            this.hopeForm1.ControlBoxColorH = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(231)))), ((int)(((byte)(237)))));
            this.hopeForm1.ControlBoxColorHC = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(108)))), ((int)(((byte)(108)))));
            this.hopeForm1.ControlBoxColorN = System.Drawing.Color.White;
            this.hopeForm1.Cursor = System.Windows.Forms.Cursors.Default;
            this.hopeForm1.Dock = System.Windows.Forms.DockStyle.Top;
            this.hopeForm1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.hopeForm1.ForeColor = System.Drawing.Color.White;
            this.hopeForm1.Image = global::MiniCapstone_TechStoreApp.Properties.Resources.White_Chat_Bubble_Icon;
            this.hopeForm1.Location = new System.Drawing.Point(0, 0);
            this.hopeForm1.MaximizeBox = false;
            this.hopeForm1.MinimizeBox = false;
            this.hopeForm1.Name = "hopeForm1";
            this.hopeForm1.Size = new System.Drawing.Size(650, 40);
            this.hopeForm1.TabIndex = 0;
            this.hopeForm1.Text = "Feedback Details";
            this.hopeForm1.ThemeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(70)))));
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.label1.ForeColor = System.Drawing.Color.DimGray;
            this.label1.Location = new System.Drawing.Point(18, 141);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 13);
            this.label1.TabIndex = 8;
            this.label1.Text = "COMMENT";
            // 
            // AdminFeedbackViewDetailsContent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(650, 690);
            this.Controls.Add(this.hopeForm1);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.pnlOrder);
            this.Controls.Add(this.pnlCustomer);
            this.Controls.Add(this.pnlFeedback);
            this.Controls.Add(this.btnClose);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(1366, 720);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(190, 40);
            this.Name = "AdminFeedbackViewDetailsContent";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Feedback Details";
            this.pnlOrder.ResumeLayout(false);
            this.pnlOrder.PerformLayout();
            this.pnlCustomer.ResumeLayout(false);
            this.pnlCustomer.PerformLayout();
            this.pnlFeedback.ResumeLayout(false);
            this.pnlFeedback.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label label1;
    }
}
