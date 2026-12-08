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
            this.cbProduct = new System.Windows.Forms.ComboBox();
            this.lblDiscountValue = new System.Windows.Forms.Label();
            this.lblStartDate = new System.Windows.Forms.Label();
            this.txtDiscountValue = new System.Windows.Forms.TextBox();
            this.lblEndDate = new System.Windows.Forms.Label();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.cbDiscountPercentage = new System.Windows.Forms.ComboBox();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblDiscountRecords = new System.Windows.Forms.Label();
            this.nudUsageLimit = new System.Windows.Forms.NumericUpDown();
            this.lblUsageLimit = new System.Windows.Forms.Label();
            this.dgvProductList = new System.Windows.Forms.DataGridView();
            this.tlpDiscountManagement = new System.Windows.Forms.TableLayoutPanel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbIcon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUsageLimit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductList)).BeginInit();
            this.tlpDiscountManagement.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(51)))), ((int)(((byte)(63)))));
            this.tlpDiscountManagement.SetColumnSpan(this.pnlHeader, 20);
            this.pnlHeader.Controls.Add(this.lblHeaderSubtitle);
            this.pnlHeader.Controls.Add(this.pbIcon);
            this.pnlHeader.Controls.Add(this.lblDiscountManagement);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHeader.EdgeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(41)))), ((int)(((byte)(50)))));
            this.pnlHeader.Location = new System.Drawing.Point(3, 2);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(4);
            this.pnlHeader.Size = new System.Drawing.Size(1189, 93);
            this.pnlHeader.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.Text = "panel1";
            // 
            // lblHeaderSubtitle
            // 
            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.LightSkyBlue;
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(31, 68);
            this.lblHeaderSubtitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.Size = new System.Drawing.Size(325, 17);
            this.lblHeaderSubtitle.TabIndex = 2;
            this.lblHeaderSubtitle.Text = "Manage product discounts and promotional offers.";
            // 
            // pbIcon
            // 
            this.pbIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(51)))), ((int)(((byte)(63)))));
            this.pbIcon.Image = global::MiniCapstone_TechStoreApp.Properties.Resources.Mentahan_foto_removebg_preview;
            this.pbIcon.Location = new System.Drawing.Point(27, 17);
            this.pbIcon.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pbIcon.Name = "pbIcon";
            this.pbIcon.Size = new System.Drawing.Size(60, 48);
            this.pbIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbIcon.TabIndex = 1;
            this.pbIcon.TabStop = false;
            // 
            // lblDiscountManagement
            // 
            this.lblDiscountManagement.AutoSize = true;
            this.lblDiscountManagement.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiscountManagement.ForeColor = System.Drawing.SystemColors.Control;
            this.lblDiscountManagement.Location = new System.Drawing.Point(83, 32);
            this.lblDiscountManagement.Name = "lblDiscountManagement";
            this.lblDiscountManagement.Size = new System.Drawing.Size(227, 25);
            this.lblDiscountManagement.TabIndex = 0;
            this.lblDiscountManagement.Text = "Discount Management";
            // 
            // lblDiscountDetails
            // 
            this.lblDiscountDetails.AutoSize = true;
            this.tlpDiscountManagement.SetColumnSpan(this.lblDiscountDetails, 5);
            this.lblDiscountDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDiscountDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiscountDetails.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblDiscountDetails.Location = new System.Drawing.Point(3, 97);
            this.lblDiscountDetails.Name = "lblDiscountDetails";
            this.lblDiscountDetails.Size = new System.Drawing.Size(188, 29);
            this.lblDiscountDetails.TabIndex = 1;
            this.lblDiscountDetails.Text = "Discount Details";
            // 
            // lblID
            // 
            this.lblID.AutoSize = true;
            this.tlpDiscountManagement.SetColumnSpan(this.lblID, 4);
            this.lblID.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblID.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblID.Location = new System.Drawing.Point(3, 126);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(98, 20);
            this.lblID.TabIndex = 2;
            this.lblID.Text = "Discount ID";
            // 
            // lblDiscountID
            // 
            this.lblDiscountID.AutoSize = true;
            this.lblDiscountID.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDiscountID.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiscountID.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblDiscountID.Location = new System.Drawing.Point(3, 157);
            this.lblDiscountID.Name = "lblDiscountID";
            this.lblDiscountID.Size = new System.Drawing.Size(39, 32);
            this.lblDiscountID.TabIndex = 3;
            this.lblDiscountID.Text = "ID";
            // 
            // lblDiscountName
            // 
            this.lblDiscountName.AutoSize = true;
            this.tlpDiscountManagement.SetColumnSpan(this.lblDiscountName, 2);
            this.lblDiscountName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDiscountName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiscountName.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblDiscountName.Location = new System.Drawing.Point(246, 126);
            this.lblDiscountName.Name = "lblDiscountName";
            this.lblDiscountName.Size = new System.Drawing.Size(250, 31);
            this.lblDiscountName.TabIndex = 4;
            this.lblDiscountName.Text = "Discount Name*";
            // 
            // txtDiscountName
            // 
            this.txtDiscountName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDiscountName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDiscountName.ForeColor = System.Drawing.SystemColors.ScrollBar;
            this.txtDiscountName.Location = new System.Drawing.Point(276, 159);
            this.txtDiscountName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtDiscountName.Name = "txtDiscountName";
            this.txtDiscountName.Size = new System.Drawing.Size(220, 26);
            this.txtDiscountName.TabIndex = 5;
            this.txtDiscountName.Text = "Enter discount name";
            // 
            // lblProduct
            // 
            this.lblProduct.AutoSize = true;
            this.tlpDiscountManagement.SetColumnSpan(this.lblProduct, 2);
            this.lblProduct.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblProduct.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProduct.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblProduct.Location = new System.Drawing.Point(3, 254);
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.Size = new System.Drawing.Size(75, 34);
            this.lblProduct.TabIndex = 6;
            this.lblProduct.Text = "Product:";
            // 
            // lblDiscountType
            // 
            this.lblDiscountType.AutoSize = true;
            this.tlpDiscountManagement.SetColumnSpan(this.lblDiscountType, 4);
            this.lblDiscountType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDiscountType.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiscountType.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblDiscountType.Location = new System.Drawing.Point(3, 189);
            this.lblDiscountType.Name = "lblDiscountType";
            this.lblDiscountType.Size = new System.Drawing.Size(188, 22);
            this.lblDiscountType.TabIndex = 7;
            this.lblDiscountType.Text = "Discount %*";
            // 
            // cbProduct
            // 
            this.tlpDiscountManagement.SetColumnSpan(this.cbProduct, 2);
            this.cbProduct.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbProduct.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbProduct.ForeColor = System.Drawing.SystemColors.ScrollBar;
            this.cbProduct.FormattingEnabled = true;
            this.cbProduct.Location = new System.Drawing.Point(84, 256);
            this.cbProduct.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbProduct.Name = "cbProduct";
            this.cbProduct.Size = new System.Drawing.Size(156, 28);
            this.cbProduct.TabIndex = 8;
            this.cbProduct.Text = "Select Product";
            // 
            // lblDiscountValue
            // 
            this.lblDiscountValue.AutoSize = true;
            this.tlpDiscountManagement.SetColumnSpan(this.lblDiscountValue, 2);
            this.lblDiscountValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDiscountValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiscountValue.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblDiscountValue.Location = new System.Drawing.Point(246, 189);
            this.lblDiscountValue.Name = "lblDiscountValue";
            this.lblDiscountValue.Size = new System.Drawing.Size(250, 22);
            this.lblDiscountValue.TabIndex = 10;
            this.lblDiscountValue.Text = "Discount Value*";
            // 
            // lblStartDate
            // 
            this.lblStartDate.AutoSize = true;
            this.tlpDiscountManagement.SetColumnSpan(this.lblStartDate, 3);
            this.lblStartDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStartDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStartDate.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblStartDate.Location = new System.Drawing.Point(502, 126);
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.Size = new System.Drawing.Size(104, 31);
            this.lblStartDate.TabIndex = 11;
            this.lblStartDate.Text = "Start Date:";
            // 
            // txtDiscountValue
            // 
            this.txtDiscountValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDiscountValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDiscountValue.ForeColor = System.Drawing.SystemColors.ScrollBar;
            this.txtDiscountValue.Location = new System.Drawing.Point(276, 213);
            this.txtDiscountValue.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtDiscountValue.Name = "txtDiscountValue";
            this.txtDiscountValue.Size = new System.Drawing.Size(220, 26);
            this.txtDiscountValue.TabIndex = 12;
            this.txtDiscountValue.Text = "Enter Discount Value";
            // 
            // lblEndDate
            // 
            this.lblEndDate.AutoSize = true;
            this.tlpDiscountManagement.SetColumnSpan(this.lblEndDate, 3);
            this.lblEndDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEndDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEndDate.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblEndDate.Location = new System.Drawing.Point(502, 189);
            this.lblEndDate.Name = "lblEndDate";
            this.lblEndDate.Size = new System.Drawing.Size(104, 22);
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
            this.dtpStartDate.Location = new System.Drawing.Point(507, 159);
            this.dtpStartDate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(336, 26);
            this.dtpStartDate.TabIndex = 14;
            // 
            // cbDiscountPercentage
            // 
            this.tlpDiscountManagement.SetColumnSpan(this.cbDiscountPercentage, 3);
            this.cbDiscountPercentage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbDiscountPercentage.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbDiscountPercentage.ForeColor = System.Drawing.SystemColors.ScrollBar;
            this.cbDiscountPercentage.FormattingEnabled = true;
            this.cbDiscountPercentage.Location = new System.Drawing.Point(3, 213);
            this.cbDiscountPercentage.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbDiscountPercentage.Name = "cbDiscountPercentage";
            this.cbDiscountPercentage.Size = new System.Drawing.Size(188, 28);
            this.cbDiscountPercentage.TabIndex = 9;
            this.cbDiscountPercentage.Text = "Percentage (%)";
            this.cbDiscountPercentage.SelectedIndexChanged += new System.EventHandler(this.cbDiscountPercentage_SelectedIndexChanged);
            // 
            // dtpEndDate
            // 
            this.dtpEndDate.CalendarTitleBackColor = System.Drawing.SystemColors.ControlText;
            this.dtpEndDate.CalendarTitleForeColor = System.Drawing.SystemColors.ScrollBar;
            this.tlpDiscountManagement.SetColumnSpan(this.dtpEndDate, 3);
            this.dtpEndDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpEndDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpEndDate.Location = new System.Drawing.Point(507, 213);
            this.dtpEndDate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Size = new System.Drawing.Size(336, 26);
            this.dtpEndDate.TabIndex = 15;
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.Green;
            this.btnAdd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(904, 213);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(84, 39);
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
            this.btnDelete.Location = new System.Drawing.Point(994, 213);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(84, 39);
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
            this.btnClear.Location = new System.Drawing.Point(1084, 213);
            this.btnClear.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(67, 39);
            this.btnClear.TabIndex = 19;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            // 
            // lblDiscountRecords
            // 
            this.lblDiscountRecords.AutoSize = true;
            this.lblDiscountRecords.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDiscountRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiscountRecords.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblDiscountRecords.Location = new System.Drawing.Point(612, 254);
            this.lblDiscountRecords.Name = "lblDiscountRecords";
            this.lblDiscountRecords.Size = new System.Drawing.Size(231, 34);
            this.lblDiscountRecords.TabIndex = 20;
            this.lblDiscountRecords.Text = "Discount Records:";
            // 
            // nudUsageLimit
            // 
            this.tlpDiscountManagement.SetColumnSpan(this.nudUsageLimit, 3);
            this.nudUsageLimit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nudUsageLimit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudUsageLimit.ForeColor = System.Drawing.SystemColors.ControlText;
            this.nudUsageLimit.Location = new System.Drawing.Point(904, 159);
            this.nudUsageLimit.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.nudUsageLimit.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudUsageLimit.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudUsageLimit.Name = "nudUsageLimit";
            this.nudUsageLimit.Size = new System.Drawing.Size(247, 26);
            this.nudUsageLimit.TabIndex = 22;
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
            this.lblUsageLimit.Location = new System.Drawing.Point(904, 126);
            this.lblUsageLimit.Name = "lblUsageLimit";
            this.lblUsageLimit.Size = new System.Drawing.Size(247, 31);
            this.lblUsageLimit.TabIndex = 23;
            this.lblUsageLimit.Text = "Maximum Number of Users:";
            // 
            // dgvProductList
            // 
            this.dgvProductList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tlpDiscountManagement.SetColumnSpan(this.dgvProductList, 8);
            this.dgvProductList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvProductList.Location = new System.Drawing.Point(3, 290);
            this.dgvProductList.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvProductList.Name = "dgvProductList";
            this.dgvProductList.RowHeadersWidth = 62;
            this.dgvProductList.RowTemplate.Height = 28;
            this.dgvProductList.Size = new System.Drawing.Size(601, 240);
            this.dgvProductList.TabIndex = 25;
            // 
            // tlpDiscountManagement
            // 
            this.tlpDiscountManagement.ColumnCount = 20;
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 0.0008206269F));
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 0.0006516744F));
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 0.002064148F));
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 0.00342894F));
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 3.794643F));
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 3.050595F));
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 9.449405F));
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 4.092262F));
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 2.529762F));
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18.89881F));
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 0.4249818F));
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.630953F));
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 0.2170435F));
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 19.86607F));
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 4.613095F));
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 7.514881F));
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 7.514881F));
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 6.101191F));
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 1.264881F));
            this.tlpDiscountManagement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 1.785714F));
            this.tlpDiscountManagement.Controls.Add(this.lblDiscountRecords, 13, 6);
            this.tlpDiscountManagement.Controls.Add(this.lblUsageLimit, 15, 2);
            this.tlpDiscountManagement.Controls.Add(this.dgvProductList, 4, 7);
            this.tlpDiscountManagement.Controls.Add(this.btnClear, 17, 5);
            this.tlpDiscountManagement.Controls.Add(this.nudUsageLimit, 15, 3);
            this.tlpDiscountManagement.Controls.Add(this.btnDelete, 16, 5);
            this.tlpDiscountManagement.Controls.Add(this.pnlHeader, 0, 0);
            this.tlpDiscountManagement.Controls.Add(this.lblDiscountDetails, 2, 1);
            this.tlpDiscountManagement.Controls.Add(this.lblID, 3, 2);
            this.tlpDiscountManagement.Controls.Add(this.lblDiscountID, 4, 3);
            this.tlpDiscountManagement.Controls.Add(this.lblDiscountType, 3, 4);
            this.tlpDiscountManagement.Controls.Add(this.btnAdd, 15, 5);
            this.tlpDiscountManagement.Controls.Add(this.cbDiscountPercentage, 4, 5);
            this.tlpDiscountManagement.Controls.Add(this.dtpEndDate, 11, 5);
            this.tlpDiscountManagement.Controls.Add(this.lblProduct, 4, 6);
            this.tlpDiscountManagement.Controls.Add(this.dtpStartDate, 11, 3);
            this.tlpDiscountManagement.Controls.Add(this.cbProduct, 6, 6);
            this.tlpDiscountManagement.Controls.Add(this.lblEndDate, 10, 4);
            this.tlpDiscountManagement.Controls.Add(this.lblDiscountName, 8, 2);
            this.tlpDiscountManagement.Controls.Add(this.lblStartDate, 10, 2);
            this.tlpDiscountManagement.Controls.Add(this.lblDiscountValue, 8, 4);
            this.tlpDiscountManagement.Controls.Add(this.txtDiscountName, 9, 3);
            this.tlpDiscountManagement.Controls.Add(this.txtDiscountValue, 9, 5);
            this.tlpDiscountManagement.Controls.Add(this.dataGridView1, 13, 7);
            this.tlpDiscountManagement.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpDiscountManagement.Location = new System.Drawing.Point(0, 0);
            this.tlpDiscountManagement.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tlpDiscountManagement.Name = "tlpDiscountManagement";
            this.tlpDiscountManagement.RowCount = 8;
            this.tlpDiscountManagement.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 18.40121F));
            this.tlpDiscountManagement.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 5.580694F));
            this.tlpDiscountManagement.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 5.882353F));
            this.tlpDiscountManagement.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.184012F));
            this.tlpDiscountManagement.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 4.223227F));
            this.tlpDiscountManagement.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.13253F));
            this.tlpDiscountManagement.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.475904F));
            this.tlpDiscountManagement.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45.09804F));
            this.tlpDiscountManagement.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 16F));
            this.tlpDiscountManagement.Size = new System.Drawing.Size(1195, 532);
            this.tlpDiscountManagement.TabIndex = 26;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tlpDiscountManagement.SetColumnSpan(this.dataGridView1, 7);
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(612, 290);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(580, 240);
            this.dataGridView1.TabIndex = 26;
            // 
            // AdminDiscountContent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1195, 532);
            this.Controls.Add(this.tlpDiscountManagement);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "AdminDiscountContent";
            this.Text = "AdminDiscountContent";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbIcon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUsageLimit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductList)).EndInit();
            this.tlpDiscountManagement.ResumeLayout(false);
            this.tlpDiscountManagement.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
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
        private System.Windows.Forms.ComboBox cbProduct;
        private System.Windows.Forms.Label lblDiscountValue;
        private System.Windows.Forms.Label lblStartDate;
        private System.Windows.Forms.TextBox txtDiscountValue;
        private System.Windows.Forms.Label lblEndDate;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.ComboBox cbDiscountPercentage;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblDiscountRecords;
        private System.Windows.Forms.NumericUpDown nudUsageLimit;
        private System.Windows.Forms.Label lblUsageLimit;
        private System.Windows.Forms.DataGridView dgvProductList;
        private System.Windows.Forms.TableLayoutPanel tlpDiscountManagement;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}