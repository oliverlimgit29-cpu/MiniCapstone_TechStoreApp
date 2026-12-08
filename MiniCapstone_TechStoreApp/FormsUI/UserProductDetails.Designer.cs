using System.Windows.Forms;

namespace MiniCapstone_TechStoreApp
{
    partial class UserProductDetails
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlActions;
        private Panel pnlScrollContent;
        private PictureBox pbProductDetailsImage;
        private Label lblProductName;
        private Label lblProductPrice;
        private Label lblProductBrand;
        private Label lblStock;
        private Label lblProductCategory;
        private Label lblRating;
        private Label lblDescriptionHeader;
        private Label lblProductDescription;
        private Label lblSpecHeader;
        private Label lblProductSpecification;
        private Label lblRateHeader;
        private ComboBox cbRating;
        private Label lblFeedbackHeader;
        private TextBox txtFeedback;
        private Button btnSubmitFeedback;
        private Label lblFeedbackListHeader; // ---> ADDED
        private FlowLayoutPanel flpFeedbacks; // ---> ADDED
        private Button btnAddCart;
        private Button btnReturn;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlActions = new System.Windows.Forms.Panel();
            this.btnReturn = new System.Windows.Forms.Button();
            this.btnAddCart = new System.Windows.Forms.Button();
            this.pnlScrollContent = new System.Windows.Forms.Panel();
            this.pbProductDetailsImage = new System.Windows.Forms.PictureBox();
            this.lblProductName = new System.Windows.Forms.Label();
            this.lblProductPrice = new System.Windows.Forms.Label();
            this.lblProductBrand = new System.Windows.Forms.Label();
            this.lblStock = new System.Windows.Forms.Label();
            this.lblProductCategory = new System.Windows.Forms.Label();
            this.lblRating = new System.Windows.Forms.Label();
            this.lblDescriptionHeader = new System.Windows.Forms.Label();
            this.lblProductDescription = new System.Windows.Forms.Label();
            this.lblSpecHeader = new System.Windows.Forms.Label();
            this.lblProductSpecification = new System.Windows.Forms.Label();
            this.lblRateHeader = new System.Windows.Forms.Label();
            this.cbRating = new System.Windows.Forms.ComboBox();
            this.lblFeedbackHeader = new System.Windows.Forms.Label();
            this.txtFeedback = new System.Windows.Forms.TextBox();
            this.btnSubmitFeedback = new System.Windows.Forms.Button();
            this.lblFeedbackListHeader = new System.Windows.Forms.Label();
            this.flpFeedbacks = new System.Windows.Forms.FlowLayoutPanel();
            this.loadingIndicatorProductDetails = new ReaLTaiizor.Controls.ProgressIndicator();
            this.pnlActions.SuspendLayout();
            this.pnlScrollContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbProductDetailsImage)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlActions
            // 
            this.pnlActions.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlActions.Controls.Add(this.btnReturn);
            this.pnlActions.Controls.Add(this.btnAddCart);
            this.pnlActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlActions.Location = new System.Drawing.Point(0, 624);
            this.pnlActions.Name = "pnlActions";
            this.pnlActions.Padding = new System.Windows.Forms.Padding(12, 8, 12, 10);
            this.pnlActions.Size = new System.Drawing.Size(460, 96);
            this.pnlActions.TabIndex = 1;
            // 
            // btnReturn
            // 
            this.btnReturn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnReturn.Location = new System.Drawing.Point(12, 50);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Size = new System.Drawing.Size(436, 36);
            this.btnReturn.TabIndex = 0;
            this.btnReturn.Text = "Close";
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click_1);
            // 
            // btnAddCart
            // 
            this.btnAddCart.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnAddCart.Location = new System.Drawing.Point(12, 8);
            this.btnAddCart.Name = "btnAddCart";
            this.btnAddCart.Size = new System.Drawing.Size(436, 36);
            this.btnAddCart.TabIndex = 1;
            this.btnAddCart.Text = "Add to Cart";
            // 
            // pnlScrollContent
            // 
            this.pnlScrollContent.AutoScroll = true;
            this.pnlScrollContent.BackColor = System.Drawing.Color.White;
            this.pnlScrollContent.Controls.Add(this.pbProductDetailsImage);
            this.pnlScrollContent.Controls.Add(this.lblProductName);
            this.pnlScrollContent.Controls.Add(this.lblProductPrice);
            this.pnlScrollContent.Controls.Add(this.lblProductBrand);
            this.pnlScrollContent.Controls.Add(this.lblStock);
            this.pnlScrollContent.Controls.Add(this.lblProductCategory);
            this.pnlScrollContent.Controls.Add(this.lblRating);
            this.pnlScrollContent.Controls.Add(this.lblDescriptionHeader);
            this.pnlScrollContent.Controls.Add(this.lblProductDescription);
            this.pnlScrollContent.Controls.Add(this.lblSpecHeader);
            this.pnlScrollContent.Controls.Add(this.lblProductSpecification);
            this.pnlScrollContent.Controls.Add(this.lblRateHeader);
            this.pnlScrollContent.Controls.Add(this.cbRating);
            this.pnlScrollContent.Controls.Add(this.lblFeedbackHeader);
            this.pnlScrollContent.Controls.Add(this.txtFeedback);
            this.pnlScrollContent.Controls.Add(this.btnSubmitFeedback);
            this.pnlScrollContent.Controls.Add(this.lblFeedbackListHeader);
            this.pnlScrollContent.Controls.Add(this.flpFeedbacks);
            this.pnlScrollContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlScrollContent.Location = new System.Drawing.Point(0, 0);
            this.pnlScrollContent.Name = "pnlScrollContent";
            this.pnlScrollContent.Padding = new System.Windows.Forms.Padding(14);
            this.pnlScrollContent.Size = new System.Drawing.Size(460, 624);
            this.pnlScrollContent.TabIndex = 0;
            // 
            // pbProductDetailsImage
            // 
            this.pbProductDetailsImage.BackColor = System.Drawing.Color.Gainsboro;
            this.pbProductDetailsImage.Location = new System.Drawing.Point(19, 14);
            this.pbProductDetailsImage.Name = "pbProductDetailsImage";
            this.pbProductDetailsImage.Size = new System.Drawing.Size(400, 190);
            this.pbProductDetailsImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbProductDetailsImage.TabIndex = 0;
            this.pbProductDetailsImage.TabStop = false;
            // 
            // lblProductName
            // 
            this.lblProductName.AutoSize = true;
            this.lblProductName.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblProductName.Location = new System.Drawing.Point(14, 216);
            this.lblProductName.MaximumSize = new System.Drawing.Size(400, 0);
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.Size = new System.Drawing.Size(184, 35);
            this.lblProductName.TabIndex = 1;
            this.lblProductName.Text = "Product Name";
            // 
            // lblProductPrice
            // 
            this.lblProductPrice.AutoSize = true;
            this.lblProductPrice.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblProductPrice.ForeColor = System.Drawing.Color.DodgerBlue;
            this.lblProductPrice.Location = new System.Drawing.Point(14, 248);
            this.lblProductPrice.Name = "lblProductPrice";
            this.lblProductPrice.Size = new System.Drawing.Size(66, 28);
            this.lblProductPrice.TabIndex = 2;
            this.lblProductPrice.Text = "₱0.00";
            // 
            // lblProductBrand
            // 
            this.lblProductBrand.AutoSize = true;
            this.lblProductBrand.Location = new System.Drawing.Point(14, 280);
            this.lblProductBrand.Name = "lblProductBrand";
            this.lblProductBrand.Size = new System.Drawing.Size(46, 16);
            this.lblProductBrand.TabIndex = 3;
            this.lblProductBrand.Text = "Brand:";
            // 
            // lblStock
            // 
            this.lblStock.AutoSize = true;
            this.lblStock.Location = new System.Drawing.Point(220, 280);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(44, 16);
            this.lblStock.TabIndex = 4;
            this.lblStock.Text = "Stock:";
            // 
            // lblProductCategory
            // 
            this.lblProductCategory.AutoSize = true;
            this.lblProductCategory.Location = new System.Drawing.Point(14, 304);
            this.lblProductCategory.Name = "lblProductCategory";
            this.lblProductCategory.Size = new System.Drawing.Size(65, 16);
            this.lblProductCategory.TabIndex = 5;
            this.lblProductCategory.Text = "Category:";
            // 
            // lblRating
            // 
            this.lblRating.AutoSize = true;
            this.lblRating.Location = new System.Drawing.Point(220, 304);
            this.lblRating.Name = "lblRating";
            this.lblRating.Size = new System.Drawing.Size(49, 16);
            this.lblRating.TabIndex = 6;
            this.lblRating.Text = "Rating:";
            // 
            // lblDescriptionHeader
            // 
            this.lblDescriptionHeader.AutoSize = true;
            this.lblDescriptionHeader.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDescriptionHeader.Location = new System.Drawing.Point(14, 336);
            this.lblDescriptionHeader.Name = "lblDescriptionHeader";
            this.lblDescriptionHeader.Size = new System.Drawing.Size(102, 23);
            this.lblDescriptionHeader.TabIndex = 7;
            this.lblDescriptionHeader.Text = "Description";
            // 
            // lblProductDescription
            // 
            this.lblProductDescription.AutoSize = true;
            this.lblProductDescription.Location = new System.Drawing.Point(14, 358);
            this.lblProductDescription.MaximumSize = new System.Drawing.Size(400, 0);
            this.lblProductDescription.Name = "lblProductDescription";
            this.lblProductDescription.Size = new System.Drawing.Size(189, 16);
            this.lblProductDescription.TabIndex = 8;
            this.lblProductDescription.Text = "Product description goes here.";
            // 
            // lblSpecHeader
            // 
            this.lblSpecHeader.AutoSize = true;
            this.lblSpecHeader.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSpecHeader.Location = new System.Drawing.Point(14, 405);
            this.lblSpecHeader.Name = "lblSpecHeader";
            this.lblSpecHeader.Size = new System.Drawing.Size(121, 23);
            this.lblSpecHeader.TabIndex = 9;
            this.lblSpecHeader.Text = "Specifications";
            // 
            // lblProductSpecification
            // 
            this.lblProductSpecification.AutoSize = true;
            this.lblProductSpecification.Location = new System.Drawing.Point(14, 427);
            this.lblProductSpecification.MaximumSize = new System.Drawing.Size(400, 0);
            this.lblProductSpecification.Name = "lblProductSpecification";
            this.lblProductSpecification.Size = new System.Drawing.Size(143, 16);
            this.lblProductSpecification.TabIndex = 10;
            this.lblProductSpecification.Text = "Specifications go here.";
            // 
            // lblRateHeader
            // 
            this.lblRateHeader.AutoSize = true;
            this.lblRateHeader.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblRateHeader.Location = new System.Drawing.Point(14, 480);
            this.lblRateHeader.Name = "lblRateHeader";
            this.lblRateHeader.Size = new System.Drawing.Size(137, 21);
            this.lblRateHeader.TabIndex = 11;
            this.lblRateHeader.Text = "Rate the Product";
            // 
            // cbRating
            // 
            this.cbRating.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbRating.Location = new System.Drawing.Point(14, 502);
            this.cbRating.Name = "cbRating";
            this.cbRating.Size = new System.Drawing.Size(140, 24);
            this.cbRating.TabIndex = 12;
            // 
            // lblFeedbackHeader
            // 
            this.lblFeedbackHeader.AutoSize = true;
            this.lblFeedbackHeader.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblFeedbackHeader.Location = new System.Drawing.Point(14, 538);
            this.lblFeedbackHeader.Name = "lblFeedbackHeader";
            this.lblFeedbackHeader.Size = new System.Drawing.Size(128, 21);
            this.lblFeedbackHeader.TabIndex = 13;
            this.lblFeedbackHeader.Text = "Write Feedback";
            // 
            // txtFeedback
            // 
            this.txtFeedback.Location = new System.Drawing.Point(14, 560);
            this.txtFeedback.Multiline = true;
            this.txtFeedback.Name = "txtFeedback";
            this.txtFeedback.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtFeedback.Size = new System.Drawing.Size(400, 80);
            this.txtFeedback.TabIndex = 14;
            // 
            // btnSubmitFeedback
            // 
            this.btnSubmitFeedback.Location = new System.Drawing.Point(14, 648);
            this.btnSubmitFeedback.Name = "btnSubmitFeedback";
            this.btnSubmitFeedback.Size = new System.Drawing.Size(400, 34);
            this.btnSubmitFeedback.TabIndex = 15;
            this.btnSubmitFeedback.Text = "Submit Rate/Feedback";
            this.btnSubmitFeedback.Click += new System.EventHandler(this.btnSubmitFeedback_Click);
            // 
            // lblFeedbackListHeader
            // 
            this.lblFeedbackListHeader.AutoSize = true;
            this.lblFeedbackListHeader.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblFeedbackListHeader.Location = new System.Drawing.Point(14, 694);
            this.lblFeedbackListHeader.Name = "lblFeedbackListHeader";
            this.lblFeedbackListHeader.Size = new System.Drawing.Size(168, 23);
            this.lblFeedbackListHeader.TabIndex = 16;
            this.lblFeedbackListHeader.Text = "Customer Feedback";
            // 
            // flpFeedbacks
            // 
            this.flpFeedbacks.AutoSize = true;
            this.flpFeedbacks.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpFeedbacks.BackColor = System.Drawing.Color.WhiteSmoke;
            this.flpFeedbacks.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpFeedbacks.Location = new System.Drawing.Point(14, 718);
            this.flpFeedbacks.Margin = new System.Windows.Forms.Padding(0);
            this.flpFeedbacks.Name = "flpFeedbacks";
            this.flpFeedbacks.Padding = new System.Windows.Forms.Padding(8);
            this.flpFeedbacks.Size = new System.Drawing.Size(16, 16);
            this.flpFeedbacks.TabIndex = 17;
            this.flpFeedbacks.WrapContents = false;
            // 
            // loadingIndicatorProductDetails
            // 
            this.loadingIndicatorProductDetails.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.loadingIndicatorProductDetails.Location = new System.Drawing.Point(160, 290);
            this.loadingIndicatorProductDetails.Margin = new System.Windows.Forms.Padding(4);
            this.loadingIndicatorProductDetails.MinimumSize = new System.Drawing.Size(67, 62);
            this.loadingIndicatorProductDetails.Name = "loadingIndicatorProductDetails";
            this.loadingIndicatorProductDetails.P_AnimationColor = System.Drawing.Color.DimGray;
            this.loadingIndicatorProductDetails.P_AnimationSpeed = 100;
            this.loadingIndicatorProductDetails.P_BaseColor = System.Drawing.Color.DarkGray;
            this.loadingIndicatorProductDetails.Size = new System.Drawing.Size(140, 140);
            this.loadingIndicatorProductDetails.TabIndex = 9;
            this.loadingIndicatorProductDetails.Text = "progressIndicator1";
            this.loadingIndicatorProductDetails.Visible = false;
            // 
            // UserProductDetails
            // 
            this.ClientSize = new System.Drawing.Size(460, 720);
            this.Controls.Add(this.loadingIndicatorProductDetails);
            this.Controls.Add(this.pnlScrollContent);
            this.Controls.Add(this.pnlActions);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "UserProductDetails";
            this.Text = "Product Details";
            this.pnlActions.ResumeLayout(false);
            this.pnlScrollContent.ResumeLayout(false);
            this.pnlScrollContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbProductDetailsImage)).EndInit();
            this.ResumeLayout(false);

        }

        private ReaLTaiizor.Controls.ProgressIndicator loadingIndicatorProductDetails;
    }
}