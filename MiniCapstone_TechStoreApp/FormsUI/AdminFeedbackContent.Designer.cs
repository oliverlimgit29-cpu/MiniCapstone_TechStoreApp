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
            this.pnlCustomerHeader = new ReaLTaiizor.Controls.Panel();
            this.picUserIcon = new System.Windows.Forms.PictureBox();
            this.lblHeaderSubtitle = new System.Windows.Forms.Label();
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.dgvFeedback = new System.Windows.Forms.DataGridView();
            this.lblRegCustomer = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.pnlTotal = new System.Windows.Forms.Panel();
            this.lblTotalFeedback = new System.Windows.Forms.Label();
            this.lblTotalReg = new System.Windows.Forms.Label();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.feedbackOrderNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.feedbackSKU = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.feedbackCustomer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.feedbackEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.feedbackMessage = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.feedbackRating = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.feedbackView = new System.Windows.Forms.DataGridViewButtonColumn();
            this.feedbackShow = new System.Windows.Forms.DataGridViewButtonColumn();
            this.pnlCustomerHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picUserIcon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFeedback)).BeginInit();
            this.pnlTotal.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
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
            this.pnlCustomerHeader.Size = new System.Drawing.Size(734, 76);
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
            this.dgvFeedback.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFeedback.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFeedback.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.feedbackOrderNumber,
            this.feedbackSKU,
            this.feedbackCustomer,
            this.feedbackEmail,
            this.feedbackMessage,
            this.feedbackRating,
            this.Column6,
            this.feedbackView,
            this.feedbackShow});
            this.tableLayoutPanel2.SetColumnSpan(this.dgvFeedback, 2);
            this.dgvFeedback.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvFeedback.Location = new System.Drawing.Point(13, 210);
            this.dgvFeedback.Name = "dgvFeedback";
            this.dgvFeedback.ReadOnly = true;
            this.dgvFeedback.RowHeadersVisible = false;
            this.dgvFeedback.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFeedback.Size = new System.Drawing.Size(714, 406);
            this.dgvFeedback.TabIndex = 4;
            // 
            // lblRegCustomer
            // 
            this.lblRegCustomer.AccessibleName = "Rea";
            this.lblRegCustomer.AutoSize = true;
            this.lblRegCustomer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblRegCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRegCustomer.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblRegCustomer.Location = new System.Drawing.Point(13, 190);
            this.lblRegCustomer.Name = "lblRegCustomer";
            this.lblRegCustomer.Size = new System.Drawing.Size(354, 17);
            this.lblRegCustomer.TabIndex = 5;
            this.lblRegCustomer.Text = "Feedback List";
            // 
            // txtSearch
            // 
            this.tableLayoutPanel2.SetColumnSpan(this.txtSearch, 2);
            this.txtSearch.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.txtSearch.Location = new System.Drawing.Point(13, 161);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(714, 20);
            this.txtSearch.TabIndex = 3;
            this.txtSearch.Text = "Search customer, email, or feedback...";
            // 
            // pnlTotal
            // 
            this.pnlTotal.BackColor = System.Drawing.Color.LightGray;
            this.tableLayoutPanel2.SetColumnSpan(this.pnlTotal, 2);
            this.pnlTotal.Controls.Add(this.lblTotalFeedback);
            this.pnlTotal.Controls.Add(this.lblTotalReg);
            this.pnlTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTotal.ForeColor = System.Drawing.SystemColors.ControlText;
            this.pnlTotal.Location = new System.Drawing.Point(13, 85);
            this.pnlTotal.Name = "pnlTotal";
            this.pnlTotal.Size = new System.Drawing.Size(714, 63);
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
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 10F));
            this.tableLayoutPanel2.Controls.Add(this.dgvFeedback, 1, 4);
            this.tableLayoutPanel2.Controls.Add(this.lblRegCustomer, 1, 3);
            this.tableLayoutPanel2.Controls.Add(this.pnlCustomerHeader, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.pnlTotal, 1, 1);
            this.tableLayoutPanel2.Controls.Add(this.txtSearch, 1, 2);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 5;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 13.40872F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.30856F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 5.331179F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 3.71567F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 66.23586F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(740, 619);
            this.tableLayoutPanel2.TabIndex = 7;
            // 
            // feedbackOrderNumber
            // 
            this.feedbackOrderNumber.FillWeight = 50F;
            this.feedbackOrderNumber.HeaderText = "No.";
            this.feedbackOrderNumber.Name = "feedbackOrderNumber";
            this.feedbackOrderNumber.ReadOnly = true;
            // 
            // feedbackSKU
            // 
            this.feedbackSKU.HeaderText = "Product SKU";
            this.feedbackSKU.Name = "feedbackSKU";
            this.feedbackSKU.ReadOnly = true;
            // 
            // feedbackCustomer
            // 
            this.feedbackCustomer.HeaderText = "Customer";
            this.feedbackCustomer.Name = "feedbackCustomer";
            this.feedbackCustomer.ReadOnly = true;
            // 
            // feedbackEmail
            // 
            this.feedbackEmail.HeaderText = "Email Address";
            this.feedbackEmail.Name = "feedbackEmail";
            this.feedbackEmail.ReadOnly = true;
            // 
            // feedbackMessage
            // 
            this.feedbackMessage.HeaderText = "Feedback Message";
            this.feedbackMessage.Name = "feedbackMessage";
            this.feedbackMessage.ReadOnly = true;
            // 
            // feedbackRating
            // 
            this.feedbackRating.HeaderText = "Rating";
            this.feedbackRating.Name = "feedbackRating";
            this.feedbackRating.ReadOnly = true;
            // 
            // Column6
            // 
            this.Column6.HeaderText = "Date Submitted";
            this.Column6.Name = "Column6";
            this.Column6.ReadOnly = true;
            // 
            // feedbackView
            // 
            this.feedbackView.HeaderText = "View Details";
            this.feedbackView.Name = "feedbackView";
            this.feedbackView.ReadOnly = true;
            this.feedbackView.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.feedbackView.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // feedbackShow
            // 
            this.feedbackShow.HeaderText = "Show/Hide";
            this.feedbackShow.Name = "feedbackShow";
            this.feedbackShow.ReadOnly = true;
            this.feedbackShow.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.feedbackShow.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // AdminFeedbackContent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(740, 619);
            this.Controls.Add(this.tableLayoutPanel2);
            this.Name = "AdminFeedbackContent";
            this.Text = "Manage Customer ";
            this.pnlCustomerHeader.ResumeLayout(false);
            this.pnlCustomerHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picUserIcon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFeedback)).EndInit();
            this.pnlTotal.ResumeLayout(false);
            this.pnlTotal.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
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
        private System.Windows.Forms.DataGridViewTextBoxColumn feedbackOrderNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn feedbackSKU;
        private System.Windows.Forms.DataGridViewTextBoxColumn feedbackCustomer;
        private System.Windows.Forms.DataGridViewTextBoxColumn feedbackEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn feedbackMessage;
        private System.Windows.Forms.DataGridViewTextBoxColumn feedbackRating;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.DataGridViewButtonColumn feedbackView;
        private System.Windows.Forms.DataGridViewButtonColumn feedbackShow;
    }
}