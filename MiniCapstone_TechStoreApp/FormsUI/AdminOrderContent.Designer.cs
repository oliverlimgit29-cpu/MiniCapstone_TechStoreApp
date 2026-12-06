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
            this.pnlHeader = new ReaLTaiizor.Controls.Panel();
            this.pbIcon = new System.Windows.Forms.PictureBox();
            this.lblOrder = new System.Windows.Forms.Label();
            this.lblCustomerOrders = new System.Windows.Forms.Label();
            this.cbOrderCategory = new System.Windows.Forms.ComboBox();
            this.cbOrderBrand = new System.Windows.Forms.ComboBox();
            this.cbOrderStatus = new System.Windows.Forms.ComboBox();
            this.dtpOrderDate = new System.Windows.Forms.DateTimePicker();
            this.lblOrderDate = new System.Windows.Forms.Label();
            this.dgvListOfOrders = new System.Windows.Forms.DataGridView();
            this.columnOrderID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnOrderCustomer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnOrderPaidBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnOrderTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnOrderStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTotalOrders = new System.Windows.Forms.Panel();
            this.lblTotalOrdersNumber = new System.Windows.Forms.Label();
            this.lblTotalOrders = new System.Windows.Forms.Label();
            this.pnlStatus = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblTotalStatusNumber = new System.Windows.Forms.Label();
            this.lblTotalStatus = new System.Windows.Forms.Label();
            this.lblListOfOrders = new System.Windows.Forms.Label();
            this.txtSearchOrderID = new System.Windows.Forms.TextBox();
            this.btnOrderGo = new System.Windows.Forms.Button();
            this.tlpOrder = new System.Windows.Forms.TableLayoutPanel();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbIcon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListOfOrders)).BeginInit();
            this.pnlTotalOrders.SuspendLayout();
            this.pnlStatus.SuspendLayout();
            this.tlpOrder.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(51)))), ((int)(((byte)(63)))));
            this.tlpOrder.SetColumnSpan(this.pnlHeader, 9);
            this.pnlHeader.Controls.Add(this.pbIcon);
            this.pnlHeader.Controls.Add(this.lblOrder);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHeader.EdgeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(41)))), ((int)(((byte)(50)))));
            this.pnlHeader.Location = new System.Drawing.Point(3, 3);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(5);
            this.pnlHeader.Size = new System.Drawing.Size(1338, 97);
            this.pnlHeader.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            this.pnlHeader.TabIndex = 1;
            this.pnlHeader.Text = "panel1";
            // 
            // pbIcon
            // 
            this.pbIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(51)))), ((int)(((byte)(63)))));
            this.pbIcon.Image = global::MiniCapstone_TechStoreApp.Properties.Resources.ordericon_removebg_preview;
            this.pbIcon.Location = new System.Drawing.Point(26, 20);
            this.pbIcon.Name = "pbIcon";
            this.pbIcon.Size = new System.Drawing.Size(67, 60);
            this.pbIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbIcon.TabIndex = 1;
            this.pbIcon.TabStop = false;
            // 
            // lblOrder
            // 
            this.lblOrder.AutoSize = true;
            this.lblOrder.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOrder.ForeColor = System.Drawing.SystemColors.Control;
            this.lblOrder.Location = new System.Drawing.Point(89, 39);
            this.lblOrder.Name = "lblOrder";
            this.lblOrder.Size = new System.Drawing.Size(81, 29);
            this.lblOrder.TabIndex = 0;
            this.lblOrder.Text = "Order";
            // 
            // lblCustomerOrders
            // 
            this.lblCustomerOrders.AutoSize = true;
            this.tlpOrder.SetColumnSpan(this.lblCustomerOrders, 2);
            this.lblCustomerOrders.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomerOrders.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblCustomerOrders.Location = new System.Drawing.Point(27, 103);
            this.lblCustomerOrders.Name = "lblCustomerOrders";
            this.lblCustomerOrders.Size = new System.Drawing.Size(244, 32);
            this.lblCustomerOrders.TabIndex = 2;
            this.lblCustomerOrders.Text = "Customer Orders";
            // 
            // cbOrderCategory
            // 
            this.cbOrderCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbOrderCategory.ForeColor = System.Drawing.SystemColors.ScrollBar;
            this.cbOrderCategory.FormattingEnabled = true;
            this.cbOrderCategory.Location = new System.Drawing.Point(27, 147);
            this.cbOrderCategory.Name = "cbOrderCategory";
            this.cbOrderCategory.Size = new System.Drawing.Size(172, 33);
            this.cbOrderCategory.TabIndex = 3;
            this.cbOrderCategory.Text = "All Categories";
            // 
            // cbOrderBrand
            // 
            this.tlpOrder.SetColumnSpan(this.cbOrderBrand, 2);
            this.cbOrderBrand.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbOrderBrand.ForeColor = System.Drawing.SystemColors.ScrollBar;
            this.cbOrderBrand.FormattingEnabled = true;
            this.cbOrderBrand.Location = new System.Drawing.Point(205, 147);
            this.cbOrderBrand.Name = "cbOrderBrand";
            this.cbOrderBrand.Size = new System.Drawing.Size(172, 33);
            this.cbOrderBrand.TabIndex = 4;
            this.cbOrderBrand.Text = "All Brands";
            // 
            // cbOrderStatus
            // 
            this.cbOrderStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbOrderStatus.ForeColor = System.Drawing.SystemColors.ScrollBar;
            this.cbOrderStatus.FormattingEnabled = true;
            this.cbOrderStatus.Location = new System.Drawing.Point(383, 147);
            this.cbOrderStatus.Name = "cbOrderStatus";
            this.cbOrderStatus.Size = new System.Drawing.Size(192, 33);
            this.cbOrderStatus.TabIndex = 5;
            this.cbOrderStatus.Text = "Status";
            // 
            // dtpOrderDate
            // 
            this.dtpOrderDate.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpOrderDate.CalendarTitleBackColor = System.Drawing.SystemColors.ControlText;
            this.dtpOrderDate.CalendarTitleForeColor = System.Drawing.SystemColors.ScrollBar;
            this.dtpOrderDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpOrderDate.Location = new System.Drawing.Point(682, 147);
            this.dtpOrderDate.Name = "dtpOrderDate";
            this.dtpOrderDate.Size = new System.Drawing.Size(339, 30);
            this.dtpOrderDate.TabIndex = 6;
            // 
            // lblOrderDate
            // 
            this.lblOrderDate.AutoSize = true;
            this.lblOrderDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOrderDate.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblOrderDate.Location = new System.Drawing.Point(584, 144);
            this.lblOrderDate.Name = "lblOrderDate";
            this.lblOrderDate.Size = new System.Drawing.Size(77, 25);
            this.lblOrderDate.TabIndex = 7;
            this.lblOrderDate.Text = "DATE:";
            // 
            // dgvListOfOrders
            // 
            this.dgvListOfOrders.BackgroundColor = System.Drawing.SystemColors.ScrollBar;
            this.dgvListOfOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvListOfOrders.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.columnOrderID,
            this.columnOrderCustomer,
            this.columnOrderPaidBy,
            this.columnOrderTotal,
            this.columnOrderStatus});
            this.tlpOrder.SetColumnSpan(this.dgvListOfOrders, 7);
            this.dgvListOfOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvListOfOrders.Location = new System.Drawing.Point(27, 301);
            this.dgvListOfOrders.Name = "dgvListOfOrders";
            this.dgvListOfOrders.RowHeadersWidth = 62;
            this.dgvListOfOrders.RowTemplate.Height = 28;
            this.dgvListOfOrders.Size = new System.Drawing.Size(1296, 360);
            this.dgvListOfOrders.TabIndex = 8;
            // 
            // columnOrderID
            // 
            this.columnOrderID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.columnOrderID.HeaderText = "Order ID";
            this.columnOrderID.MinimumWidth = 8;
            this.columnOrderID.Name = "columnOrderID";
            // 
            // columnOrderCustomer
            // 
            this.columnOrderCustomer.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.columnOrderCustomer.HeaderText = "Customer";
            this.columnOrderCustomer.MinimumWidth = 8;
            this.columnOrderCustomer.Name = "columnOrderCustomer";
            // 
            // columnOrderPaidBy
            // 
            this.columnOrderPaidBy.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.columnOrderPaidBy.HeaderText = "Paid by:";
            this.columnOrderPaidBy.MinimumWidth = 8;
            this.columnOrderPaidBy.Name = "columnOrderPaidBy";
            // 
            // columnOrderTotal
            // 
            this.columnOrderTotal.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.columnOrderTotal.HeaderText = "Total";
            this.columnOrderTotal.MinimumWidth = 8;
            this.columnOrderTotal.Name = "columnOrderTotal";
            // 
            // columnOrderStatus
            // 
            this.columnOrderStatus.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.columnOrderStatus.HeaderText = "Status";
            this.columnOrderStatus.MinimumWidth = 8;
            this.columnOrderStatus.Name = "columnOrderStatus";
            // 
            // pnlTotalOrders
            // 
            this.pnlTotalOrders.BackColor = System.Drawing.Color.MidnightBlue;
            this.tlpOrder.SetColumnSpan(this.pnlTotalOrders, 2);
            this.pnlTotalOrders.Controls.Add(this.lblTotalOrdersNumber);
            this.pnlTotalOrders.Controls.Add(this.lblTotalOrders);
            this.pnlTotalOrders.Location = new System.Drawing.Point(27, 193);
            this.pnlTotalOrders.Name = "pnlTotalOrders";
            this.pnlTotalOrders.Size = new System.Drawing.Size(271, 69);
            this.pnlTotalOrders.TabIndex = 9;
            // 
            // lblTotalOrdersNumber
            // 
            this.lblTotalOrdersNumber.AutoSize = true;
            this.lblTotalOrdersNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalOrdersNumber.ForeColor = System.Drawing.Color.White;
            this.lblTotalOrdersNumber.Location = new System.Drawing.Point(141, 11);
            this.lblTotalOrdersNumber.Name = "lblTotalOrdersNumber";
            this.lblTotalOrdersNumber.Size = new System.Drawing.Size(38, 26);
            this.lblTotalOrdersNumber.TabIndex = 11;
            this.lblTotalOrdersNumber.Text = "00";
            // 
            // lblTotalOrders
            // 
            this.lblTotalOrders.AutoSize = true;
            this.lblTotalOrders.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalOrders.ForeColor = System.Drawing.Color.White;
            this.lblTotalOrders.Location = new System.Drawing.Point(6, 11);
            this.lblTotalOrders.Name = "lblTotalOrders";
            this.lblTotalOrders.Size = new System.Drawing.Size(129, 22);
            this.lblTotalOrders.TabIndex = 10;
            this.lblTotalOrders.Text = "Total Orders:";
            // 
            // pnlStatus
            // 
            this.pnlStatus.BackColor = System.Drawing.Color.MidnightBlue;
            this.tlpOrder.SetColumnSpan(this.pnlStatus, 2);
            this.pnlStatus.Controls.Add(this.lblStatus);
            this.pnlStatus.Controls.Add(this.lblTotalStatusNumber);
            this.pnlStatus.Controls.Add(this.lblTotalStatus);
            this.pnlStatus.Location = new System.Drawing.Point(304, 193);
            this.pnlStatus.Name = "pnlStatus";
            this.pnlStatus.Size = new System.Drawing.Size(272, 69);
            this.pnlStatus.TabIndex = 10;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.ForeColor = System.Drawing.Color.White;
            this.lblStatus.Location = new System.Drawing.Point(81, 11);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(87, 22);
            this.lblStatus.TabIndex = 11;
            this.lblStatus.Text = "(Status):";
            // 
            // lblTotalStatusNumber
            // 
            this.lblTotalStatusNumber.AutoSize = true;
            this.lblTotalStatusNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalStatusNumber.ForeColor = System.Drawing.Color.White;
            this.lblTotalStatusNumber.Location = new System.Drawing.Point(174, 8);
            this.lblTotalStatusNumber.Name = "lblTotalStatusNumber";
            this.lblTotalStatusNumber.Size = new System.Drawing.Size(38, 26);
            this.lblTotalStatusNumber.TabIndex = 11;
            this.lblTotalStatusNumber.Text = "00";
            // 
            // lblTotalStatus
            // 
            this.lblTotalStatus.AutoSize = true;
            this.lblTotalStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalStatus.ForeColor = System.Drawing.Color.White;
            this.lblTotalStatus.Location = new System.Drawing.Point(6, 11);
            this.lblTotalStatus.Name = "lblTotalStatus";
            this.lblTotalStatus.Size = new System.Drawing.Size(79, 22);
            this.lblTotalStatus.TabIndex = 10;
            this.lblTotalStatus.Text = "Total of";
            // 
            // lblListOfOrders
            // 
            this.lblListOfOrders.AutoSize = true;
            this.tlpOrder.SetColumnSpan(this.lblListOfOrders, 2);
            this.lblListOfOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblListOfOrders.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblListOfOrders.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblListOfOrders.Location = new System.Drawing.Point(27, 265);
            this.lblListOfOrders.Name = "lblListOfOrders";
            this.lblListOfOrders.Size = new System.Drawing.Size(271, 33);
            this.lblListOfOrders.TabIndex = 11;
            this.lblListOfOrders.Text = "List of orders:";
            // 
            // txtSearchOrderID
            // 
            this.txtSearchOrderID.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchOrderID.ForeColor = System.Drawing.SystemColors.ScrollBar;
            this.txtSearchOrderID.Location = new System.Drawing.Point(1027, 147);
            this.txtSearchOrderID.Name = "txtSearchOrderID";
            this.txtSearchOrderID.Size = new System.Drawing.Size(284, 32);
            this.txtSearchOrderID.TabIndex = 12;
            this.txtSearchOrderID.Text = "🔍︎ Search Order ID";
            // 
            // btnOrderGo
            // 
            this.btnOrderGo.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnOrderGo.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnOrderGo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOrderGo.Location = new System.Drawing.Point(584, 193);
            this.btnOrderGo.Name = "btnOrderGo";
            this.btnOrderGo.Size = new System.Drawing.Size(92, 37);
            this.btnOrderGo.TabIndex = 14;
            this.btnOrderGo.Text = "GO";
            this.btnOrderGo.UseVisualStyleBackColor = false;
            // 
            // tlpOrder
            // 
            this.tlpOrder.ColumnCount = 9;
            this.tlpOrder.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 1.785714F));
            this.tlpOrder.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 13.31845F));
            this.tlpOrder.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 7.366071F));
            this.tlpOrder.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 5.877976F));
            this.tlpOrder.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.95536F));
            this.tlpOrder.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 7.291667F));
            this.tlpOrder.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.66964F));
            this.tlpOrder.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22.47024F));
            this.tlpOrder.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 1.264881F));
            this.tlpOrder.Controls.Add(this.dgvListOfOrders, 1, 5);
            this.tlpOrder.Controls.Add(this.lblListOfOrders, 1, 4);
            this.tlpOrder.Controls.Add(this.btnOrderGo, 5, 3);
            this.tlpOrder.Controls.Add(this.pnlHeader, 0, 0);
            this.tlpOrder.Controls.Add(this.txtSearchOrderID, 7, 2);
            this.tlpOrder.Controls.Add(this.pnlStatus, 3, 3);
            this.tlpOrder.Controls.Add(this.lblCustomerOrders, 1, 1);
            this.tlpOrder.Controls.Add(this.pnlTotalOrders, 1, 3);
            this.tlpOrder.Controls.Add(this.cbOrderCategory, 1, 2);
            this.tlpOrder.Controls.Add(this.cbOrderBrand, 2, 2);
            this.tlpOrder.Controls.Add(this.cbOrderStatus, 4, 2);
            this.tlpOrder.Controls.Add(this.lblOrderDate, 5, 2);
            this.tlpOrder.Controls.Add(this.dtpOrderDate, 6, 2);
            this.tlpOrder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpOrder.Location = new System.Drawing.Point(0, 0);
            this.tlpOrder.Name = "tlpOrder";
            this.tlpOrder.RowCount = 6;
            this.tlpOrder.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 15.66265F));
            this.tlpOrder.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.325301F));
            this.tlpOrder.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.078313F));
            this.tlpOrder.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.44578F));
            this.tlpOrder.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 5.120482F));
            this.tlpOrder.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 54.96988F));
            this.tlpOrder.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpOrder.Size = new System.Drawing.Size(1344, 664);
            this.tlpOrder.TabIndex = 15;
            // 
            // AdminOrderContent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1344, 664);
            this.Controls.Add(this.tlpOrder);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "AdminOrderContent";
            this.Text = "AdminOrderContent";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbIcon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListOfOrders)).EndInit();
            this.pnlTotalOrders.ResumeLayout(false);
            this.pnlTotalOrders.PerformLayout();
            this.pnlStatus.ResumeLayout(false);
            this.pnlStatus.PerformLayout();
            this.tlpOrder.ResumeLayout(false);
            this.tlpOrder.PerformLayout();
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
        private System.Windows.Forms.DataGridView dgvListOfOrders;
        private System.Windows.Forms.Panel pnlTotalOrders;
        private System.Windows.Forms.Label lblTotalOrdersNumber;
        private System.Windows.Forms.Label lblTotalOrders;
        private System.Windows.Forms.Panel pnlStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblTotalStatusNumber;
        private System.Windows.Forms.Label lblTotalStatus;
        private System.Windows.Forms.Label lblListOfOrders;
        private System.Windows.Forms.TextBox txtSearchOrderID;
        private System.Windows.Forms.Button btnOrderGo;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnOrderID;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnOrderCustomer;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnOrderPaidBy;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnOrderTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnOrderStatus;
        private System.Windows.Forms.TableLayoutPanel tlpOrder;
    }
}