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
            this.dgvDiscountRecords = new System.Windows.Forms.DataGridView();
            this.nudUsageLimit = new System.Windows.Forms.NumericUpDown();
            this.lblUsageLimit = new System.Windows.Forms.Label();
            this.pnlHeader2 = new System.Windows.Forms.Panel();
            this.dgvProductList = new System.Windows.Forms.DataGridView();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbIcon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiscountRecords)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUsageLimit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductList)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(51)))), ((int)(((byte)(63)))));
            this.pnlHeader.Controls.Add(this.lblHeaderSubtitle);
            this.pnlHeader.Controls.Add(this.pbIcon);
            this.pnlHeader.Controls.Add(this.lblDiscountManagement);
            this.pnlHeader.EdgeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(41)))), ((int)(((byte)(50)))));
            this.pnlHeader.Location = new System.Drawing.Point(-3, -1);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(5);
            this.pnlHeader.Size = new System.Drawing.Size(669, 134);
            this.pnlHeader.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.Text = "panel1";
            // 
            // lblHeaderSubtitle
            // 
            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.LightSkyBlue;
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(30, 86);
            this.lblHeaderSubtitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.Size = new System.Drawing.Size(382, 20);
            this.lblHeaderSubtitle.TabIndex = 2;
            this.lblHeaderSubtitle.Text = "Manage product discounts and promotional offers.";
            // 
            // pbIcon
            // 
            this.pbIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(51)))), ((int)(((byte)(63)))));
            this.pbIcon.Image = global::MiniCapstone_TechStoreApp.Properties.Resources.Mentahan_foto_removebg_preview;
            this.pbIcon.Location = new System.Drawing.Point(25, 23);
            this.pbIcon.Name = "pbIcon";
            this.pbIcon.Size = new System.Drawing.Size(67, 60);
            this.pbIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbIcon.TabIndex = 1;
            this.pbIcon.TabStop = false;
            // 
            // lblDiscountManagement
            // 
            this.lblDiscountManagement.AutoSize = true;
            this.lblDiscountManagement.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiscountManagement.ForeColor = System.Drawing.SystemColors.Control;
            this.lblDiscountManagement.Location = new System.Drawing.Point(88, 42);
            this.lblDiscountManagement.Name = "lblDiscountManagement";
            this.lblDiscountManagement.Size = new System.Drawing.Size(271, 29);
            this.lblDiscountManagement.TabIndex = 0;
            this.lblDiscountManagement.Text = "Discount Management";
            // 
            // lblDiscountDetails
            // 
            this.lblDiscountDetails.AutoSize = true;
            this.lblDiscountDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiscountDetails.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblDiscountDetails.Location = new System.Drawing.Point(17, 150);
            this.lblDiscountDetails.Name = "lblDiscountDetails";
            this.lblDiscountDetails.Size = new System.Drawing.Size(202, 29);
            this.lblDiscountDetails.TabIndex = 1;
            this.lblDiscountDetails.Text = "Discount Details";
            // 
            // lblID
            // 
            this.lblID.AutoSize = true;
            this.lblID.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblID.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblID.Location = new System.Drawing.Point(31, 185);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(112, 25);
            this.lblID.TabIndex = 2;
            this.lblID.Text = "Discount ID";
            // 
            // lblDiscountID
            // 
            this.lblDiscountID.AutoSize = true;
            this.lblDiscountID.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiscountID.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblDiscountID.Location = new System.Drawing.Point(31, 222);
            this.lblDiscountID.Name = "lblDiscountID";
            this.lblDiscountID.Size = new System.Drawing.Size(33, 25);
            this.lblDiscountID.TabIndex = 3;
            this.lblDiscountID.Text = "ID";
            // 
            // lblDiscountName
            // 
            this.lblDiscountName.AutoSize = true;
            this.lblDiscountName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiscountName.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblDiscountName.Location = new System.Drawing.Point(293, 185);
            this.lblDiscountName.Name = "lblDiscountName";
            this.lblDiscountName.Size = new System.Drawing.Size(145, 25);
            this.lblDiscountName.TabIndex = 4;
            this.lblDiscountName.Text = "Discount Name";
            // 
            // txtDiscountName
            // 
            this.txtDiscountName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDiscountName.ForeColor = System.Drawing.SystemColors.ControlText;
            this.txtDiscountName.Location = new System.Drawing.Point(304, 222);
            this.txtDiscountName.Name = "txtDiscountName";
            this.txtDiscountName.Size = new System.Drawing.Size(221, 30);
            this.txtDiscountName.TabIndex = 5;
            this.txtDiscountName.Text = "Enter discount name";
            // 
            // lblProduct
            // 
            this.lblProduct.AutoSize = true;
            this.lblProduct.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProduct.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblProduct.Location = new System.Drawing.Point(681, 69);
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.Size = new System.Drawing.Size(79, 25);
            this.lblProduct.TabIndex = 6;
            this.lblProduct.Text = "Product";
            // 
            // lblDiscountType
            // 
            this.lblDiscountType.AutoSize = true;
            this.lblDiscountType.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiscountType.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblDiscountType.Location = new System.Drawing.Point(31, 258);
            this.lblDiscountType.Name = "lblDiscountType";
            this.lblDiscountType.Size = new System.Drawing.Size(111, 25);
            this.lblDiscountType.TabIndex = 7;
            this.lblDiscountType.Text = "Discount %";
            // 
            // cbProduct
            // 
            this.cbProduct.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbProduct.ForeColor = System.Drawing.SystemColors.ControlText;
            this.cbProduct.FormattingEnabled = true;
            this.cbProduct.Location = new System.Drawing.Point(686, 100);
            this.cbProduct.Name = "cbProduct";
            this.cbProduct.Size = new System.Drawing.Size(207, 33);
            this.cbProduct.TabIndex = 8;
            this.cbProduct.Text = "Select Product";
            // 
            // lblDiscountValue
            // 
            this.lblDiscountValue.AutoSize = true;
            this.lblDiscountValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiscountValue.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblDiscountValue.Location = new System.Drawing.Point(293, 258);
            this.lblDiscountValue.Name = "lblDiscountValue";
            this.lblDiscountValue.Size = new System.Drawing.Size(144, 25);
            this.lblDiscountValue.TabIndex = 10;
            this.lblDiscountValue.Text = "Discount Value";
            // 
            // lblStartDate
            // 
            this.lblStartDate.AutoSize = true;
            this.lblStartDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStartDate.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblStartDate.Location = new System.Drawing.Point(31, 343);
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.Size = new System.Drawing.Size(105, 25);
            this.lblStartDate.TabIndex = 11;
            this.lblStartDate.Text = "Start Date:";
            // 
            // txtDiscountValue
            // 
            this.txtDiscountValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDiscountValue.ForeColor = System.Drawing.SystemColors.ControlText;
            this.txtDiscountValue.Location = new System.Drawing.Point(304, 289);
            this.txtDiscountValue.Name = "txtDiscountValue";
            this.txtDiscountValue.Size = new System.Drawing.Size(221, 30);
            this.txtDiscountValue.TabIndex = 12;
            this.txtDiscountValue.Text = "Enter Discount Value";
            // 
            // lblEndDate
            // 
            this.lblEndDate.AutoSize = true;
            this.lblEndDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEndDate.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblEndDate.Location = new System.Drawing.Point(31, 422);
            this.lblEndDate.Name = "lblEndDate";
            this.lblEndDate.Size = new System.Drawing.Size(99, 25);
            this.lblEndDate.TabIndex = 13;
            this.lblEndDate.Text = "End Date:";
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.CalendarTitleBackColor = System.Drawing.SystemColors.ControlText;
            this.dtpStartDate.CalendarTitleForeColor = System.Drawing.SystemColors.ScrollBar;
            this.dtpStartDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpStartDate.Location = new System.Drawing.Point(36, 371);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(360, 30);
            this.dtpStartDate.TabIndex = 14;
            // 
            // cbDiscountPercentage
            // 
            this.cbDiscountPercentage.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbDiscountPercentage.ForeColor = System.Drawing.SystemColors.ControlText;
            this.cbDiscountPercentage.FormattingEnabled = true;
            this.cbDiscountPercentage.Location = new System.Drawing.Point(36, 289);
            this.cbDiscountPercentage.Name = "cbDiscountPercentage";
            this.cbDiscountPercentage.Size = new System.Drawing.Size(207, 33);
            this.cbDiscountPercentage.TabIndex = 9;
            this.cbDiscountPercentage.Text = "Percentage (%)";
            this.cbDiscountPercentage.SelectedIndexChanged += new System.EventHandler(this.cbDiscountPercentage_SelectedIndexChanged);
            // 
            // dtpEndDate
            // 
            this.dtpEndDate.CalendarTitleBackColor = System.Drawing.SystemColors.ControlText;
            this.dtpEndDate.CalendarTitleForeColor = System.Drawing.SystemColors.ScrollBar;
            this.dtpEndDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpEndDate.Location = new System.Drawing.Point(36, 450);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Size = new System.Drawing.Size(360, 30);
            this.dtpEndDate.TabIndex = 15;
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.Green;
            this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(36, 580);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(94, 46);
            this.btnAdd.TabIndex = 17;
            this.btnAdd.Text = "+ Add";
            this.btnAdd.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.DarkRed;
            this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(149, 580);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(94, 46);
            this.btnDelete.TabIndex = 18;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.Ivory;
            this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.ForeColor = System.Drawing.Color.Black;
            this.btnClear.Location = new System.Drawing.Point(267, 580);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(94, 46);
            this.btnClear.TabIndex = 19;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            // 
            // lblDiscountRecords
            // 
            this.lblDiscountRecords.AutoSize = true;
            this.lblDiscountRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiscountRecords.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblDiscountRecords.Location = new System.Drawing.Point(681, 386);
            this.lblDiscountRecords.Name = "lblDiscountRecords";
            this.lblDiscountRecords.Size = new System.Drawing.Size(226, 29);
            this.lblDiscountRecords.TabIndex = 20;
            this.lblDiscountRecords.Text = "Discount Records:";
            // 
            // dgvDiscountRecords
            // 
            this.dgvDiscountRecords.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDiscountRecords.Location = new System.Drawing.Point(686, 418);
            this.dgvDiscountRecords.Name = "dgvDiscountRecords";
            this.dgvDiscountRecords.RowHeadersWidth = 62;
            this.dgvDiscountRecords.RowTemplate.Height = 28;
            this.dgvDiscountRecords.Size = new System.Drawing.Size(646, 234);
            this.dgvDiscountRecords.TabIndex = 21;
            // 
            // nudUsageLimit
            // 
            this.nudUsageLimit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudUsageLimit.ForeColor = System.Drawing.SystemColors.ControlText;
            this.nudUsageLimit.Location = new System.Drawing.Point(36, 532);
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
            this.nudUsageLimit.Size = new System.Drawing.Size(249, 30);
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
            this.lblUsageLimit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsageLimit.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblUsageLimit.Location = new System.Drawing.Point(31, 504);
            this.lblUsageLimit.Name = "lblUsageLimit";
            this.lblUsageLimit.Size = new System.Drawing.Size(254, 25);
            this.lblUsageLimit.TabIndex = 23;
            this.lblUsageLimit.Text = "Maximum Number of Users:";
            // 
            // pnlHeader2
            // 
            this.pnlHeader2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(51)))), ((int)(((byte)(63)))));
            this.pnlHeader2.Location = new System.Drawing.Point(-3, -1);
            this.pnlHeader2.Name = "pnlHeader2";
            this.pnlHeader2.Size = new System.Drawing.Size(1351, 60);
            this.pnlHeader2.TabIndex = 24;
            // 
            // dgvProductList
            // 
            this.dgvProductList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProductList.Location = new System.Drawing.Point(686, 139);
            this.dgvProductList.Name = "dgvProductList";
            this.dgvProductList.RowHeadersWidth = 62;
            this.dgvProductList.RowTemplate.Height = 28;
            this.dgvProductList.Size = new System.Drawing.Size(646, 233);
            this.dgvProductList.TabIndex = 25;
            // 
            // AdminDiscountContent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1344, 664);
            this.Controls.Add(this.dgvProductList);
            this.Controls.Add(this.lblUsageLimit);
            this.Controls.Add(this.nudUsageLimit);
            this.Controls.Add(this.dgvDiscountRecords);
            this.Controls.Add(this.lblDiscountRecords);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.dtpEndDate);
            this.Controls.Add(this.dtpStartDate);
            this.Controls.Add(this.lblEndDate);
            this.Controls.Add(this.txtDiscountValue);
            this.Controls.Add(this.lblStartDate);
            this.Controls.Add(this.lblDiscountValue);
            this.Controls.Add(this.cbDiscountPercentage);
            this.Controls.Add(this.cbProduct);
            this.Controls.Add(this.lblDiscountType);
            this.Controls.Add(this.lblProduct);
            this.Controls.Add(this.txtDiscountName);
            this.Controls.Add(this.lblDiscountName);
            this.Controls.Add(this.lblDiscountID);
            this.Controls.Add(this.lblID);
            this.Controls.Add(this.lblDiscountDetails);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlHeader2);
            this.Name = "AdminDiscountContent";
            this.Text = "AdminDiscountContent";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbIcon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiscountRecords)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUsageLimit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductList)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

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
        private System.Windows.Forms.DataGridView dgvDiscountRecords;
        private System.Windows.Forms.NumericUpDown nudUsageLimit;
        private System.Windows.Forms.Label lblUsageLimit;
        private System.Windows.Forms.Panel pnlHeader2;
        private System.Windows.Forms.DataGridView dgvProductList;
    }
}