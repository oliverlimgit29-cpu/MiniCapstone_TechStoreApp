namespace MiniCapstone_TechStoreApp.FormsUI
{
    partial class AdminInvetoryManageStock
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlProduct;
        private System.Windows.Forms.Label lblProductSection;
        private System.Windows.Forms.Label lblSkuCaption;
        private System.Windows.Forms.Label lblSkuValue;
        private System.Windows.Forms.Label lblNameCaption;
        private System.Windows.Forms.Label lblNameValue;
        private System.Windows.Forms.Label lblCategoryCaption;
        private System.Windows.Forms.Label lblCategoryValue;
        private System.Windows.Forms.Label lblBrandCaption;
        private System.Windows.Forms.Label lblBrandValue;
        private System.Windows.Forms.Label lblCurrentStockCaption;
        private System.Windows.Forms.Label lblCurrentStockValue;
        private System.Windows.Forms.Label lblStockStatus;
        private System.Windows.Forms.Panel pnlChange;
        private System.Windows.Forms.Label lblChangeSection;
        private System.Windows.Forms.Label lblStockType;
        private System.Windows.Forms.ComboBox cbStockType;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.NumericUpDown numQuantity;
        private System.Windows.Forms.Label lblHelp;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.Label lblTitle;
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pnlProduct = new System.Windows.Forms.Panel();
            this.lblStockStatus = new System.Windows.Forms.Label();
            this.lblCurrentStockValue = new System.Windows.Forms.Label();
            this.lblCurrentStockCaption = new System.Windows.Forms.Label();
            this.lblBrandValue = new System.Windows.Forms.Label();
            this.lblBrandCaption = new System.Windows.Forms.Label();
            this.lblCategoryValue = new System.Windows.Forms.Label();
            this.lblCategoryCaption = new System.Windows.Forms.Label();
            this.lblNameValue = new System.Windows.Forms.Label();
            this.lblNameCaption = new System.Windows.Forms.Label();
            this.lblSkuValue = new System.Windows.Forms.Label();
            this.lblSkuCaption = new System.Windows.Forms.Label();
            this.lblProductSection = new System.Windows.Forms.Label();
            this.pnlChange = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.lblHelp = new System.Windows.Forms.Label();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.cbStockType = new System.Windows.Forms.ComboBox();
            this.lblStockType = new System.Windows.Forms.Label();
            this.lblChangeSection = new System.Windows.Forms.Label();
            lblTitle = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlProduct.SuspendLayout();
            this.pnlChange.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.Black;
            lblTitle.Location = new System.Drawing.Point(22, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(198, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Manage Stock";
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.Transparent;
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(650, 88);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblSubtitle.Location = new System.Drawing.Point(27, 53);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(275, 15);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Update the stock quantity for the selected product.";
            // 
            // pnlProduct
            // 
            this.pnlProduct.BackColor = System.Drawing.Color.White;
            this.pnlProduct.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlProduct.Controls.Add(this.lblStockStatus);
            this.pnlProduct.Controls.Add(this.lblCurrentStockValue);
            this.pnlProduct.Controls.Add(this.lblCurrentStockCaption);
            this.pnlProduct.Controls.Add(this.lblBrandValue);
            this.pnlProduct.Controls.Add(this.lblBrandCaption);
            this.pnlProduct.Controls.Add(this.lblCategoryValue);
            this.pnlProduct.Controls.Add(this.lblCategoryCaption);
            this.pnlProduct.Controls.Add(this.lblNameValue);
            this.pnlProduct.Controls.Add(this.lblNameCaption);
            this.pnlProduct.Controls.Add(this.lblSkuValue);
            this.pnlProduct.Controls.Add(this.lblSkuCaption);
            this.pnlProduct.Controls.Add(this.lblProductSection);
            this.pnlProduct.Location = new System.Drawing.Point(24, 110);
            this.pnlProduct.Name = "pnlProduct";
            this.pnlProduct.Size = new System.Drawing.Size(602, 210);
            this.pnlProduct.TabIndex = 1;
            // 
            // lblStockStatus
            // 
            this.lblStockStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(239)))), ((int)(((byte)(204)))));
            this.lblStockStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStockStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(90)))), ((int)(((byte)(0)))));
            this.lblStockStatus.Location = new System.Drawing.Point(420, 119);
            this.lblStockStatus.Name = "lblStockStatus";
            this.lblStockStatus.Size = new System.Drawing.Size(145, 28);
            this.lblStockStatus.TabIndex = 11;
            this.lblStockStatus.Text = "LOW STOCK";
            this.lblStockStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCurrentStockValue
            // 
            this.lblCurrentStockValue.AutoSize = true;
            this.lblCurrentStockValue.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblCurrentStockValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(105)))), ((int)(((byte)(184)))));
            this.lblCurrentStockValue.Location = new System.Drawing.Point(420, 76);
            this.lblCurrentStockValue.Name = "lblCurrentStockValue";
            this.lblCurrentStockValue.Size = new System.Drawing.Size(27, 31);
            this.lblCurrentStockValue.TabIndex = 10;
            this.lblCurrentStockValue.Text = "0";
            // 
            // lblCurrentStockCaption
            // 
            this.lblCurrentStockCaption.AutoSize = true;
            this.lblCurrentStockCaption.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCurrentStockCaption.ForeColor = System.Drawing.Color.DimGray;
            this.lblCurrentStockCaption.Location = new System.Drawing.Point(420, 54);
            this.lblCurrentStockCaption.Name = "lblCurrentStockCaption";
            this.lblCurrentStockCaption.Size = new System.Drawing.Size(85, 15);
            this.lblCurrentStockCaption.TabIndex = 9;
            this.lblCurrentStockCaption.Text = "Current Stock";
            // 
            // lblBrandValue
            // 
            this.lblBrandValue.AutoSize = true;
            this.lblBrandValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblBrandValue.Location = new System.Drawing.Point(220, 137);
            this.lblBrandValue.Name = "lblBrandValue";
            this.lblBrandValue.Size = new System.Drawing.Size(45, 19);
            this.lblBrandValue.TabIndex = 8;
            this.lblBrandValue.Text = "Brand";
            // 
            // lblBrandCaption
            // 
            this.lblBrandCaption.AutoSize = true;
            this.lblBrandCaption.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBrandCaption.ForeColor = System.Drawing.Color.DimGray;
            this.lblBrandCaption.Location = new System.Drawing.Point(220, 115);
            this.lblBrandCaption.Name = "lblBrandCaption";
            this.lblBrandCaption.Size = new System.Drawing.Size(40, 15);
            this.lblBrandCaption.TabIndex = 7;
            this.lblBrandCaption.Text = "Brand";
            // 
            // lblCategoryValue
            // 
            this.lblCategoryValue.AutoSize = true;
            this.lblCategoryValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCategoryValue.Location = new System.Drawing.Point(20, 137);
            this.lblCategoryValue.Name = "lblCategoryValue";
            this.lblCategoryValue.Size = new System.Drawing.Size(65, 19);
            this.lblCategoryValue.TabIndex = 6;
            this.lblCategoryValue.Text = "Category";
            // 
            // lblCategoryCaption
            // 
            this.lblCategoryCaption.AutoSize = true;
            this.lblCategoryCaption.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCategoryCaption.ForeColor = System.Drawing.Color.DimGray;
            this.lblCategoryCaption.Location = new System.Drawing.Point(20, 115);
            this.lblCategoryCaption.Name = "lblCategoryCaption";
            this.lblCategoryCaption.Size = new System.Drawing.Size(57, 15);
            this.lblCategoryCaption.TabIndex = 5;
            this.lblCategoryCaption.Text = "Category";
            // 
            // lblNameValue
            // 
            this.lblNameValue.AutoSize = true;
            this.lblNameValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNameValue.Location = new System.Drawing.Point(220, 76);
            this.lblNameValue.Name = "lblNameValue";
            this.lblNameValue.Size = new System.Drawing.Size(103, 19);
            this.lblNameValue.TabIndex = 4;
            this.lblNameValue.Text = "Product name";
            // 
            // lblNameCaption
            // 
            this.lblNameCaption.AutoSize = true;
            this.lblNameCaption.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNameCaption.ForeColor = System.Drawing.Color.DimGray;
            this.lblNameCaption.Location = new System.Drawing.Point(220, 54);
            this.lblNameCaption.Name = "lblNameCaption";
            this.lblNameCaption.Size = new System.Drawing.Size(87, 15);
            this.lblNameCaption.TabIndex = 3;
            this.lblNameCaption.Text = "Product Name";
            // 
            // lblSkuValue
            // 
            this.lblSkuValue.AutoSize = true;
            this.lblSkuValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSkuValue.Location = new System.Drawing.Point(20, 76);
            this.lblSkuValue.Name = "lblSkuValue";
            this.lblSkuValue.Size = new System.Drawing.Size(64, 19);
            this.lblSkuValue.TabIndex = 2;
            this.lblSkuValue.Text = "SKU-001";
            // 
            // lblSkuCaption
            // 
            this.lblSkuCaption.AutoSize = true;
            this.lblSkuCaption.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSkuCaption.ForeColor = System.Drawing.Color.DimGray;
            this.lblSkuCaption.Location = new System.Drawing.Point(20, 54);
            this.lblSkuCaption.Name = "lblSkuCaption";
            this.lblSkuCaption.Size = new System.Drawing.Size(31, 15);
            this.lblSkuCaption.TabIndex = 1;
            this.lblSkuCaption.Text = "SKU";
            // 
            // lblProductSection
            // 
            this.lblProductSection.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(240)))), ((int)(((byte)(250)))));
            this.lblProductSection.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblProductSection.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblProductSection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(65)))), ((int)(((byte)(105)))));
            this.lblProductSection.Location = new System.Drawing.Point(0, 0);
            this.lblProductSection.Name = "lblProductSection";
            this.lblProductSection.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.lblProductSection.Size = new System.Drawing.Size(600, 36);
            this.lblProductSection.TabIndex = 0;
            this.lblProductSection.Text = "SELECTED PRODUCT";
            this.lblProductSection.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlChange
            // 
            this.pnlChange.BackColor = System.Drawing.Color.White;
            this.pnlChange.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlChange.Controls.Add(this.btnCancel);
            this.pnlChange.Controls.Add(this.btnSave);
            this.pnlChange.Controls.Add(this.lblHelp);
            this.pnlChange.Controls.Add(this.numQuantity);
            this.pnlChange.Controls.Add(this.lblQuantity);
            this.pnlChange.Controls.Add(this.cbStockType);
            this.pnlChange.Controls.Add(this.lblStockType);
            this.pnlChange.Controls.Add(this.lblChangeSection);
            this.pnlChange.Location = new System.Drawing.Point(24, 340);
            this.pnlChange.Name = "pnlChange";
            this.pnlChange.Size = new System.Drawing.Size(602, 235);
            this.pnlChange.TabIndex = 2;
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(237)))), ((int)(((byte)(244)))));
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(60)))), ((int)(((byte)(80)))));
            this.btnCancel.Location = new System.Drawing.Point(478, 169);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(90, 38);
            this.btnCancel.TabIndex = 7;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(105)))), ((int)(((byte)(184)))));
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(318, 169);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(145, 38);
            this.btnSave.TabIndex = 6;
            this.btnSave.Text = "Save Changes";
            this.btnSave.UseVisualStyleBackColor = false;
            // 
            // lblHelp
            // 
            this.lblHelp.AutoSize = true;
            this.lblHelp.ForeColor = System.Drawing.Color.DimGray;
            this.lblHelp.Location = new System.Drawing.Point(22, 46);
            this.lblHelp.Name = "lblHelp";
            this.lblHelp.Size = new System.Drawing.Size(395, 15);
            this.lblHelp.TabIndex = 5;
            this.lblHelp.Text = "Choose Stock In to add units or Stock Out to deduct units from inventory.";
            // 
            // numQuantity
            // 
            this.numQuantity.Location = new System.Drawing.Point(318, 101);
            this.numQuantity.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numQuantity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numQuantity.Name = "numQuantity";
            this.numQuantity.Size = new System.Drawing.Size(250, 23);
            this.numQuantity.TabIndex = 4;
            this.numQuantity.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblQuantity.Location = new System.Drawing.Point(315, 79);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(55, 15);
            this.lblQuantity.TabIndex = 3;
            this.lblQuantity.Text = "Quantity";
            // 
            // cbStockType
            // 
            this.cbStockType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbStockType.FormattingEnabled = true;
            this.cbStockType.Items.AddRange(new object[] {
            "Stock In",
            "Stock Out"});
            this.cbStockType.Location = new System.Drawing.Point(25, 101);
            this.cbStockType.Name = "cbStockType";
            this.cbStockType.Size = new System.Drawing.Size(250, 23);
            this.cbStockType.TabIndex = 2;
            this.cbStockType.SelectedIndexChanged += new System.EventHandler(this.cbStockType_SelectedIndexChanged);
            // 
            // lblStockType
            // 
            this.lblStockType.AutoSize = true;
            this.lblStockType.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStockType.Location = new System.Drawing.Point(22, 79);
            this.lblStockType.Name = "lblStockType";
            this.lblStockType.Size = new System.Drawing.Size(68, 15);
            this.lblStockType.TabIndex = 1;
            this.lblStockType.Text = "Stock Type";
            // 
            // lblChangeSection
            // 
            this.lblChangeSection.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(105)))), ((int)(((byte)(184)))));
            this.lblChangeSection.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblChangeSection.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblChangeSection.ForeColor = System.Drawing.Color.White;
            this.lblChangeSection.Location = new System.Drawing.Point(0, 0);
            this.lblChangeSection.Name = "lblChangeSection";
            this.lblChangeSection.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.lblChangeSection.Size = new System.Drawing.Size(600, 36);
            this.lblChangeSection.TabIndex = 0;
            this.lblChangeSection.Text = "UPDATE STOCK";
            this.lblChangeSection.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // AdminInvetoryManageStock
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(246)))), ((int)(((byte)(252)))));
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(650, 605);
            this.Controls.Add(this.pnlChange);
            this.Controls.Add(this.pnlProduct);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AdminInvetoryManageStock";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Manage Stock";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlProduct.ResumeLayout(false);
            this.pnlProduct.PerformLayout();
            this.pnlChange.ResumeLayout(false);
            this.pnlChange.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
