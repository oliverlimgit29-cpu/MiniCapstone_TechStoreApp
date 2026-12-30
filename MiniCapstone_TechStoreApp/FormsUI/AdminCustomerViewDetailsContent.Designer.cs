
namespace MiniCapstone_TechStoreApp.FormsUI
{
    partial class AdminCustomerViewDetailsContent
    {
        private System.ComponentModel.IContainer components = null;

        private ReaLTaiizor.Forms.HopeForm hopeForm1;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlCustomerInfo;
        private System.Windows.Forms.Panel pnlFeedback;

        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblSubtitle;

        private System.Windows.Forms.Label lblCustomerHeader;
        private System.Windows.Forms.Label lblUsernameTitle;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblEmailTitle;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblAddressTitle;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.Label lblDateTitle;
        private System.Windows.Forms.Label lblDateRegistered;
        private System.Windows.Forms.Label lblStatusTitle;
        private System.Windows.Forms.Label lblAccountStatus;

        private System.Windows.Forms.Label lblActivityHeader;
        private System.Windows.Forms.Label lblOrdersTitle;
        private System.Windows.Forms.Label lblTotalOrders;
        private System.Windows.Forms.Label lblFeedbackTitle;
        private System.Windows.Forms.Label lblTotalFeedback;
        private System.Windows.Forms.DataGridView dgvCustomerOrders;

