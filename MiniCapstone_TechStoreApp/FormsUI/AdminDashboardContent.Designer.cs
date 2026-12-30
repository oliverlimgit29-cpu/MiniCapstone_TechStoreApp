namespace MiniCapstone_TechStoreApp.FormsUI
{
    partial class AdminDashboardContent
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tblPanelAdminDashboard = new System.Windows.Forms.TableLayoutPanel();
            this.pnlDiscounts = new System.Windows.Forms.Panel();
            this.lblActiveDiscounts = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.pnlTotalCustomers = new System.Windows.Forms.Panel();
            this.label = new System.Windows.Forms.Label();
            this.lblTotalOrders = new System.Windows.Forms.Label();
            this.pnlTotalSales = new System.Windows.Forms.Panel();
            this.lblTotalSales = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pnlTotalOrders = new System.Windows.Forms.Panel();
            this.lblNewCustomers = new System.Windows.Forms.Label();
            this.lbl = new System.Windows.Forms.Label();
            this.pnlSalesOverview = new System.Windows.Forms.Panel();
            this.loadingIndicatorSales = new ReaLTaiizor.Controls.ProgressIndicator();
            this.chartSalesOverview = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.pnlRecentOrders = new System.Windows.Forms.Panel();
            this.loadingIndicatorOrder = new ReaLTaiizor.Controls.ProgressIndicator();
            this.dgvRecentOrders = new ReaLTaiizor.Controls.PoisonDataGridView();
            this.OrderID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Customer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Total = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Date = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlRecentOrdersHeader = new System.Windows.Forms.Panel();
            this.label11 = new System.Windows.Forms.Label();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.pbIcon = new System.Windows.Forms.PictureBox();
            this.lblHeaderSubtitle = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.rbtn12Months = new System.Windows.Forms.RadioButton();
            this.label3 = new System.Windows.Forms.Label();
            this.rbtn6Months = new System.Windows.Forms.RadioButton();
            this.rbtn3Months = new System.Windows.Forms.RadioButton();
            this.tblPanelAdminDashboard.SuspendLayout();
            this.pnlDiscounts.SuspendLayout();
            this.pnlTotalCustomers.SuspendLayout();
            this.pnlTotalSales.SuspendLayout();
            this.pnlTotalOrders.SuspendLayout();
            this.pnlSalesOverview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartSalesOverview)).BeginInit();
            this.pnlRecentOrders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentOrders)).BeginInit();
            this.pnlRecentOrdersHeader.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbIcon)).BeginInit();
            this.pnlFilter.SuspendLayout();
            this.SuspendLayout();
            // 
            // tblPanelAdminDashboard
            // 
            this.tblPanelAdminDashboard.BackColor = System.Drawing.Color.Gainsboro;
            this.tblPanelAdminDashboard.ColumnCount = 8;
            this.tblPanelAdminDashboard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.83784F));
            this.tblPanelAdminDashboard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.04955F));
            this.tblPanelAdminDashboard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tblPanelAdminDashboard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tblPanelAdminDashboard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tblPanelAdminDashboard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tblPanelAdminDashboard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.83784F));
            this.tblPanelAdminDashboard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.16216F));
            this.tblPanelAdminDashboard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tblPanelAdminDashboard.Controls.Add(this.pnlDiscounts, 6, 2);
            this.tblPanelAdminDashboard.Controls.Add(this.pnlTotalCustomers, 4, 2);
            this.tblPanelAdminDashboard.Controls.Add(this.pnlTotalSales, 0, 2);
            this.tblPanelAdminDashboard.Controls.Add(this.pnlTotalOrders, 2, 2);
            this.tblPanelAdminDashboard.Controls.Add(this.pnlSalesOverview, 0, 3);
            this.tblPanelAdminDashboard.Controls.Add(this.pnlRecentOrders, 4, 3);
            this.tblPanelAdminDashboard.Controls.Add(this.pnlHeader, 0, 0);
            this.tblPanelAdminDashboard.Controls.Add(this.pnlFilter, 0, 1);
            this.tblPanelAdminDashboard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblPanelAdminDashboard.Location = new System.Drawing.Point(0, 0);
            this.tblPanelAdminDashboard.Name = "tblPanelAdminDashboard";
            this.tblPanelAdminDashboard.RowCount = 5;
            this.tblPanelAdminDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 18.89923F));
            this.tblPanelAdminDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tblPanelAdminDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 15.75F));
            this.tblPanelAdminDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 19.75F));
            this.tblPanelAdminDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45.04379F));
            this.tblPanelAdminDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tblPanelAdminDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tblPanelAdminDashboard.Size = new System.Drawing.Size(888, 450);
            this.tblPanelAdminDashboard.TabIndex = 0;
            // 
            // pnlDiscounts
            // 
            this.pnlDiscounts.BackColor = System.Drawing.Color.White;
            this.tblPanelAdminDashboard.SetColumnSpan(this.pnlDiscounts, 2);
            this.pnlDiscounts.Controls.Add(this.lblActiveDiscounts);
            this.pnlDiscounts.Controls.Add(this.label9);
            this.pnlDiscounts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDiscounts.Location = new System.Drawing.Point(668, 129);
            this.pnlDiscounts.Name = "pnlDiscounts";
            this.pnlDiscounts.Size = new System.Drawing.Size(217, 57);
            this.pnlDiscounts.TabIndex = 6;
            // 
            // lblActiveDiscounts
            // 
            this.lblActiveDiscounts.AutoSize = true;
            this.lblActiveDiscounts.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblActiveDiscounts.ForeColor = System.Drawing.Color.Black;
            this.lblActiveDiscounts.Location = new System.Drawing.Point(18, 38);
            this.lblActiveDiscounts.Name = "lblActiveDiscounts";
            this.lblActiveDiscounts.Size = new System.Drawing.Size(16, 18);
            this.lblActiveDiscounts.TabIndex = 4;
            this.lblActiveDiscounts.Text = "0";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.Black;
            this.label9.Location = new System.Drawing.Point(18, 14);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(118, 18);
            this.label9.TabIndex = 5;
            this.label9.Text = "Active Discounts";
            // 
            // pnlTotalCustomers
            // 
            this.pnlTotalCustomers.BackColor = System.Drawing.Color.White;
            this.tblPanelAdminDashboard.SetColumnSpan(this.pnlTotalCustomers, 2);
            this.pnlTotalCustomers.Controls.Add(this.label);
            this.pnlTotalCustomers.Controls.Add(this.lblTotalOrders);
            this.pnlTotalCustomers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTotalCustomers.Location = new System.Drawing.Point(446, 129);
            this.pnlTotalCustomers.Name = "pnlTotalCustomers";
            this.pnlTotalCustomers.Size = new System.Drawing.Size(216, 57);
            this.pnlTotalCustomers.TabIndex = 3;
            // 
            // label
            // 
            this.label.AutoSize = true;
            this.label.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label.ForeColor = System.Drawing.Color.Black;
            this.label.Location = new System.Drawing.Point(21, 14);
            this.label.Name = "label";
            this.label.Size = new System.Drawing.Size(111, 18);
            this.label.TabIndex = 3;
            this.label.Text = "Pending Orders";
            // 
            // lblTotalOrders
            // 
            this.lblTotalOrders.AutoSize = true;
            this.lblTotalOrders.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalOrders.ForeColor = System.Drawing.Color.Black;
            this.lblTotalOrders.Location = new System.Drawing.Point(21, 38);
            this.lblTotalOrders.Name = "lblTotalOrders";
            this.lblTotalOrders.Size = new System.Drawing.Size(16, 18);
            this.lblTotalOrders.TabIndex = 3;
            this.lblTotalOrders.Text = "0";
            // 
            // pnlTotalSales
            // 
            this.pnlTotalSales.BackColor = System.Drawing.Color.White;
            this.tblPanelAdminDashboard.SetColumnSpan(this.pnlTotalSales, 2);
            this.pnlTotalSales.Controls.Add(this.lblTotalSales);
            this.pnlTotalSales.Controls.Add(this.label2);
            this.pnlTotalSales.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTotalSales.ForeColor = System.Drawing.SystemColors.ControlText;
            this.pnlTotalSales.Location = new System.Drawing.Point(3, 129);
            this.pnlTotalSales.Name = "pnlTotalSales";
            this.pnlTotalSales.Size = new System.Drawing.Size(215, 57);
            this.pnlTotalSales.TabIndex = 1;
            // 
            // lblTotalSales
            // 
            this.lblTotalSales.AutoSize = true;
            this.lblTotalSales.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalSales.ForeColor = System.Drawing.Color.Black;
            this.lblTotalSales.Location = new System.Drawing.Point(20, 38);
            this.lblTotalSales.Name = "lblTotalSales";
            this.lblTotalSales.Size = new System.Drawing.Size(74, 18);
            this.lblTotalSales.TabIndex = 2;
            this.lblTotalSales.Text = "₱0,000.00";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(20, 14);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(96, 18);
            this.label2.TabIndex = 1;
            this.label2.Text = "Recent Sales";
            // 
            // pnlTotalOrders
            // 
            this.pnlTotalOrders.BackColor = System.Drawing.Color.White;
            this.tblPanelAdminDashboard.SetColumnSpan(this.pnlTotalOrders, 2);
            this.pnlTotalOrders.Controls.Add(this.lblNewCustomers);
            this.pnlTotalOrders.Controls.Add(this.lbl);
            this.pnlTotalOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTotalOrders.ForeColor = System.Drawing.SystemColors.ControlText;
            this.pnlTotalOrders.Location = new System.Drawing.Point(224, 129);
            this.pnlTotalOrders.Name = "pnlTotalOrders";
            this.pnlTotalOrders.Size = new System.Drawing.Size(216, 57);
            this.pnlTotalOrders.TabIndex = 2;
            // 
            // lblNewCustomers
            // 
            this.lblNewCustomers.AutoSize = true;
            this.lblNewCustomers.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNewCustomers.ForeColor = System.Drawing.Color.Black;
            this.lblNewCustomers.Location = new System.Drawing.Point(24, 38);
            this.lblNewCustomers.Name = "lblNewCustomers";
            this.lblNewCustomers.Size = new System.Drawing.Size(16, 18);
            this.lblNewCustomers.TabIndex = 4;
            this.lblNewCustomers.Text = "0";
            // 
            // lbl
            // 
            this.lbl.AutoSize = true;
            this.lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl.ForeColor = System.Drawing.Color.Black;
            this.lbl.Location = new System.Drawing.Point(24, 14);
            this.lbl.Name = "lbl";
            this.lbl.Size = new System.Drawing.Size(116, 18);
            this.lbl.TabIndex = 5;
            this.lbl.Text = "New Customers";
            // 
            // pnlSalesOverview
            // 
            this.pnlSalesOverview.BackColor = System.Drawing.Color.White;
            this.tblPanelAdminDashboard.SetColumnSpan(this.pnlSalesOverview, 4);
            this.pnlSalesOverview.Controls.Add(this.loadingIndicatorSales);
            this.pnlSalesOverview.Controls.Add(this.chartSalesOverview);
            this.pnlSalesOverview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSalesOverview.Location = new System.Drawing.Point(3, 192);
            this.pnlSalesOverview.Name = "pnlSalesOverview";
            this.tblPanelAdminDashboard.SetRowSpan(this.pnlSalesOverview, 2);
            this.pnlSalesOverview.Size = new System.Drawing.Size(437, 255);
            this.pnlSalesOverview.TabIndex = 4;
            // 
            // loadingIndicatorSales
            // 
            this.loadingIndicatorSales.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.loadingIndicatorSales.Location = new System.Drawing.Point(166, 75);
            this.loadingIndicatorSales.MinimumSize = new System.Drawing.Size(50, 50);
            this.loadingIndicatorSales.Name = "loadingIndicatorSales";
            this.loadingIndicatorSales.P_AnimationColor = System.Drawing.Color.DimGray;
            this.loadingIndicatorSales.P_AnimationSpeed = 100;
            this.loadingIndicatorSales.P_BaseColor = System.Drawing.Color.DarkGray;
            this.loadingIndicatorSales.Size = new System.Drawing.Size(105, 105);
            this.loadingIndicatorSales.TabIndex = 7;
            this.loadingIndicatorSales.Text = "progressIndicator1";
            this.loadingIndicatorSales.Visible = false;
            // 
            // chartSalesOverview
            // 
            chartArea2.Name = "ChartArea1";
            this.chartSalesOverview.ChartAreas.Add(chartArea2);
            this.chartSalesOverview.Dock = System.Windows.Forms.DockStyle.Fill;
            legend2.Name = "Legend1";
            this.chartSalesOverview.Legends.Add(legend2);
            this.chartSalesOverview.Location = new System.Drawing.Point(0, 0);
            this.chartSalesOverview.Name = "chartSalesOverview";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chartSalesOverview.Series.Add(series2);
            this.chartSalesOverview.Size = new System.Drawing.Size(437, 255);
            this.chartSalesOverview.TabIndex = 5;
            this.chartSalesOverview.Text = "chart1";
            // 
            // pnlRecentOrders
            // 
            this.pnlRecentOrders.BackColor = System.Drawing.Color.White;
            this.tblPanelAdminDashboard.SetColumnSpan(this.pnlRecentOrders, 4);
            this.pnlRecentOrders.Controls.Add(this.loadingIndicatorOrder);
            this.pnlRecentOrders.Controls.Add(this.dgvRecentOrders);
            this.pnlRecentOrders.Controls.Add(this.pnlRecentOrdersHeader);
            this.pnlRecentOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRecentOrders.Location = new System.Drawing.Point(446, 192);
            this.pnlRecentOrders.Name = "pnlRecentOrders";
            this.tblPanelAdminDashboard.SetRowSpan(this.pnlRecentOrders, 2);
            this.pnlRecentOrders.Size = new System.Drawing.Size(439, 255);
            this.pnlRecentOrders.TabIndex = 5;
            // 
            // loadingIndicatorOrder
            // 
            this.loadingIndicatorOrder.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.loadingIndicatorOrder.Location = new System.Drawing.Point(167, 75);
            this.loadingIndicatorOrder.MinimumSize = new System.Drawing.Size(50, 50);
            this.loadingIndicatorOrder.Name = "loadingIndicatorOrder";
            this.loadingIndicatorOrder.P_AnimationColor = System.Drawing.Color.DimGray;
            this.loadingIndicatorOrder.P_AnimationSpeed = 100;
            this.loadingIndicatorOrder.P_BaseColor = System.Drawing.Color.DarkGray;
            this.loadingIndicatorOrder.Size = new System.Drawing.Size(105, 105);
            this.loadingIndicatorOrder.TabIndex = 6;
            this.loadingIndicatorOrder.Text = "progressIndicator1";
            this.loadingIndicatorOrder.Visible = false;
            // 
            // dgvRecentOrders
            // 
            this.dgvRecentOrders.AllowUserToAddRows = false;
            this.dgvRecentOrders.AllowUserToDeleteRows = false;
            this.dgvRecentOrders.AllowUserToResizeColumns = false;
            this.dgvRecentOrders.AllowUserToResizeRows = false;
            this.dgvRecentOrders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRecentOrders.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dgvRecentOrders.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRecentOrders.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dgvRecentOrders.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvRecentOrders.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvRecentOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRecentOrders.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.OrderID,
            this.Customer,
            this.Total,
            this.Status,
            this.Date});
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.DodgerBlue;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvRecentOrders.DefaultCellStyle = dataGridViewCellStyle5;
            this.dgvRecentOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRecentOrders.EnableHeadersVisualStyles = false;
            this.dgvRecentOrders.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.dgvRecentOrders.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dgvRecentOrders.Location = new System.Drawing.Point(0, 29);
            this.dgvRecentOrders.Name = "dgvRecentOrders";
            this.dgvRecentOrders.ReadOnly = true;
            this.dgvRecentOrders.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvRecentOrders.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dgvRecentOrders.RowHeadersVisible = false;
            this.dgvRecentOrders.RowHeadersWidth = 20;
            this.dgvRecentOrders.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgvRecentOrders.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvRecentOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecentOrders.ShowCellErrors = false;
            this.dgvRecentOrders.ShowRowErrors = false;
            this.dgvRecentOrders.Size = new System.Drawing.Size(439, 226);
            this.dgvRecentOrders.TabIndex = 5;
            // 
            // OrderID
            // 
            this.OrderID.HeaderText = "OrderID";
            this.OrderID.Name = "OrderID";
            this.OrderID.ReadOnly = true;
            // 
            // Customer
            // 
            this.Customer.HeaderText = "Customer";
            this.Customer.Name = "Customer";
            this.Customer.ReadOnly = true;
            // 
            // Total
            // 
            this.Total.HeaderText = "Total";
            this.Total.Name = "Total";
            this.Total.ReadOnly = true;
            // 
            // Status
            // 
            this.Status.HeaderText = "Status";
            this.Status.Name = "Status";
            this.Status.ReadOnly = true;
            // 
            // Date
            // 
            this.Date.HeaderText = "Date";
            this.Date.Name = "Date";
            this.Date.ReadOnly = true;
            // 
            // pnlRecentOrdersHeader
            // 
            this.pnlRecentOrdersHeader.Controls.Add(this.label11);
            this.pnlRecentOrdersHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlRecentOrdersHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlRecentOrdersHeader.Name = "pnlRecentOrdersHeader";
            this.pnlRecentOrdersHeader.Size = new System.Drawing.Size(439, 29);
            this.pnlRecentOrdersHeader.TabIndex = 6;
            // 
            // label11
            // 
            this.label11.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.Black;
            this.label11.Location = new System.Drawing.Point(160, 8);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(118, 18);
            this.label11.TabIndex = 4;
            this.label11.Text = "Recent Orders";
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(51)))), ((int)(((byte)(63)))));
            this.tblPanelAdminDashboard.SetColumnSpan(this.pnlHeader, 8);
            this.pnlHeader.Controls.Add(this.pbIcon);
            this.pnlHeader.Controls.Add(this.lblHeaderSubtitle);
            this.pnlHeader.Controls.Add(this.label1);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(3, 3);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(882, 70);
            this.pnlHeader.TabIndex = 0;
            // 
            // pbIcon
            // 
            this.pbIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(51)))), ((int)(((byte)(63)))));
            this.pbIcon.Image = global::MiniCapstone_TechStoreApp.Properties.Resources.dashboard;
            this.pbIcon.Location = new System.Drawing.Point(23, 17);
            this.pbIcon.Margin = new System.Windows.Forms.Padding(2);
            this.pbIcon.Name = "pbIcon";
            this.pbIcon.Size = new System.Drawing.Size(24, 24);
            this.pbIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbIcon.TabIndex = 6;
            this.pbIcon.TabStop = false;
            // 
            // lblHeaderSubtitle
            // 
            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.LightSkyBlue;
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(18, 48);
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.Size = new System.Drawing.Size(189, 13);
            this.lblHeaderSubtitle.TabIndex = 5;
            this.lblHeaderSubtitle.Text = "View sales overview and recent orders";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(63, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(97, 20);
            this.label1.TabIndex = 4;
            this.label1.Text = "Dashboard";
            // 
            // pnlFilter
            // 
            this.pnlFilter.BackColor = System.Drawing.Color.White;
            this.tblPanelAdminDashboard.SetColumnSpan(this.pnlFilter, 4);
            this.pnlFilter.Controls.Add(this.rbtn12Months);
            this.pnlFilter.Controls.Add(this.label3);
            this.pnlFilter.Controls.Add(this.rbtn6Months);
            this.pnlFilter.Controls.Add(this.rbtn3Months);
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFilter.Location = new System.Drawing.Point(3, 79);
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Size = new System.Drawing.Size(437, 44);
            this.pnlFilter.TabIndex = 8;
            // 
            // rbtn12Months
            // 
            this.rbtn12Months.AutoSize = true;
            this.rbtn12Months.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtn12Months.ForeColor = System.Drawing.Color.Black;
            this.rbtn12Months.Location = new System.Drawing.Point(331, 11);
            this.rbtn12Months.Name = "rbtn12Months";
            this.rbtn12Months.Size = new System.Drawing.Size(62, 21);
            this.rbtn12Months.TabIndex = 12;
            this.rbtn12Months.TabStop = true;
            this.rbtn12Months.Text = "1 Year";
            this.rbtn12Months.UseCompatibleTextRendering = true;
            this.rbtn12Months.UseVisualStyleBackColor = true;
            this.rbtn12Months.CheckedChanged += new System.EventHandler(this.rbtn12Months_CheckedChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(8, 11);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(66, 22);
            this.label3.TabIndex = 9;
            this.label3.Text = "Filter By:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label3.UseCompatibleTextRendering = true;
            // 
            // rbtn6Months
            // 
            this.rbtn6Months.AutoSize = true;
            this.rbtn6Months.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtn6Months.ForeColor = System.Drawing.Color.Black;
            this.rbtn6Months.Location = new System.Drawing.Point(221, 11);
            this.rbtn6Months.Name = "rbtn6Months";
            this.rbtn6Months.Size = new System.Drawing.Size(78, 21);
            this.rbtn6Months.TabIndex = 11;
            this.rbtn6Months.TabStop = true;
            this.rbtn6Months.Text = "6 Months";
            this.rbtn6Months.UseCompatibleTextRendering = true;
            this.rbtn6Months.UseVisualStyleBackColor = true;
            this.rbtn6Months.CheckedChanged += new System.EventHandler(this.rbtn6Months_CheckedChanged);
            // 
            // rbtn3Months
            // 
            this.rbtn3Months.AutoSize = true;
            this.rbtn3Months.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtn3Months.ForeColor = System.Drawing.Color.Black;
            this.rbtn3Months.Location = new System.Drawing.Point(111, 12);
            this.rbtn3Months.Name = "rbtn3Months";
            this.rbtn3Months.Size = new System.Drawing.Size(78, 21);
            this.rbtn3Months.TabIndex = 10;
            this.rbtn3Months.TabStop = true;
            this.rbtn3Months.Text = "3 Months";
            this.rbtn3Months.UseCompatibleTextRendering = true;
            this.rbtn3Months.UseVisualStyleBackColor = true;
            this.rbtn3Months.CheckedChanged += new System.EventHandler(this.rbtn3Months_CheckedChanged);
            // 
            // AdminDashboardContent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(888, 450);
            this.Controls.Add(this.tblPanelAdminDashboard);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "AdminDashboardContent";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "AdminDashboardContent";
            this.Load += new System.EventHandler(this.AdminDashboardContent_Load);
            this.tblPanelAdminDashboard.ResumeLayout(false);
            this.pnlDiscounts.ResumeLayout(false);
            this.pnlDiscounts.PerformLayout();
            this.pnlTotalCustomers.ResumeLayout(false);
            this.pnlTotalCustomers.PerformLayout();
            this.pnlTotalSales.ResumeLayout(false);
            this.pnlTotalSales.PerformLayout();
            this.pnlTotalOrders.ResumeLayout(false);
            this.pnlTotalOrders.PerformLayout();
            this.pnlSalesOverview.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartSalesOverview)).EndInit();
            this.pnlRecentOrders.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentOrders)).EndInit();
            this.pnlRecentOrdersHeader.ResumeLayout(false);
            this.pnlRecentOrdersHeader.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbIcon)).EndInit();
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tblPanelAdminDashboard;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlTotalSales;
        private System.Windows.Forms.Panel pnlRecentOrders;
        private System.Windows.Forms.Panel pnlTotalCustomers;
        private System.Windows.Forms.Panel pnlTotalOrders;
        private System.Windows.Forms.Panel pnlSalesOverview;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblTotalSales;
        private System.Windows.Forms.Label lblTotalOrders;
        private System.Windows.Forms.Label label;
        private System.Windows.Forms.Panel pnlDiscounts;
        private System.Windows.Forms.Label lblActiveDiscounts;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lblNewCustomers;
        private System.Windows.Forms.Label lbl;
        private System.Windows.Forms.Panel pnlRecentOrdersHeader;
        private ReaLTaiizor.Controls.PoisonDataGridView dgvRecentOrders;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSalesOverview;
        private System.Windows.Forms.DataGridViewTextBoxColumn OrderID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Customer;
        private System.Windows.Forms.DataGridViewTextBoxColumn Total;
        private System.Windows.Forms.DataGridViewTextBoxColumn Status;
        private System.Windows.Forms.DataGridViewTextBoxColumn Date;
        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.RadioButton rbtn3Months;
        private System.Windows.Forms.RadioButton rbtn12Months;
        private System.Windows.Forms.RadioButton rbtn6Months;
        private ReaLTaiizor.Controls.ProgressIndicator loadingIndicatorOrder;
        private ReaLTaiizor.Controls.ProgressIndicator loadingIndicatorSales;
        private System.Windows.Forms.Label lblHeaderSubtitle;
        private System.Windows.Forms.PictureBox pbIcon;
    }
}