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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlCustomerHeader = new ReaLTaiizor.Controls.Panel();
            this.picUserIcon = new System.Windows.Forms.PictureBox();
            this.lblHeaderSubtitle = new System.Windows.Forms.Label();
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.dgvCustomers = new System.Windows.Forms.DataGridView();
            this.customerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.customerEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.customerAddress = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.customerStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.customerDeactivatedUntil = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.customerViewDetails = new System.Windows.Forms.DataGridViewImageColumn();
            this.customerChangeStatus = new System.Windows.Forms.DataGridViewImageColumn();
            this.lblRegCustomer = new System.Windows.Forms.Label();
            this.pnlActive = new System.Windows.Forms.Panel();
            this.lblTotalActive = new System.Windows.Forms.Label();
            this.lblTotalAct = new System.Windows.Forms.Label();
            this.pnlTotal = new System.Windows.Forms.Panel();
            this.lblTotalRegistered = new System.Windows.Forms.Label();
            this.lblTotalReg = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblPermanentDeactivated = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblTemporaryDeactivated = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.cbAccountStatus = new System.Windows.Forms.ComboBox();
            this.panel4 = new System.Windows.Forms.Panel();
            this.loadingIndicator = new ReaLTaiizor.Controls.ProgressIndicator();
            this.pnlCustomerHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picUserIcon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).BeginInit();
            this.pnlActive.SuspendLayout();
            this.pnlTotal.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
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
            this.pnlCustomerHeader.Location = new System.Drawing.Point(4, 4);
            this.pnlCustomerHeader.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlCustomerHeader.Name = "pnlCustomerHeader";
            this.pnlCustomerHeader.Padding = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pnlCustomerHeader.Size = new System.Drawing.Size(979, 80);
            this.pnlCustomerHeader.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            this.pnlCustomerHeader.TabIndex = 0;
            this.pnlCustomerHeader.Text = "panel1";
            // 
            // picUserIcon
            // 
            this.picUserIcon.BackColor = System.Drawing.Color.Transparent;
            this.picUserIcon.Image = global::MiniCapstone_TechStoreApp.Properties.Resources.customer;
            this.picUserIcon.Location = new System.Drawing.Point(23, 21);
            this.picUserIcon.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.picUserIcon.Name = "picUserIcon";
            this.picUserIcon.Size = new System.Drawing.Size(32, 30);
            this.picUserIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picUserIcon.TabIndex = 2;
            this.picUserIcon.TabStop = false;
            // 
            // lblHeaderSubtitle
            // 
            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.LightSkyBlue;
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(21, 57);
            this.lblHeaderSubtitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.Size = new System.Drawing.Size(228, 17);
            this.lblHeaderSubtitle.TabIndex = 1;
            this.lblHeaderSubtitle.Text = "View registered customer accounts";
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeaderTitle.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblHeaderTitle.Location = new System.Drawing.Point(55, 26);
            this.lblHeaderTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(285, 25);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "Manage Customer Accounts";
            // 
            // txtSearch
            // 
            this.tableLayoutPanel1.SetColumnSpan(this.txtSearch, 2);
            this.txtSearch.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.txtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.ForeColor = System.Drawing.Color.DimGray;
            this.txtSearch.Location = new System.Drawing.Point(17, 245);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(952, 24);
            this.txtSearch.TabIndex = 3;
            this.txtSearch.Text = "Search username or email...";
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            this.txtSearch.Enter += new System.EventHandler(this.txtSearch_Enter);
            this.txtSearch.Leave += new System.EventHandler(this.txtSearch_Leave);
            // 
            // dgvCustomers
            // 
            this.dgvCustomers.AllowUserToAddRows = false;
            this.dgvCustomers.AllowUserToDeleteRows = false;
            this.dgvCustomers.AllowUserToResizeColumns = false;
            this.dgvCustomers.AllowUserToResizeRows = false;
            this.dgvCustomers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCustomers.BackgroundColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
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
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Silver;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvCustomers.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvCustomers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCustomers.Location = new System.Drawing.Point(0, 0);
            this.dgvCustomers.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvCustomers.Name = "dgvCustomers";
            this.dgvCustomers.ReadOnly = true;
            this.dgvCustomers.RowHeadersWidth = 51;
            this.dgvCustomers.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dgvCustomers.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.LightGray;
            this.dgvCustomers.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvCustomers.RowTemplate.ReadOnly = true;
            this.dgvCustomers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCustomers.Size = new System.Drawing.Size(952, 452);
            this.dgvCustomers.TabIndex = 4;
            this.dgvCustomers.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCustomers_CellContentClick);
            this.dgvCustomers.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvCustomers_CellFormatting);
            this.dgvCustomers.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.dgvCustomers_RowPostPaint);
            // 
            // customerName
            // 
            this.customerName.HeaderText = "Username";
            this.customerName.MinimumWidth = 6;
            this.customerName.Name = "customerName";
            this.customerName.ReadOnly = true;
            // 
            // customerEmail
            // 
            this.customerEmail.HeaderText = "Email";
            this.customerEmail.MinimumWidth = 6;
            this.customerEmail.Name = "customerEmail";
            this.customerEmail.ReadOnly = true;
            // 
            // customerAddress
            // 
            this.customerAddress.HeaderText = "Address";
            this.customerAddress.MinimumWidth = 6;
            this.customerAddress.Name = "customerAddress";
            this.customerAddress.ReadOnly = true;
            // 
            // customerStatus
            // 
            this.customerStatus.HeaderText = "Account Status";
            this.customerStatus.MinimumWidth = 6;
            this.customerStatus.Name = "customerStatus";
            this.customerStatus.ReadOnly = true;
            // 
            // customerDeactivatedUntil
            // 
            this.customerDeactivatedUntil.HeaderText = "Deactivated Until";
            this.customerDeactivatedUntil.MinimumWidth = 6;
            this.customerDeactivatedUntil.Name = "customerDeactivatedUntil";
            this.customerDeactivatedUntil.ReadOnly = true;
            // 
            // customerViewDetails
            // 
            this.customerViewDetails.FillWeight = 40F;
            this.customerViewDetails.HeaderText = "View Details";
            this.customerViewDetails.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom;
            this.customerViewDetails.MinimumWidth = 6;
            this.customerViewDetails.Name = "customerViewDetails";
            this.customerViewDetails.ReadOnly = true;
            this.customerViewDetails.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.customerViewDetails.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // customerChangeStatus
            // 
            this.customerChangeStatus.FillWeight = 40F;
            this.customerChangeStatus.HeaderText = "Manage Status";
            this.customerChangeStatus.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom;
            this.customerChangeStatus.MinimumWidth = 6;
            this.customerChangeStatus.Name = "customerChangeStatus";
            this.customerChangeStatus.ReadOnly = true;
            this.customerChangeStatus.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // lblRegCustomer
            // 
            this.lblRegCustomer.AccessibleName = "Rea";
            this.lblRegCustomer.AutoSize = true;
            this.lblRegCustomer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblRegCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRegCustomer.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblRegCustomer.Location = new System.Drawing.Point(17, 282);
            this.lblRegCustomer.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRegCustomer.Name = "lblRegCustomer";
            this.lblRegCustomer.Size = new System.Drawing.Size(472, 20);
            this.lblRegCustomer.TabIndex = 5;
            this.lblRegCustomer.Text = "Registered Customers";
            // 
            // pnlActive
            // 
            this.pnlActive.BackColor = System.Drawing.Color.LightGray;
            this.pnlActive.Controls.Add(this.lblTotalActive);
            this.pnlActive.Controls.Add(this.lblTotalAct);
            this.pnlActive.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlActive.ForeColor = System.Drawing.SystemColors.ControlText;
            this.pnlActive.Location = new System.Drawing.Point(497, 92);
            this.pnlActive.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlActive.Name = "pnlActive";
            this.pnlActive.Size = new System.Drawing.Size(472, 65);
            this.pnlActive.TabIndex = 2;
            // 
            // lblTotalActive
            // 
            this.lblTotalActive.AutoSize = true;
            this.lblTotalActive.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalActive.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalActive.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblTotalActive.Location = new System.Drawing.Point(24, 33);
            this.lblTotalActive.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalActive.Name = "lblTotalActive";
            this.lblTotalActive.Size = new System.Drawing.Size(29, 31);
            this.lblTotalActive.TabIndex = 2;
            this.lblTotalActive.Text = "0";
            // 
            // lblTotalAct
            // 
            this.lblTotalAct.AutoSize = true;
            this.lblTotalAct.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalAct.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalAct.Location = new System.Drawing.Point(27, 12);
            this.lblTotalAct.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalAct.Name = "lblTotalAct";
            this.lblTotalAct.Size = new System.Drawing.Size(97, 20);
            this.lblTotalAct.TabIndex = 2;
            this.lblTotalAct.Text = "Total Active";
            // 
            // pnlTotal
            // 
            this.pnlTotal.BackColor = System.Drawing.Color.LightGray;
            this.pnlTotal.Controls.Add(this.lblTotalRegistered);
            this.pnlTotal.Controls.Add(this.lblTotalReg);
            this.pnlTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTotal.ForeColor = System.Drawing.SystemColors.ControlText;
            this.pnlTotal.Location = new System.Drawing.Point(17, 92);
            this.pnlTotal.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlTotal.Name = "pnlTotal";
            this.pnlTotal.Size = new System.Drawing.Size(472, 65);
            this.pnlTotal.TabIndex = 1;
            // 
            // lblTotalRegistered
            // 
            this.lblTotalRegistered.AutoSize = true;
            this.lblTotalRegistered.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalRegistered.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblTotalRegistered.Location = new System.Drawing.Point(24, 33);
            this.lblTotalRegistered.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalRegistered.Name = "lblTotalRegistered";
            this.lblTotalRegistered.Size = new System.Drawing.Size(29, 31);
            this.lblTotalRegistered.TabIndex = 1;
            this.lblTotalRegistered.Text = "0";
            // 
            // lblTotalReg
            // 
            this.lblTotalReg.AutoSize = true;
            this.lblTotalReg.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalReg.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblTotalReg.Location = new System.Drawing.Point(27, 12);
            this.lblTotalReg.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalReg.Name = "lblTotalReg";
            this.lblTotalReg.Size = new System.Drawing.Size(132, 20);
            this.lblTotalReg.TabIndex = 0;
            this.lblTotalReg.Text = "Total Registered";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 4;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 13F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 13F));
            this.tableLayoutPanel1.Controls.Add(this.panel2, 2, 2);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.lblRegCustomer, 1, 4);
            this.tableLayoutPanel1.Controls.Add(this.pnlCustomerHeader, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.pnlTotal, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.pnlActive, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.txtSearch, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.panel3, 2, 4);
            this.tableLayoutPanel1.Controls.Add(this.panel4, 1, 5);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 6;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.63166F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.693053F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10.50081F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 4.361874F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 3.877221F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 60.58158F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(987, 762);
            this.tableLayoutPanel1.TabIndex = 6;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.LightGray;
            this.panel2.Controls.Add(this.lblPermanentDeactivated);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.panel2.Location = new System.Drawing.Point(497, 165);
            this.panel2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(472, 71);
            this.panel2.TabIndex = 3;
            // 
            // lblPermanentDeactivated
            // 
            this.lblPermanentDeactivated.AutoSize = true;
            this.lblPermanentDeactivated.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPermanentDeactivated.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblPermanentDeactivated.Location = new System.Drawing.Point(24, 33);
            this.lblPermanentDeactivated.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPermanentDeactivated.Name = "lblPermanentDeactivated";
            this.lblPermanentDeactivated.Size = new System.Drawing.Size(29, 31);
            this.lblPermanentDeactivated.TabIndex = 1;
            this.lblPermanentDeactivated.Text = "0";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label4.Location = new System.Drawing.Point(27, 12);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(196, 20);
            this.label4.TabIndex = 0;
            this.label4.Text = "Permanently Deactivated";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightGray;
            this.panel1.Controls.Add(this.lblTemporaryDeactivated);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.panel1.Location = new System.Drawing.Point(17, 165);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(472, 71);
            this.panel1.TabIndex = 2;
            // 
            // lblTemporaryDeactivated
            // 
            this.lblTemporaryDeactivated.AutoSize = true;
            this.lblTemporaryDeactivated.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTemporaryDeactivated.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblTemporaryDeactivated.Location = new System.Drawing.Point(24, 33);
            this.lblTemporaryDeactivated.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTemporaryDeactivated.Name = "lblTemporaryDeactivated";
            this.lblTemporaryDeactivated.Size = new System.Drawing.Size(29, 31);
            this.lblTemporaryDeactivated.TabIndex = 1;
            this.lblTemporaryDeactivated.Text = "0";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label2.Location = new System.Drawing.Point(27, 12);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(191, 20);
            this.label2.TabIndex = 0;
            this.label2.Text = "Temporarily Deactivated";
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.label1);
            this.panel3.Controls.Add(this.cbAccountStatus);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(497, 277);
            this.panel3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(472, 21);
            this.panel3.TabIndex = 6;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Dock = System.Windows.Forms.DockStyle.Right;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label1.Location = new System.Drawing.Point(72, 0);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(193, 20);
            this.label1.TabIndex = 3;
            this.label1.Text = "Filter by Account Status:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbAccountStatus
            // 
            this.cbAccountStatus.Dock = System.Windows.Forms.DockStyle.Right;
            this.cbAccountStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbAccountStatus.FormattingEnabled = true;
            this.cbAccountStatus.Items.AddRange(new object[] {
            "Active",
            "Temporarily Deactivated",
            "Permanently Deactivated"});
            this.cbAccountStatus.Location = new System.Drawing.Point(265, 0);
            this.cbAccountStatus.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbAccountStatus.Name = "cbAccountStatus";
            this.cbAccountStatus.Size = new System.Drawing.Size(207, 24);
            this.cbAccountStatus.TabIndex = 4;
            // 
            // panel4
            // 
            this.tableLayoutPanel1.SetColumnSpan(this.panel4, 2);
            this.panel4.Controls.Add(this.loadingIndicator);
            this.panel4.Controls.Add(this.dgvCustomers);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel4.Location = new System.Drawing.Point(17, 306);
            this.panel4.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(952, 452);
            this.panel4.TabIndex = 7;
            // 
            // loadingIndicator
            // 
            this.loadingIndicator.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.loadingIndicator.Location = new System.Drawing.Point(384, 184);
            this.loadingIndicator.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.loadingIndicator.MinimumSize = new System.Drawing.Size(67, 62);
            this.loadingIndicator.Name = "loadingIndicator";
            this.loadingIndicator.P_AnimationColor = System.Drawing.Color.DimGray;
            this.loadingIndicator.P_AnimationSpeed = 100;
            this.loadingIndicator.P_BaseColor = System.Drawing.Color.DarkGray;
            this.loadingIndicator.Size = new System.Drawing.Size(140, 140);
            this.loadingIndicator.TabIndex = 7;
            this.loadingIndicator.Text = "progressIndicator1";
            this.loadingIndicator.Visible = false;
            // 
            // AdminCustomerContent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(987, 762);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "AdminCustomerContent";
            this.Text = "AdminCustomerContent";
            this.Load += new System.EventHandler(this.AdminCustomerContent_Load);
            this.pnlCustomerHeader.ResumeLayout(false);
            this.pnlCustomerHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picUserIcon)).EndInit();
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
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel4.ResumeLayout(false);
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
        private System.Windows.Forms.Label lblTotalActive;
        private System.Windows.Forms.Label lblTotalAct;
        private System.Windows.Forms.Panel pnlTotal;
        private System.Windows.Forms.Label lblTotalRegistered;
        private System.Windows.Forms.Label lblTotalReg;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label lblHeaderSubtitle;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblPermanentDeactivated;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblTemporaryDeactivated;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridViewTextBoxColumn customerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn customerEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn customerAddress;
        private System.Windows.Forms.DataGridViewTextBoxColumn customerStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn customerDeactivatedUntil;
        private System.Windows.Forms.DataGridViewImageColumn customerViewDetails;
        private System.Windows.Forms.DataGridViewImageColumn customerChangeStatus;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbAccountStatus;
        private System.Windows.Forms.Panel panel4;
        private ReaLTaiizor.Controls.ProgressIndicator loadingIndicator;
    }
}