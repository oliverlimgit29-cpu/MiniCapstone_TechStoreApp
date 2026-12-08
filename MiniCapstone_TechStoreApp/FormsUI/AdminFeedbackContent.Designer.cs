namespace MiniCapstone_TechStoreApp.FormsUI
{
    partial class AdminFeedbackContent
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
            this.dgvFeedback = new System.Windows.Forms.DataGridView();
            this.feedbackCustomer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.feedbackEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.feedbackMessage = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.feedbackRating = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.feedbackSKU = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.feedbackOrder = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.feedbackDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.feedbackView = new System.Windows.Forms.DataGridViewImageColumn();
            this.feedbackShowHide = new System.Windows.Forms.DataGridViewImageColumn();
            this.feedbackShow = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.lblRegCustomer = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblVisibleFeedback = new System.Windows.Forms.Label();
            this.lblTotalReg = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lblHiddenFeedback = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.pnlSearch = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.cbVisibility = new System.Windows.Forms.ComboBox();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.cbRating = new System.Windows.Forms.ComboBox();
            this.panel5 = new System.Windows.Forms.Panel();
            this.loadingIndicator = new ReaLTaiizor.Controls.ProgressIndicator();
            this.pnlCustomerHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picUserIcon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFeedback)).BeginInit();
            this.tableLayoutPanel2.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.pnlSearch.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel5.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlCustomerHeader
            // 
            this.pnlCustomerHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(51)))), ((int)(((byte)(63)))));
            this.tableLayoutPanel2.SetColumnSpan(this.pnlCustomerHeader, 5);
            this.pnlCustomerHeader.Controls.Add(this.picUserIcon);
            this.pnlCustomerHeader.Controls.Add(this.lblHeaderSubtitle);
            this.pnlCustomerHeader.Controls.Add(this.lblHeaderTitle);
            this.pnlCustomerHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCustomerHeader.EdgeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(41)))), ((int)(((byte)(50)))));
            this.pnlCustomerHeader.Location = new System.Drawing.Point(4, 4);
            this.pnlCustomerHeader.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlCustomerHeader.Name = "pnlCustomerHeader";
            this.pnlCustomerHeader.Padding = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pnlCustomerHeader.Size = new System.Drawing.Size(1143, 94);
            this.pnlCustomerHeader.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            this.pnlCustomerHeader.TabIndex = 0;
            this.pnlCustomerHeader.Text = "panel1";
            // 
            // picUserIcon
            // 
            this.picUserIcon.BackColor = System.Drawing.Color.Transparent;
            this.picUserIcon.Image = global::MiniCapstone_TechStoreApp.Properties.Resources.White_Chat_Bubble_Icon;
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
            this.lblHeaderSubtitle.Size = new System.Drawing.Size(339, 17);
            this.lblHeaderSubtitle.TabIndex = 1;
            this.lblHeaderSubtitle.Text = "View, review, and manage feedback from customers.";
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeaderTitle.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblHeaderTitle.Location = new System.Drawing.Point(55, 26);
            this.lblHeaderTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(301, 25);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "Manage Customer Feedbacks";
            // 
            // dgvFeedback
            // 
            this.dgvFeedback.AllowUserToAddRows = false;
            this.dgvFeedback.AllowUserToDeleteRows = false;
            this.dgvFeedback.AllowUserToResizeColumns = false;
            this.dgvFeedback.AllowUserToResizeRows = false;
            this.dgvFeedback.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFeedback.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dgvFeedback.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvFeedback.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvFeedback.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFeedback.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.feedbackCustomer,
            this.feedbackEmail,
            this.feedbackMessage,
            this.feedbackRating,
            this.feedbackSKU,
            this.feedbackOrder,
            this.feedbackDate,
            this.feedbackView,
            this.feedbackShowHide,
            this.feedbackShow});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.CornflowerBlue;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvFeedback.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvFeedback.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvFeedback.Location = new System.Drawing.Point(0, 0);
            this.dgvFeedback.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvFeedback.Name = "dgvFeedback";
            this.dgvFeedback.RowHeadersWidth = 51;
            this.dgvFeedback.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvFeedback.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dgvFeedback.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvFeedback.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvFeedback.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFeedback.Size = new System.Drawing.Size(1104, 500);
            this.dgvFeedback.TabIndex = 4;
            this.dgvFeedback.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvFeedback_CellContentClick);
            this.dgvFeedback.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.dgvFeedback_RowPostPaint);
            // 
            // feedbackCustomer
            // 
            this.feedbackCustomer.FillWeight = 91.19549F;
            this.feedbackCustomer.HeaderText = "Customer";
            this.feedbackCustomer.MinimumWidth = 6;
            this.feedbackCustomer.Name = "feedbackCustomer";
            this.feedbackCustomer.ReadOnly = true;
            this.feedbackCustomer.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // feedbackEmail
            // 
            this.feedbackEmail.FillWeight = 91.19549F;
            this.feedbackEmail.HeaderText = "Email Address";
            this.feedbackEmail.MinimumWidth = 6;
            this.feedbackEmail.Name = "feedbackEmail";
            this.feedbackEmail.ReadOnly = true;
            this.feedbackEmail.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // feedbackMessage
            // 
            this.feedbackMessage.FillWeight = 93.93136F;
            this.feedbackMessage.HeaderText = "Comment";
            this.feedbackMessage.MinimumWidth = 6;
            this.feedbackMessage.Name = "feedbackMessage";
            this.feedbackMessage.ReadOnly = true;
            this.feedbackMessage.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // feedbackRating
            // 
            this.feedbackRating.FillWeight = 60F;
            this.feedbackRating.HeaderText = "Rating";
            this.feedbackRating.MinimumWidth = 6;
            this.feedbackRating.Name = "feedbackRating";
            this.feedbackRating.ReadOnly = true;
            this.feedbackRating.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // feedbackSKU
            // 
            this.feedbackSKU.FillWeight = 91.19549F;
            this.feedbackSKU.HeaderText = "Product SKU";
            this.feedbackSKU.MinimumWidth = 6;
            this.feedbackSKU.Name = "feedbackSKU";
            this.feedbackSKU.ReadOnly = true;
            this.feedbackSKU.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // feedbackOrder
            // 
            this.feedbackOrder.FillWeight = 91.19549F;
            this.feedbackOrder.HeaderText = "Order ID";
            this.feedbackOrder.MinimumWidth = 6;
            this.feedbackOrder.Name = "feedbackOrder";
            this.feedbackOrder.ReadOnly = true;
            this.feedbackOrder.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // feedbackDate
            // 
            this.feedbackDate.FillWeight = 80F;
            this.feedbackDate.HeaderText = "Date Submitted";
            this.feedbackDate.MinimumWidth = 6;
            this.feedbackDate.Name = "feedbackDate";
            this.feedbackDate.ReadOnly = true;
            this.feedbackDate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // feedbackView
            // 
            this.feedbackView.FillWeight = 50F;
            this.feedbackView.HeaderText = "View Details";
            this.feedbackView.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom;
            this.feedbackView.MinimumWidth = 6;
            this.feedbackView.Name = "feedbackView";
            this.feedbackView.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.feedbackView.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // feedbackShowHide
            // 
            this.feedbackShowHide.FillWeight = 50F;
            this.feedbackShowHide.HeaderText = "Show/Hide";
            this.feedbackShowHide.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom;
            this.feedbackShowHide.MinimumWidth = 6;
            this.feedbackShowHide.Name = "feedbackShowHide";
            this.feedbackShowHide.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // feedbackShow
            // 
            this.feedbackShow.FalseValue = "False";
            this.feedbackShow.FillWeight = 50F;
            this.feedbackShow.HeaderText = "Show/Hide Feedback";
            this.feedbackShow.IndeterminateValue = "False";
            this.feedbackShow.MinimumWidth = 6;
            this.feedbackShow.Name = "feedbackShow";
            this.feedbackShow.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.feedbackShow.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.feedbackShow.TrueValue = "True";
            this.feedbackShow.Visible = false;
            // 
            // lblRegCustomer
            // 
            this.lblRegCustomer.AccessibleName = "Rea";
            this.lblRegCustomer.AutoSize = true;
            this.lblRegCustomer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblRegCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRegCustomer.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblRegCustomer.Location = new System.Drawing.Point(17, 234);
            this.lblRegCustomer.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRegCustomer.Name = "lblRegCustomer";
            this.lblRegCustomer.Size = new System.Drawing.Size(538, 20);
            this.lblRegCustomer.TabIndex = 5;
            this.lblRegCustomer.Text = "Feedback List";
            // 
            // txtSearch
            // 
            this.txtSearch.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.txtSearch.ForeColor = System.Drawing.SystemColors.WindowFrame;
            this.txtSearch.Location = new System.Drawing.Point(0, 0);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(1104, 22);
            this.txtSearch.TabIndex = 3;
            this.txtSearch.Text = "Search customer, email, SKU, or order ID...";
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            this.txtSearch.Enter += new System.EventHandler(this.txtSearch_Enter);
            this.txtSearch.Leave += new System.EventHandler(this.txtSearch_Leave);
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 5;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 13F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 49.04762F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 26.10778F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 24.79042F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel2.Controls.Add(this.lblRegCustomer, 1, 3);
            this.tableLayoutPanel2.Controls.Add(this.panel2, 1, 1);
            this.tableLayoutPanel2.Controls.Add(this.panel3, 2, 1);
            this.tableLayoutPanel2.Controls.Add(this.pnlCustomerHeader, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.pnlSearch, 1, 2);
            this.tableLayoutPanel2.Controls.Add(this.panel1, 3, 3);
            this.tableLayoutPanel2.Controls.Add(this.panel4, 2, 3);
            this.tableLayoutPanel2.Controls.Add(this.panel5, 1, 4);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 5;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 13.43042F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.45955F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 4.045307F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 3.721683F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 66.34304F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(1151, 762);
            this.tableLayoutPanel2.TabIndex = 7;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.LightGray;
            this.panel2.Controls.Add(this.lblVisibleFeedback);
            this.panel2.Controls.Add(this.lblTotalReg);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(17, 106);
            this.panel2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(538, 86);
            this.panel2.TabIndex = 2;
            // 
            // lblVisibleFeedback
            // 
            this.lblVisibleFeedback.AutoSize = true;
            this.lblVisibleFeedback.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVisibleFeedback.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblVisibleFeedback.Location = new System.Drawing.Point(24, 44);
            this.lblVisibleFeedback.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblVisibleFeedback.Name = "lblVisibleFeedback";
            this.lblVisibleFeedback.Size = new System.Drawing.Size(29, 31);
            this.lblVisibleFeedback.TabIndex = 1;
            this.lblVisibleFeedback.Text = "0";
            // 
            // lblTotalReg
            // 
            this.lblTotalReg.AutoSize = true;
            this.lblTotalReg.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalReg.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblTotalReg.Location = new System.Drawing.Point(27, 12);
            this.lblTotalReg.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalReg.Name = "lblTotalReg";
            this.lblTotalReg.Size = new System.Drawing.Size(136, 20);
            this.lblTotalReg.TabIndex = 0;
            this.lblTotalReg.Text = "Visible Feedback";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.LightGray;
            this.tableLayoutPanel2.SetColumnSpan(this.panel3, 2);
            this.panel3.Controls.Add(this.lblHiddenFeedback);
            this.panel3.Controls.Add(this.label4);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(563, 106);
            this.panel3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(558, 86);
            this.panel3.TabIndex = 3;
            // 
            // lblHiddenFeedback
            // 
            this.lblHiddenFeedback.AutoSize = true;
            this.lblHiddenFeedback.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHiddenFeedback.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblHiddenFeedback.Location = new System.Drawing.Point(24, 44);
            this.lblHiddenFeedback.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHiddenFeedback.Name = "lblHiddenFeedback";
            this.lblHiddenFeedback.Size = new System.Drawing.Size(29, 31);
            this.lblHiddenFeedback.TabIndex = 1;
            this.lblHiddenFeedback.Text = "0";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label4.Location = new System.Drawing.Point(27, 12);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(139, 20);
            this.label4.TabIndex = 0;
            this.label4.Text = "Hidden Feedback";
            // 
            // pnlSearch
            // 
            this.tableLayoutPanel2.SetColumnSpan(this.pnlSearch, 3);
            this.pnlSearch.Controls.Add(this.txtSearch);
            this.pnlSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSearch.Location = new System.Drawing.Point(17, 200);
            this.pnlSearch.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Size = new System.Drawing.Size(1104, 22);
            this.pnlSearch.TabIndex = 7;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.cbVisibility);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(853, 230);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(268, 20);
            this.panel1.TabIndex = 8;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Dock = System.Windows.Forms.DockStyle.Right;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label2.Location = new System.Drawing.Point(14, 0);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(141, 20);
            this.label2.TabIndex = 10;
            this.label2.Text = "Filter by Visibility:";
            // 
            // cbVisibility
            // 
            this.cbVisibility.Dock = System.Windows.Forms.DockStyle.Right;
            this.cbVisibility.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbVisibility.FormattingEnabled = true;
            this.cbVisibility.Items.AddRange(new object[] {
            "All",
            "Visible",
            "Hidden"});
            this.cbVisibility.Location = new System.Drawing.Point(155, 0);
            this.cbVisibility.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbVisibility.Name = "cbVisibility";
            this.cbVisibility.Size = new System.Drawing.Size(113, 24);
            this.cbVisibility.TabIndex = 9;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.label1);
            this.panel4.Controls.Add(this.cbRating);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel4.Location = new System.Drawing.Point(563, 230);
            this.panel4.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(282, 20);
            this.panel4.TabIndex = 9;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Dock = System.Windows.Forms.DockStyle.Right;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label1.Location = new System.Drawing.Point(42, 0);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(127, 20);
            this.label1.TabIndex = 2;
            this.label1.Text = "Filter by Rating:";
            // 
            // cbRating
            // 
            this.cbRating.Dock = System.Windows.Forms.DockStyle.Right;
            this.cbRating.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbRating.FormattingEnabled = true;
            this.cbRating.Items.AddRange(new object[] {
            "All Ratings",
            "1 Star",
            "2 Stars",
            "3 Stars",
            "4 Stars",
            "5 Stars"});
            this.cbRating.Location = new System.Drawing.Point(169, 0);
            this.cbRating.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbRating.Name = "cbRating";
            this.cbRating.Size = new System.Drawing.Size(113, 24);
            this.cbRating.TabIndex = 7;
            // 
            // panel5
            // 
            this.tableLayoutPanel2.SetColumnSpan(this.panel5, 3);
            this.panel5.Controls.Add(this.loadingIndicator);
            this.panel5.Controls.Add(this.dgvFeedback);
            this.panel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel5.Location = new System.Drawing.Point(17, 258);
            this.panel5.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(1104, 500);
            this.panel5.TabIndex = 10;
            // 
            // loadingIndicator
            // 
            this.loadingIndicator.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.loadingIndicator.BackColor = System.Drawing.SystemColors.Control;
            this.loadingIndicator.Location = new System.Drawing.Point(483, 186);
            this.loadingIndicator.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.loadingIndicator.MinimumSize = new System.Drawing.Size(67, 62);
            this.loadingIndicator.Name = "loadingIndicator";
            this.loadingIndicator.P_AnimationColor = System.Drawing.Color.DimGray;
            this.loadingIndicator.P_AnimationSpeed = 100;
            this.loadingIndicator.P_BaseColor = System.Drawing.Color.DarkGray;
            this.loadingIndicator.Size = new System.Drawing.Size(140, 140);
            this.loadingIndicator.TabIndex = 5;
            this.loadingIndicator.Text = "progressIndicator1";
            this.loadingIndicator.Visible = false;
            // 
            // AdminFeedbackContent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1151, 762);
            this.Controls.Add(this.tableLayoutPanel2);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "AdminFeedbackContent";
            this.Text = "Manage Customer ";
            this.Load += new System.EventHandler(this.AdminFeedbackContent_Load);
            this.pnlCustomerHeader.ResumeLayout(false);
            this.pnlCustomerHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picUserIcon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFeedback)).EndInit();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private ReaLTaiizor.Controls.Panel pnlCustomerHeader;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.DataGridView dgvFeedback;
        private System.Windows.Forms.Label lblRegCustomer;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.PictureBox picUserIcon;
        private System.Windows.Forms.Label lblHeaderSubtitle;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Panel pnlSearch;
        private System.Windows.Forms.ComboBox cbRating;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbVisibility;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblVisibleFeedback;
        private System.Windows.Forms.Label lblTotalReg;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lblHiddenFeedback;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel5;
        private ReaLTaiizor.Controls.ProgressIndicator loadingIndicator;
        private System.Windows.Forms.DataGridViewTextBoxColumn feedbackCustomer;
        private System.Windows.Forms.DataGridViewTextBoxColumn feedbackEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn feedbackMessage;
        private System.Windows.Forms.DataGridViewTextBoxColumn feedbackRating;
        private System.Windows.Forms.DataGridViewTextBoxColumn feedbackSKU;
        private System.Windows.Forms.DataGridViewTextBoxColumn feedbackOrder;
        private System.Windows.Forms.DataGridViewTextBoxColumn feedbackDate;
        private System.Windows.Forms.DataGridViewImageColumn feedbackView;
        private System.Windows.Forms.DataGridViewImageColumn feedbackShowHide;
        private System.Windows.Forms.DataGridViewCheckBoxColumn feedbackShow;
    }
}