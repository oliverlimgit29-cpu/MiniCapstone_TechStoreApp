
namespace MiniCapstone_TechStoreApp.FormsUI
{
    partial class UserProfile
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Panel pnlAccount;
        private System.Windows.Forms.Panel pnlAddress;
        private System.Windows.Forms.Panel pnlSecurity;
        private System.Windows.Forms.Panel pnlOrders;

        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblAccountTitle;
        private System.Windows.Forms.Label lblAddressTitle;
        private System.Windows.Forms.Label lblSecurityTitle;
        private System.Windows.Forms.Label lblOrderTitle;

        private System.Windows.Forms.Label lblUserNameTitle;
        private System.Windows.Forms.Label lblEmailTitle;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Label lblEmail;

        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Button btnSaveAddress;

        private System.Windows.Forms.TextBox txtSearchOrder;
        private System.Windows.Forms.ComboBox cbOrderStatus;
        private System.Windows.Forms.DataGridView dgvOrderHistory;

        private System.Windows.Forms.DataGridViewTextBoxColumn colOrderNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrderDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrderItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrderTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrderStatus;
        private System.Windows.Forms.DataGridViewButtonColumn colViewDetails;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlTop = new System.Windows.Forms.Panel();
            this.pnlAccount = new System.Windows.Forms.Panel();
            this.lblAccountTitle = new System.Windows.Forms.Label();
            this.lblUserNameTitle = new System.Windows.Forms.Label();
            this.lblEmailTitle = new System.Windows.Forms.Label();
            this.lblUserName = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.pnlAddress = new System.Windows.Forms.Panel();
            this.btnSelectAddress = new System.Windows.Forms.Button();
            this.lblAddressTitle = new System.Windows.Forms.Label();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.btnSaveAddress = new System.Windows.Forms.Button();
            this.pnlSecurity = new System.Windows.Forms.Panel();
            this.loadingIndicator = new ReaLTaiizor.Controls.ProgressIndicator();
            this.label1 = new System.Windows.Forms.Label();
            this.lblSendCode = new System.Windows.Forms.LinkLabel();
            this.txtVerify = new System.Windows.Forms.TextBox();
            this.btnUpdatePassword = new System.Windows.Forms.Button();
            this.lblSecurityTitle = new System.Windows.Forms.Label();
            this.lblOldPassword = new System.Windows.Forms.Label();
            this.pnlOrders = new System.Windows.Forms.Panel();
            this.loadingIndicatorOrderHistory = new ReaLTaiizor.Controls.ProgressIndicator();
            this.cbSearchFilter = new System.Windows.Forms.ComboBox();
            this.btnReturn = new System.Windows.Forms.Button();
            this.lblOrderTitle = new System.Windows.Forms.Label();
            this.txtSearchOrder = new System.Windows.Forms.TextBox();
            this.cbOrderStatus = new System.Windows.Forms.ComboBox();
            this.dgvOrderHistory = new System.Windows.Forms.DataGridView();
            this.colOrderNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrderDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrderItems = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrderTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrderStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colViewDetails = new System.Windows.Forms.DataGridViewButtonColumn();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.pnlTop.SuspendLayout();
            this.pnlAccount.SuspendLayout();
            this.pnlAddress.SuspendLayout();
            this.pnlSecurity.SuspendLayout();
            this.pnlOrders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderHistory)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.Transparent;
            this.pnlTop.Controls.Add(this.pnlAccount);
            this.pnlTop.Controls.Add(this.pnlAddress);
            this.pnlTop.Controls.Add(this.pnlSecurity);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Padding = new System.Windows.Forms.Padding(18, 5, 18, 10);
            this.pnlTop.Size = new System.Drawing.Size(1100, 245);
            this.pnlTop.TabIndex = 2;
            // 
            // pnlAccount
            // 
            this.pnlAccount.BackColor = System.Drawing.Color.White;
            this.pnlAccount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAccount.Controls.Add(this.lblAccountTitle);
            this.pnlAccount.Controls.Add(this.lblUserNameTitle);
            this.pnlAccount.Controls.Add(this.lblEmailTitle);
            this.pnlAccount.Controls.Add(this.lblUserName);
            this.pnlAccount.Controls.Add(this.lblEmail);
            this.pnlAccount.Location = new System.Drawing.Point(20, 8);
            this.pnlAccount.Name = "pnlAccount";
            this.pnlAccount.Size = new System.Drawing.Size(330, 220);
            this.pnlAccount.TabIndex = 0;
            // 
            // lblAccountTitle
            // 
            this.lblAccountTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAccountTitle.AutoSize = true;
            this.lblAccountTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblAccountTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(85)))), ((int)(((byte)(130)))));
            this.lblAccountTitle.Location = new System.Drawing.Point(17, 15);
            this.lblAccountTitle.Name = "lblAccountTitle";
            this.lblAccountTitle.Size = new System.Drawing.Size(169, 21);
            this.lblAccountTitle.TabIndex = 0;
            this.lblAccountTitle.Text = "Account Information";
            // 
            // lblUserNameTitle
            // 
            this.lblUserNameTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUserNameTitle.AutoSize = true;
            this.lblUserNameTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblUserNameTitle.Location = new System.Drawing.Point(20, 65);
            this.lblUserNameTitle.Name = "lblUserNameTitle";
            this.lblUserNameTitle.Size = new System.Drawing.Size(60, 15);
            this.lblUserNameTitle.TabIndex = 1;
            this.lblUserNameTitle.Text = "Username";
            // 
            // lblEmailTitle
            // 
            this.lblEmailTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblEmailTitle.AutoSize = true;
            this.lblEmailTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblEmailTitle.Location = new System.Drawing.Point(20, 130);
            this.lblEmailTitle.Name = "lblEmailTitle";
            this.lblEmailTitle.Size = new System.Drawing.Size(36, 15);
            this.lblEmailTitle.TabIndex = 3;
            this.lblEmailTitle.Text = "Email";
            // 
            // lblUserName
            // 
            this.lblUserName.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUserName.AutoSize = true;
            this.lblUserName.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblUserName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.lblUserName.Location = new System.Drawing.Point(20, 85);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(80, 20);
            this.lblUserName.TabIndex = 2;
            this.lblUserName.Text = "Username";
            // 
            // lblEmail
            // 
            this.lblEmail.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.lblEmail.Location = new System.Drawing.Point(20, 151);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(109, 19);
            this.lblEmail.TabIndex = 4;
            this.lblEmail.Text = "user@email.com";
            // 
            // pnlAddress
            // 
            this.pnlAddress.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlAddress.BackColor = System.Drawing.Color.White;
            this.pnlAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAddress.Controls.Add(this.btnSelectAddress);
            this.pnlAddress.Controls.Add(this.lblAddressTitle);
            this.pnlAddress.Controls.Add(this.lblAddress);
            this.pnlAddress.Controls.Add(this.txtAddress);
            this.pnlAddress.Controls.Add(this.btnSaveAddress);
            this.pnlAddress.Location = new System.Drawing.Point(370, 8);
            this.pnlAddress.Name = "pnlAddress";
            this.pnlAddress.Size = new System.Drawing.Size(330, 220);
            this.pnlAddress.TabIndex = 1;
            // 
            // btnSelectAddress
            // 
            this.btnSelectAddress.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSelectAddress.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(115)))), ((int)(((byte)(170)))));
            this.btnSelectAddress.FlatAppearance.BorderSize = 0;
            this.btnSelectAddress.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSelectAddress.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSelectAddress.ForeColor = System.Drawing.Color.White;
            this.btnSelectAddress.Location = new System.Drawing.Point(20, 165);
            this.btnSelectAddress.Name = "btnSelectAddress";
            this.btnSelectAddress.Size = new System.Drawing.Size(125, 32);
            this.btnSelectAddress.TabIndex = 4;
            this.btnSelectAddress.Text = "Select Address";
            this.btnSelectAddress.UseVisualStyleBackColor = false;
            this.btnSelectAddress.Click += new System.EventHandler(this.btnSelectAddress_Click);
            // 
            // lblAddressTitle
            // 
            this.lblAddressTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAddressTitle.AutoSize = true;
            this.lblAddressTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblAddressTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(85)))), ((int)(((byte)(130)))));
            this.lblAddressTitle.Location = new System.Drawing.Point(17, 15);
            this.lblAddressTitle.Name = "lblAddressTitle";
            this.lblAddressTitle.Size = new System.Drawing.Size(139, 21);
            this.lblAddressTitle.TabIndex = 0;
            this.lblAddressTitle.Text = "Delivery Address";
            // 
            // lblAddress
            // 
            this.lblAddress.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAddress.AutoSize = true;
            this.lblAddress.ForeColor = System.Drawing.Color.Gray;
            this.lblAddress.Location = new System.Drawing.Point(20, 53);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(88, 15);
            this.lblAddress.TabIndex = 1;
            this.lblAddress.Text = "Default address";
            // 
            // txtAddress
            // 
            this.txtAddress.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtAddress.BackColor = System.Drawing.Color.White;
            this.txtAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtAddress.Location = new System.Drawing.Point(20, 75);
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.ReadOnly = true;
            this.txtAddress.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtAddress.Size = new System.Drawing.Size(285, 75);
            this.txtAddress.TabIndex = 2;
            // 
            // btnSaveAddress
            // 
            this.btnSaveAddress.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSaveAddress.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(115)))), ((int)(((byte)(170)))));
            this.btnSaveAddress.FlatAppearance.BorderSize = 0;
            this.btnSaveAddress.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveAddress.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSaveAddress.ForeColor = System.Drawing.Color.White;
            this.btnSaveAddress.Location = new System.Drawing.Point(180, 165);
            this.btnSaveAddress.Name = "btnSaveAddress";
            this.btnSaveAddress.Size = new System.Drawing.Size(125, 32);
            this.btnSaveAddress.TabIndex = 3;
            this.btnSaveAddress.Text = "Save Address";
            this.btnSaveAddress.UseVisualStyleBackColor = false;
            this.btnSaveAddress.Click += new System.EventHandler(this.btnSaveAddress_Click);
            // 
            // pnlSecurity
            // 
            this.pnlSecurity.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlSecurity.BackColor = System.Drawing.Color.White;
            this.pnlSecurity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSecurity.Controls.Add(this.loadingIndicator);
            this.pnlSecurity.Controls.Add(this.label1);
            this.pnlSecurity.Controls.Add(this.lblSendCode);
            this.pnlSecurity.Controls.Add(this.txtVerify);
            this.pnlSecurity.Controls.Add(this.btnUpdatePassword);
            this.pnlSecurity.Controls.Add(this.lblSecurityTitle);
            this.pnlSecurity.Controls.Add(this.lblOldPassword);
            this.pnlSecurity.Location = new System.Drawing.Point(720, 8);
            this.pnlSecurity.Name = "pnlSecurity";
            this.pnlSecurity.Size = new System.Drawing.Size(360, 220);
            this.pnlSecurity.TabIndex = 2;
            // 
            // loadingIndicator
            // 
            this.loadingIndicator.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.loadingIndicator.BackColor = System.Drawing.Color.White;
            this.loadingIndicator.ForeColor = System.Drawing.SystemColors.ControlText;
            this.loadingIndicator.Location = new System.Drawing.Point(122, 52);
            this.loadingIndicator.MinimumSize = new System.Drawing.Size(50, 50);
            this.loadingIndicator.Name = "loadingIndicator";
            this.loadingIndicator.P_AnimationColor = System.Drawing.Color.DimGray;
            this.loadingIndicator.P_AnimationSpeed = 100;
            this.loadingIndicator.P_BaseColor = System.Drawing.Color.DarkGray;
            this.loadingIndicator.Size = new System.Drawing.Size(114, 114);
            this.loadingIndicator.TabIndex = 16;
            this.loadingIndicator.Text = "progressIndicator2";
            this.loadingIndicator.Visible = false;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.Gray;
            this.label1.Location = new System.Drawing.Point(17, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(142, 15);
            this.label1.TabIndex = 5;
            this.label1.Text = "Password and Verification";
            // 
            // lblSendCode
            // 
            this.lblSendCode.AutoSize = true;
            this.lblSendCode.BackColor = System.Drawing.Color.Transparent;
            this.lblSendCode.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSendCode.LinkBehavior = System.Windows.Forms.LinkBehavior.AlwaysUnderline;
            this.lblSendCode.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.lblSendCode.Location = new System.Drawing.Point(239, 140);
            this.lblSendCode.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSendCode.Name = "lblSendCode";
            this.lblSendCode.Size = new System.Drawing.Size(75, 19);
            this.lblSendCode.TabIndex = 8;
            this.lblSendCode.TabStop = true;
            this.lblSendCode.Text = "Send Code";
            this.lblSendCode.VisitedLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(119)))), ((int)(((byte)(70)))));
            // 
            // txtVerify
            // 
            this.txtVerify.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtVerify.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtVerify.Location = new System.Drawing.Point(27, 110);
            this.txtVerify.MaxLength = 6;
            this.txtVerify.Name = "txtVerify";
            this.txtVerify.Size = new System.Drawing.Size(305, 23);
            this.txtVerify.TabIndex = 5;
            this.txtVerify.TextChanged += new System.EventHandler(this.txtVerify_TextChanged);
            this.txtVerify.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.VerificationCode_KeyPress);
            // 
            // btnUpdatePassword
            // 
            this.btnUpdatePassword.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUpdatePassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(115)))), ((int)(((byte)(170)))));
            this.btnUpdatePassword.FlatAppearance.BorderSize = 0;
            this.btnUpdatePassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdatePassword.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnUpdatePassword.ForeColor = System.Drawing.Color.White;
            this.btnUpdatePassword.Location = new System.Drawing.Point(22, 165);
            this.btnUpdatePassword.Name = "btnUpdatePassword";
            this.btnUpdatePassword.Size = new System.Drawing.Size(156, 32);
            this.btnUpdatePassword.TabIndex = 5;
            this.btnUpdatePassword.Text = "Update Password";
            this.btnUpdatePassword.UseVisualStyleBackColor = false;
            this.btnUpdatePassword.Click += new System.EventHandler(this.btnUpdatePassword_Click);
            // 
            // lblSecurityTitle
            // 
            this.lblSecurityTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSecurityTitle.AutoSize = true;
            this.lblSecurityTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSecurityTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(85)))), ((int)(((byte)(130)))));
            this.lblSecurityTitle.Location = new System.Drawing.Point(17, 15);
            this.lblSecurityTitle.Name = "lblSecurityTitle";
            this.lblSecurityTitle.Size = new System.Drawing.Size(72, 21);
            this.lblSecurityTitle.TabIndex = 0;
            this.lblSecurityTitle.Text = "Security";
            // 
            // lblOldPassword
            // 
            this.lblOldPassword.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblOldPassword.AutoSize = true;
            this.lblOldPassword.Location = new System.Drawing.Point(27, 82);
            this.lblOldPassword.Name = "lblOldPassword";
            this.lblOldPassword.Size = new System.Drawing.Size(67, 15);
            this.lblOldPassword.TabIndex = 1;
            this.lblOldPassword.Text = "Verify Code";
            // 
            // pnlOrders
            // 
            this.pnlOrders.BackColor = System.Drawing.Color.White;
            this.pnlOrders.Controls.Add(this.label3);
            this.pnlOrders.Controls.Add(this.label2);
            this.pnlOrders.Controls.Add(this.loadingIndicatorOrderHistory);
            this.pnlOrders.Controls.Add(this.cbSearchFilter);
            this.pnlOrders.Controls.Add(this.btnReturn);
            this.pnlOrders.Controls.Add(this.lblOrderTitle);
            this.pnlOrders.Controls.Add(this.txtSearchOrder);
            this.pnlOrders.Controls.Add(this.cbOrderStatus);
            this.pnlOrders.Controls.Add(this.dgvOrderHistory);
            this.pnlOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOrders.Location = new System.Drawing.Point(0, 245);
            this.pnlOrders.Name = "pnlOrders";
            this.pnlOrders.Padding = new System.Windows.Forms.Padding(20, 10, 20, 15);
            this.pnlOrders.Size = new System.Drawing.Size(1100, 455);
            this.pnlOrders.TabIndex = 3;
            // 
            // loadingIndicatorOrderHistory
            // 
            this.loadingIndicatorOrderHistory.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.loadingIndicatorOrderHistory.BackColor = System.Drawing.SystemColors.Control;
            this.loadingIndicatorOrderHistory.Location = new System.Drawing.Point(480, 157);
            this.loadingIndicatorOrderHistory.Margin = new System.Windows.Forms.Padding(4);
            this.loadingIndicatorOrderHistory.MinimumSize = new System.Drawing.Size(67, 62);
            this.loadingIndicatorOrderHistory.Name = "loadingIndicatorOrderHistory";
            this.loadingIndicatorOrderHistory.P_AnimationColor = System.Drawing.Color.DimGray;
            this.loadingIndicatorOrderHistory.P_AnimationSpeed = 100;
            this.loadingIndicatorOrderHistory.P_BaseColor = System.Drawing.Color.DarkGray;
            this.loadingIndicatorOrderHistory.Size = new System.Drawing.Size(140, 140);
            this.loadingIndicatorOrderHistory.TabIndex = 34;
            this.loadingIndicatorOrderHistory.Text = "progressIndicator1";
            this.loadingIndicatorOrderHistory.Visible = false;
            // 
            // cbSearchFilter
            // 
            this.cbSearchFilter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cbSearchFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSearchFilter.FormattingEnabled = true;
            this.cbSearchFilter.Items.AddRange(new object[] {
            "Order Number",
            "Date",
            "Items",
            "Total"});
            this.cbSearchFilter.Location = new System.Drawing.Point(434, 14);
            this.cbSearchFilter.Name = "cbSearchFilter";
            this.cbSearchFilter.Size = new System.Drawing.Size(135, 23);
            this.cbSearchFilter.TabIndex = 5;
            // 
            // btnReturn
            // 
            this.btnReturn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReturn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(115)))), ((int)(((byte)(170)))));
            this.btnReturn.FlatAppearance.BorderSize = 0;
            this.btnReturn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReturn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnReturn.ForeColor = System.Drawing.Color.White;
            this.btnReturn.Location = new System.Drawing.Point(950, 413);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Size = new System.Drawing.Size(125, 32);
            this.btnReturn.TabIndex = 4;
            this.btnReturn.Text = "Return";
            this.btnReturn.UseVisualStyleBackColor = false;
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click_1);
            // 
            // lblOrderTitle
            // 
            this.lblOrderTitle.AutoSize = true;
            this.lblOrderTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblOrderTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.lblOrderTitle.Location = new System.Drawing.Point(20, 12);
            this.lblOrderTitle.Name = "lblOrderTitle";
            this.lblOrderTitle.Size = new System.Drawing.Size(142, 28);
            this.lblOrderTitle.TabIndex = 0;
            this.lblOrderTitle.Text = "Order History";
            // 
            // txtSearchOrder
            // 
            this.txtSearchOrder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearchOrder.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSearchOrder.Location = new System.Drawing.Point(575, 15);
            this.txtSearchOrder.MaxLength = 100;
            this.txtSearchOrder.Name = "txtSearchOrder";
            this.txtSearchOrder.Size = new System.Drawing.Size(305, 23);
            this.txtSearchOrder.TabIndex = 1;
            // 
            // cbOrderStatus
            // 
            this.cbOrderStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cbOrderStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbOrderStatus.FormattingEnabled = true;
            this.cbOrderStatus.Items.AddRange(new object[] {
            "All Orders",
            "Pending",
            "Processing",
            "Shipped",
            "Delivered",
            "Cancellation Requested",
            "Cancelled",
            "Return Requested",
            "Returned"});
            this.cbOrderStatus.Location = new System.Drawing.Point(890, 15);
            this.cbOrderStatus.Name = "cbOrderStatus";
            this.cbOrderStatus.Size = new System.Drawing.Size(185, 23);
            this.cbOrderStatus.TabIndex = 2;
            // 
            // dgvOrderHistory
            // 
            this.dgvOrderHistory.AllowUserToAddRows = false;
            this.dgvOrderHistory.AllowUserToDeleteRows = false;
            this.dgvOrderHistory.AllowUserToResizeColumns = false;
            this.dgvOrderHistory.AllowUserToResizeRows = false;
            this.dgvOrderHistory.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvOrderHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOrderHistory.BackgroundColor = System.Drawing.Color.White;
            this.dgvOrderHistory.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvOrderHistory.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvOrderHistory.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvOrderHistory.ColumnHeadersHeight = 42;
            this.dgvOrderHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvOrderHistory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colOrderNumber,
            this.colOrderDate,
            this.colOrderItems,
            this.colOrderTotal,
            this.colOrderStatus,
            this.colViewDetails});
            this.dgvOrderHistory.EnableHeadersVisualStyles = false;
            this.dgvOrderHistory.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(233)))), ((int)(((byte)(238)))));
            this.dgvOrderHistory.Location = new System.Drawing.Point(20, 55);
            this.dgvOrderHistory.MultiSelect = false;
            this.dgvOrderHistory.Name = "dgvOrderHistory";
            this.dgvOrderHistory.ReadOnly = true;
            this.dgvOrderHistory.RowHeadersVisible = false;
            this.dgvOrderHistory.RowHeadersWidth = 51;
            this.dgvOrderHistory.RowTemplate.Height = 42;
            this.dgvOrderHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrderHistory.Size = new System.Drawing.Size(1055, 352);
            this.dgvOrderHistory.TabIndex = 3;
            // 
            // colOrderNumber
            // 
            this.colOrderNumber.HeaderText = "Order Number";
            this.colOrderNumber.MinimumWidth = 6;
            this.colOrderNumber.Name = "colOrderNumber";
            this.colOrderNumber.ReadOnly = true;
            // 
            // colOrderDate
            // 
            this.colOrderDate.HeaderText = "Date";
            this.colOrderDate.MinimumWidth = 6;
            this.colOrderDate.Name = "colOrderDate";
            this.colOrderDate.ReadOnly = true;
            // 
            // colOrderItems
            // 
            this.colOrderItems.HeaderText = "Items";
            this.colOrderItems.MinimumWidth = 6;
            this.colOrderItems.Name = "colOrderItems";
            this.colOrderItems.ReadOnly = true;
            // 
            // colOrderTotal
            // 
            this.colOrderTotal.HeaderText = "Total";
            this.colOrderTotal.MinimumWidth = 6;
            this.colOrderTotal.Name = "colOrderTotal";
            this.colOrderTotal.ReadOnly = true;
            // 
            // colOrderStatus
            // 
            this.colOrderStatus.HeaderText = "Status";
            this.colOrderStatus.MinimumWidth = 6;
            this.colOrderStatus.Name = "colOrderStatus";
            this.colOrderStatus.ReadOnly = true;
            // 
            // colViewDetails
            // 
            this.colViewDetails.HeaderText = "Action";
            this.colViewDetails.MinimumWidth = 6;
            this.colViewDetails.Name = "colViewDetails";
            this.colViewDetails.ReadOnly = true;
            this.colViewDetails.Text = "View Details";
            this.colViewDetails.UseColumnTextForButtonValue = true;
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.lblPageTitle.Location = new System.Drawing.Point(22, 15);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(141, 36);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "My Profile";
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(85)))), ((int)(((byte)(130)))));
            this.label2.Location = new System.Drawing.Point(12, 427);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(96, 21);
            this.label2.TabIndex = 5;
            this.label2.Text = "Contact Us:";
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.label3.Location = new System.Drawing.Point(114, 428);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(192, 19);
            this.label3.TabIndex = 5;
            this.label3.Text = "techyshopyadmin@gmail.com";
            // 
            // UserProfile
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.Controls.Add(this.pnlOrders);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.lblPageTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximumSize = new System.Drawing.Size(1366, 720);
            this.Name = "UserProfile";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "User Profile";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.pnlTop.ResumeLayout(false);
            this.pnlAccount.ResumeLayout(false);
            this.pnlAccount.PerformLayout();
            this.pnlAddress.ResumeLayout(false);
            this.pnlAddress.PerformLayout();
            this.pnlSecurity.ResumeLayout(false);
            this.pnlSecurity.PerformLayout();
            this.pnlOrders.ResumeLayout(false);
            this.pnlOrders.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderHistory)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Button btnReturn;
        private System.Windows.Forms.Button btnSelectAddress;
        private System.Windows.Forms.Label lblOldPassword;
        private System.Windows.Forms.Button btnUpdatePassword;
        private System.Windows.Forms.TextBox txtVerify;
        private System.Windows.Forms.LinkLabel lblSendCode;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbSearchFilter;
        private ReaLTaiizor.Controls.ProgressIndicator loadingIndicatorOrderHistory;
        private ReaLTaiizor.Controls.ProgressIndicator loadingIndicator;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
    }
}
