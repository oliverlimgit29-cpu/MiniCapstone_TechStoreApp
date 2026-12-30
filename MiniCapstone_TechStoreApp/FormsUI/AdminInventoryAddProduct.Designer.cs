using SkyComboBox = ReaLTaiizor.Controls.SkyComboBox;
using PoisonDataGridView = ReaLTaiizor.Controls.PoisonDataGridView;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace MiniCapstone_TechStoreApp.FormsUI
{
    partial class AdminInventoryAddProduct
    {
        private IContainer components = null;

        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblProductName;
        private Label lblSKU;
        private Label lblCategory;
        private Label lblBrand;
        private Label lblPrice;
        private Label lblStock;
        private Label lblDescription;
        private Label lblImage;
        private Label lblImageHint;
        private Label lblSpecifications;

        private TextBox txtProductName;
        private TextBox txtSKU;
        private TextBox txtPrice;
        private TextBox txtDescription;

        private SkyComboBox cbCategory;
        private SkyComboBox cbBrand;
        private NumericUpDown numStock;
        private PictureBox picProduct;

        private System.Windows.Forms.Button btnBrowseImage;
        private System.Windows.Forms.Button btnGenerateSKU;
        private System.Windows.Forms.Button btnAddSpecification;
        private System.Windows.Forms.Button btnRemoveSpecification;
        private System.Windows.Forms.Button btnSaveProduct;
        private System.Windows.Forms.Button btnCancel;


        private PoisonDataGridView dgvSpecifications;
        private DataGridViewTextBoxColumn colSpecName;
        private DataGridViewTextBoxColumn colSpecValue;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblProductName = new System.Windows.Forms.Label();
            this.lblSKU = new System.Windows.Forms.Label();
            this.lblCategory = new System.Windows.Forms.Label();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblStock = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblImage = new System.Windows.Forms.Label();
            this.lblImageHint = new System.Windows.Forms.Label();
            this.lblSpecifications = new System.Windows.Forms.Label();
            this.txtProductName = new System.Windows.Forms.TextBox();
            this.txtSKU = new System.Windows.Forms.TextBox();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.cbCategory = new ReaLTaiizor.Controls.SkyComboBox();
            this.cbBrand = new ReaLTaiizor.Controls.SkyComboBox();
            this.numStock = new System.Windows.Forms.NumericUpDown();
            this.picProduct = new System.Windows.Forms.PictureBox();
            this.btnBrowseImage = new System.Windows.Forms.Button();
            this.btnGenerateSKU = new System.Windows.Forms.Button();
            this.btnAddSpecification = new System.Windows.Forms.Button();
            this.btnRemoveSpecification = new System.Windows.Forms.Button();
            this.btnSaveProduct = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.dgvSpecifications = new ReaLTaiizor.Controls.PoisonDataGridView();
            this.colSpecName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSpecValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.rounder = new ReaLTaiizor.Controls.ParrotFormEllipse();
            this.parrotControlEllipse1 = new ReaLTaiizor.Controls.ParrotControlEllipse();
            this.parrotControlEllipse2 = new ReaLTaiizor.Controls.ParrotControlEllipse();
            this.parrotControlEllipse3 = new ReaLTaiizor.Controls.ParrotControlEllipse();
            this.parrotControlEllipse4 = new ReaLTaiizor.Controls.ParrotControlEllipse();
            this.parrotControlEllipse5 = new ReaLTaiizor.Controls.ParrotControlEllipse();
            this.loadingIndicator = new ReaLTaiizor.Controls.ProgressIndicator();
            this.dungeonLabel6 = new ReaLTaiizor.Controls.DungeonLabel();
            this.dungeonLabel1 = new ReaLTaiizor.Controls.DungeonLabel();
            this.dungeonLabel2 = new ReaLTaiizor.Controls.DungeonLabel();
            this.dungeonLabel4 = new ReaLTaiizor.Controls.DungeonLabel();
            this.dungeonLabel5 = new ReaLTaiizor.Controls.DungeonLabel();
            this.dungeonLabel7 = new ReaLTaiizor.Controls.DungeonLabel();
            this.dungeonLabel8 = new ReaLTaiizor.Controls.DungeonLabel();
            ((System.ComponentModel.ISupportInitialize)(this.numStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picProduct)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSpecifications)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(35)))), ((int)(((byte)(50)))));
            this.lblTitle.Location = new System.Drawing.Point(31, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(244, 37);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Add New Product";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.ForeColor = System.Drawing.Color.Gray;
            this.lblSubtitle.Location = new System.Drawing.Point(34, 46);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(274, 19);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Enter the product details and specifications.";
            // 
            // lblProductName
            // 
            this.lblProductName.AutoSize = true;
            this.lblProductName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblProductName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.lblProductName.Location = new System.Drawing.Point(35, 82);
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.Size = new System.Drawing.Size(96, 17);
            this.lblProductName.TabIndex = 2;
            this.lblProductName.Text = "Product Name";
            // 
            // lblSKU
            // 
            this.lblSKU.AutoSize = true;
            this.lblSKU.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSKU.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.lblSKU.Location = new System.Drawing.Point(35, 223);
            this.lblSKU.Name = "lblSKU";
            this.lblSKU.Size = new System.Drawing.Size(32, 17);
            this.lblSKU.TabIndex = 4;
            this.lblSKU.Text = "SKU";
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.lblCategory.Location = new System.Drawing.Point(35, 155);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(64, 17);
            this.lblCategory.TabIndex = 7;
            this.lblCategory.Text = "Category";
            // 
            // lblBrand
            // 
            this.lblBrand.AutoSize = true;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.lblBrand.Location = new System.Drawing.Point(285, 155);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(44, 17);
            this.lblBrand.TabIndex = 9;
            this.lblBrand.Text = "Brand";
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.lblPrice.Location = new System.Drawing.Point(35, 291);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(60, 17);
            this.lblPrice.TabIndex = 11;
            this.lblPrice.Text = "Price (₱)";
            // 
            // lblStock
            // 
            this.lblStock.AutoSize = true;
            this.lblStock.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.lblStock.Location = new System.Drawing.Point(285, 291);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(81, 17);
            this.lblStock.TabIndex = 13;
            this.lblStock.Text = "Initial Stock";
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.lblDescription.Location = new System.Drawing.Point(553, 364);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(79, 17);
            this.lblDescription.TabIndex = 15;
            this.lblDescription.Text = "Description";
            // 
            // lblImage
            // 
            this.lblImage.AutoSize = true;
            this.lblImage.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblImage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.lblImage.Location = new System.Drawing.Point(35, 364);
            this.lblImage.Name = "lblImage";
            this.lblImage.Size = new System.Drawing.Size(98, 17);
            this.lblImage.TabIndex = 17;
            this.lblImage.Text = "Product Image";
            // 
            // lblImageHint
            // 
            this.lblImageHint.ForeColor = System.Drawing.Color.Gray;
            this.lblImageHint.Location = new System.Drawing.Point(34, 655);
            this.lblImageHint.Name = "lblImageHint";
            this.lblImageHint.Size = new System.Drawing.Size(460, 45);
            this.lblImageHint.TabIndex = 20;
            this.lblImageHint.Text = "Drag and drop an image here, or browse your files. \r\nPNG or JPG recommended.";
            this.lblImageHint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSpecifications
            // 
            this.lblSpecifications.AutoSize = true;
            this.lblSpecifications.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSpecifications.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.lblSpecifications.Location = new System.Drawing.Point(556, 82);
            this.lblSpecifications.Name = "lblSpecifications";
            this.lblSpecifications.Size = new System.Drawing.Size(145, 17);
            this.lblSpecifications.TabIndex = 21;
            this.lblSpecifications.Text = "Product Specifications";
            // 
            // txtProductName
            // 
            this.txtProductName.BackColor = System.Drawing.Color.White;
            this.txtProductName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtProductName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtProductName.ForeColor = System.Drawing.Color.Black;
            this.txtProductName.Location = new System.Drawing.Point(35, 107);
            this.txtProductName.MaxLength = 50;
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.Size = new System.Drawing.Size(470, 25);
            this.txtProductName.TabIndex = 3;
            // 
            // txtSKU
            // 
            this.txtSKU.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(249)))));
            this.txtSKU.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSKU.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.txtSKU.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSKU.ForeColor = System.Drawing.Color.Black;
            this.txtSKU.Location = new System.Drawing.Point(35, 248);
            this.txtSKU.Name = "txtSKU";
            this.txtSKU.ReadOnly = true;
            this.txtSKU.Size = new System.Drawing.Size(390, 25);
            this.txtSKU.TabIndex = 5;
            // 
            // txtPrice
            // 
            this.txtPrice.BackColor = System.Drawing.Color.White;
            this.txtPrice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPrice.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPrice.ForeColor = System.Drawing.Color.Black;
            this.txtPrice.Location = new System.Drawing.Point(35, 316);
            this.txtPrice.MaxLength = 9;
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(220, 25);
            this.txtPrice.TabIndex = 12;
            this.txtPrice.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDiscountValue_KeyPress);
            // 
            // txtDescription
            // 
            this.txtDescription.BackColor = System.Drawing.Color.White;
            this.txtDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDescription.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDescription.ForeColor = System.Drawing.Color.Black;
            this.txtDescription.Location = new System.Drawing.Point(556, 390);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.Size = new System.Drawing.Size(474, 212);
            this.txtDescription.TabIndex = 16;
            // 
            // cbCategory
            // 
            this.cbCategory.BackColor = System.Drawing.Color.Transparent;
            this.cbCategory.BGColorA = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.cbCategory.BGColorB = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.cbCategory.BorderColorA = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(252)))), ((int)(((byte)(252)))));
            this.cbCategory.BorderColorB = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(249)))), ((int)(((byte)(249)))));
            this.cbCategory.BorderColorC = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(189)))), ((int)(((byte)(189)))));
            this.cbCategory.BorderColorD = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(168)))), ((int)(((byte)(168)))), ((int)(((byte)(168)))));
            this.cbCategory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbCategory.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCategory.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold);
            this.cbCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(94)))), ((int)(((byte)(137)))));
            this.cbCategory.ItemHeight = 16;
            this.cbCategory.ItemHighlightColor = System.Drawing.Color.FromArgb(((int)(((byte)(121)))), ((int)(((byte)(176)))), ((int)(((byte)(214)))));
            this.cbCategory.Items.AddRange(new object[] {
            "Desktop",
            "Laptop",
            "Mouse",
            "Keyboard",
            "Monitor",
            "Phone"});
            this.cbCategory.LineColorA = System.Drawing.Color.White;
            this.cbCategory.LineColorB = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(189)))), ((int)(((byte)(189)))));
            this.cbCategory.LineColorC = System.Drawing.Color.White;
            this.cbCategory.ListBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cbCategory.ListBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cbCategory.ListDashType = System.Drawing.Drawing2D.DashStyle.Dot;
            this.cbCategory.ListForeColor = System.Drawing.Color.Black;
            this.cbCategory.ListSelectedBackColorA = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cbCategory.ListSelectedBackColorB = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cbCategory.Location = new System.Drawing.Point(35, 180);
            this.cbCategory.Name = "cbCategory";
            this.cbCategory.Size = new System.Drawing.Size(220, 22);
            this.cbCategory.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            this.cbCategory.StartIndex = 0;
            this.cbCategory.TabIndex = 8;
            this.cbCategory.TriangleColorA = System.Drawing.Color.FromArgb(((int)(((byte)(121)))), ((int)(((byte)(176)))), ((int)(((byte)(214)))));
            this.cbCategory.TriangleColorB = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(94)))), ((int)(((byte)(137)))));
            this.cbCategory.SelectedIndexChanged += new System.EventHandler(this.cbCategory_SelectedIndexChanged);
            // 
            // cbBrand
            // 
            this.cbBrand.BackColor = System.Drawing.Color.Transparent;
            this.cbBrand.BGColorA = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.cbBrand.BGColorB = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.cbBrand.BorderColorA = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(252)))), ((int)(((byte)(252)))));
            this.cbBrand.BorderColorB = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(249)))), ((int)(((byte)(249)))));
            this.cbBrand.BorderColorC = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(189)))), ((int)(((byte)(189)))));
            this.cbBrand.BorderColorD = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(168)))), ((int)(((byte)(168)))), ((int)(((byte)(168)))));
            this.cbBrand.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbBrand.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbBrand.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbBrand.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold);
            this.cbBrand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(94)))), ((int)(((byte)(137)))));
            this.cbBrand.ItemHeight = 16;
            this.cbBrand.ItemHighlightColor = System.Drawing.Color.FromArgb(((int)(((byte)(121)))), ((int)(((byte)(176)))), ((int)(((byte)(214)))));
            this.cbBrand.Items.AddRange(new object[] {
            "Apple",
            "Huawei",
            "Samsung",
            "ASUS",
            "Lenovo",
            "Xiaomi"});
            this.cbBrand.LineColorA = System.Drawing.Color.White;
            this.cbBrand.LineColorB = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(189)))), ((int)(((byte)(189)))));
            this.cbBrand.LineColorC = System.Drawing.Color.White;
            this.cbBrand.ListBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cbBrand.ListBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cbBrand.ListDashType = System.Drawing.Drawing2D.DashStyle.Dot;
            this.cbBrand.ListForeColor = System.Drawing.Color.Black;
            this.cbBrand.ListSelectedBackColorA = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cbBrand.ListSelectedBackColorB = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cbBrand.Location = new System.Drawing.Point(285, 180);
            this.cbBrand.Name = "cbBrand";
            this.cbBrand.Size = new System.Drawing.Size(220, 22);
            this.cbBrand.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            this.cbBrand.StartIndex = 0;
            this.cbBrand.TabIndex = 10;
            this.cbBrand.TriangleColorA = System.Drawing.Color.FromArgb(((int)(((byte)(121)))), ((int)(((byte)(176)))), ((int)(((byte)(214)))));
            this.cbBrand.TriangleColorB = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(94)))), ((int)(((byte)(137)))));
            this.cbBrand.SelectedIndexChanged += new System.EventHandler(this.cbBrand_SelectedIndexChanged);
            // 
            // numStock
            // 
            this.numStock.BackColor = System.Drawing.Color.White;
            this.numStock.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numStock.Location = new System.Drawing.Point(285, 316);
            this.numStock.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.numStock.Name = "numStock";
            this.numStock.Size = new System.Drawing.Size(220, 25);
            this.numStock.TabIndex = 14;
            this.numStock.ThousandsSeparator = true;
            this.numStock.KeyDown += new System.Windows.Forms.KeyEventHandler(this.nudUsageLimit_KeyDown);
            this.numStock.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.nudUsageLimit_KeyPress);
            this.numStock.Leave += new System.EventHandler(this.nudUsageLimit_Leave);
            // 
            // picProduct
            // 
            this.picProduct.AllowDrop = true;
            this.picProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(253)))));
            this.picProduct.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picProduct.Location = new System.Drawing.Point(35, 390);
            this.picProduct.Name = "picProduct";
            this.picProduct.Size = new System.Drawing.Size(460, 212);
            this.picProduct.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picProduct.TabIndex = 18;
            this.picProduct.TabStop = false;
            this.picProduct.DragDrop += new System.Windows.Forms.DragEventHandler(this.PicProduct_DragDrop);
            this.picProduct.DragEnter += new System.Windows.Forms.DragEventHandler(this.PicProduct_DragEnter);
            // 
            // btnBrowseImage
            // 
            this.btnBrowseImage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(240)))), ((int)(((byte)(255)))));
            this.btnBrowseImage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBrowseImage.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(220)))), ((int)(((byte)(235)))));
            this.btnBrowseImage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrowseImage.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnBrowseImage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(45)))), ((int)(((byte)(65)))));
            this.btnBrowseImage.Location = new System.Drawing.Point(34, 612);
            this.btnBrowseImage.Name = "btnBrowseImage";
            this.btnBrowseImage.Size = new System.Drawing.Size(460, 40);
            this.btnBrowseImage.TabIndex = 19;
            this.btnBrowseImage.Text = "Browse Image";
            this.btnBrowseImage.UseVisualStyleBackColor = false;
            this.btnBrowseImage.Click += new System.EventHandler(this.BtnBrowseImage_Click);
            // 
            // btnGenerateSKU
            // 
            this.btnGenerateSKU.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(240)))), ((int)(((byte)(255)))));
            this.btnGenerateSKU.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGenerateSKU.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(220)))), ((int)(((byte)(235)))));
            this.btnGenerateSKU.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerateSKU.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGenerateSKU.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(45)))), ((int)(((byte)(65)))));
            this.btnGenerateSKU.Location = new System.Drawing.Point(435, 248);
            this.btnGenerateSKU.Name = "btnGenerateSKU";
            this.btnGenerateSKU.Size = new System.Drawing.Size(70, 25);
            this.btnGenerateSKU.TabIndex = 6;
            this.btnGenerateSKU.Text = "↻";
            this.btnGenerateSKU.UseVisualStyleBackColor = false;
            this.btnGenerateSKU.Click += new System.EventHandler(this.btnGenerateSKU_Click);
            // 
            // btnAddSpecification
            // 
            this.btnAddSpecification.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(240)))), ((int)(((byte)(255)))));
            this.btnAddSpecification.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddSpecification.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(220)))), ((int)(((byte)(235)))));
            this.btnAddSpecification.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddSpecification.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddSpecification.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(45)))), ((int)(((byte)(65)))));
            this.btnAddSpecification.Location = new System.Drawing.Point(762, 74);
            this.btnAddSpecification.Name = "btnAddSpecification";
            this.btnAddSpecification.Size = new System.Drawing.Size(130, 35);
            this.btnAddSpecification.TabIndex = 22;
            this.btnAddSpecification.Text = "+ Add Specification";
            this.btnAddSpecification.UseVisualStyleBackColor = false;
            this.btnAddSpecification.Click += new System.EventHandler(this.BtnAddSpecification_Click);
            // 
            // btnRemoveSpecification
            // 
            this.btnRemoveSpecification.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.btnRemoveSpecification.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemoveSpecification.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.btnRemoveSpecification.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveSpecification.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnRemoveSpecification.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(45)))), ((int)(((byte)(65)))));
            this.btnRemoveSpecification.Location = new System.Drawing.Point(920, 74);
            this.btnRemoveSpecification.Name = "btnRemoveSpecification";
            this.btnRemoveSpecification.Size = new System.Drawing.Size(110, 35);
            this.btnRemoveSpecification.TabIndex = 23;
            this.btnRemoveSpecification.Text = "Remove Selected";
            this.btnRemoveSpecification.UseVisualStyleBackColor = false;
            this.btnRemoveSpecification.Click += new System.EventHandler(this.BtnRemoveSpecification_Click);
            // 
            // btnSaveProduct
            // 
            this.btnSaveProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnSaveProduct.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveProduct.FlatAppearance.BorderSize = 0;
            this.btnSaveProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveProduct.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSaveProduct.ForeColor = System.Drawing.Color.White;
            this.btnSaveProduct.Location = new System.Drawing.Point(780, 650);
            this.btnSaveProduct.Name = "btnSaveProduct";
            this.btnSaveProduct.Size = new System.Drawing.Size(112, 44);
            this.btnSaveProduct.TabIndex = 26;
            this.btnSaveProduct.Text = "Save Product";
            this.btnSaveProduct.UseVisualStyleBackColor = false;
            this.btnSaveProduct.Click += new System.EventHandler(this.btnSaveProduct_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(45)))), ((int)(((byte)(65)))));
            this.btnCancel.Location = new System.Drawing.Point(920, 650);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(112, 44);
            this.btnCancel.TabIndex = 25;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // dgvSpecifications
            // 
            this.dgvSpecifications.AllowUserToAddRows = false;
            this.dgvSpecifications.AllowUserToDeleteRows = false;
            this.dgvSpecifications.AllowUserToResizeColumns = false;
            this.dgvSpecifications.AllowUserToResizeRows = false;
            this.dgvSpecifications.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSpecifications.BackgroundColor = System.Drawing.Color.White;
            this.dgvSpecifications.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgvSpecifications.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
            this.dgvSpecifications.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvSpecifications.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dgvSpecifications.ColumnHeadersHeight = 30;
            this.dgvSpecifications.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSpecName,
            this.colSpecValue});
            this.dgvSpecifications.Cursor = System.Windows.Forms.Cursors.Default;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvSpecifications.DefaultCellStyle = dataGridViewCellStyle8;
            this.dgvSpecifications.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgvSpecifications.EnableHeadersVisualStyles = false;
            this.dgvSpecifications.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.dgvSpecifications.GridColor = System.Drawing.Color.Black;
            this.dgvSpecifications.Location = new System.Drawing.Point(559, 115);
            this.dgvSpecifications.MultiSelect = false;
            this.dgvSpecifications.Name = "dgvSpecifications";
            this.dgvSpecifications.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvSpecifications.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.dgvSpecifications.RowHeadersVisible = false;
            this.dgvSpecifications.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgvSpecifications.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvSpecifications.Size = new System.Drawing.Size(471, 226);
            this.dgvSpecifications.TabIndex = 24;
            // 
            // colSpecName
            // 
            this.colSpecName.FillWeight = 40F;
            this.colSpecName.HeaderText = "Specification";
            this.colSpecName.Name = "colSpecName";
            // 
            // colSpecValue
            // 
            this.colSpecValue.FillWeight = 60F;
            this.colSpecValue.HeaderText = "Value";
            this.colSpecValue.Name = "colSpecValue";
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.ForeColor = System.Drawing.Color.Gray;
            this.label1.Location = new System.Drawing.Point(66, 216);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(119, 26);
            this.label1.TabIndex = 27;
            this.label1.Text = "(Auto Generated)";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // rounder
            // 
            this.rounder.CornerRadius = 10;
            this.rounder.EffectedForm = this;
            // 
            // parrotControlEllipse1
            // 
            this.parrotControlEllipse1.CornerRadius = 10;
            this.parrotControlEllipse1.EffectedControl = this.btnBrowseImage;
            // 
            // parrotControlEllipse2
            // 
            this.parrotControlEllipse2.CornerRadius = 10;
            this.parrotControlEllipse2.EffectedControl = this.btnAddSpecification;
            // 
            // parrotControlEllipse3
            // 
            this.parrotControlEllipse3.CornerRadius = 10;
            this.parrotControlEllipse3.EffectedControl = this.btnRemoveSpecification;
            // 
            // parrotControlEllipse4
            // 
            this.parrotControlEllipse4.CornerRadius = 10;
            this.parrotControlEllipse4.EffectedControl = this.btnCancel;
            // 
            // parrotControlEllipse5
            // 
            this.parrotControlEllipse5.CornerRadius = 10;
            this.parrotControlEllipse5.EffectedControl = this.btnSaveProduct;
            // 
            // loadingIndicator
            // 
            this.loadingIndicator.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.loadingIndicator.Location = new System.Drawing.Point(484, 303);
            this.loadingIndicator.MinimumSize = new System.Drawing.Size(50, 50);
            this.loadingIndicator.Name = "loadingIndicator";
            this.loadingIndicator.P_AnimationColor = System.Drawing.Color.DimGray;
            this.loadingIndicator.P_AnimationSpeed = 100;
            this.loadingIndicator.P_BaseColor = System.Drawing.Color.DarkGray;
            this.loadingIndicator.Size = new System.Drawing.Size(114, 114);
            this.loadingIndicator.TabIndex = 28;
            this.loadingIndicator.Text = "progressIndicator1";
            this.loadingIndicator.Visible = false;
            // 
            // dungeonLabel6
            // 
            this.dungeonLabel6.AutoSize = true;
            this.dungeonLabel6.BackColor = System.Drawing.Color.Transparent;
            this.dungeonLabel6.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dungeonLabel6.ForeColor = System.Drawing.Color.Red;
            this.dungeonLabel6.Location = new System.Drawing.Point(128, 79);
            this.dungeonLabel6.Name = "dungeonLabel6";
            this.dungeonLabel6.Size = new System.Drawing.Size(16, 20);
            this.dungeonLabel6.TabIndex = 29;
            this.dungeonLabel6.Text = "*";
            // 
            // dungeonLabel1
            // 
            this.dungeonLabel1.AutoSize = true;
            this.dungeonLabel1.BackColor = System.Drawing.Color.Transparent;
            this.dungeonLabel1.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dungeonLabel1.ForeColor = System.Drawing.Color.Red;
            this.dungeonLabel1.Location = new System.Drawing.Point(97, 152);
            this.dungeonLabel1.Name = "dungeonLabel1";
            this.dungeonLabel1.Size = new System.Drawing.Size(16, 20);
            this.dungeonLabel1.TabIndex = 30;
            this.dungeonLabel1.Text = "*";
            // 
            // dungeonLabel2
            // 
            this.dungeonLabel2.AutoSize = true;
            this.dungeonLabel2.BackColor = System.Drawing.Color.Transparent;
            this.dungeonLabel2.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dungeonLabel2.ForeColor = System.Drawing.Color.Red;
            this.dungeonLabel2.Location = new System.Drawing.Point(324, 152);
            this.dungeonLabel2.Name = "dungeonLabel2";
            this.dungeonLabel2.Size = new System.Drawing.Size(16, 20);
            this.dungeonLabel2.TabIndex = 31;
            this.dungeonLabel2.Text = "*";
            // 
            // dungeonLabel4
            // 
            this.dungeonLabel4.AutoSize = true;
            this.dungeonLabel4.BackColor = System.Drawing.Color.Transparent;
            this.dungeonLabel4.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dungeonLabel4.ForeColor = System.Drawing.Color.Red;
            this.dungeonLabel4.Location = new System.Drawing.Point(363, 288);
            this.dungeonLabel4.Name = "dungeonLabel4";
            this.dungeonLabel4.Size = new System.Drawing.Size(16, 20);
            this.dungeonLabel4.TabIndex = 33;
            this.dungeonLabel4.Text = "*";
            // 
            // dungeonLabel5
            // 
            this.dungeonLabel5.AutoSize = true;
            this.dungeonLabel5.BackColor = System.Drawing.Color.Transparent;
            this.dungeonLabel5.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dungeonLabel5.ForeColor = System.Drawing.Color.Red;
            this.dungeonLabel5.Location = new System.Drawing.Point(93, 289);
            this.dungeonLabel5.Name = "dungeonLabel5";
            this.dungeonLabel5.Size = new System.Drawing.Size(16, 20);
            this.dungeonLabel5.TabIndex = 34;
            this.dungeonLabel5.Text = "*";
            // 
            // dungeonLabel7
            // 
            this.dungeonLabel7.AutoSize = true;
            this.dungeonLabel7.BackColor = System.Drawing.Color.Transparent;
            this.dungeonLabel7.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dungeonLabel7.ForeColor = System.Drawing.Color.Red;
            this.dungeonLabel7.Location = new System.Drawing.Point(128, 362);
            this.dungeonLabel7.Name = "dungeonLabel7";
            this.dungeonLabel7.Size = new System.Drawing.Size(16, 20);
            this.dungeonLabel7.TabIndex = 35;
            this.dungeonLabel7.Text = "*";
            // 
            // dungeonLabel8
            // 
            this.dungeonLabel8.AutoSize = true;
            this.dungeonLabel8.BackColor = System.Drawing.Color.Transparent;
            this.dungeonLabel8.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dungeonLabel8.ForeColor = System.Drawing.Color.Red;
            this.dungeonLabel8.Location = new System.Drawing.Point(628, 361);
            this.dungeonLabel8.Name = "dungeonLabel8";
            this.dungeonLabel8.Size = new System.Drawing.Size(16, 20);
            this.dungeonLabel8.TabIndex = 36;
            this.dungeonLabel8.Text = "*";
            // 
            // AdminInventoryAddProduct
            // 
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1082, 720);
            this.Controls.Add(this.dungeonLabel8);
            this.Controls.Add(this.dungeonLabel7);
            this.Controls.Add(this.dungeonLabel5);
            this.Controls.Add(this.dungeonLabel4);
            this.Controls.Add(this.dungeonLabel2);
            this.Controls.Add(this.loadingIndicator);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblProductName);
            this.Controls.Add(this.txtProductName);
            this.Controls.Add(this.lblSKU);
            this.Controls.Add(this.txtSKU);
            this.Controls.Add(this.btnGenerateSKU);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.cbCategory);
            this.Controls.Add(this.lblBrand);
            this.Controls.Add(this.cbBrand);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.txtPrice);
            this.Controls.Add(this.lblStock);
            this.Controls.Add(this.numStock);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.lblImage);
            this.Controls.Add(this.picProduct);
            this.Controls.Add(this.btnBrowseImage);
            this.Controls.Add(this.lblImageHint);
            this.Controls.Add(this.lblSpecifications);
            this.Controls.Add(this.btnAddSpecification);
            this.Controls.Add(this.btnRemoveSpecification);
            this.Controls.Add(this.dgvSpecifications);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSaveProduct);
            this.Controls.Add(this.dungeonLabel6);
            this.Controls.Add(this.dungeonLabel1);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(1000, 630);
            this.Name = "AdminInventoryAddProduct";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add Product";
            ((System.ComponentModel.ISupportInitialize)(this.numStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picProduct)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSpecifications)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private Label label1;
        private ReaLTaiizor.Controls.ParrotFormEllipse rounder;
        private ReaLTaiizor.Controls.ParrotControlEllipse parrotControlEllipse1;
        private ReaLTaiizor.Controls.ParrotControlEllipse parrotControlEllipse2;
        private ReaLTaiizor.Controls.ParrotControlEllipse parrotControlEllipse3;
        private ReaLTaiizor.Controls.ParrotControlEllipse parrotControlEllipse4;
        private ReaLTaiizor.Controls.ParrotControlEllipse parrotControlEllipse5;
        private ReaLTaiizor.Controls.ProgressIndicator loadingIndicator;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel5;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel4;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel2;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel6;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel1;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel8;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel7;
    }
}
