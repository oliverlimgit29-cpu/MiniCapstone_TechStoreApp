namespace MiniCapstone_TechStoreApp.FormsUI
{
    partial class AdminCustomerContent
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
            this.pnlCustomerHeader = new ReaLTaiizor.Controls.Panel();
            this.lblHeaderSubtitle = new System.Windows.Forms.Label();
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.dgvCustomers = new System.Windows.Forms.DataGridView();
            this.lblRegCustomer = new System.Windows.Forms.Label();
            this.pnlActive = new System.Windows.Forms.Panel();
            this.lblTotalActAcount = new System.Windows.Forms.Label();
            this.lblTotalAct = new System.Windows.Forms.Label();
            this.pnlTotal = new System.Windows.Forms.Panel();
            this.lblTotalRegCount = new System.Windows.Forms.Label();
            this.lblTotalReg = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblTemporar = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.customerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.customerEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.customerAddress = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.customerStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.customerDeactivatedUntil = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.customerViewDetails = new System.Windows.Forms.DataGridViewImageColumn();
            this.customerChangeStatus = new System.Windows.Forms.DataGridViewImageColumn();
            this.picUserIcon = new System.Windows.Forms.PictureBox();
            this.pnlCustomerHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).BeginInit();
            this.pnlActive.SuspendLayout();
            this.pnlTotal.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picUserIcon)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlCustomerHeader
            // 
            this.pnlCustomerHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(51)))), ((int)(((byte)(63)))));
            this.tableLayoutPanel1.SetColumnSpan(this.pnlCustomerHeader, 4);
            this.pnlCustomerHeader.Controls.Add(this.picUserIcon);
            this.pnlCustomerHeader.Controls.Add(this.lblHeaderSubtitle);
            this.pnlCustomerHeader.Controls.Add(this.lblHeaderTitle);
            this.pnlCustomerHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCustomerHeader.EdgeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(41)))), ((int)(((byte)(50)))));
            this.pnlCustomerHeader.Location = new System.Drawing.Point(3, 3);
            this.pnlCustomerHeader.Name = "pnlCustomerHeader";
            this.pnlCustomerHeader.Padding = new System.Windows.Forms.Padding(5);
            this.pnlCustomerHeader.Size = new System.Drawing.Size(734, 66);
            this.pnlCustomerHeader.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            this.pnlCustomerHeader.TabIndex = 0;
            this.pnlCustomerHeader.Text = "panel1";
            // 
            // lblHeaderSubtitle
            // 
            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.LightSkyBlue;
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(16, 46);
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.Size = new System.Drawing.Size(172, 13);
            this.lblHeaderSubtitle.TabIndex = 1;
            this.lblHeaderSubtitle.Text = "View registered customer accounts";
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeaderTitle.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblHeaderTitle.Location = new System.Drawing.Point(41, 21);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(235, 20);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "Manage Customer Accounts";
            // 
            // txtSearch
            // 
            this.tableLayoutPanel1.SetColumnSpan(this.txtSearch, 2);
            this.txtSearch.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.txtSearch.Location = new System.Drawing.Point(13, 201);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(714, 20);
            this.txtSearch.TabIndex = 3;
            this.txtSearch.Text = "Search username or email....";
            // 
            // dgvCustomers
            // 
            this.dgvCustomers.AllowUserToAddRows = false;
            this.dgvCustomers.AllowUserToDeleteRows = false;
            this.dgvCustomers.AllowUserToResizeColumns = false;
            this.dgvCustomers.AllowUserToResizeRows = false;
            this.dgvCustomers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvCustomers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvCustomers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCustomers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.customerName,
            this.customerEmail,
            this.customerAddress,
            this.customerStatus,
            this.customerDeactivatedUntil,
            this.customerViewDetails,
            this.customerChangeStatus});
            this.tableLayoutPanel1.SetColumnSpan(this.dgvCustomers, 2);
            this.dgvCustomers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCustomers.Location = new System.Drawing.Point(13, 245);
            this.dgvCustomers.Name = "dgvCustomers";
            this.dgvCustomers.ReadOnly = true;
            this.dgvCustomers.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dgvCustomers.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvCustomers.RowTemplate.ReadOnly = true;
            this.dgvCustomers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCustomers.Size = new System.Drawing.Size(714, 371);
            this.dgvCustomers.TabIndex = 4;
            this.dgvCustomers.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCustomers_CellContentClick);
            this.dgvCustomers.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvCustomers_CellFormatting);
            this.dgvCustomers.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.dgvCustomers_RowPostPaint);
            // 
            // lblRegCustomer
            // 
            this.lblRegCustomer.AccessibleName = "Rea";
            this.lblRegCustomer.AutoSize = true;
            this.lblRegCustomer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblRegCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRegCustomer.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblRegCustomer.Location = new System.Drawing.Point(13, 225);
            this.lblRegCustomer.Name = "lblRegCustomer";
            this.lblRegCustomer.Size = new System.Drawing.Size(354, 17);
            this.lblRegCustomer.TabIndex = 5;
            this.lblRegCustomer.Text = "Registered Customers";
            // 
            // pnlActive
            // 
            this.pnlActive.BackColor = System.Drawing.Color.LightGray;
            this.pnlActive.Controls.Add(this.lblTotalActAcount);
            this.pnlActive.Controls.Add(this.lblTotalAct);
            this.pnlActive.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlActive.ForeColor = System.Drawing.SystemColors.ControlText;
            this.pnlActive.Location = new System.Drawing.Point(373, 75);
            this.pnlActive.Name = "pnlActive";
            this.pnlActive.Size = new System.Drawing.Size(354, 54);
            this.pnlActive.TabIndex = 2;
            // 
            // lblTotalActAcount
            // 
            this.lblTotalActAcount.AutoSize = true;
            this.lblTotalActAcount.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalActAcount.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalActAcount.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblTotalActAcount.Location = new System.Drawing.Point(18, 27);
            this.lblTotalActAcount.Name = "lblTotalActAcount";
            this.lblTotalActAcount.Size = new System.Drawing.Size(24, 25);
            this.lblTotalActAcount.TabIndex = 2;
            this.lblTotalActAcount.Text = "0";
            // 
            // lblTotalAct
            // 
            this.lblTotalAct.AutoSize = true;
            this.lblTotalAct.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalAct.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalAct.Location = new System.Drawing.Point(20, 10);
            this.lblTotalAct.Name = "lblTotalAct";
            this.lblTotalAct.Size = new System.Drawing.Size(78, 16);
            this.lblTotalAct.TabIndex = 2;
            this.lblTotalAct.Text = "Total Active";
            // 
            // pnlTotal
            // 
            this.pnlTotal.BackColor = System.Drawing.Color.LightGray;
            this.pnlTotal.Controls.Add(this.lblTotalRegCount);
            this.pnlTotal.Controls.Add(this.lblTotalReg);
            this.pnlTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTotal.ForeColor = System.Drawing.SystemColors.ControlText;
            this.pnlTotal.Location = new System.Drawing.Point(13, 75);
            this.pnlTotal.Name = "pnlTotal";
            this.pnlTotal.Size = new System.Drawing.Size(354, 54);
            this.pnlTotal.TabIndex = 1;
            // 
            // lblTotalRegCount
            // 
            this.lblTotalRegCount.AutoSize = true;
            this.lblTotalRegCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalRegCount.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblTotalRegCount.Location = new System.Drawing.Point(18, 27);
            this.lblTotalRegCount.Name = "lblTotalRegCount";
            this.lblTotalRegCount.Size = new System.Drawing.Size(24, 25);
            this.lblTotalRegCount.TabIndex = 1;
            this.lblTotalRegCount.Text = "0";
            // 
            // lblTotalReg
            // 
            this.lblTotalReg.AutoSize = true;
            this.lblTotalReg.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalReg.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblTotalReg.Location = new System.Drawing.Point(20, 10);
            this.lblTotalReg.Name = "lblTotalReg";
            this.lblTotalReg.Size = new System.Drawing.Size(108, 16);
            this.lblTotalReg.TabIndex = 0;
            this.lblTotalReg.Text = "Total Registered";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 4;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 10F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 10F));
            this.tableLayoutPanel1.Controls.Add(this.panel2, 2, 2);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.dgvCustomers, 1, 5);
            this.tableLayoutPanel1.Controls.Add(this.lblRegCustomer, 1, 4);
            this.tableLayoutPanel1.Controls.Add(this.pnlCustomerHeader, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.pnlTotal, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.pnlActive, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.txtSearch, 1, 3);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 6;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.63166F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.693053F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10.50081F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 4.361874F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 2.907916F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 60.74313F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(740, 619);
            this.tableLayoutPanel1.TabIndex = 6;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.LightGray;
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.panel2.Location = new System.Drawing.Point(373, 135);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(354, 59);
            this.panel2.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label3.Location = new System.Drawing.Point(18, 27);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(24, 25);
            this.label3.TabIndex = 1;
            this.label3.Text = "0";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label4.Location = new System.Drawing.Point(20, 10);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(158, 16);
            this.label4.TabIndex = 0;
            this.label4.Text = "Permanently Deactivated";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightGray;
            this.panel1.Controls.Add(this.lblTemporar);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.panel1.Location = new System.Drawing.Point(13, 135);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(354, 59);
            this.panel1.TabIndex = 2;
            // 
            // lblTemporar
            // 
            this.lblTemporar.AutoSize = true;
            this.lblTemporar.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTemporar.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblTemporar.Location = new System.Drawing.Point(18, 27);
            this.lblTemporar.Name = "lblTemporar";
            this.lblTemporar.Size = new System.Drawing.Size(24, 25);
            this.lblTemporar.TabIndex = 1;
            this.lblTemporar.Text = "0";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label2.Location = new System.Drawing.Point(20, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(156, 16);
            this.label2.TabIndex = 0;
            this.label2.Text = "Temporarily Deactivated";
            // 
            // customerName
            // 
            this.customerName.HeaderText = "Username";
            this.customerName.Name = "customerName";
            this.customerName.ReadOnly = true;
            // 
            // customerEmail
            // 
            this.customerEmail.HeaderText = "Email";
            this.customerEmail.Name = "customerEmail";
            this.customerEmail.ReadOnly = true;
            // 
            // customerAddress
            // 
            this.customerAddress.HeaderText = "Address";
            this.customerAddress.Name = "customerAddress";
            this.customerAddress.ReadOnly = true;
            // 
            // customerStatus
            // 
            this.customerStatus.HeaderText = "Status";
            this.customerStatus.Name = "customerStatus";
            this.customerStatus.ReadOnly = true;
            // 
            // customerDeactivatedUntil
            // 
            this.customerDeactivatedUntil.HeaderText = "Deactivated Until";
            this.customerDeactivatedUntil.Name = "customerDeactivatedUntil";
            this.customerDeactivatedUntil.ReadOnly = true;
            // 
            // customerViewDetails
            // 
            this.customerViewDetails.FillWeight = 40F;
            this.customerViewDetails.HeaderText = "View Details";
            this.customerViewDetails.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom;
            this.customerViewDetails.Name = "customerViewDetails";
            this.customerViewDetails.ReadOnly = true;
            this.customerViewDetails.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.customerViewDetails.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // customerChangeStatus
            // 
            this.customerChangeStatus.FillWeight = 40F;
            this.customerChangeStatus.HeaderText = "Change Status";
            this.customerChangeStatus.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom;
            this.customerChangeStatus.Name = "customerChangeStatus";
            this.customerChangeStatus.ReadOnly = true;
            this.customerChangeStatus.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // picUserIcon
            // 
            this.picUserIcon.BackColor = System.Drawing.Color.Transparent;
            this.picUserIcon.Image = global::MiniCapstone_TechStoreApp.Properties.Resources.customer;
            this.picUserIcon.Location = new System.Drawing.Point(17, 17);
            this.picUserIcon.Name = "picUserIcon";
            this.picUserIcon.Size = new System.Drawing.Size(24, 24);
            this.picUserIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picUserIcon.TabIndex = 2;
            this.picUserIcon.TabStop = false;
            // 
            // AdminCustomerContent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(740, 619);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "AdminCustomerContent";
            this.Text = "AdminCustomerContent";
            this.Load += new System.EventHandler(this.AdminCustomerContent_Load);
            this.pnlCustomerHeader.ResumeLayout(false);
            this.pnlCustomerHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).EndInit();
            this.pnlActive.ResumeLayout(false);
            this.pnlActive.PerformLayout();
            this.pnlTotal.ResumeLayout(false);
            this.pnlTotal.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picUserIcon)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private ReaLTaiizor.Controls.Panel pnlCustomerHeader;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.DataGridView dgvCustomers;
        private System.Windows.Forms.Label lblRegCustomer;
        private System.Windows.Forms.PictureBox picUserIcon;
        private System.Windows.Forms.Panel pnlActive;
        private System.Windows.Forms.Label lblTotalActAcount;
        private System.Windows.Forms.Label lblTotalAct;
        private System.Windows.Forms.Panel pnlTotal;
        private System.Windows.Forms.Label lblTotalRegCount;
        private System.Windows.Forms.Label lblTotalReg;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label lblHeaderSubtitle;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblTemporar;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridViewTextBoxColumn customerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn customerEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn customerAddress;
        private System.Windows.Forms.DataGridViewTextBoxColumn customerStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn customerDeactivatedUntil;
        private System.Windows.Forms.DataGridViewImageColumn customerViewDetails;
        private System.Windows.Forms.DataGridViewImageColumn customerChangeStatus;
    }
}