        private ReaLTaiizor.Controls.HopeButton btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dgvCustomerOrders = new System.Windows.Forms.DataGridView();
            this.orderNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.orderItems = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.orderTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.orderPaymentStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.orderStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.orderDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvCustomerFeedback = new System.Windows.Forms.DataGridView();
            this.feedbackSKU = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.feedbackProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.feedbackRating = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.feedbackComment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.feedbackDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.feedbackVisibility = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pnlCustomerInfo = new System.Windows.Forms.Panel();
            this.lblCustomerHeader = new System.Windows.Forms.Label();
            this.lblUsernameTitle = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblEmailTitle = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblAddressTitle = new System.Windows.Forms.Label();
            this.lblAddress = new System.Windows.Forms.Label();
            this.lblDateTitle = new System.Windows.Forms.Label();
            this.lblDateRegistered = new System.Windows.Forms.Label();
            this.lblStatusTitle = new System.Windows.Forms.Label();
            this.lblAccountStatus = new System.Windows.Forms.Label();
            this.pnlFeedback = new System.Windows.Forms.Panel();
            this.lblActivityHeader = new System.Windows.Forms.Label();
            this.lblOrdersTitle = new System.Windows.Forms.Label();
            this.lblTotalOrders = new System.Windows.Forms.Label();
            this.lblFeedbackTitle = new System.Windows.Forms.Label();
            this.lblTotalFeedback = new System.Windows.Forms.Label();
            this.btnClose = new ReaLTaiizor.Controls.HopeButton();
            this.hopeForm1 = new ReaLTaiizor.Forms.HopeForm();
            this.pnlMain.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomerOrders)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomerFeedback)).BeginInit();
            this.pnlCustomerInfo.SuspendLayout();
            this.pnlFeedback.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            this.pnlMain.AutoScroll = true;
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlMain.Controls.Add(this.panel2);
            this.pnlMain.Controls.Add(this.panel1);
            this.pnlMain.Controls.Add(this.lblHeader);
            this.pnlMain.Controls.Add(this.lblSubtitle);
            this.pnlMain.Controls.Add(this.pnlCustomerInfo);
            this.pnlMain.Controls.Add(this.pnlFeedback);
            this.pnlMain.Controls.Add(this.btnClose);
            this.pnlMain.Location = new System.Drawing.Point(0, 35);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Padding = new System.Windows.Forms.Padding(19);
            this.pnlMain.Size = new System.Drawing.Size(900, 800);
            this.pnlMain.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.dgvCustomerOrders);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Location = new System.Drawing.Point(21, 311);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(836, 212);
            this.panel2.TabIndex = 6;
            // 
            // dgvCustomerOrders
            // 
            this.dgvCustomerOrders.AllowUserToAddRows = false;
            this.dgvCustomerOrders.AllowUserToDeleteRows = false;
            this.dgvCustomerOrders.AllowUserToResizeColumns = false;
            this.dgvCustomerOrders.AllowUserToResizeRows = false;
            this.dgvCustomerOrders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCustomerOrders.BackgroundColor = System.Drawing.Color.White;
            this.dgvCustomerOrders.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvCustomerOrders.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvCustomerOrders.ColumnHeadersHeight = 38;
            this.dgvCustomerOrders.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.orderNumber,
            this.orderItems,
            this.orderTotal,
            this.orderPaymentStatus,
            this.orderStatus,
            this.orderDate});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(230)))), ((int)(((byte)(245)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvCustomerOrders.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvCustomerOrders.EnableHeadersVisualStyles = false;
            this.dgvCustomerOrders.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(233)))), ((int)(((byte)(238)))));
            this.dgvCustomerOrders.Location = new System.Drawing.Point(17, 61);
            this.dgvCustomerOrders.Name = "dgvCustomerOrders";
            this.dgvCustomerOrders.ReadOnly = true;
            this.dgvCustomerOrders.RowHeadersVisible = false;
            this.dgvCustomerOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCustomerOrders.Size = new System.Drawing.Size(801, 134);
            this.dgvCustomerOrders.TabIndex = 0;
            // 
            // orderNumber
            // 
            this.orderNumber.HeaderText = "Order Number";
            this.orderNumber.Name = "orderNumber";
            this.orderNumber.ReadOnly = true;
            // 
            // orderItems
            // 
            this.orderItems.HeaderText = "Items Ordered";
            this.orderItems.Name = "orderItems";
            this.orderItems.ReadOnly = true;
            // 
            // orderTotal
            // 
            this.orderTotal.HeaderText = "Order Total";
            this.orderTotal.Name = "orderTotal";
            this.orderTotal.ReadOnly = true;
            // 
            // orderPaymentStatus
            // 
            this.orderPaymentStatus.HeaderText = "Payment Status";
            this.orderPaymentStatus.Name = "orderPaymentStatus";
            this.orderPaymentStatus.ReadOnly = true;
            // 
            // orderStatus
            // 
            this.orderStatus.HeaderText = "Order Status";
            this.orderStatus.Name = "orderStatus";
            this.orderStatus.ReadOnly = true;
            // 
            // orderDate
            // 
            this.orderDate.HeaderText = "Date";
            this.orderDate.Name = "orderDate";
            this.orderDate.ReadOnly = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.label3.Location = new System.Drawing.Point(15, 14);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(113, 21);
            this.label3.TabIndex = 2;
            this.label3.Text = "Order History";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.label4.ForeColor = System.Drawing.Color.Gray;
            this.label4.Location = new System.Drawing.Point(15, 35);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(174, 15);
            this.label4.TabIndex = 3;
            this.label4.Text = "Orders placed by this customer.";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.dgvCustomerFeedback);
            this.panel1.Location = new System.Drawing.Point(21, 532);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(836, 212);
            this.panel1.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.label1.Location = new System.Drawing.Point(15, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(142, 21);
            this.label1.TabIndex = 0;
            this.label1.Text = "Feedback History";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.label2.ForeColor = System.Drawing.Color.Gray;
            this.label2.Location = new System.Drawing.Point(15, 35);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(208, 15);
            this.label2.TabIndex = 1;
            this.label2.Text = "Feedback submitted by this customer.";
            // 
            // dgvCustomerFeedback
            // 
            this.dgvCustomerFeedback.AllowUserToAddRows = false;
            this.dgvCustomerFeedback.AllowUserToDeleteRows = false;
            this.dgvCustomerFeedback.AllowUserToResizeColumns = false;
            this.dgvCustomerFeedback.AllowUserToResizeRows = false;
            this.dgvCustomerFeedback.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCustomerFeedback.BackgroundColor = System.Drawing.Color.White;
            this.dgvCustomerFeedback.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvCustomerFeedback.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvCustomerFeedback.ColumnHeadersHeight = 38;
            this.dgvCustomerFeedback.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.feedbackSKU,
            this.feedbackProductName,
            this.feedbackRating,
            this.feedbackComment,
            this.feedbackDate,
            this.feedbackVisibility});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(230)))), ((int)(((byte)(245)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvCustomerFeedback.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgvCustomerFeedback.EnableHeadersVisualStyles = false;
            this.dgvCustomerFeedback.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(233)))), ((int)(((byte)(238)))));
            this.dgvCustomerFeedback.Location = new System.Drawing.Point(17, 61);
            this.dgvCustomerFeedback.Name = "dgvCustomerFeedback";
            this.dgvCustomerFeedback.ReadOnly = true;
            this.dgvCustomerFeedback.RowHeadersVisible = false;
            this.dgvCustomerFeedback.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCustomerFeedback.Size = new System.Drawing.Size(801, 134);
            this.dgvCustomerFeedback.TabIndex = 0;
            // 
            // feedbackSKU
            // 
            this.feedbackSKU.HeaderText = "SKU";
            this.feedbackSKU.Name = "feedbackSKU";
            this.feedbackSKU.ReadOnly = true;
            // 
            // feedbackProductName
            // 
            this.feedbackProductName.HeaderText = "Product Name";
            this.feedbackProductName.Name = "feedbackProductName";
            this.feedbackProductName.ReadOnly = true;
            // 
            // feedbackRating
            // 
            this.feedbackRating.HeaderText = "Rating";
            this.feedbackRating.Name = "feedbackRating";
            this.feedbackRating.ReadOnly = true;
            // 
            // feedbackComment
            // 
            this.feedbackComment.HeaderText = "Comment";
            this.feedbackComment.Name = "feedbackComment";
            this.feedbackComment.ReadOnly = true;
            // 
            // feedbackDate
            // 
            this.feedbackDate.HeaderText = "Date";
            this.feedbackDate.Name = "feedbackDate";
            this.feedbackDate.ReadOnly = true;
            // 
            // feedbackVisibility
            // 
            this.feedbackVisibility.HeaderText = "Visibility";
            this.feedbackVisibility.Name = "feedbackVisibility";
            this.feedbackVisibility.ReadOnly = true;
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.lblHeader.Location = new System.Drawing.Point(15, 8);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(209, 32);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "Customer Details";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.Gray;
            this.lblSubtitle.Location = new System.Drawing.Point(18, 40);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(345, 15);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "View customer information, feedback activity, and order history.";
            // 
            // pnlCustomerInfo
            // 
            this.pnlCustomerInfo.BackColor = System.Drawing.Color.White;
            this.pnlCustomerInfo.Controls.Add(this.lblCustomerHeader);
            this.pnlCustomerInfo.Controls.Add(this.lblUsernameTitle);
            this.pnlCustomerInfo.Controls.Add(this.lblUsername);
            this.pnlCustomerInfo.Controls.Add(this.lblEmailTitle);
            this.pnlCustomerInfo.Controls.Add(this.lblEmail);
            this.pnlCustomerInfo.Controls.Add(this.lblAddressTitle);
            this.pnlCustomerInfo.Controls.Add(this.lblAddress);
            this.pnlCustomerInfo.Controls.Add(this.lblDateTitle);
            this.pnlCustomerInfo.Controls.Add(this.lblDateRegistered);
            this.pnlCustomerInfo.Controls.Add(this.lblStatusTitle);
            this.pnlCustomerInfo.Controls.Add(this.lblAccountStatus);
            this.pnlCustomerInfo.Location = new System.Drawing.Point(21, 65);
            this.pnlCustomerInfo.Name = "pnlCustomerInfo";
            this.pnlCustomerInfo.Size = new System.Drawing.Size(836, 157);
            this.pnlCustomerInfo.TabIndex = 2;
            // 
            // lblCustomerHeader
            // 
            this.lblCustomerHeader.AutoSize = true;
            this.lblCustomerHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblCustomerHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.lblCustomerHeader.Location = new System.Drawing.Point(15, 13);
            this.lblCustomerHeader.Name = "lblCustomerHeader";
            this.lblCustomerHeader.Size = new System.Drawing.Size(179, 21);
            this.lblCustomerHeader.TabIndex = 0;
            this.lblCustomerHeader.Text = "Customer Information";
            // 
            // lblUsernameTitle
            // 
            this.lblUsernameTitle.AutoSize = true;
            this.lblUsernameTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUsernameTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblUsernameTitle.Location = new System.Drawing.Point(17, 52);
            this.lblUsernameTitle.Name = "lblUsernameTitle";
            this.lblUsernameTitle.Size = new System.Drawing.Size(64, 15);
            this.lblUsernameTitle.TabIndex = 1;
            this.lblUsernameTitle.Text = "Username";
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.lblUsername.Location = new System.Drawing.Point(17, 72);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(15, 19);
            this.lblUsername.TabIndex = 2;
            this.lblUsername.Text = "-";
            // 
            // lblEmailTitle
            // 
            this.lblEmailTitle.AutoSize = true;
            this.lblEmailTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEmailTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblEmailTitle.Location = new System.Drawing.Point(283, 52);
            this.lblEmailTitle.Name = "lblEmailTitle";
            this.lblEmailTitle.Size = new System.Drawing.Size(83, 15);
            this.lblEmailTitle.TabIndex = 3;
            this.lblEmailTitle.Text = "Email Address";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.lblEmail.Location = new System.Drawing.Point(283, 72);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(15, 19);
            this.lblEmail.TabIndex = 4;
            this.lblEmail.Text = "-";
            // 
            // lblAddressTitle
            // 
            this.lblAddressTitle.AutoSize = true;
            this.lblAddressTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAddressTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblAddressTitle.Location = new System.Drawing.Point(557, 52);
            this.lblAddressTitle.Name = "lblAddressTitle";
            this.lblAddressTitle.Size = new System.Drawing.Size(51, 15);
            this.lblAddressTitle.TabIndex = 5;
            this.lblAddressTitle.Text = "Address";
            // 
            // lblAddress
            // 
            this.lblAddress.AutoEllipsis = true;
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.lblAddress.Location = new System.Drawing.Point(557, 72);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(249, 62);
            this.lblAddress.TabIndex = 6;
            this.lblAddress.Text = "-";
            // 
            // lblDateTitle
            // 
            this.lblDateTitle.AutoSize = true;
            this.lblDateTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDateTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblDateTitle.Location = new System.Drawing.Point(17, 105);
            this.lblDateTitle.Name = "lblDateTitle";
            this.lblDateTitle.Size = new System.Drawing.Size(98, 15);
            this.lblDateTitle.TabIndex = 7;
            this.lblDateTitle.Text = "Date Registered";
            // 
            // lblDateRegistered
            // 
            this.lblDateRegistered.AutoSize = true;
            this.lblDateRegistered.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDateRegistered.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.lblDateRegistered.Location = new System.Drawing.Point(17, 125);
            this.lblDateRegistered.Name = "lblDateRegistered";
            this.lblDateRegistered.Size = new System.Drawing.Size(15, 19);
            this.lblDateRegistered.TabIndex = 8;
            this.lblDateRegistered.Text = "-";
            // 
            // lblStatusTitle
            // 
            this.lblStatusTitle.AutoSize = true;
            this.lblStatusTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatusTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblStatusTitle.Location = new System.Drawing.Point(283, 105);
            this.lblStatusTitle.Name = "lblStatusTitle";
            this.lblStatusTitle.Size = new System.Drawing.Size(91, 15);
            this.lblStatusTitle.TabIndex = 9;
            this.lblStatusTitle.Text = "Account Status";
            // 
            // lblAccountStatus
            // 
            this.lblAccountStatus.AutoSize = true;
            this.lblAccountStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAccountStatus.ForeColor = System.Drawing.Color.Green;
            this.lblAccountStatus.Location = new System.Drawing.Point(283, 125);
            this.lblAccountStatus.Name = "lblAccountStatus";
            this.lblAccountStatus.Size = new System.Drawing.Size(15, 19);
            this.lblAccountStatus.TabIndex = 10;
            this.lblAccountStatus.Text = "-";
            // 
            // pnlFeedback
            // 
            this.pnlFeedback.BackColor = System.Drawing.Color.White;
            this.pnlFeedback.Controls.Add(this.lblActivityHeader);
            this.pnlFeedback.Controls.Add(this.lblOrdersTitle);
            this.pnlFeedback.Controls.Add(this.lblTotalOrders);
            this.pnlFeedback.Controls.Add(this.lblFeedbackTitle);
            this.pnlFeedback.Controls.Add(this.lblTotalFeedback);
            this.pnlFeedback.Location = new System.Drawing.Point(21, 233);
            this.pnlFeedback.Name = "pnlFeedback";
            this.pnlFeedback.Size = new System.Drawing.Size(836, 63);
            this.pnlFeedback.TabIndex = 3;
            // 
            // lblActivityHeader
            // 
            this.lblActivityHeader.AutoSize = true;
            this.lblActivityHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblActivityHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.lblActivityHeader.Location = new System.Drawing.Point(15, 9);
            this.lblActivityHeader.Name = "lblActivityHeader";
            this.lblActivityHeader.Size = new System.Drawing.Size(146, 21);
            this.lblActivityHeader.TabIndex = 0;
            this.lblActivityHeader.Text = "Customer Activity";
            // 
            // lblOrdersTitle
            // 
            this.lblOrdersTitle.AutoSize = true;
            this.lblOrdersTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblOrdersTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblOrdersTitle.Location = new System.Drawing.Point(17, 39);
            this.lblOrdersTitle.Name = "lblOrdersTitle";
            this.lblOrdersTitle.Size = new System.Drawing.Size(74, 15);
            this.lblOrdersTitle.TabIndex = 1;
            this.lblOrdersTitle.Text = "Total Orders:";
            // 
            // lblTotalOrders
            // 
            this.lblTotalOrders.AutoSize = true;
            this.lblTotalOrders.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotalOrders.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.lblTotalOrders.Location = new System.Drawing.Point(90, 35);
            this.lblTotalOrders.Name = "lblTotalOrders";
            this.lblTotalOrders.Size = new System.Drawing.Size(19, 21);
            this.lblTotalOrders.TabIndex = 2;
            this.lblTotalOrders.Text = "0";
            // 
            // lblFeedbackTitle
            // 
            this.lblFeedbackTitle.AutoSize = true;
            this.lblFeedbackTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFeedbackTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblFeedbackTitle.Location = new System.Drawing.Point(206, 39);
            this.lblFeedbackTitle.Name = "lblFeedbackTitle";
            this.lblFeedbackTitle.Size = new System.Drawing.Size(89, 15);
            this.lblFeedbackTitle.TabIndex = 3;
            this.lblFeedbackTitle.Text = "Total Feedback:";
            // 
            // lblTotalFeedback
            // 
            this.lblTotalFeedback.AutoSize = true;
            this.lblTotalFeedback.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotalFeedback.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.lblTotalFeedback.Location = new System.Drawing.Point(300, 35);
            this.lblTotalFeedback.Name = "lblTotalFeedback";
            this.lblTotalFeedback.Size = new System.Drawing.Size(19, 21);
            this.lblTotalFeedback.TabIndex = 4;
            this.lblTotalFeedback.Text = "0";
            // 
            // btnClose
            // 
            this.btnClose.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.btnClose.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.DangerColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(108)))), ((int)(((byte)(108)))));
            this.btnClose.DefaultColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.HoverTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.btnClose.InfoColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(147)))), ((int)(((byte)(153)))));
            this.btnClose.Location = new System.Drawing.Point(750, 819);
            this.btnClose.Name = "btnClose";
            this.btnClose.PrimaryColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(158)))), ((int)(((byte)(255)))));
            this.btnClose.Size = new System.Drawing.Size(107, 33);
            this.btnClose.SuccessColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(194)))), ((int)(((byte)(58)))));
            this.btnClose.TabIndex = 5;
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
            this.hopeForm1.Image = global::MiniCapstone_TechStoreApp.Properties.Resources.customer;
            this.hopeForm1.Location = new System.Drawing.Point(0, 0);
            this.hopeForm1.MaximizeBox = false;
            this.hopeForm1.MinimizeBox = false;
            this.hopeForm1.Name = "hopeForm1";
            this.hopeForm1.Size = new System.Drawing.Size(900, 40);
            this.hopeForm1.TabIndex = 0;
            this.hopeForm1.Text = "Customer Details";
            this.hopeForm1.ThemeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            // 
            // AdminCustomerViewDetailsContent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(900, 720);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.hopeForm1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(1171, 720);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(190, 40);
            this.Name = "AdminCustomerViewDetailsContent";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Customer Details";
            this.Load += new System.EventHandler(this.AdminCustomerViewDetailsContent_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomerOrders)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomerFeedback)).EndInit();
            this.pnlCustomerInfo.ResumeLayout(false);
            this.pnlCustomerInfo.PerformLayout();
            this.pnlFeedback.ResumeLayout(false);
            this.pnlFeedback.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.DataGridViewTextBoxColumn orderNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn orderItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn orderTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn orderPaymentStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn orderStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn orderDate;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView dgvCustomerFeedback;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridViewTextBoxColumn feedbackSKU;
        private System.Windows.Forms.DataGridViewTextBoxColumn feedbackProductName;
        private System.Windows.Forms.DataGridViewTextBoxColumn feedbackRating;
        private System.Windows.Forms.DataGridViewTextBoxColumn feedbackComment;
        private System.Windows.Forms.DataGridViewTextBoxColumn feedbackDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn feedbackVisibility;
    }
}
