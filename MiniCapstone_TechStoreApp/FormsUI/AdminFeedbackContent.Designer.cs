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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle23 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle24 = new System.Windows.Forms.DataGridViewCellStyle();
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
            this.pnlTotal = new System.Windows.Forms.Panel();
            this.lblTotalFeedback = new System.Windows.Forms.Label();
            this.lblTotalReg = new System.Windows.Forms.Label();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.cbRating = new System.Windows.Forms.ComboBox();
            this.pnlSearch = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlCustomerHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picUserIcon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFeedback)).BeginInit();
            this.pnlTotal.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.pnlSearch.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlCustomerHeader
            // 
            this.pnlCustomerHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(51)))), ((int)(((byte)(63)))));
            this.tableLayoutPanel2.SetColumnSpan(this.pnlCustomerHeader, 4);
            this.pnlCustomerHeader.Controls.Add(this.picUserIcon);
            this.pnlCustomerHeader.Controls.Add(this.lblHeaderSubtitle);
            this.pnlCustomerHeader.Controls.Add(this.lblHeaderTitle);
            this.pnlCustomerHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCustomerHeader.EdgeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(41)))), ((int)(((byte)(50)))));
            this.pnlCustomerHeader.Location = new System.Drawing.Point(3, 3);
            this.pnlCustomerHeader.Name = "pnlCustomerHeader";
            this.pnlCustomerHeader.Padding = new System.Windows.Forms.Padding(5);
            this.pnlCustomerHeader.Size = new System.Drawing.Size(769, 77);
            this.pnlCustomerHeader.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            this.pnlCustomerHeader.TabIndex = 0;
            this.pnlCustomerHeader.Text = "panel1";
            // 
            // picUserIcon
            // 
            this.picUserIcon.BackColor = System.Drawing.Color.Transparent;
            this.picUserIcon.Image = global::MiniCapstone_TechStoreApp.Properties.Resources.White_Chat_Bubble_Icon;
            this.picUserIcon.Location = new System.Drawing.Point(17, 17);
            this.picUserIcon.Name = "picUserIcon";
            this.picUserIcon.Size = new System.Drawing.Size(24, 24);
            this.picUserIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picUserIcon.TabIndex = 2;
            this.picUserIcon.TabStop = false;
            // 
            // lblHeaderSubtitle
            // 
            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.LightSkyBlue;
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(16, 46);
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.Size = new System.Drawing.Size(257, 13);
            this.lblHeaderSubtitle.TabIndex = 1;
            this.lblHeaderSubtitle.Text = "View, review, and manage feedback from customers.";
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeaderTitle.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblHeaderTitle.Location = new System.Drawing.Point(41, 21);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(248, 20);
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
            this.dgvFeedback.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle23.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle23.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle23.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle23.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle23.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle23.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle23.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvFeedback.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle23;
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
            this.tableLayoutPanel2.SetColumnSpan(this.dgvFeedback, 2);
            dataGridViewCellStyle24.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle24.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle24.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle24.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle24.SelectionBackColor = System.Drawing.Color.CornflowerBlue;
            dataGridViewCellStyle24.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle24.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvFeedback.DefaultCellStyle = dataGridViewCellStyle24;
            this.dgvFeedback.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvFeedback.Location = new System.Drawing.Point(13, 211);
            this.dgvFeedback.Name = "dgvFeedback";
            this.dgvFeedback.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvFeedback.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dgvFeedback.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvFeedback.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvFeedback.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFeedback.Size = new System.Drawing.Size(748, 405);
            this.dgvFeedback.TabIndex = 4;
            this.dgvFeedback.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvFeedback_CellContentClick);
            this.dgvFeedback.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.dgvFeedback_RowPostPaint);
            // 
            // feedbackCustomer
            // 
            this.feedbackCustomer.HeaderText = "Customer";
            this.feedbackCustomer.Name = "feedbackCustomer";
            this.feedbackCustomer.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // feedbackEmail
            // 
            this.feedbackEmail.HeaderText = "Email Address";
            this.feedbackEmail.Name = "feedbackEmail";
            this.feedbackEmail.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // feedbackMessage
            // 
            this.feedbackMessage.FillWeight = 103F;
            this.feedbackMessage.HeaderText = "Comment";
            this.feedbackMessage.Name = "feedbackMessage";
            this.feedbackMessage.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // feedbackRating
            // 
            this.feedbackRating.HeaderText = "Rating";
            this.feedbackRating.Name = "feedbackRating";
            this.feedbackRating.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // feedbackSKU
            // 
            this.feedbackSKU.HeaderText = "Product SKU";
            this.feedbackSKU.Name = "feedbackSKU";
            this.feedbackSKU.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // feedbackOrder
            // 
            this.feedbackOrder.HeaderText = "Order ID";
            this.feedbackOrder.Name = "feedbackOrder";
            this.feedbackOrder.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // feedbackDate
            // 
            this.feedbackDate.HeaderText = "Date Submitted";
            this.feedbackDate.Name = "feedbackDate";
            this.feedbackDate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // feedbackView
            // 
            this.feedbackView.FillWeight = 40F;
            this.feedbackView.HeaderText = "View Details";
            this.feedbackView.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom;
            this.feedbackView.Name = "feedbackView";
            this.feedbackView.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.feedbackView.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // feedbackShowHide
            // 
            this.feedbackShowHide.FillWeight = 50F;
            this.feedbackShowHide.HeaderText = "Show Feedback";
            this.feedbackShowHide.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom;
            this.feedbackShowHide.Name = "feedbackShowHide";
            this.feedbackShowHide.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // feedbackShow
            // 
            this.feedbackShow.FalseValue = "False";
            this.feedbackShow.FillWeight = 50F;
            this.feedbackShow.HeaderText = "Show/Hide Feedback";
            this.feedbackShow.IndeterminateValue = "False";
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
            this.lblRegCustomer.Location = new System.Drawing.Point(13, 191);
            this.lblRegCustomer.Name = "lblRegCustomer";
            this.lblRegCustomer.Size = new System.Drawing.Size(371, 17);
            this.lblRegCustomer.TabIndex = 5;
            this.lblRegCustomer.Text = "Feedback List";
            // 
            // txtSearch
            // 
            this.txtSearch.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.txtSearch.ForeColor = System.Drawing.SystemColors.WindowFrame;
            this.txtSearch.Location = new System.Drawing.Point(0, -1);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(748, 20);
            this.txtSearch.TabIndex = 3;
            this.txtSearch.Text = "Search customer, email, SKU, or order ID...";
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            this.txtSearch.Enter += new System.EventHandler(this.txtSearch_Enter);
            this.txtSearch.Leave += new System.EventHandler(this.txtSearch_Leave);
            // 
            // pnlTotal
            // 
            this.pnlTotal.BackColor = System.Drawing.Color.LightGray;
            this.tableLayoutPanel2.SetColumnSpan(this.pnlTotal, 2);
            this.pnlTotal.Controls.Add(this.lblTotalFeedback);
            this.pnlTotal.Controls.Add(this.lblTotalReg);
            this.pnlTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTotal.ForeColor = System.Drawing.SystemColors.ControlText;
            this.pnlTotal.Location = new System.Drawing.Point(13, 86);
            this.pnlTotal.Name = "pnlTotal";
            this.pnlTotal.Size = new System.Drawing.Size(748, 71);
            this.pnlTotal.TabIndex = 1;
            // 
            // lblTotalFeedback
            // 
            this.lblTotalFeedback.AutoSize = true;
            this.lblTotalFeedback.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalFeedback.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblTotalFeedback.Location = new System.Drawing.Point(18, 27);
            this.lblTotalFeedback.Name = "lblTotalFeedback";
            this.lblTotalFeedback.Size = new System.Drawing.Size(24, 25);
            this.lblTotalFeedback.TabIndex = 1;
            this.lblTotalFeedback.Text = "0";
            // 
            // lblTotalReg
            // 
            this.lblTotalReg.AutoSize = true;
            this.lblTotalReg.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalReg.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblTotalReg.Location = new System.Drawing.Point(20, 10);
            this.lblTotalReg.Name = "lblTotalReg";
            this.lblTotalReg.Size = new System.Drawing.Size(103, 16);
            this.lblTotalReg.TabIndex = 0;
            this.lblTotalReg.Text = "Total Feedback";
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 4;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 10F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 11F));
            this.tableLayoutPanel2.Controls.Add(this.dgvFeedback, 1, 4);
            this.tableLayoutPanel2.Controls.Add(this.lblRegCustomer, 1, 3);
            this.tableLayoutPanel2.Controls.Add(this.pnlCustomerHeader, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.pnlTotal, 1, 1);
            this.tableLayoutPanel2.Controls.Add(this.pnlSearch, 1, 2);
            this.tableLayoutPanel2.Controls.Add(this.panel1, 2, 3);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 5;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 13.40872F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.43942F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 4.038772F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 3.71567F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 66.23586F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(775, 619);
            this.tableLayoutPanel2.TabIndex = 7;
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
            this.cbRating.Location = new System.Drawing.Point(247, 0);
            this.cbRating.Name = "cbRating";
            this.cbRating.Size = new System.Drawing.Size(124, 21);
            this.cbRating.TabIndex = 7;
            // 
            // pnlSearch
            // 
            this.tableLayoutPanel2.SetColumnSpan(this.pnlSearch, 2);
            this.pnlSearch.Controls.Add(this.txtSearch);
            this.pnlSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSearch.Location = new System.Drawing.Point(13, 163);
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Size = new System.Drawing.Size(748, 19);
            this.pnlSearch.TabIndex = 7;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.cbRating);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(390, 188);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(371, 17);
            this.panel1.TabIndex = 8;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Dock = System.Windows.Forms.DockStyle.Right;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label1.Location = new System.Drawing.Point(148, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(99, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "Filter by Rating:";
            // 
            // AdminFeedbackContent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(775, 619);
            this.Controls.Add(this.tableLayoutPanel2);
            this.Name = "AdminFeedbackContent";
            this.Text = "Manage Customer ";
            this.Load += new System.EventHandler(this.AdminFeedbackContent_Load);
            this.pnlCustomerHeader.ResumeLayout(false);
            this.pnlCustomerHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picUserIcon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFeedback)).EndInit();
            this.pnlTotal.ResumeLayout(false);
            this.pnlTotal.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private ReaLTaiizor.Controls.Panel pnlCustomerHeader;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.DataGridView dgvFeedback;
        private System.Windows.Forms.Label lblRegCustomer;
        private System.Windows.Forms.Panel pnlTotal;
        private System.Windows.Forms.Label lblTotalFeedback;
        private System.Windows.Forms.Label lblTotalReg;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.PictureBox picUserIcon;
        private System.Windows.Forms.Label lblHeaderSubtitle;
        private System.Windows.Forms.Label lblHeaderTitle;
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
        private System.Windows.Forms.Panel pnlSearch;
        private System.Windows.Forms.ComboBox cbRating;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
    }
}