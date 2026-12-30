namespace MiniCapstone_TechStoreApp
{
    partial class UserCart
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserCart));
            this.panel3 = new System.Windows.Forms.Panel();
            this.loadingIndicatorUserCart = new ReaLTaiizor.Controls.ProgressIndicator();
            this.dgvUserCart = new System.Windows.Forms.DataGridView();
            this.CheckItem = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Image = new System.Windows.Forms.DataGridViewImageColumn();
            this.ItemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MinusButton = new System.Windows.Forms.DataGridViewButtonColumn();
            this.ItemQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AddButton = new System.Windows.Forms.DataGridViewButtonColumn();
            this.ItemSubtotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel4 = new System.Windows.Forms.Panel();
            this.lblUserCart = new System.Windows.Forms.Label();
            this.txtSearchCart = new System.Windows.Forms.TextBox();
            this.panel5 = new System.Windows.Forms.Panel();
            this.btnRemove = new ReaLTaiizor.Controls.Button();
            this.btnReturn = new ReaLTaiizor.Controls.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dungeonLabel6 = new ReaLTaiizor.Controls.DungeonLabel();
            this.btnSelectAddress = new System.Windows.Forms.Button();
            this.btnSaveAddress = new System.Windows.Forms.Button();
            this.pnlCardPayment = new System.Windows.Forms.Panel();
            this.lblChracterLimitCVV = new ReaLTaiizor.Controls.DungeonLabel();
            this.lblCharacterLimitCardholderName = new ReaLTaiizor.Controls.DungeonLabel();
            this.lblCharacterLimitCardNumber = new ReaLTaiizor.Controls.DungeonLabel();
            this.dungeonLabel4 = new ReaLTaiizor.Controls.DungeonLabel();
            this.dungeonLabel3 = new ReaLTaiizor.Controls.DungeonLabel();
            this.dungeonLabel2 = new ReaLTaiizor.Controls.DungeonLabel();
            this.dungeonLabel1 = new ReaLTaiizor.Controls.DungeonLabel();
            this.txtCVV = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.cbExpiryYear = new System.Windows.Forms.ComboBox();
            this.cbExpiryMonth = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtCardNumber = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtCardholderName = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.btnOrder = new System.Windows.Forms.Button();
            this.pnlPaymentDetails = new System.Windows.Forms.Panel();
            this.lblMerchendiseCost = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblTotalCost = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblItemDiscount = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblShippingCost = new System.Windows.Forms.Label();
            this.lblTotalPayment = new System.Windows.Forms.Label();
            this.txtUserAddress = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.cbPaymentMethod = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUserCart)).BeginInit();
            this.panel4.SuspendLayout();
            this.panel5.SuspendLayout();
            this.panel2.SuspendLayout();
            this.pnlCardPayment.SuspendLayout();
            this.pnlPaymentDetails.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Transparent;
            this.panel3.Controls.Add(this.loadingIndicatorUserCart);
            this.panel3.Controls.Add(this.dgvUserCart);
            this.panel3.Controls.Add(this.panel4);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(671, 585);
            this.panel3.TabIndex = 1;
            // 
            // loadingIndicatorUserCart
            // 
            this.loadingIndicatorUserCart.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.loadingIndicatorUserCart.BackColor = System.Drawing.SystemColors.Control;
            this.loadingIndicatorUserCart.Location = new System.Drawing.Point(254, 189);
            this.loadingIndicatorUserCart.MinimumSize = new System.Drawing.Size(50, 50);
            this.loadingIndicatorUserCart.Name = "loadingIndicatorUserCart";
            this.loadingIndicatorUserCart.P_AnimationColor = System.Drawing.Color.DimGray;
            this.loadingIndicatorUserCart.P_AnimationSpeed = 100;
            this.loadingIndicatorUserCart.P_BaseColor = System.Drawing.Color.DarkGray;
            this.loadingIndicatorUserCart.Size = new System.Drawing.Size(114, 114);
            this.loadingIndicatorUserCart.TabIndex = 33;
            this.loadingIndicatorUserCart.Text = "progressIndicator1";
            this.loadingIndicatorUserCart.Visible = false;
            // 
            // dgvUserCart
            // 
            this.dgvUserCart.AllowUserToAddRows = false;
            this.dgvUserCart.AllowUserToResizeColumns = false;
            this.dgvUserCart.AllowUserToResizeRows = false;
            this.dgvUserCart.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUserCart.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvUserCart.ColumnHeadersHeight = 36;
            this.dgvUserCart.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvUserCart.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.CheckItem,
            this.Image,
            this.ItemName,
            this.ItemPrice,
            this.MinusButton,
            this.ItemQuantity,
            this.AddButton,
            this.ItemSubtotal,
            this.ItemID});
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle6.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvUserCart.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgvUserCart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUserCart.Location = new System.Drawing.Point(0, 52);
            this.dgvUserCart.Name = "dgvUserCart";
            this.dgvUserCart.RowHeadersVisible = false;
            this.dgvUserCart.RowHeadersWidth = 51;
            this.dgvUserCart.RowTemplate.Height = 64;
            this.dgvUserCart.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvUserCart.Size = new System.Drawing.Size(671, 533);
            this.dgvUserCart.TabIndex = 0;
            // 
            // CheckItem
            // 
            this.CheckItem.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.CheckItem.FillWeight = 144.544F;
            this.CheckItem.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.CheckItem.HeaderText = "";
            this.CheckItem.MinimumWidth = 6;
            this.CheckItem.Name = "CheckItem";
            this.CheckItem.Width = 40;
            // 
            // Image
            // 
            this.Image.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Image.FillWeight = 271.0201F;
            this.Image.HeaderText = "Image";
            this.Image.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom;
            this.Image.MinimumWidth = 6;
            this.Image.Name = "Image";
            this.Image.ReadOnly = true;
            this.Image.Width = 75;
            // 
            // ItemName
            // 
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.ItemName.DefaultCellStyle = dataGridViewCellStyle1;
            this.ItemName.FillWeight = 42.85786F;
            this.ItemName.HeaderText = "Item Name";
            this.ItemName.MinimumWidth = 160;
            this.ItemName.Name = "ItemName";
            this.ItemName.ReadOnly = true;
            // 
            // ItemPrice
            // 
            this.ItemPrice.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.ItemPrice.DefaultCellStyle = dataGridViewCellStyle2;
            this.ItemPrice.FillWeight = 42.85786F;
            this.ItemPrice.HeaderText = "Item Price";
            this.ItemPrice.MinimumWidth = 6;
            this.ItemPrice.Name = "ItemPrice";
            this.ItemPrice.ReadOnly = true;
            this.ItemPrice.Width = 105;
            // 
            // MinusButton
            // 
            this.MinusButton.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.MinusButton.FillWeight = 31.50036F;
            this.MinusButton.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.MinusButton.HeaderText = "";
            this.MinusButton.MinimumWidth = 6;
            this.MinusButton.Name = "MinusButton";
            this.MinusButton.Text = "-";
            this.MinusButton.UseColumnTextForButtonValue = true;
            this.MinusButton.Width = 45;
            // 
            // ItemQuantity
            // 
            this.ItemQuantity.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.ItemQuantity.DefaultCellStyle = dataGridViewCellStyle3;
            this.ItemQuantity.FillWeight = 31.50036F;
            this.ItemQuantity.HeaderText = "QTY";
            this.ItemQuantity.MinimumWidth = 6;
            this.ItemQuantity.Name = "ItemQuantity";
            this.ItemQuantity.ReadOnly = true;
            this.ItemQuantity.Width = 55;
            // 
            // AddButton
            // 
            this.AddButton.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.AddButton.FillWeight = 31.50036F;
            this.AddButton.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.AddButton.HeaderText = "";
            this.AddButton.MinimumWidth = 6;
            this.AddButton.Name = "AddButton";
            this.AddButton.Text = "+";
            this.AddButton.UseColumnTextForButtonValue = true;
            this.AddButton.Width = 45;
            // 
            // ItemSubtotal
            // 
            this.ItemSubtotal.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.ItemSubtotal.DefaultCellStyle = dataGridViewCellStyle4;
            this.ItemSubtotal.FillWeight = 48.4621F;
            this.ItemSubtotal.HeaderText = "Subtotal";
            this.ItemSubtotal.MinimumWidth = 6;
            this.ItemSubtotal.Name = "ItemSubtotal";
            this.ItemSubtotal.ReadOnly = true;
            this.ItemSubtotal.Width = 105;
            // 
            // ItemID
            // 
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.ItemID.DefaultCellStyle = dataGridViewCellStyle5;
            this.ItemID.HeaderText = "ItemID";
            this.ItemID.MinimumWidth = 6;
            this.ItemID.Name = "ItemID";
            this.ItemID.ReadOnly = true;
            this.ItemID.Visible = false;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.lblUserCart);
            this.panel4.Controls.Add(this.txtSearchCart);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel4.Location = new System.Drawing.Point(0, 0);
            this.panel4.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(671, 52);
            this.panel4.TabIndex = 1;
            // 
            // lblUserCart
            // 
            this.lblUserCart.AutoSize = true;
            this.lblUserCart.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblUserCart.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.lblUserCart.Location = new System.Drawing.Point(8, 12);
            this.lblUserCart.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblUserCart.Name = "lblUserCart";
            this.lblUserCart.Size = new System.Drawing.Size(52, 28);
            this.lblUserCart.TabIndex = 2;
            this.lblUserCart.Text = "Cart";
            // 
            // txtSearchCart
            // 
            this.txtSearchCart.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearchCart.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSearchCart.Location = new System.Drawing.Point(404, 15);
            this.txtSearchCart.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtSearchCart.MaxLength = 100;
            this.txtSearchCart.Name = "txtSearchCart";
            this.txtSearchCart.Size = new System.Drawing.Size(265, 23);
            this.txtSearchCart.TabIndex = 3;
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.btnRemove);
            this.panel5.Controls.Add(this.btnReturn);
            this.panel5.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel5.Location = new System.Drawing.Point(0, 544);
            this.panel5.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(671, 41);
            this.panel5.TabIndex = 12;
            // 
            // btnRemove
            // 
            this.btnRemove.BackColor = System.Drawing.Color.Transparent;
            this.btnRemove.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(34)))), ((int)(((byte)(37)))));
            this.btnRemove.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemove.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnRemove.EnteredBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(37)))), ((int)(((byte)(37)))));
            this.btnRemove.EnteredColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(34)))), ((int)(((byte)(37)))));
            this.btnRemove.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnRemove.Image = ((System.Drawing.Image)(resources.GetObject("btnRemove.Image")));
            this.btnRemove.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRemove.InactiveColor = System.Drawing.SystemColors.AppWorkspace;
            this.btnRemove.Location = new System.Drawing.Point(0, 0);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.PressedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(37)))), ((int)(((byte)(37)))));
            this.btnRemove.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(37)))), ((int)(((byte)(37)))));
            this.btnRemove.Size = new System.Drawing.Size(206, 41);
            this.btnRemove.TabIndex = 12;
            this.btnRemove.Text = "     Remove Selected";
            this.btnRemove.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // btnReturn
            // 
            this.btnReturn.BackColor = System.Drawing.Color.Transparent;
            this.btnReturn.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(34)))), ((int)(((byte)(37)))));
            this.btnReturn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReturn.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnReturn.EnteredBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(37)))), ((int)(((byte)(37)))));
            this.btnReturn.EnteredColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(34)))), ((int)(((byte)(37)))));
            this.btnReturn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnReturn.Image = ((System.Drawing.Image)(resources.GetObject("btnReturn.Image")));
            this.btnReturn.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReturn.InactiveColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnReturn.Location = new System.Drawing.Point(465, 0);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.PressedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(37)))), ((int)(((byte)(37)))));
            this.btnReturn.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(37)))), ((int)(((byte)(37)))));
            this.btnReturn.Size = new System.Drawing.Size(206, 41);
            this.btnReturn.TabIndex = 11;
            this.btnReturn.Text = "   Return";
            this.btnReturn.TextAlignment = System.Drawing.StringAlignment.Center;
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.Highlight;
            this.panel2.Controls.Add(this.dungeonLabel6);
            this.panel2.Controls.Add(this.btnSelectAddress);
            this.panel2.Controls.Add(this.btnSaveAddress);
            this.panel2.Controls.Add(this.pnlCardPayment);
            this.panel2.Controls.Add(this.btnOrder);
            this.panel2.Controls.Add(this.pnlPaymentDetails);
            this.panel2.Controls.Add(this.txtUserAddress);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.cbPaymentMethod);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(353, 585);
            this.panel2.TabIndex = 1;
            // 
            // dungeonLabel6
            // 
            this.dungeonLabel6.AutoSize = true;
            this.dungeonLabel6.BackColor = System.Drawing.Color.Transparent;
            this.dungeonLabel6.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dungeonLabel6.ForeColor = System.Drawing.Color.Red;
            this.dungeonLabel6.Location = new System.Drawing.Point(179, 27);
            this.dungeonLabel6.Name = "dungeonLabel6";
            this.dungeonLabel6.Size = new System.Drawing.Size(16, 20);
            this.dungeonLabel6.TabIndex = 21;
            this.dungeonLabel6.Text = "*";
            // 
            // btnSelectAddress
            // 
            this.btnSelectAddress.Location = new System.Drawing.Point(179, 109);
            this.btnSelectAddress.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnSelectAddress.Name = "btnSelectAddress";
            this.btnSelectAddress.Size = new System.Drawing.Size(102, 26);
            this.btnSelectAddress.TabIndex = 16;
            this.btnSelectAddress.Text = "Select Address";
            this.btnSelectAddress.UseVisualStyleBackColor = true;
            this.btnSelectAddress.Click += new System.EventHandler(this.btnSelectAddress_Click);
            // 
            // btnSaveAddress
            // 
            this.btnSaveAddress.Location = new System.Drawing.Point(54, 110);
            this.btnSaveAddress.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnSaveAddress.Name = "btnSaveAddress";
            this.btnSaveAddress.Size = new System.Drawing.Size(102, 26);
            this.btnSaveAddress.TabIndex = 15;
            this.btnSaveAddress.Text = "Use save address";
            this.btnSaveAddress.UseVisualStyleBackColor = true;
            this.btnSaveAddress.Click += new System.EventHandler(this.btnSaveAddress_Click);
            // 
            // pnlCardPayment
            // 
            this.pnlCardPayment.BackColor = System.Drawing.SystemColors.Highlight;
            this.pnlCardPayment.Controls.Add(this.lblChracterLimitCVV);
            this.pnlCardPayment.Controls.Add(this.lblCharacterLimitCardholderName);
            this.pnlCardPayment.Controls.Add(this.lblCharacterLimitCardNumber);
            this.pnlCardPayment.Controls.Add(this.dungeonLabel4);
            this.pnlCardPayment.Controls.Add(this.dungeonLabel3);
            this.pnlCardPayment.Controls.Add(this.dungeonLabel2);
            this.pnlCardPayment.Controls.Add(this.dungeonLabel1);
            this.pnlCardPayment.Controls.Add(this.txtCVV);
            this.pnlCardPayment.Controls.Add(this.label11);
            this.pnlCardPayment.Controls.Add(this.cbExpiryYear);
            this.pnlCardPayment.Controls.Add(this.cbExpiryMonth);
            this.pnlCardPayment.Controls.Add(this.label10);
            this.pnlCardPayment.Controls.Add(this.txtCardNumber);
            this.pnlCardPayment.Controls.Add(this.label9);
            this.pnlCardPayment.Controls.Add(this.txtCardholderName);
            this.pnlCardPayment.Controls.Add(this.label8);
            this.pnlCardPayment.Location = new System.Drawing.Point(4, 197);
            this.pnlCardPayment.Name = "pnlCardPayment";
            this.pnlCardPayment.Size = new System.Drawing.Size(344, 215);
            this.pnlCardPayment.TabIndex = 11;
            this.pnlCardPayment.Visible = false;
            // 
            // lblChracterLimitCVV
            // 
            this.lblChracterLimitCVV.AutoSize = true;
            this.lblChracterLimitCVV.BackColor = System.Drawing.Color.Transparent;
            this.lblChracterLimitCVV.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChracterLimitCVV.ForeColor = System.Drawing.Color.DarkRed;
            this.lblChracterLimitCVV.Location = new System.Drawing.Point(172, 189);
            this.lblChracterLimitCVV.Name = "lblChracterLimitCVV";
            this.lblChracterLimitCVV.Size = new System.Drawing.Size(174, 15);
            this.lblChracterLimitCVV.TabIndex = 32;
            this.lblChracterLimitCVV.Text = "CVV/CVC can\'t exceed 4 digits";
            this.lblChracterLimitCVV.Visible = false;
            // 
            // lblCharacterLimitCardholderName
            // 
            this.lblCharacterLimitCardholderName.AutoSize = true;
            this.lblCharacterLimitCardholderName.BackColor = System.Drawing.Color.Transparent;
            this.lblCharacterLimitCardholderName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCharacterLimitCardholderName.ForeColor = System.Drawing.Color.DarkRed;
            this.lblCharacterLimitCardholderName.Location = new System.Drawing.Point(12, 53);
            this.lblCharacterLimitCardholderName.Name = "lblCharacterLimitCardholderName";
            this.lblCharacterLimitCardholderName.Size = new System.Drawing.Size(277, 15);
            this.lblCharacterLimitCardholderName.TabIndex = 31;
            this.lblCharacterLimitCardholderName.Text = "Cardholder name must not exceed 50 characters";
            this.lblCharacterLimitCardholderName.Visible = false;
            // 
            // lblCharacterLimitCardNumber
            // 
            this.lblCharacterLimitCardNumber.AutoSize = true;
            this.lblCharacterLimitCardNumber.BackColor = System.Drawing.Color.Transparent;
            this.lblCharacterLimitCardNumber.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCharacterLimitCardNumber.ForeColor = System.Drawing.Color.DarkRed;
            this.lblCharacterLimitCardNumber.Location = new System.Drawing.Point(15, 124);
            this.lblCharacterLimitCardNumber.Name = "lblCharacterLimitCardNumber";
            this.lblCharacterLimitCardNumber.Size = new System.Drawing.Size(160, 15);
            this.lblCharacterLimitCardNumber.TabIndex = 30;
            this.lblCharacterLimitCardNumber.Text = "Must be 13 to 19 digits only";
            this.lblCharacterLimitCardNumber.Visible = false;
            // 
            // dungeonLabel4
            // 
            this.dungeonLabel4.AutoSize = true;
            this.dungeonLabel4.BackColor = System.Drawing.Color.Transparent;
            this.dungeonLabel4.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dungeonLabel4.ForeColor = System.Drawing.Color.Red;
            this.dungeonLabel4.Location = new System.Drawing.Point(242, 144);
            this.dungeonLabel4.Name = "dungeonLabel4";
            this.dungeonLabel4.Size = new System.Drawing.Size(16, 20);
            this.dungeonLabel4.TabIndex = 29;
            this.dungeonLabel4.Text = "*";
            // 
            // dungeonLabel3
            // 
            this.dungeonLabel3.AutoSize = true;
            this.dungeonLabel3.BackColor = System.Drawing.Color.Transparent;
            this.dungeonLabel3.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dungeonLabel3.ForeColor = System.Drawing.Color.Red;
            this.dungeonLabel3.Location = new System.Drawing.Point(117, 141);
            this.dungeonLabel3.Name = "dungeonLabel3";
            this.dungeonLabel3.Size = new System.Drawing.Size(16, 20);
            this.dungeonLabel3.TabIndex = 28;
            this.dungeonLabel3.Text = "*";
            // 
            // dungeonLabel2
            // 
            this.dungeonLabel2.AutoSize = true;
            this.dungeonLabel2.BackColor = System.Drawing.Color.Transparent;
            this.dungeonLabel2.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dungeonLabel2.ForeColor = System.Drawing.Color.Red;
            this.dungeonLabel2.Location = new System.Drawing.Point(128, 75);
            this.dungeonLabel2.Name = "dungeonLabel2";
            this.dungeonLabel2.Size = new System.Drawing.Size(16, 20);
            this.dungeonLabel2.TabIndex = 27;
            this.dungeonLabel2.Text = "*";
            // 
            // dungeonLabel1
            // 
            this.dungeonLabel1.AutoSize = true;
            this.dungeonLabel1.BackColor = System.Drawing.Color.Transparent;
            this.dungeonLabel1.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dungeonLabel1.ForeColor = System.Drawing.Color.Red;
            this.dungeonLabel1.Location = new System.Drawing.Point(161, 5);
            this.dungeonLabel1.Name = "dungeonLabel1";
            this.dungeonLabel1.Size = new System.Drawing.Size(16, 20);
            this.dungeonLabel1.TabIndex = 26;
            this.dungeonLabel1.Text = "*";
            // 
            // txtCVV
            // 
            this.txtCVV.Location = new System.Drawing.Point(172, 168);
            this.txtCVV.MaxLength = 4;
            this.txtCVV.Name = "txtCVV";
            this.txtCVV.Size = new System.Drawing.Size(60, 20);
            this.txtCVV.TabIndex = 22;
            this.txtCVV.UseSystemPasswordChar = true;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label11.Location = new System.Drawing.Point(166, 146);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(79, 20);
            this.label11.TabIndex = 21;
            this.label11.Text = "CVV/CVC";
            // 
            // cbExpiryYear
            // 
            this.cbExpiryYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbExpiryYear.FormattingEnabled = true;
            this.cbExpiryYear.Location = new System.Drawing.Point(70, 167);
            this.cbExpiryYear.Name = "cbExpiryYear";
            this.cbExpiryYear.Size = new System.Drawing.Size(49, 21);
            this.cbExpiryYear.TabIndex = 20;
            // 
            // cbExpiryMonth
            // 
            this.cbExpiryMonth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbExpiryMonth.FormattingEnabled = true;
            this.cbExpiryMonth.Location = new System.Drawing.Point(15, 167);
            this.cbExpiryMonth.Name = "cbExpiryMonth";
            this.cbExpiryMonth.Size = new System.Drawing.Size(49, 21);
            this.cbExpiryMonth.TabIndex = 19;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label10.Location = new System.Drawing.Point(6, 143);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(117, 20);
            this.label10.TabIndex = 18;
            this.label10.Text = "Expiry (MM/YY)";
            // 
            // txtCardNumber
            // 
            this.txtCardNumber.Location = new System.Drawing.Point(15, 102);
            this.txtCardNumber.MaxLength = 22;
            this.txtCardNumber.Name = "txtCardNumber";
            this.txtCardNumber.Size = new System.Drawing.Size(263, 20);
            this.txtCardNumber.TabIndex = 17;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label9.Location = new System.Drawing.Point(6, 75);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(129, 24);
            this.label9.TabIndex = 16;
            this.label9.Text = "Card Number ";
            // 
            // txtCardholderName
            // 
            this.txtCardholderName.Location = new System.Drawing.Point(15, 32);
            this.txtCardholderName.MaxLength = 50;
            this.txtCardholderName.Name = "txtCardholderName";
            this.txtCardholderName.Size = new System.Drawing.Size(263, 20);
            this.txtCardholderName.TabIndex = 15;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label8.Location = new System.Drawing.Point(6, 5);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(165, 24);
            this.label8.TabIndex = 2;
            this.label8.Text = "Cardholder Name ";
            // 
            // btnOrder
            // 
            this.btnOrder.BackColor = System.Drawing.Color.NavajoWhite;
            this.btnOrder.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnOrder.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnOrder.Location = new System.Drawing.Point(0, 531);
            this.btnOrder.Name = "btnOrder";
            this.btnOrder.Size = new System.Drawing.Size(353, 54);
            this.btnOrder.TabIndex = 14;
            this.btnOrder.Text = "Order";
            this.btnOrder.UseVisualStyleBackColor = false;
            // 
            // pnlPaymentDetails
            // 
            this.pnlPaymentDetails.BackColor = System.Drawing.SystemColors.Highlight;
            this.pnlPaymentDetails.Controls.Add(this.lblMerchendiseCost);
            this.pnlPaymentDetails.Controls.Add(this.label2);
            this.pnlPaymentDetails.Controls.Add(this.lblTotalCost);
            this.pnlPaymentDetails.Controls.Add(this.label3);
            this.pnlPaymentDetails.Controls.Add(this.label4);
            this.pnlPaymentDetails.Controls.Add(this.lblItemDiscount);
            this.pnlPaymentDetails.Controls.Add(this.label5);
            this.pnlPaymentDetails.Controls.Add(this.lblShippingCost);
            this.pnlPaymentDetails.Controls.Add(this.lblTotalPayment);
            this.pnlPaymentDetails.Location = new System.Drawing.Point(4, 418);
            this.pnlPaymentDetails.Name = "pnlPaymentDetails";
            this.pnlPaymentDetails.Size = new System.Drawing.Size(344, 110);
            this.pnlPaymentDetails.TabIndex = 1;
            // 
            // lblMerchendiseCost
            // 
            this.lblMerchendiseCost.AutoSize = true;
            this.lblMerchendiseCost.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMerchendiseCost.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblMerchendiseCost.Location = new System.Drawing.Point(236, 23);
            this.lblMerchendiseCost.Name = "lblMerchendiseCost";
            this.lblMerchendiseCost.Size = new System.Drawing.Size(44, 17);
            this.lblMerchendiseCost.TabIndex = 10;
            this.lblMerchendiseCost.Text = "00.00";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label2.Location = new System.Drawing.Point(68, -1);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(143, 24);
            this.label2.TabIndex = 2;
            this.label2.Text = "Payment Details";
            // 
            // lblTotalCost
            // 
            this.lblTotalCost.AutoSize = true;
            this.lblTotalCost.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalCost.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblTotalCost.Location = new System.Drawing.Point(94, 23);
            this.lblTotalCost.Name = "lblTotalCost";
            this.lblTotalCost.Size = new System.Drawing.Size(125, 17);
            this.lblTotalCost.TabIndex = 3;
            this.lblTotalCost.Text = "Merchendise Cost:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label3.Location = new System.Drawing.Point(95, 43);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(97, 17);
            this.label3.TabIndex = 4;
            this.label3.Text = "Item Discount:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label4.Location = new System.Drawing.Point(95, 63);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(99, 17);
            this.label4.TabIndex = 5;
            this.label4.Text = "Shipping Cost:";
            // 
            // lblItemDiscount
            // 
            this.lblItemDiscount.AutoSize = true;
            this.lblItemDiscount.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemDiscount.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblItemDiscount.Location = new System.Drawing.Point(236, 43);
            this.lblItemDiscount.Name = "lblItemDiscount";
            this.lblItemDiscount.Size = new System.Drawing.Size(44, 17);
            this.lblItemDiscount.TabIndex = 9;
            this.lblItemDiscount.Text = "00.00";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label5.Location = new System.Drawing.Point(95, 88);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(107, 18);
            this.label5.TabIndex = 6;
            this.label5.Text = "Total Payment:";
            // 
            // lblShippingCost
            // 
            this.lblShippingCost.AutoSize = true;
            this.lblShippingCost.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblShippingCost.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblShippingCost.Location = new System.Drawing.Point(236, 63);
            this.lblShippingCost.Name = "lblShippingCost";
            this.lblShippingCost.Size = new System.Drawing.Size(52, 17);
            this.lblShippingCost.TabIndex = 8;
            this.lblShippingCost.Text = "300.00";
            // 
            // lblTotalPayment
            // 
            this.lblTotalPayment.AutoSize = true;
            this.lblTotalPayment.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalPayment.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblTotalPayment.Location = new System.Drawing.Point(236, 88);
            this.lblTotalPayment.Name = "lblTotalPayment";
            this.lblTotalPayment.Size = new System.Drawing.Size(44, 18);
            this.lblTotalPayment.TabIndex = 7;
            this.lblTotalPayment.Text = "00.00";
            // 
            // txtUserAddress
            // 
            this.txtUserAddress.BackColor = System.Drawing.Color.White;
            this.txtUserAddress.ForeColor = System.Drawing.Color.Black;
            this.txtUserAddress.Location = new System.Drawing.Point(54, 54);
            this.txtUserAddress.Multiline = true;
            this.txtUserAddress.Name = "txtUserAddress";
            this.txtUserAddress.ReadOnly = true;
            this.txtUserAddress.Size = new System.Drawing.Size(228, 51);
            this.txtUserAddress.TabIndex = 13;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label7.Location = new System.Drawing.Point(54, 29);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(127, 20);
            this.label7.TabIndex = 12;
            this.label7.Text = "Delivery Address";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label6.Location = new System.Drawing.Point(28, 2);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(150, 24);
            this.label6.TabIndex = 11;
            this.label6.Text = "Checkout Details";
            // 
            // cbPaymentMethod
            // 
            this.cbPaymentMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPaymentMethod.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbPaymentMethod.FormattingEnabled = true;
            this.cbPaymentMethod.Items.AddRange(new object[] {
            "Cash"});
            this.cbPaymentMethod.Location = new System.Drawing.Point(54, 169);
            this.cbPaymentMethod.Name = "cbPaymentMethod";
            this.cbPaymentMethod.Size = new System.Drawing.Size(188, 25);
            this.cbPaymentMethod.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label1.Location = new System.Drawing.Point(54, 139);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(152, 24);
            this.label1.TabIndex = 0;
            this.label1.Text = "Payment Method";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.Highlight;
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel1.Location = new System.Drawing.Point(671, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(353, 585);
            this.panel1.TabIndex = 0;
            // 
            // UserCart
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1024, 585);
            this.Controls.Add(this.panel5);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MaximumSize = new System.Drawing.Size(1366, 720);
            this.Name = "UserCart";
            this.Text = "UserCart";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUserCart)).EndInit();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.pnlCardPayment.ResumeLayout(false);
            this.pnlCardPayment.PerformLayout();
            this.pnlPaymentDetails.ResumeLayout(false);
            this.pnlPaymentDetails.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.DataGridView dgvUserCart;
        private System.Windows.Forms.Panel pnlPaymentDetails;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TextBox txtUserAddress;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblItemDiscount;
        private System.Windows.Forms.Label lblShippingCost;
        private System.Windows.Forms.Label lblTotalPayment;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblTotalCost;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbPaymentMethod;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnOrder;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel pnlCardPayment;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtCardNumber;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtCardholderName;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cbExpiryMonth;
        private System.Windows.Forms.ComboBox cbExpiryYear;
        private System.Windows.Forms.Button btnSaveAddress;
        private System.Windows.Forms.Panel panel5;
        private ReaLTaiizor.Controls.Button btnReturn;
        private ReaLTaiizor.Controls.Button btnRemove;
        private System.Windows.Forms.Label lblMerchendiseCost;
        private System.Windows.Forms.TextBox txtCVV;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button btnSelectAddress;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.TextBox txtSearchCart;
        private System.Windows.Forms.Label lblUserCart;
        private System.Windows.Forms.DataGridViewCheckBoxColumn CheckItem;
        private System.Windows.Forms.DataGridViewImageColumn Image;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemName;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemPrice;
        private System.Windows.Forms.DataGridViewButtonColumn MinusButton;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemQuantity;
        private System.Windows.Forms.DataGridViewButtonColumn AddButton;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemSubtotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemID;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel6;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel4;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel3;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel2;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel1;
        private ReaLTaiizor.Controls.DungeonLabel lblCharacterLimitCardNumber;
        private ReaLTaiizor.Controls.DungeonLabel lblCharacterLimitCardholderName;
        private ReaLTaiizor.Controls.DungeonLabel lblChracterLimitCVV;
        private ReaLTaiizor.Controls.ProgressIndicator loadingIndicatorUserCart;
    }
}