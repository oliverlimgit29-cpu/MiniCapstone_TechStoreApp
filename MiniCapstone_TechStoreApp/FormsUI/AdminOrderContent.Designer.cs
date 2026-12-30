namespace MiniCapstone_TechStoreApp.FormsUI
{
    partial class AdminOrderContent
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeader = new ReaLTaiizor.Controls.Panel();
            this.lblHeaderSubtitle = new System.Windows.Forms.Label();
            this.pbIcon = new System.Windows.Forms.PictureBox();
            this.lblOrder = new System.Windows.Forms.Label();
            this.lblCustomerOrders = new System.Windows.Forms.Label();
            this.cbOrderCategory = new System.Windows.Forms.ComboBox();
            this.cbOrderBrand = new System.Windows.Forms.ComboBox();
            this.cbOrderStatus = new System.Windows.Forms.ComboBox();
            this.dtpOrderDate = new System.Windows.Forms.DateTimePicker();
            this.lblOrderDate = new System.Windows.Forms.Label();
            this.dgvOrders = new System.Windows.Forms.DataGridView();
            this.columnOrderID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnOrderCustomer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnOrderTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnOrderPaymentMethod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnOrderPaymentStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnOrderStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnOrderDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnOrderViewReceipt = new System.Windows.Forms.DataGridViewImageColumn();
            this.columnOrderUpdateStatus = new System.Windows.Forms.DataGridViewButtonColumn();
            this.pnlTotalOrders = new System.Windows.Forms.Panel();
            this.lblTotalOrders = new System.Windows.Forms.Label();
            this.pnlStatus = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblListOfOrders = new System.Windows.Forms.Label();
            this.txtSearchOrderID = new System.Windows.Forms.TextBox();
            this.btnOrderGo = new System.Windows.Forms.Button();
            this.tlpOrder = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.loadingIndicatorOrder = new ReaLTaiizor.Controls.ProgressIndicator();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbIcon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).BeginInit();
            this.pnlTotalOrders.SuspendLayout();
            this.pnlStatus.SuspendLayout();
            this.tlpOrder.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.AutoScroll = true;
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(51)))), ((int)(((byte)(63)))));
            this.tlpOrder.SetColumnSpan(this.pnlHeader, 9);
            this.pnlHeader.Controls.Add(this.lblHeaderSubtitle);
            this.pnlHeader.Controls.Add(this.pbIcon);
            this.pnlHeader.Controls.Add(this.lblOrder);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHeader.EdgeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(41)))), ((int)(((byte)(50)))));
            this.pnlHeader.Location = new System.Drawing.Point(2, 2);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(2);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(3);
            this.pnlHeader.Size = new System.Drawing.Size(892, 42);
            this.pnlHeader.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            this.pnlHeader.TabIndex = 1;
            this.pnlHeader.Text = "panel1";
            // 
            // lblHeaderSubtitle
            // 
            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.LightSkyBlue;
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(13, 33);
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.Size = new System.Drawing.Size(304, 13);
            this.lblHeaderSubtitle.TabIndex = 3;
            this.lblHeaderSubtitle.Text = "View customer orders and update status of payment and orders";
            // 
            // pbIcon
            // 
            this.pbIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(51)))), ((int)(((byte)(63)))));
            this.pbIcon.Image = global::MiniCapstone_TechStoreApp.Properties.Resources.ordericon_removebg_preview;
            this.pbIcon.Location = new System.Drawing.Point(17, 7);
            this.pbIcon.Margin = new System.Windows.Forms.Padding(2);
            this.pbIcon.Name = "pbIcon";
            this.pbIcon.Size = new System.Drawing.Size(24, 24);
            this.pbIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbIcon.TabIndex = 1;
            this.pbIcon.TabStop = false;
            // 
            // lblOrder
            // 
            this.lblOrder.AutoSize = true;
            this.lblOrder.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOrder.ForeColor = System.Drawing.SystemColors.Control;
            this.lblOrder.Location = new System.Drawing.Point(45, 11);
            this.lblOrder.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblOrder.Name = "lblOrder";
            this.lblOrder.Size = new System.Drawing.Size(54, 20);
            this.lblOrder.TabIndex = 0;
            this.lblOrder.Text = "Order";
            // 
            // lblCustomerOrders
            // 
            this.lblCustomerOrders.AutoSize = true;
            this.tlpOrder.SetColumnSpan(this.lblCustomerOrders, 2);
            this.lblCustomerOrders.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomerOrders.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblCustomerOrders.Location = new System.Drawing.Point(18, 46);
            this.lblCustomerOrders.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCustomerOrders.Name = "lblCustomerOrders";
            this.lblCustomerOrders.Size = new System.Drawing.Size(169, 23);
            this.lblCustomerOrders.TabIndex = 2;
            this.lblCustomerOrders.Text = "Customer Orders";
            // 
            // cbOrderCategory
            // 
            this.cbOrderCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbOrderCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbOrderCategory.ForeColor = System.Drawing.Color.Black;
            this.cbOrderCategory.FormattingEnabled = true;
            this.cbOrderCategory.Items.AddRange(new object[] {
            "All Categories",
            "Desktop",
            "Laptop",
            "Mouse",
            "Keyboard",
            "Monitor",
            "Phone"});
            this.cbOrderCategory.Location = new System.Drawing.Point(18, 71);
            this.cbOrderCategory.Margin = new System.Windows.Forms.Padding(2);
            this.cbOrderCategory.Name = "cbOrderCategory";
            this.cbOrderCategory.Size = new System.Drawing.Size(122, 24);
            this.cbOrderCategory.TabIndex = 3;
            // 
            // cbOrderBrand
            // 
            this.tlpOrder.SetColumnSpan(this.cbOrderBrand, 2);
            this.cbOrderBrand.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbOrderBrand.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbOrderBrand.ForeColor = System.Drawing.Color.Black;
            this.cbOrderBrand.FormattingEnabled = true;
            this.cbOrderBrand.Items.AddRange(new object[] {
            "All Brands",
            "Apple",
            "Huawei",
            "Samsung",
            "ASUS",
            "Lenovo",
            "Xiaomi"});
            this.cbOrderBrand.Location = new System.Drawing.Point(147, 71);
            this.cbOrderBrand.Margin = new System.Windows.Forms.Padding(2);
            this.cbOrderBrand.Name = "cbOrderBrand";
            this.cbOrderBrand.Size = new System.Drawing.Size(114, 24);
            this.cbOrderBrand.TabIndex = 4;
            // 
            // cbOrderStatus
            // 
            this.cbOrderStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbOrderStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbOrderStatus.ForeColor = System.Drawing.Color.Black;
            this.cbOrderStatus.FormattingEnabled = true;
            this.cbOrderStatus.Items.AddRange(new object[] {
            "All Status",
            "Pending",
            "Processing",
            "Shipped",
            "Delivered",
            "Cancellation Requested",
            "Cancelled",
            "Return Requested",
            "Returned"});
            this.cbOrderStatus.Location = new System.Drawing.Point(265, 71);
            this.cbOrderStatus.Margin = new System.Windows.Forms.Padding(2);
            this.cbOrderStatus.Name = "cbOrderStatus";
            this.cbOrderStatus.Size = new System.Drawing.Size(175, 24);
            this.cbOrderStatus.TabIndex = 5;
            // 
            // dtpOrderDate
            // 
            this.dtpOrderDate.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpOrderDate.CalendarTitleBackColor = System.Drawing.SystemColors.ControlText;
            this.dtpOrderDate.CalendarTitleForeColor = System.Drawing.SystemColors.ScrollBar;
            this.dtpOrderDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpOrderDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpOrderDate.Location = new System.Drawing.Point(508, 71);
            this.dtpOrderDate.Margin = new System.Windows.Forms.Padding(2);
            this.dtpOrderDate.Name = "dtpOrderDate";
            this.dtpOrderDate.Size = new System.Drawing.Size(171, 23);
            this.dtpOrderDate.TabIndex = 6;
            this.dtpOrderDate.ValueChanged += new System.EventHandler(this.dtpOrderDate_ValueChanged);
            // 
            // lblOrderDate
            // 
            this.lblOrderDate.AutoSize = true;
            this.lblOrderDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOrderDate.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblOrderDate.Location = new System.Drawing.Point(445, 69);
            this.lblOrderDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblOrderDate.Name = "lblOrderDate";
            this.lblOrderDate.Size = new System.Drawing.Size(54, 17);
            this.lblOrderDate.TabIndex = 7;
            this.lblOrderDate.Text = "DATE:";
            // 
            // dgvOrders
            // 
            this.dgvOrders.AllowUserToAddRows = false;
            this.dgvOrders.AllowUserToDeleteRows = false;
            this.dgvOrders.AllowUserToResizeColumns = false;
            this.dgvOrders.AllowUserToResizeRows = false;
            this.dgvOrders.BackgroundColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvOrders.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOrders.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.columnOrderID,
            this.columnOrderCustomer,
            this.columnOrderTotal,
            this.columnOrderPaymentMethod,
            this.columnOrderPaymentStatus,
            this.columnOrderStatus,
            this.columnOrderDate,
            this.columnOrderViewReceipt,
            this.columnOrderUpdateStatus});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Silver;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvOrders.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOrders.Location = new System.Drawing.Point(0, 0);
            this.dgvOrders.Margin = new System.Windows.Forms.Padding(2);
            this.dgvOrders.MultiSelect = false;
            this.dgvOrders.Name = "dgvOrders";
            this.dgvOrders.RowHeadersWidth = 51;
            this.dgvOrders.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgvOrders.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dgvOrders.RowTemplate.Height = 28;
            this.dgvOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrders.Size = new System.Drawing.Size(860, 264);
            this.dgvOrders.TabIndex = 8;
            this.dgvOrders.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOrders_CellContentClick);
            this.dgvOrders.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.dgvOrders_RowPostPaint);
            // 
            // columnOrderID
            // 
            this.columnOrderID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.columnOrderID.HeaderText = "Order ID";
            this.columnOrderID.MinimumWidth = 8;
            this.columnOrderID.Name = "columnOrderID";
            this.columnOrderID.ReadOnly = true;
            // 
            // columnOrderCustomer
            // 
            this.columnOrderCustomer.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.columnOrderCustomer.HeaderText = "Customer";
            this.columnOrderCustomer.MinimumWidth = 8;
            this.columnOrderCustomer.Name = "columnOrderCustomer";
            this.columnOrderCustomer.ReadOnly = true;
            // 
            // columnOrderTotal
            // 
            this.columnOrderTotal.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.columnOrderTotal.HeaderText = "Total";
            this.columnOrderTotal.MinimumWidth = 8;
            this.columnOrderTotal.Name = "columnOrderTotal";
            this.columnOrderTotal.ReadOnly = true;
            // 
            // columnOrderPaymentMethod
            // 
            this.columnOrderPaymentMethod.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.columnOrderPaymentMethod.HeaderText = "Payment Method";
            this.columnOrderPaymentMethod.MinimumWidth = 8;
            this.columnOrderPaymentMethod.Name = "columnOrderPaymentMethod";
            this.columnOrderPaymentMethod.ReadOnly = true;
            // 
            // columnOrderPaymentStatus
            // 
            this.columnOrderPaymentStatus.HeaderText = "Payment Status";
            this.columnOrderPaymentStatus.MinimumWidth = 6;
            this.columnOrderPaymentStatus.Name = "columnOrderPaymentStatus";
            this.columnOrderPaymentStatus.ReadOnly = true;
            this.columnOrderPaymentStatus.Width = 125;
            // 
            // columnOrderStatus
            // 
            this.columnOrderStatus.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.columnOrderStatus.HeaderText = "Order Status";
            this.columnOrderStatus.MinimumWidth = 8;
            this.columnOrderStatus.Name = "columnOrderStatus";
            this.columnOrderStatus.ReadOnly = true;
            // 
            // columnOrderDate
            // 
            this.columnOrderDate.HeaderText = "Date Created";
            this.columnOrderDate.MinimumWidth = 6;
            this.columnOrderDate.Name = "columnOrderDate";
            this.columnOrderDate.ReadOnly = true;
            this.columnOrderDate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.columnOrderDate.Width = 125;
            // 
            // columnOrderViewReceipt
            // 
            this.columnOrderViewReceipt.FillWeight = 30F;
            this.columnOrderViewReceipt.HeaderText = "View Receipt";
            this.columnOrderViewReceipt.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom;
            this.columnOrderViewReceipt.MinimumWidth = 6;
            this.columnOrderViewReceipt.Name = "columnOrderViewReceipt";
            this.columnOrderViewReceipt.ReadOnly = true;
            this.columnOrderViewReceipt.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.columnOrderViewReceipt.Width = 125;
            // 
            // columnOrderUpdateStatus
            // 
            this.columnOrderUpdateStatus.FillWeight = 30F;
            this.columnOrderUpdateStatus.HeaderText = "Update Status";
            this.columnOrderUpdateStatus.MinimumWidth = 6;
            this.columnOrderUpdateStatus.Name = "columnOrderUpdateStatus";
            this.columnOrderUpdateStatus.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.columnOrderUpdateStatus.Width = 125;
            // 
            // pnlTotalOrders
            // 
            this.pnlTotalOrders.BackColor = System.Drawing.Color.MidnightBlue;
            this.tlpOrder.SetColumnSpan(this.pnlTotalOrders, 2);
            this.pnlTotalOrders.Controls.Add(this.lblTotalOrders);
            this.pnlTotalOrders.Location = new System.Drawing.Point(18, 101);
            this.pnlTotalOrders.Margin = new System.Windows.Forms.Padding(2);
            this.pnlTotalOrders.Name = "pnlTotalOrders";
            this.pnlTotalOrders.Size = new System.Drawing.Size(180, 41);
            this.pnlTotalOrders.TabIndex = 9;
            // 
            // lblTotalOrders
            // 
            this.lblTotalOrders.AutoSize = true;
            this.lblTotalOrders.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalOrders.ForeColor = System.Drawing.Color.White;
            this.lblTotalOrders.Location = new System.Drawing.Point(4, 13);
            this.lblTotalOrders.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTotalOrders.Name = "lblTotalOrders";
            this.lblTotalOrders.Size = new System.Drawing.Size(110, 15);
            this.lblTotalOrders.TabIndex = 10;
            this.lblTotalOrders.Text = "Total Orders: 00";
            // 
            // pnlStatus
            // 
            this.pnlStatus.BackColor = System.Drawing.Color.MidnightBlue;
            this.tlpOrder.SetColumnSpan(this.pnlStatus, 2);
            this.pnlStatus.Controls.Add(this.lblStatus);
            this.pnlStatus.Location = new System.Drawing.Point(203, 101);
            this.pnlStatus.Margin = new System.Windows.Forms.Padding(2);
            this.pnlStatus.Name = "pnlStatus";
            this.pnlStatus.Size = new System.Drawing.Size(238, 41);
            this.pnlStatus.TabIndex = 10;
            // 
            // lblStatus
            // 
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.ForeColor = System.Drawing.Color.White;
            this.lblStatus.Location = new System.Drawing.Point(6, 0);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(219, 45);
            this.lblStatus.TabIndex = 11;
            this.lblStatus.Text = "Cancellation Requested: 00";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblListOfOrders
            // 
            this.lblListOfOrders.AutoSize = true;
            this.tlpOrder.SetColumnSpan(this.lblListOfOrders, 2);
            this.lblListOfOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblListOfOrders.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblListOfOrders.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblListOfOrders.Location = new System.Drawing.Point(18, 144);
            this.lblListOfOrders.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblListOfOrders.Name = "lblListOfOrders";
            this.lblListOfOrders.Size = new System.Drawing.Size(181, 18);
            this.lblListOfOrders.TabIndex = 11;
            this.lblListOfOrders.Text = "List of orders:";
            // 
            // txtSearchOrderID
            // 
            this.txtSearchOrderID.Dock = System.Windows.Forms.DockStyle.Right;
            this.txtSearchOrderID.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchOrderID.ForeColor = System.Drawing.SystemColors.ScrollBar;
            this.txtSearchOrderID.Location = new System.Drawing.Point(689, 71);
            this.txtSearchOrderID.Margin = new System.Windows.Forms.Padding(2);
            this.txtSearchOrderID.Name = "txtSearchOrderID";
            this.txtSearchOrderID.Size = new System.Drawing.Size(191, 24);
            this.txtSearchOrderID.TabIndex = 12;
            // 
            // btnOrderGo
            // 
            this.btnOrderGo.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnOrderGo.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnOrderGo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOrderGo.Location = new System.Drawing.Point(445, 101);
            this.btnOrderGo.Margin = new System.Windows.Forms.Padding(2);
            this.btnOrderGo.Name = "btnOrderGo";
            this.btnOrderGo.Size = new System.Drawing.Size(59, 24);
            this.btnOrderGo.TabIndex = 14;
            this.btnOrderGo.Text = "GO";
            this.btnOrderGo.UseVisualStyleBackColor = false;
            this.btnOrderGo.Click += new System.EventHandler(this.btnOrderGo_Click);
            // 
            // tlpOrder
            // 
            this.tlpOrder.ColumnCount = 9;
            this.tlpOrder.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 1.785714F));
            this.tlpOrder.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.39732F));
            this.tlpOrder.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 6.25F));
            this.tlpOrder.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 6.919643F));
            this.tlpOrder.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.08928F));
            this.tlpOrder.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 7.03125F));
            this.tlpOrder.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 19.53125F));
            this.tlpOrder.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22.47024F));
            this.tlpOrder.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 1.264881F));
            this.tlpOrder.Controls.Add(this.lblListOfOrders, 1, 4);
            this.tlpOrder.Controls.Add(this.pnlHeader, 0, 0);
            this.tlpOrder.Controls.Add(this.txtSearchOrderID, 7, 2);
            this.tlpOrder.Controls.Add(this.pnlStatus, 3, 3);
            this.tlpOrder.Controls.Add(this.lblCustomerOrders, 1, 1);
            this.tlpOrder.Controls.Add(this.pnlTotalOrders, 1, 3);
            this.tlpOrder.Controls.Add(this.cbOrderCategory, 1, 2);
            this.tlpOrder.Controls.Add(this.cbOrderBrand, 2, 2);
            this.tlpOrder.Controls.Add(this.cbOrderStatus, 4, 2);
            this.tlpOrder.Controls.Add(this.dtpOrderDate, 6, 2);
            this.tlpOrder.Controls.Add(this.btnOrderGo, 5, 3);
            this.tlpOrder.Controls.Add(this.lblOrderDate, 5, 2);
            this.tlpOrder.Controls.Add(this.panel1, 1, 5);
            this.tlpOrder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpOrder.Location = new System.Drawing.Point(0, 0);
            this.tlpOrder.Margin = new System.Windows.Forms.Padding(2);
            this.tlpOrder.Name = "tlpOrder";
            this.tlpOrder.RowCount = 6;
            this.tlpOrder.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10.64815F));
            this.tlpOrder.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 5.555555F));
            this.tlpOrder.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.175926F));
            this.tlpOrder.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10.41667F));
            this.tlpOrder.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 4.398148F));
            this.tlpOrder.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 61.80556F));
            this.tlpOrder.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 13F));
            this.tlpOrder.Size = new System.Drawing.Size(896, 432);
            this.tlpOrder.TabIndex = 15;
            // 
            // panel1
            // 
            this.tlpOrder.SetColumnSpan(this.panel1, 7);
            this.panel1.Controls.Add(this.loadingIndicatorOrder);
            this.panel1.Controls.Add(this.dgvOrders);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(19, 165);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(860, 264);
            this.panel1.TabIndex = 15;
            // 
            // loadingIndicatorOrder
            // 
            this.loadingIndicatorOrder.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.loadingIndicatorOrder.Location = new System.Drawing.Point(379, 107);
            this.loadingIndicatorOrder.MinimumSize = new System.Drawing.Size(50, 50);
            this.loadingIndicatorOrder.Name = "loadingIndicatorOrder";
            this.loadingIndicatorOrder.P_AnimationColor = System.Drawing.Color.DimGray;
            this.loadingIndicatorOrder.P_AnimationSpeed = 100;
            this.loadingIndicatorOrder.P_BaseColor = System.Drawing.Color.DarkGray;
            this.loadingIndicatorOrder.Size = new System.Drawing.Size(114, 114);
            this.loadingIndicatorOrder.TabIndex = 9;
            this.loadingIndicatorOrder.Text = "progressIndicator1";
            this.loadingIndicatorOrder.Visible = false;
            // 
            // AdminOrderContent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(896, 432);
            this.Controls.Add(this.tlpOrder);
            this.Name = "AdminOrderContent";
            this.Text = "AdminOrderContent";
            this.Load += new System.EventHandler(this.AdminOrderContent_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbIcon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).EndInit();
            this.pnlTotalOrders.ResumeLayout(false);
            this.pnlTotalOrders.PerformLayout();
            this.pnlStatus.ResumeLayout(false);
            this.tlpOrder.ResumeLayout(false);
            this.tlpOrder.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private ReaLTaiizor.Controls.Panel pnlHeader;
        private System.Windows.Forms.PictureBox pbIcon;
        private System.Windows.Forms.Label lblOrder;
        private System.Windows.Forms.Label lblCustomerOrders;
        private System.Windows.Forms.ComboBox cbOrderCategory;
        private System.Windows.Forms.ComboBox cbOrderBrand;
        private System.Windows.Forms.ComboBox cbOrderStatus;
        private System.Windows.Forms.DateTimePicker dtpOrderDate;
        private System.Windows.Forms.Label lblOrderDate;
        private System.Windows.Forms.DataGridView dgvOrders;
        private System.Windows.Forms.Panel pnlTotalOrders;
        private System.Windows.Forms.Label lblTotalOrders;
        private System.Windows.Forms.Panel pnlStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblListOfOrders;
        private System.Windows.Forms.TextBox txtSearchOrderID;
        private System.Windows.Forms.Button btnOrderGo;
        private System.Windows.Forms.TableLayoutPanel tlpOrder;
        private System.Windows.Forms.Panel panel1;
        private ReaLTaiizor.Controls.ProgressIndicator loadingIndicatorOrder;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnOrderID;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnOrderCustomer;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnOrderTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnOrderPaymentMethod;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnOrderPaymentStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnOrderStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnOrderDate;
        private System.Windows.Forms.DataGridViewImageColumn columnOrderViewReceipt;
        private System.Windows.Forms.DataGridViewButtonColumn columnOrderUpdateStatus;
        private System.Windows.Forms.Label lblHeaderSubtitle;
    }
}