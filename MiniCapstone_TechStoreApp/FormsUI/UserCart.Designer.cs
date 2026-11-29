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
            System.Windows.Forms.Label lblMerchendiseCost;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserCart));
            this.panel3 = new System.Windows.Forms.Panel();
            this.dgvUserCart = new System.Windows.Forms.DataGridView();
            this.CheckItem = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Image = new System.Windows.Forms.DataGridViewImageColumn();
            this.ItemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MinusButton = new System.Windows.Forms.DataGridViewButtonColumn();
            this.ItemQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AddButton = new System.Windows.Forms.DataGridViewButtonColumn();
            this.ItemSubtotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemRemove = new System.Windows.Forms.DataGridViewButtonColumn();
            this.ItemID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.cbPaymentMethod = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lblTotalCost = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblTotalPayment = new System.Windows.Forms.Label();
            this.lblShippingCost = new System.Windows.Forms.Label();
            this.lblItemDiscount = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtUserAddress = new System.Windows.Forms.TextBox();
            this.pnlPaymentDetails = new System.Windows.Forms.Panel();
            this.btnOrder = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnReturn = new ReaLTaiizor.Controls.Button();
            this.btnRemove = new ReaLTaiizor.Controls.Button();
            this.cbSelectAll = new System.Windows.Forms.CheckBox();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label8 = new System.Windows.Forms.Label();
            this.txtCardholderName = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtCardNumber = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.cbExpiryMonth = new System.Windows.Forms.ComboBox();
            this.cbExpiryYear = new System.Windows.Forms.ComboBox();
            lblMerchendiseCost = new System.Windows.Forms.Label();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUserCart)).BeginInit();
            this.panel2.SuspendLayout();
            this.pnlPaymentDetails.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Transparent;
            this.panel3.Controls.Add(this.dgvUserCart);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1013, 624);
            this.panel3.TabIndex = 1;
            // 
            // lblItemDiscount
            // 
            this.dgvUserCart.AllowUserToAddRows = false;
            this.dgvUserCart.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUserCart.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUserCart.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.CheckItem,
            this.Image,
            this.ItemName,
            this.ItemPrice,
            this.MinusButton,
            this.ItemQuantity,
            this.AddButton,
            this.ItemSubtotal,
            this.ItemRemove,
            this.ItemID});
            this.dgvUserCart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUserCart.Location = new System.Drawing.Point(0, 0);
            this.dgvUserCart.Name = "dgvUserCart";
            this.dgvUserCart.RowHeadersWidth = 51;
            this.dgvUserCart.RowTemplate.Height = 24;
            this.dgvUserCart.Size = new System.Drawing.Size(1013, 624);
            this.dgvUserCart.TabIndex = 0;
            // 
            // CheckItem
            // 
            this.CheckItem.FillWeight = 50.43583F;
            this.CheckItem.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.CheckItem.HeaderText = "Check Item";
            this.CheckItem.MinimumWidth = 6;
            this.CheckItem.Name = "CheckItem";
            // 
            // Image
            // 
            this.Image.FillWeight = 88.43583F;
            this.Image.HeaderText = "Item Image";
            this.Image.MinimumWidth = 6;
            this.Image.Name = "Image";
            // 
            // ItemName
            // 
            this.ItemName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ItemName.FillWeight = 88.43583F;
            this.ItemName.HeaderText = "Item Name";
            this.ItemName.MinimumWidth = 6;
            this.ItemName.Name = "ItemName";
            // 
            // ItemPrice
            // 
            this.ItemPrice.FillWeight = 88.43583F;
            this.ItemPrice.HeaderText = "Item Price";
            this.ItemPrice.MinimumWidth = 6;
            this.ItemPrice.Name = "ItemPrice";
            // 
            // MinusButton
            // 
            this.MinusButton.FillWeight = 65F;
            this.MinusButton.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.MinusButton.HeaderText = "Minus Button";
            this.MinusButton.MinimumWidth = 6;
            this.MinusButton.Name = "MinusButton";
            this.MinusButton.Text = "-";
            this.MinusButton.UseColumnTextForButtonValue = true;
            // 
            // ItemQuantity
            // 
            this.ItemQuantity.FillWeight = 65F;
            this.ItemQuantity.HeaderText = "Item Quantity";
            this.ItemQuantity.MinimumWidth = 6;
            this.ItemQuantity.Name = "ItemQuantity";
            // 
            // AddButton
            // 
            this.AddButton.FillWeight = 65F;
            this.AddButton.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.AddButton.HeaderText = "Add Button";
            this.AddButton.MinimumWidth = 6;
            this.AddButton.Name = "AddButton";
            this.AddButton.Text = "+";
            this.AddButton.UseColumnTextForButtonValue = true;
            // 
            // ItemSubtotal
            // 
            this.ItemSubtotal.HeaderText = "Item Subtotal";
            this.ItemSubtotal.MinimumWidth = 6;
            this.ItemSubtotal.Name = "ItemSubtotal";
            // 
            // ItemRemove
            // 
            this.ItemRemove.FillWeight = 65F;
            this.ItemRemove.HeaderText = "Item Remove";
            this.ItemRemove.MinimumWidth = 6;
            this.ItemRemove.Name = "ItemRemove";
            this.ItemRemove.Text = "X";
            // 
            // ItemID
            // 
            this.ItemID.HeaderText = "ItemID";
            this.ItemID.MinimumWidth = 6;
            this.ItemID.Name = "ItemID";
            this.ItemID.Visible = false;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.Highlight;
            this.panel2.Controls.Add(this.panel4);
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
            this.panel2.Size = new System.Drawing.Size(353, 720);
            this.panel2.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label1.Location = new System.Drawing.Point(54, 137);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(193, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Payment Method";
            // 
            // lblTotalPayment
            // 
            this.cbPaymentMethod.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbPaymentMethod.FormattingEnabled = true;
            this.cbPaymentMethod.Items.AddRange(new object[] {
            "Cash"});
            this.cbPaymentMethod.Location = new System.Drawing.Point(54, 169);
            this.cbPaymentMethod.Name = "cbPaymentMethod";
            this.cbPaymentMethod.Size = new System.Drawing.Size(188, 28);
            this.cbPaymentMethod.TabIndex = 1;
            // 
            // label5
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label2.Location = new System.Drawing.Point(8, 40);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(186, 29);
            this.label2.TabIndex = 2;
            this.label2.Text = "Payment Details";
            // 
            // label4
            // 
            this.lblTotalCost.AutoSize = true;
            this.lblTotalCost.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalCost.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblTotalCost.Location = new System.Drawing.Point(35, 69);
            this.lblTotalCost.Name = "lblTotalCost";
            this.lblTotalCost.Size = new System.Drawing.Size(150, 20);
            this.lblTotalCost.TabIndex = 3;
            this.lblTotalCost.Text = "Merchendise Cost:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label3.Location = new System.Drawing.Point(36, 89);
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
            this.label4.Location = new System.Drawing.Point(36, 109);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(118, 20);
            this.label4.TabIndex = 5;
            this.label4.Text = "Shipping Cost:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label5.Location = new System.Drawing.Point(36, 134);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(131, 22);
            this.label5.TabIndex = 6;
            this.label5.Text = "Total Payment:";
            // 
            // label2
            // 
            this.lblTotalPayment.AutoSize = true;
            this.lblTotalPayment.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalPayment.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblTotalPayment.Location = new System.Drawing.Point(206, 134);
            this.lblTotalPayment.Name = "lblTotalPayment";
            this.lblTotalPayment.Size = new System.Drawing.Size(55, 22);
            this.lblTotalPayment.TabIndex = 7;
            this.lblTotalPayment.Text = "00.00";
            // 
            // cbPaymentMethod
            // 
            this.lblShippingCost.AutoSize = true;
            this.lblShippingCost.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblShippingCost.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblShippingCost.Location = new System.Drawing.Point(206, 109);
            this.lblShippingCost.Name = "lblShippingCost";
            this.lblShippingCost.Size = new System.Drawing.Size(49, 20);
            this.lblShippingCost.TabIndex = 8;
            this.lblShippingCost.Text = "00.00";
            // 
            // label1
            // 
            this.lblItemDiscount.AutoSize = true;
            this.lblItemDiscount.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemDiscount.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblItemDiscount.Location = new System.Drawing.Point(206, 89);
            this.lblItemDiscount.Name = "lblItemDiscount";
            this.lblItemDiscount.Size = new System.Drawing.Size(49, 20);
            this.lblItemDiscount.TabIndex = 9;
            this.lblItemDiscount.Text = "00.00";
            // 
            // panel3
            // 
            lblMerchendiseCost.AutoSize = true;
            lblMerchendiseCost.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            lblMerchendiseCost.ForeColor = System.Drawing.SystemColors.ButtonFace;
            lblMerchendiseCost.Location = new System.Drawing.Point(206, 69);
            lblMerchendiseCost.Name = "lblMerchendiseCost";
            lblMerchendiseCost.Size = new System.Drawing.Size(49, 20);
            lblMerchendiseCost.TabIndex = 10;
            lblMerchendiseCost.Text = "00.00";
            // 
            // dgvUserCart
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label6.Location = new System.Drawing.Point(28, 9);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(194, 29);
            this.label6.TabIndex = 11;
            this.label6.Text = "Checkout Details";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label7.Location = new System.Drawing.Point(54, 38);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(160, 25);
            this.label7.TabIndex = 12;
            this.label7.Text = "Delivery Address";
            // 
            // txtUserAddress
            // 
            this.txtUserAddress.Location = new System.Drawing.Point(54, 73);
            this.txtUserAddress.Multiline = true;
            this.txtUserAddress.Name = "txtUserAddress";
            this.txtUserAddress.Size = new System.Drawing.Size(228, 51);
            this.txtUserAddress.TabIndex = 13;
            // 
            // pnlPaymentDetails
            // 
            this.pnlPaymentDetails.BackColor = System.Drawing.SystemColors.Highlight;
            this.pnlPaymentDetails.Controls.Add(this.label2);
            this.pnlPaymentDetails.Controls.Add(this.lblTotalCost);
            this.pnlPaymentDetails.Controls.Add(this.label3);
            this.pnlPaymentDetails.Controls.Add(lblMerchendiseCost);
            this.pnlPaymentDetails.Controls.Add(this.label4);
            this.pnlPaymentDetails.Controls.Add(this.lblItemDiscount);
            this.pnlPaymentDetails.Controls.Add(this.label5);
            this.pnlPaymentDetails.Controls.Add(this.lblShippingCost);
            this.pnlPaymentDetails.Controls.Add(this.lblTotalPayment);
            this.pnlPaymentDetails.Location = new System.Drawing.Point(54, 428);
            this.pnlPaymentDetails.Name = "pnlPaymentDetails";
            this.pnlPaymentDetails.Size = new System.Drawing.Size(269, 196);
            this.pnlPaymentDetails.TabIndex = 1;
            // 
            // btnOrder
            // 
            this.btnOrder.BackColor = System.Drawing.Color.NavajoWhite;
            this.btnOrder.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnOrder.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnOrder.Location = new System.Drawing.Point(0, 666);
            this.btnOrder.Name = "btnOrder";
            this.btnOrder.Size = new System.Drawing.Size(353, 54);
            this.btnOrder.TabIndex = 14;
            this.btnOrder.Text = "Order";
            this.btnOrder.UseVisualStyleBackColor = false;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.Highlight;
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel1.Location = new System.Drawing.Point(1013, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(353, 720);
            this.panel1.TabIndex = 0;
            // 
            // btnReturn
            // 
            this.btnReturn.BackColor = System.Drawing.Color.Transparent;
            this.btnReturn.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(34)))), ((int)(((byte)(37)))));
            this.btnReturn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReturn.EnteredBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(37)))), ((int)(((byte)(37)))));
            this.btnReturn.EnteredColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(34)))), ((int)(((byte)(37)))));
            this.btnReturn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnReturn.Image = ((System.Drawing.Image)(resources.GetObject("btnReturn.Image")));
            this.btnReturn.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReturn.InactiveColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnReturn.Location = new System.Drawing.Point(785, 643);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.PressedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(37)))), ((int)(((byte)(37)))));
            this.btnReturn.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(37)))), ((int)(((byte)(37)))));
            this.btnReturn.Size = new System.Drawing.Size(222, 55);
            this.btnReturn.TabIndex = 9;
            this.btnReturn.Text = "   Return";
            this.btnReturn.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // btnRemove
            // 
            this.btnRemove.BackColor = System.Drawing.Color.Transparent;
            this.btnRemove.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(34)))), ((int)(((byte)(37)))));
            this.btnRemove.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemove.EnteredBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(37)))), ((int)(((byte)(37)))));
            this.btnRemove.EnteredColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(34)))), ((int)(((byte)(37)))));
            this.btnRemove.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnRemove.Image = ((System.Drawing.Image)(resources.GetObject("btnRemove.Image")));
            this.btnRemove.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRemove.InactiveColor = System.Drawing.SystemColors.AppWorkspace;
            this.btnRemove.Location = new System.Drawing.Point(180, 643);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.PressedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(37)))), ((int)(((byte)(37)))));
            this.btnRemove.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(37)))), ((int)(((byte)(37)))));
            this.btnRemove.Size = new System.Drawing.Size(222, 55);
            this.btnRemove.TabIndex = 10;
            this.btnRemove.Text = "  Remove Selected";
            this.btnRemove.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // cbSelectAll
            // 
            this.cbSelectAll.AutoSize = true;
            this.cbSelectAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbSelectAll.Location = new System.Drawing.Point(21, 659);
            this.cbSelectAll.Name = "cbSelectAll";
            this.cbSelectAll.Size = new System.Drawing.Size(90, 22);
            this.cbSelectAll.TabIndex = 11;
            this.cbSelectAll.Text = "Select All";
            this.cbSelectAll.UseVisualStyleBackColor = true;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.SystemColors.Highlight;
            this.panel4.Controls.Add(this.cbExpiryYear);
            this.panel4.Controls.Add(this.cbExpiryMonth);
            this.panel4.Controls.Add(this.label10);
            this.panel4.Controls.Add(this.txtCardNumber);
            this.panel4.Controls.Add(this.label9);
            this.panel4.Controls.Add(this.txtCardholderName);
            this.panel4.Controls.Add(this.label8);
            this.panel4.Location = new System.Drawing.Point(54, 226);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(269, 196);
            this.panel4.TabIndex = 11;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label8.Location = new System.Drawing.Point(8, 5);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(211, 29);
            this.label8.TabIndex = 2;
            this.label8.Text = "Cardholder Name ";
            // 
            // txtCardholderName
            // 
            this.txtCardholderName.Location = new System.Drawing.Point(13, 37);
            this.txtCardholderName.Name = "txtCardholderName";
            this.txtCardholderName.Size = new System.Drawing.Size(242, 22);
            this.txtCardholderName.TabIndex = 15;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label9.Location = new System.Drawing.Point(8, 72);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(164, 29);
            this.label9.TabIndex = 16;
            this.label9.Text = "Card Number ";
            // 
            // txtCardNumber
            // 
            this.txtCardNumber.Location = new System.Drawing.Point(13, 104);
            this.txtCardNumber.Name = "txtCardNumber";
            this.txtCardNumber.Size = new System.Drawing.Size(242, 22);
            this.txtCardNumber.TabIndex = 17;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label10.Location = new System.Drawing.Point(8, 129);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(151, 25);
            this.label10.TabIndex = 18;
            this.label10.Text = "Expiry (MM/YY)";
            // 
            // cbExpiryMonth
            // 
            this.cbExpiryMonth.FormattingEnabled = true;
            this.cbExpiryMonth.Location = new System.Drawing.Point(13, 157);
            this.cbExpiryMonth.Name = "cbExpiryMonth";
            this.cbExpiryMonth.Size = new System.Drawing.Size(49, 24);
            this.cbExpiryMonth.TabIndex = 19;
            // 
            // cbExpiryYear
            // 
            this.cbExpiryYear.FormattingEnabled = true;
            this.cbExpiryYear.Location = new System.Drawing.Point(68, 157);
            this.cbExpiryYear.Name = "cbExpiryYear";
            this.cbExpiryYear.Size = new System.Drawing.Size(49, 24);
            this.cbExpiryYear.TabIndex = 20;
            // 
            // UserCart
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1366, 720);
            this.Controls.Add(this.cbSelectAll);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.btnReturn);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MaximumSize = new System.Drawing.Size(1366, 720);
            this.Name = "UserCart";
            this.Text = "UserCart";
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUserCart)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.pnlPaymentDetails.ResumeLayout(false);
            this.pnlPaymentDetails.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.DataGridView dgvUserCart;
        private System.Windows.Forms.DataGridViewCheckBoxColumn CheckItem;
        private System.Windows.Forms.DataGridViewImageColumn Image;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemName;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemPrice;
        private System.Windows.Forms.DataGridViewButtonColumn MinusButton;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemQuantity;
        private System.Windows.Forms.DataGridViewButtonColumn AddButton;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemSubtotal;
        private System.Windows.Forms.DataGridViewButtonColumn ItemRemove;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemID;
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
        private ReaLTaiizor.Controls.Button btnReturn;
        private ReaLTaiizor.Controls.Button btnRemove;
        private System.Windows.Forms.CheckBox cbSelectAll;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtCardNumber;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtCardholderName;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cbExpiryMonth;
        private System.Windows.Forms.ComboBox cbExpiryYear;
    }
}