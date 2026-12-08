namespace MiniCapstone_TechStoreApp.FormsUI
{
    partial class AdminDiscountContent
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
            this.pnlHeader = new ReaLTaiizor.Controls.Panel();
            this.lblHeaderSubtitle = new System.Windows.Forms.Label();
            this.pbIcon = new System.Windows.Forms.PictureBox();
            this.lblDiscountManagement = new System.Windows.Forms.Label();
            this.lblDiscountDetails = new System.Windows.Forms.Label();
            this.lblID = new System.Windows.Forms.Label();
            this.lblDiscountID = new System.Windows.Forms.Label();
            this.lblDiscountName = new System.Windows.Forms.Label();
            this.txtDiscountName = new System.Windows.Forms.TextBox();
            this.lblProduct = new System.Windows.Forms.Label();
            this.lblDiscountType = new System.Windows.Forms.Label();
            this.lblDiscountValue = new System.Windows.Forms.Label();
            this.lblStartDate = new System.Windows.Forms.Label();
            this.txtDiscountValue = new System.Windows.Forms.TextBox();
            this.lblEndDate = new System.Windows.Forms.Label();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.cmbDiscountType = new System.Windows.Forms.ComboBox();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblDiscountRecords = new System.Windows.Forms.Label();
            this.nudUsageLimit = new System.Windows.Forms.NumericUpDown();
            this.lblUsageLimit = new System.Windows.Forms.Label();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.tlpDiscountManagement = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.cmbBrand = new System.Windows.Forms.ComboBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.loadingIndicatorProduct = new ReaLTaiizor.Controls.ProgressIndicator();
            this.chkSelectAllProducts = new System.Windows.Forms.CheckBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.loadingIndicatorDiscount = new ReaLTaiizor.Controls.ProgressIndicator();
            this.chkSelectAllDiscounts = new System.Windows.Forms.CheckBox();
            this.dgvDiscounts = new System.Windows.Forms.DataGridView();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbIcon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUsageLimit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.tlpDiscountManagement.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiscounts)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.AutoScroll = true;
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(51)))), ((int)(((byte)(63)))));
            this.tlpDiscountManagement.SetColumnSpan(this.pnlHeader, 21);
            this.pnlHeader.Controls.Add(this.lblHeaderSubtitle);
            this.pnlHeader.Controls.Add(this.pbIcon);
            this.pnlHeader.Controls.Add(this.lblDiscountManagement);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHeader.EdgeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(41)))), ((int)(((byte)(50)))));
            this.pnlHeader.Location = new System.Drawing.Point(2, 2);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(2);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(2);
            this.pnlHeader.Size = new System.Drawing.Size(892, 49);
            this.pnlHeader.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.Text = "panel1";
            // 
            // lblHeaderSubtitle
            // 
            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.LightSkyBlue;
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(23, 32);
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.Size = new System.Drawing.Size(243, 13);
            this.lblHeaderSubtitle.TabIndex = 2;
            this.lblHeaderSubtitle.Text = "Manage product discounts and promotional offers.";
            // 
            // pbIcon
            // 
            this.pbIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(51)))), ((int)(((byte)(63)))));
            this.pbIcon.Image = global::MiniCapstone_TechStoreApp.Properties.Resources.Mentahan_foto_removebg_preview;
            this.pbIcon.Location = new System.Drawing.Point(26, 3);
            this.pbIcon.Margin = new System.Windows.Forms.Padding(2);
            this.pbIcon.Name = "pbIcon";
            this.pbIcon.Size = new System.Drawing.Size(24, 24);
            this.pbIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbIcon.TabIndex = 1;
            this.pbIcon.TabStop = false;
            // 
            // lblDiscountManagement
            // 
            this.lblDiscountManagement.AutoSize = true;
            this.lblDiscountManagement.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiscountManagement.ForeColor = System.Drawing.SystemColors.Control;
            this.lblDiscountManagement.Location = new System.Drawing.Point(54, 7);
            this.lblDiscountManagement.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDiscountManagement.Name = "lblDiscountManagement";
            this.lblDiscountManagement.Size = new System.Drawing.Size(189, 20);
            this.lblDiscountManagement.TabIndex = 0;
            this.lblDiscountManagement.Text = "Discount Management";
            // 
            // lblDiscountDetails
            // 
            this.lblDiscountDetails.AutoSize = true;
            this.tlpDiscountManagement.SetColumnSpan(this.lblDiscountDetails, 6);
            this.lblDiscountDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDiscountDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiscountDetails.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblDiscountDetails.Location = new System.Drawing.Point(2, 53);
            this.lblDiscountDetails.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDiscountDetails.Name = "lblDiscountDetails";
            this.lblDiscountDetails.Size = new System.Drawing.Size(174, 27);
            this.lblDiscountDetails.TabIndex = 1;
            this.lblDiscountDetails.Text = "Discount Details";
            // 
            // lblID
            // 
            this.lblID.AutoSize = true;
            this.tlpDiscountManagement.SetColumnSpan(this.lblID, 4);
            this.lblID.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblID.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblID.Location = new System.Drawing.Point(2, 80);
            this.lblID.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(80, 17);
            this.lblID.TabIndex = 2;
            this.lblID.Text = "Discount ID";
            // 
            // lblDiscountID
            // 
            this.lblDiscountID.AutoSize = true;
            this.tlpDiscountManagement.SetColumnSpan(this.lblDiscountID, 4);
            this.lblDiscountID.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDiscountID.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiscountID.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblDiscountID.Location = new System.Drawing.Point(2, 102);
            this.lblDiscountID.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDiscountID.Name = "lblDiscountID";
            this.lblDiscountID.Size = new System.Drawing.Size(174, 31);
            this.lblDiscountID.TabIndex = 3;
            this.lblDiscountID.Text = "ID";
            // 
            // lblDiscountName
            // 
            this.lblDiscountName.AutoSize = true;
            this.tlpDiscountManagement.SetColumnSpan(this.lblDiscountName, 3);
            this.lblDiscountName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDiscountName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiscountName.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblDiscountName.Location = new System.Drawing.Point(180, 80);
            this.lblDiscountName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDiscountName.Name = "lblDiscountName";
            this.lblDiscountName.Size = new System.Drawing.Size(193, 22);
            this.lblDiscountName.TabIndex = 4;
            this.lblDiscountName.Text = "Discount Name*";
            // 
            // txtDiscountName
            // 
            this.tlpDiscountManagement.SetColumnSpan(this.txtDiscountName, 3);
            this.txtDiscountName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDiscountName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDiscountName.ForeColor = System.Drawing.SystemColors.ScrollBar;
            this.txtDiscountName.Location = new System.Drawing.Point(180, 104);
            this.txtDiscountName.Margin = new System.Windows.Forms.Padding(2);
            this.txtDiscountName.MaxLength = 50;
            this.txtDiscountName.Name = "txtDiscountName";
            this.txtDiscountName.Size = new System.Drawing.Size(193, 23);
            this.txtDiscountName.TabIndex = 5;
            this.txtDiscountName.Text = "Enter discount name";
            // 
            // lblProduct
            // 
            this.lblProduct.AutoSize = true;
            this.tlpDiscountManagement.SetColumnSpan(this.lblProduct, 5);
            this.lblProduct.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblProduct.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProduct.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblProduct.Location = new System.Drawing.Point(2, 191);
            this.lblProduct.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.Size = new System.Drawing.Size(196, 17);
            this.lblProduct.TabIndex = 6;
            this.lblProduct.Text = "Select Products to Discount";
            // 
            // lblDiscountType
            // 
            this.lblDiscountType.AutoSize = true;
            this.tlpDiscountManagement.SetColumnSpan(this.lblDiscountType, 4);
            this.lblDiscountType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDiscountType.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiscountType.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblDiscountType.Location = new System.Drawing.Point(2, 133);
            this.lblDiscountType.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDiscountType.Name = "lblDiscountType";
            this.lblDiscountType.Size = new System.Drawing.Size(138, 18);
            this.lblDiscountType.TabIndex = 7;
            this.lblDiscountType.Text = "Discount Type*";
            // 
            // lblDiscountValue
            // 
            this.lblDiscountValue.AutoSize = true;
            this.tlpDiscountManagement.SetColumnSpan(this.lblDiscountValue, 3);
            this.lblDiscountValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDiscountValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiscountValue.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblDiscountValue.Location = new System.Drawing.Point(180, 133);
            this.lblDiscountValue.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDiscountValue.Name = "lblDiscountValue";
            this.lblDiscountValue.Size = new System.Drawing.Size(193, 18);
            this.lblDiscountValue.TabIndex = 10;
            this.lblDiscountValue.Text = "Discount Value*";
            // 
            // lblStartDate
            // 
            this.lblStartDate.AutoSize = true;
            this.lblStartDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStartDate.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblStartDate.Location = new System.Drawing.Point(380, 80);
            this.lblStartDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.Size = new System.Drawing.Size(76, 17);
            this.lblStartDate.TabIndex = 11;
            this.lblStartDate.Text = "Start Date:";
            // 
            // txtDiscountValue
            // 
            this.tlpDiscountManagement.SetColumnSpan(this.txtDiscountValue, 3);
            this.txtDiscountValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDiscountValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDiscountValue.ForeColor = System.Drawing.SystemColors.ScrollBar;
            this.txtDiscountValue.Location = new System.Drawing.Point(180, 153);
            this.txtDiscountValue.Margin = new System.Windows.Forms.Padding(2);
            this.txtDiscountValue.MaxLength = 6;
            this.txtDiscountValue.Name = "txtDiscountValue";
            this.txtDiscountValue.Size = new System.Drawing.Size(193, 23);
            this.txtDiscountValue.TabIndex = 12;
            this.txtDiscountValue.Text = "Enter Discount Value";
            // 
            // lblEndDate
            // 
            this.lblEndDate.AutoSize = true;
            this.tlpDiscountManagement.SetColumnSpan(this.lblEndDate, 3);
            this.lblEndDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEndDate.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblEndDate.Location = new System.Drawing.Point(380, 133);
            this.lblEndDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEndDate.Name = "lblEndDate";
            this.lblEndDate.Size = new System.Drawing.Size(71, 17);
            this.lblEndDate.TabIndex = 13;
            this.lblEndDate.Text = "End Date:";
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.CalendarTitleBackColor = System.Drawing.SystemColors.ControlText;
            this.dtpStartDate.CalendarTitleForeColor = System.Drawing.SystemColors.ScrollBar;
            this.tlpDiscountManagement.SetColumnSpan(this.dtpStartDate, 3);
            this.dtpStartDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpStartDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpStartDate.Location = new System.Drawing.Point(380, 104);
            this.dtpStartDate.Margin = new System.Windows.Forms.Padding(2);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(253, 23);
            this.dtpStartDate.TabIndex = 14;
            // 
            // cmbDiscountType
            // 
            this.tlpDiscountManagement.SetColumnSpan(this.cmbDiscountType, 3);
            this.cmbDiscountType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbDiscountType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDiscountType.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDiscountType.ForeColor = System.Drawing.SystemColors.ScrollBar;
            this.cmbDiscountType.FormattingEnabled = true;
            this.cmbDiscountType.Location = new System.Drawing.Point(2, 153);
            this.cmbDiscountType.Margin = new System.Windows.Forms.Padding(2);
            this.cmbDiscountType.Name = "cmbDiscountType";
            this.cmbDiscountType.Size = new System.Drawing.Size(138, 24);
            this.cmbDiscountType.TabIndex = 9;
            // 
            // dtpEndDate
            // 
            this.dtpEndDate.CalendarTitleBackColor = System.Drawing.SystemColors.ControlText;
            this.dtpEndDate.CalendarTitleForeColor = System.Drawing.SystemColors.ScrollBar;
            this.tlpDiscountManagement.SetColumnSpan(this.dtpEndDate, 3);
            this.dtpEndDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpEndDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpEndDate.Location = new System.Drawing.Point(380, 153);
            this.dtpEndDate.Margin = new System.Windows.Forms.Padding(2);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Size = new System.Drawing.Size(253, 23);
            this.dtpEndDate.TabIndex = 15;
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.Green;
            this.btnAdd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(677, 153);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(2);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(62, 24);
            this.btnAdd.TabIndex = 17;
            this.btnAdd.Text = "+ Add";
            this.btnAdd.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.DarkRed;
            this.btnDelete.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(743, 153);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(2);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(62, 24);
            this.btnDelete.TabIndex = 18;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.Ivory;
            this.btnClear.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.ForeColor = System.Drawing.Color.Black;
            this.btnClear.Location = new System.Drawing.Point(809, 153);
            this.btnClear.Margin = new System.Windows.Forms.Padding(2);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(49, 24);
            this.btnClear.TabIndex = 19;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            // 
            // lblDiscountRecords
            // 
            this.lblDiscountRecords.AutoSize = true;
            this.lblDiscountRecords.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblDiscountRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiscountRecords.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblDiscountRecords.Location = new System.Drawing.Point(462, 188);
            this.lblDiscountRecords.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDiscountRecords.Name = "lblDiscountRecords";
            this.lblDiscountRecords.Size = new System.Drawing.Size(171, 20);
            this.lblDiscountRecords.TabIndex = 20;
            this.lblDiscountRecords.Text = "Active Discounts:";
            // 
            // nudUsageLimit
            // 
            this.tlpDiscountManagement.SetColumnSpan(this.nudUsageLimit, 3);
            this.nudUsageLimit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nudUsageLimit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudUsageLimit.ForeColor = System.Drawing.SystemColors.ControlText;
            this.nudUsageLimit.Location = new System.Drawing.Point(677, 104);
            this.nudUsageLimit.Margin = new System.Windows.Forms.Padding(2);
            this.nudUsageLimit.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.nudUsageLimit.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudUsageLimit.Name = "nudUsageLimit";
            this.nudUsageLimit.Size = new System.Drawing.Size(181, 23);
            this.nudUsageLimit.TabIndex = 22;
            this.nudUsageLimit.ThousandsSeparator = true;
            this.nudUsageLimit.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            // 
            // lblUsageLimit
            // 
            this.lblUsageLimit.AutoSize = true;
            this.tlpDiscountManagement.SetColumnSpan(this.lblUsageLimit, 3);
            this.lblUsageLimit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblUsageLimit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsageLimit.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblUsageLimit.Location = new System.Drawing.Point(677, 80);
            this.lblUsageLimit.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblUsageLimit.Name = "lblUsageLimit";
            this.lblUsageLimit.Size = new System.Drawing.Size(181, 22);
            this.lblUsageLimit.TabIndex = 23;
            this.lblUsageLimit.Text = "Discount Usage Limit";
            // 
            // dgvProducts
            // 
            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.AllowUserToDeleteRows = false;
            this.dgvProducts.AllowUserToOrderColumns = true;
            this.dgvProducts.AllowUserToResizeColumns = false;
            this.dgvProducts.AllowUserToResizeRows = false;
            this.dgvProducts.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvProducts.Location = new System.Drawing.Point(0, 0);
            this.dgvProducts.Margin = new System.Windows.Forms.Padding(2);
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.RowHeadersWidth = 62;
            this.dgvProducts.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dgvProducts.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Gainsboro;
            this.dgvProducts.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvProducts.RowTemplate.Height = 28;
            this.dgvProducts.Size = new System.Drawing.Size(455, 220);
            this.dgvProducts.TabIndex = 25;
            // 
            // tlpDiscountManagement
            // 
            this.tlpDiscountManagement.ColumnCount = 21;
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 0.0008206269F));
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 0.0006516744F));
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 0.002064148F));
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 0.00342894F));
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 3.794643F));
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 3.050595F));
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 9.449405F));
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 4.092262F));
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 2.529762F));
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 15F));
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18.19197F));
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 0.4249818F));
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 9.263392F));
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 0.2170435F));
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 19.86607F));
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 4.613095F));
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 7.514881F));
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 7.514881F));
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 6.101191F));
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 1.264881F));
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 1.785714F));
            this.tlpDiscountManagement.Controls.Add(this.lblDiscountRecords, 14, 6);
            this.tlpDiscountManagement.Controls.Add(this.lblUsageLimit, 16, 2);
            this.tlpDiscountManagement.Controls.Add(this.btnClear, 18, 5);
            this.tlpDiscountManagement.Controls.Add(this.nudUsageLimit, 16, 3);
            this.tlpDiscountManagement.Controls.Add(this.btnDelete, 17, 5);
            this.tlpDiscountManagement.Controls.Add(this.pnlHeader, 0, 0);
            this.tlpDiscountManagement.Controls.Add(this.lblDiscountDetails, 2, 1);
            this.tlpDiscountManagement.Controls.Add(this.lblID, 3, 2);
            this.tlpDiscountManagement.Controls.Add(this.lblDiscountID, 4, 3);
            this.tlpDiscountManagement.Controls.Add(this.lblDiscountType, 3, 4);
            this.tlpDiscountManagement.Controls.Add(this.btnAdd, 16, 5);
            this.tlpDiscountManagement.Controls.Add(this.cmbDiscountType, 4, 5);
            this.tlpDiscountManagement.Controls.Add(this.dtpEndDate, 12, 5);
            this.tlpDiscountManagement.Controls.Add(this.lblProduct, 4, 6);
            this.tlpDiscountManagement.Controls.Add(this.dtpStartDate, 12, 3);
            this.tlpDiscountManagement.Controls.Add(this.lblDiscountName, 8, 2);
            this.tlpDiscountManagement.Controls.Add(this.lblStartDate, 12, 2);
            this.tlpDiscountManagement.Controls.Add(this.lblDiscountValue, 8, 4);
            this.tlpDiscountManagement.Controls.Add(this.txtDiscountName, 8, 3);
            this.tlpDiscountManagement.Controls.Add(this.txtDiscountValue, 8, 5);
            this.tlpDiscountManagement.Controls.Add(this.panel1, 9, 6);
            this.tlpDiscountManagement.Controls.Add(this.panel2, 4, 7);
            this.tlpDiscountManagement.Controls.Add(this.panel3, 14, 7);
            this.tlpDiscountManagement.Controls.Add(this.lblEndDate, 12, 4);
            this.tlpDiscountManagement.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpDiscountManagement.Location = new System.Drawing.Point(0, 0);
            this.tlpDiscountManagement.Margin = new System.Windows.Forms.Padding(2);
            this.tlpDiscountManagement.Name = "tlpDiscountManagement";
            this.tlpDiscountManagement.RowCount = 8;
            this.tlpDiscountManagement.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.26852F));
            this.tlpDiscountManagement.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.25F));
            this.tlpDiscountManagement.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 5.092593F));
            this.tlpDiscountManagement.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.175926F));
            this.tlpDiscountManagement.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 4.166667F));
            this.tlpDiscountManagement.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.481482F));
            this.tlpDiscountManagement.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.712963F));
            this.tlpDiscountManagement.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 51.85185F));
            this.tlpDiscountManagement.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 11F));
            this.tlpDiscountManagement.Size = new System.Drawing.Size(896, 432);
            this.tlpDiscountManagement.TabIndex = 26;
            // 
            // panel1
            // 
            this.tlpDiscountManagement.SetColumnSpan(this.panel1, 4);
            this.panel1.Controls.Add(this.cmbCategory);
            this.panel1.Controls.Add(this.cmbBrand);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(202, 181);
            this.panel1.Margin = new System.Windows.Forms.Padding(2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(255, 25);
            this.panel1.TabIndex = 29;
            // 
            // cmbCategory
            // 
            this.cmbCategory.Dock = System.Windows.Forms.DockStyle.Left;
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCategory.ForeColor = System.Drawing.SystemColors.ScrollBar;
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Location = new System.Drawing.Point(0, 0);
            this.cmbCategory.Margin = new System.Windows.Forms.Padding(2);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(134, 24);
            this.cmbCategory.TabIndex = 28;
            // 
            // cmbBrand
            // 
            this.cmbBrand.Dock = System.Windows.Forms.DockStyle.Right;
            this.cmbBrand.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBrand.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbBrand.ForeColor = System.Drawing.SystemColors.ScrollBar;
            this.cmbBrand.FormattingEnabled = true;
            this.cmbBrand.Location = new System.Drawing.Point(138, 0);
            this.cmbBrand.Margin = new System.Windows.Forms.Padding(2);
            this.cmbBrand.Name = "cmbBrand";
            this.cmbBrand.Size = new System.Drawing.Size(117, 24);
            this.cmbBrand.TabIndex = 27;
            // 
            // panel2
            // 
            this.tlpDiscountManagement.SetColumnSpan(this.panel2, 9);
            this.panel2.Controls.Add(this.loadingIndicatorProduct);
            this.panel2.Controls.Add(this.chkSelectAllProducts);
            this.panel2.Controls.Add(this.dgvProducts);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(2, 210);
            this.panel2.Margin = new System.Windows.Forms.Padding(2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(455, 220);
            this.panel2.TabIndex = 30;
            // 
            // loadingIndicatorProduct
            // 
            this.loadingIndicatorProduct.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.loadingIndicatorProduct.Location = new System.Drawing.Point(188, 68);
            this.loadingIndicatorProduct.Margin = new System.Windows.Forms.Padding(2);
            this.loadingIndicatorProduct.MinimumSize = new System.Drawing.Size(38, 41);
            this.loadingIndicatorProduct.Name = "loadingIndicatorProduct";
            this.loadingIndicatorProduct.P_AnimationColor = System.Drawing.Color.DimGray;
            this.loadingIndicatorProduct.P_AnimationSpeed = 100;
            this.loadingIndicatorProduct.P_BaseColor = System.Drawing.Color.DarkGray;
            this.loadingIndicatorProduct.Size = new System.Drawing.Size(85, 85);
            this.loadingIndicatorProduct.TabIndex = 27;
            this.loadingIndicatorProduct.Text = "progressIndicator1";
            this.loadingIndicatorProduct.Visible = false;
            // 
            // chkSelectAllProducts
            // 
            this.chkSelectAllProducts.AutoSize = true;
            this.chkSelectAllProducts.Location = new System.Drawing.Point(9, 4);
            this.chkSelectAllProducts.Margin = new System.Windows.Forms.Padding(2);
            this.chkSelectAllProducts.Name = "chkSelectAllProducts";
            this.chkSelectAllProducts.Size = new System.Drawing.Size(15, 14);
            this.chkSelectAllProducts.TabIndex = 26;
            this.chkSelectAllProducts.UseVisualStyleBackColor = true;
            // 
            // panel3
            // 
            this.tlpDiscountManagement.SetColumnSpan(this.panel3, 7);
            this.panel3.Controls.Add(this.loadingIndicatorDiscount);
            this.panel3.Controls.Add(this.chkSelectAllDiscounts);
            this.panel3.Controls.Add(this.dgvDiscounts);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(462, 210);
            this.panel3.Margin = new System.Windows.Forms.Padding(2);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(432, 220);
            this.panel3.TabIndex = 31;
            // 
            // loadingIndicatorDiscount
            // 
            this.loadingIndicatorDiscount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.loadingIndicatorDiscount.Location = new System.Drawing.Point(177, 68);
            this.loadingIndicatorDiscount.Margin = new System.Windows.Forms.Padding(2);
            this.loadingIndicatorDiscount.MinimumSize = new System.Drawing.Size(38, 41);
            this.loadingIndicatorDiscount.Name = "loadingIndicatorDiscount";
            this.loadingIndicatorDiscount.P_AnimationColor = System.Drawing.Color.DimGray;
            this.loadingIndicatorDiscount.P_AnimationSpeed = 100;
            this.loadingIndicatorDiscount.P_BaseColor = System.Drawing.Color.DarkGray;
            this.loadingIndicatorDiscount.Size = new System.Drawing.Size(85, 85);
            this.loadingIndicatorDiscount.TabIndex = 28;
            this.loadingIndicatorDiscount.Text = "progressIndicator1";
            this.loadingIndicatorDiscount.Visible = false;
            // 
            // chkSelectAllDiscounts
            // 
            this.chkSelectAllDiscounts.AutoSize = true;
            this.chkSelectAllDiscounts.Location = new System.Drawing.Point(9, 10);
            this.chkSelectAllDiscounts.Margin = new System.Windows.Forms.Padding(2);
            this.chkSelectAllDiscounts.Name = "chkSelectAllDiscounts";
            this.chkSelectAllDiscounts.Size = new System.Drawing.Size(15, 14);
            this.chkSelectAllDiscounts.TabIndex = 27;
            this.chkSelectAllDiscounts.UseVisualStyleBackColor = true;
            // 
            // dgvDiscounts
            // 
            this.dgvDiscounts.AllowUserToAddRows = false;
            this.dgvDiscounts.AllowUserToDeleteRows = false;
            this.dgvDiscounts.AllowUserToOrderColumns = true;
            this.dgvDiscounts.AllowUserToResizeColumns = false;
            this.dgvDiscounts.AllowUserToResizeRows = false;
            this.dgvDiscounts.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dgvDiscounts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDiscounts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDiscounts.Location = new System.Drawing.Point(0, 0);
            this.dgvDiscounts.Margin = new System.Windows.Forms.Padding(2);
            this.dgvDiscounts.Name = "dgvDiscounts";
            this.dgvDiscounts.RowHeadersWidth = 62;
            this.dgvDiscounts.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dgvDiscounts.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Gainsboro;
            this.dgvDiscounts.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvDiscounts.RowTemplate.Height = 28;
            this.dgvDiscounts.Size = new System.Drawing.Size(432, 220);
            this.dgvDiscounts.TabIndex = 26;
            // 
            // AdminDiscountContent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(896, 432);
            this.Controls.Add(this.tlpDiscountManagement);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "AdminDiscountContent";
            this.Text = "AdminDiscountContent";
            this.Load += new System.EventHandler(this.AdminDiscountContent_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbIcon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUsageLimit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.tlpDiscountManagement.ResumeLayout(false);
            this.tlpDiscountManagement.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiscounts)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private ReaLTaiizor.Controls.Panel pnlHeader;
        private System.Windows.Forms.Label lblDiscountManagement;
        private System.Windows.Forms.PictureBox pbIcon;
        private System.Windows.Forms.Label lblHeaderSubtitle;
        private System.Windows.Forms.Label lblDiscountDetails;
        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.Label lblDiscountID;
        private System.Windows.Forms.Label lblDiscountName;
        private System.Windows.Forms.TextBox txtDiscountName;
        private System.Windows.Forms.Label lblProduct;
        private System.Windows.Forms.Label lblDiscountType;
        private System.Windows.Forms.Label lblDiscountValue;
        private System.Windows.Forms.Label lblStartDate;
        private System.Windows.Forms.TextBox txtDiscountValue;
        private System.Windows.Forms.Label lblEndDate;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.ComboBox cmbDiscountType;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblDiscountRecords;
        private System.Windows.Forms.NumericUpDown nudUsageLimit;
        private System.Windows.Forms.Label lblUsageLimit;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.TableLayoutPanel tlpDiscountManagement;
        private System.Windows.Forms.DataGridView dgvDiscounts;
        private System.Windows.Forms.ComboBox cmbBrand;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.CheckBox chkSelectAllProducts;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.CheckBox chkSelectAllDiscounts;
        private ReaLTaiizor.Controls.ProgressIndicator loadingIndicatorProduct;
        private ReaLTaiizor.Controls.ProgressIndicator loadingIndicatorDiscount;
    }
}