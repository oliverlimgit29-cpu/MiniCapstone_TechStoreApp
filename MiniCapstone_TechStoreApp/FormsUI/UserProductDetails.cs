using MiniCapstone_TechStoreApp.DatabaseMongoDB;
using MiniCapstone_TechStoreApp.Helper;
using MiniCapstone_TechStoreApp.Models;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniCapstone_TechStoreApp
{
    public partial class UserProductDetails : Form
    {
        // ==========================================
        // FIELDS & DATABASE CONNECTION
        // ==========================================

        private readonly ProductDB _product;
        private readonly MongoDBConnector _db = new MongoDBConnector();

        // ==========================================
        // FORM INITIALIZATION & EVENT SETUP
        // ==========================================

        public UserProductDetails()
        {
            InitializeComponent();
            cbRating.Items.AddRange(new object[] { 1, 2, 3, 4, 5 });
            cbRating.SelectedIndex = 4;
            btnAddCart.Click += btnAddCart_Click;
        }

        public UserProductDetails(ProductDB product) : this()
        {
            _product = product;
            this.Shown += UserProductDetails_Shown;
        }

        // ==========================================
        // PRODUCT DETAILS DISPLAY
        // ==========================================

        private void UserProductDetails_Shown(object sender, EventArgs e)
        {
            PopulateProductDetails();
        }

        private void PopulateProductDetails()
        {
            if (_product == null)
            {
                return;
            }

            if (pnlScrollContent != null)
            {
                pnlScrollContent.AutoScrollPosition = new Point(0, 0);
            }

            lblProductName.Text = _product.ProductName ?? "N/A";
            lblProductBrand.Text = $"Brand: {(_product.Brand ?? "N/A")}";
            lblProductCategory.Text = $"Category: {(_product.Category ?? "N/A")}";
            lblStock.Text = $"Stock: {_product.StockQuantity}";
            lblRating.Text = "Rating: No ratings yet";
            lblProductPrice.Text = $"₱{_product.Price:N2}";
            lblProductDescription.Text = string.IsNullOrWhiteSpace(_product.Description)
                ? "No description available."
                : _product.Description;

            lblProductSpecification.Text = FormatSpecifications(_product);
            LoadProductImage(_product);
            btnAddCart.Enabled = _product.StockQuantity > 0;

            LayoutDetailsSections();
            _ = LoadAndRenderFeedbacksAsync();
        }

        // ==========================================
        // FEEDBACK LOADING & SUBMISSION
        // ==========================================

        private async Task LoadAndRenderFeedbacksAsync()
        {
            if (_product == null || string.IsNullOrWhiteSpace(_product.Id))
            {
                RenderFeedbackList(Array.Empty<string>());
                return;
            }

            List<FeedbackDB> productFeedbacks = (await _db.Feedbacks
                    .Find(f => f.ProductId == _product.Id && f.IsVisible)
                    .ToListAsync())
                .OrderByDescending(f => f.UpdatedAt ?? f.CreatedAt)
                .ToList();

            if (productFeedbacks.Count > 0)
            {
                double avgRating = productFeedbacks.Average(f => f.Rating);
                lblRating.Text = $"Rating: {avgRating:0.0}/5 ({productFeedbacks.Count})";
            }
            else
            {
                lblRating.Text = "Rating: No ratings yet";
            }

            List<string> displayLines = productFeedbacks.Select(f =>
            {
                string comment = string.IsNullOrWhiteSpace(f.Comment) ? "(No comment)" : f.Comment.Trim();
                string dateText = (f.UpdatedAt ?? f.CreatedAt).ToLocalTime().ToString("MMM dd, yyyy");
                return $"★ {f.Rating}/5  •  {dateText}\n{comment}";
            }).ToList();

            RenderFeedbackList(displayLines);
        }

        private async void btnSubmitFeedback_Click(object sender, EventArgs e)
        {
            try
            {
                if (_product == null || string.IsNullOrWhiteSpace(_product.Id))
                {
                    return;
                }

                string buyerId = UserSession.CurrentUser?.Id;
                if (string.IsNullOrWhiteSpace(buyerId))
                {
                    MessageBox.Show(
                        "Please log in again to submit feedback.",
                        "Session Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                string comment = txtFeedback.Text?.Trim();
                if (string.IsNullOrWhiteSpace(comment))
                {
                    MessageBox.Show(
                        "Please enter your feedback before submitting.",
                        "Feedback Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                int rating = cbRating.SelectedItem is int selectedRating ? selectedRating : 5;
                DateTime now = DateTime.UtcNow;

                FeedbackDB existingFeedback = await _db.Feedbacks
                .Find(f => f.ProductId == _product.Id && f.BuyerId == buyerId)
                .ToListAsync()
                .ContinueWith(t => t.Result
                .OrderByDescending(f => f.UpdatedAt ?? f.CreatedAt)
                .FirstOrDefault());

                if (existingFeedback == null)
                {
                    FeedbackDB newFeedback = new FeedbackDB
                    {
                        BuyerId = buyerId,
                        ProductId = _product.Id,
                        OrderId = null,
                        Rating = rating,
                        Comment = comment,
                        IsVisible = true,
                        CreatedAt = now,
                        UpdatedAt = null
                    };

                    await _db.Feedbacks.InsertOneAsync(newFeedback);
                }
                else
                {
                    existingFeedback.Rating = rating;
                    existingFeedback.Comment = comment;
                    existingFeedback.IsVisible = true;
                    existingFeedback.UpdatedAt = now;

                    await _db.Feedbacks.ReplaceOneAsync(f => f.Id == existingFeedback.Id, existingFeedback);
                }

                txtFeedback.Clear();
                await LoadAndRenderFeedbacksAsync();

                MessageBox.Show(
                    "Thank you! Your rating and feedback have been saved.",
                    "Feedback Submitted",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error submitting feedback: " + ex.Message,
                    "Feedback Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void RenderFeedbackList(IEnumerable<string> reviews)
        {
            if (flpFeedbacks == null)
            {
                return;
            }

            flpFeedbacks.SuspendLayout();
            try
            {
                flpFeedbacks.Controls.Clear();

                List<string> items = reviews?.Where(r => !string.IsNullOrWhiteSpace(r)).ToList()
                    ?? new List<string>();

                if (items.Count == 0)
                {
                    Label emptyLabel = new Label
                    {
                        AutoSize = true,
                        ForeColor = System.Drawing.Color.DimGray,
                        Text = "No feedback yet for this product."
                    };
                    flpFeedbacks.Controls.Add(emptyLabel);
                }
                else
                {
                    foreach (string reviewText in items)
                    {
                        Panel itemPanel = new Panel
                        {
                            BackColor = System.Drawing.Color.White,
                            BorderStyle = BorderStyle.FixedSingle,
                            Margin = new Padding(0, 0, 0, 8),
                            Padding = new Padding(8),
                            Width = Math.Max(260, flpFeedbacks.Width - 20)
                        };

                        Label bodyLabel = new Label
                        {
                            AutoSize = true,
                            Location = new Point(8, 8),
                            MaximumSize = new Size(Math.Max(220, itemPanel.Width - 20), 0),
                            Text = reviewText
                        };

                        itemPanel.Controls.Add(bodyLabel);
                        itemPanel.Height = bodyLabel.Bottom + 10;
                        flpFeedbacks.Controls.Add(itemPanel);
                    }
                }
            }
            finally
            {
                flpFeedbacks.ResumeLayout();
                LayoutDetailsSections();
            }
        }

        // ==========================================
        // ADD PRODUCT TO CART
        // ==========================================

        private async void btnAddCart_Click(object sender, EventArgs e)
        {
            try
            {
                if (_product == null)
                {
                    return;
                }

                string buyerId = UserSession.CurrentUser?.Id;
                if (string.IsNullOrWhiteSpace(buyerId))
                {
                    MessageBox.Show(
                        "Please log in again to add items to your cart.",
                        "Session Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (_product.StockQuantity <= 0)
                {
                    MessageBox.Show(
                        $"{_product.ProductName} is currently out of stock.",
                        "Out of Stock",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                CartDB cart = await _db.Carts
                    .Find(c => c.BuyerId == buyerId)
                    .FirstOrDefaultAsync();

                if (cart == null)
                {
                    cart = new CartDB
                    {
                        BuyerId = buyerId,
                        Items = new List<CartItemDB>
                        {
                            new CartItemDB
                            {
                                ProductId = _product.Id,
                                ProductName = _product.ProductName,
                                Quantity = 1,
                                UnitPrice = _product.Price
                            }
                        },
                        UpdatedAt = DateTime.UtcNow
                    };

                    await _db.Carts.InsertOneAsync(cart);
                }
                else
                {
                    if (cart.Items == null)
                    {
                        cart.Items = new List<CartItemDB>();
                    }

                    CartItemDB existingItem = cart.Items.FirstOrDefault(i => i.ProductId == _product.Id);

                    if (existingItem != null)
                    {
                        if (existingItem.Quantity >= _product.StockQuantity)
                        {
                            MessageBox.Show(
                                $"You already have the maximum available stock ({_product.StockQuantity}) of {_product.ProductName} in your cart.",
                                "Stock Limit Reached",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                            return;
                        }

                        existingItem.Quantity += 1;
                        existingItem.UnitPrice = _product.Price;
                        existingItem.ProductName = _product.ProductName;
                    }
                    else
                    {
                        cart.Items.Add(new CartItemDB
                        {
                            ProductId = _product.Id,
                            ProductName = _product.ProductName,
                            Quantity = 1,
                            UnitPrice = _product.Price
                        });
                    }

                    cart.UpdatedAt = DateTime.UtcNow;
                    await _db.Carts.ReplaceOneAsync(c => c.Id == cart.Id, cart);
                }

                MessageBox.Show(
                    $"Added \"{_product.ProductName}\" to cart.",
                    "Added to Cart",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error adding product to cart: " + ex.Message,
                    "Cart Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // PRODUCT SPECIFICATIONS & SECTION LAYOUT
        // ==========================================

        private void LayoutDetailsSections()
        {
            if (pnlScrollContent == null)
            {
                return;
            }

            int gap = 8;
            int sectionGap = 16;

            if (lblDescriptionHeader != null && lblProductDescription != null)
            {
                lblProductDescription.Top = lblDescriptionHeader.Bottom + gap;
            }

            if (lblSpecHeader != null && lblProductDescription != null)
            {
                lblSpecHeader.Top = lblProductDescription.Bottom + sectionGap;
            }

            if (lblSpecHeader != null && lblProductSpecification != null)
            {
                lblProductSpecification.Top = lblSpecHeader.Bottom + gap;
            }

            int ratingAnchorBottom = lblProductSpecification != null
                ? lblProductSpecification.Bottom
                : (lblProductDescription != null ? lblProductDescription.Bottom : 0);

            if (lblRateHeader != null)
            {
                lblRateHeader.Top = ratingAnchorBottom + sectionGap;
            }

            if (cbRating != null && lblRateHeader != null)
            {
                cbRating.Top = lblRateHeader.Bottom + gap;
            }

            int feedbackAnchorBottom = cbRating != null
                ? cbRating.Bottom
                : (lblRateHeader != null ? lblRateHeader.Bottom : ratingAnchorBottom);

            if (lblFeedbackHeader != null)
            {
                lblFeedbackHeader.Top = feedbackAnchorBottom + sectionGap;
            }

            if (txtFeedback != null && lblFeedbackHeader != null)
            {
                txtFeedback.Top = lblFeedbackHeader.Bottom + gap;
            }

            if (btnSubmitFeedback != null && txtFeedback != null)
            {
                btnSubmitFeedback.Top = txtFeedback.Bottom + 10;
            }

            if (lblFeedbackListHeader != null && btnSubmitFeedback != null)
            {
                lblFeedbackListHeader.Top = btnSubmitFeedback.Bottom + sectionGap;
            }

            if (flpFeedbacks != null && lblFeedbackListHeader != null)
            {
                flpFeedbacks.Top = lblFeedbackListHeader.Bottom + gap;
            }

            int bottomControlBottom = flpFeedbacks != null
                ? flpFeedbacks.Bottom
                : (btnSubmitFeedback != null ? btnSubmitFeedback.Bottom : 0);

            if (bottomControlBottom > 0)
            {
                pnlScrollContent.AutoScrollMinSize = new Size(0, bottomControlBottom + 18);
            }

            pnlScrollContent.PerformLayout();
        }

        private string FormatSpecifications(ProductDB product)
        {
            BsonDocument specs = product?.Specifications;
            if (specs == null || specs.ElementCount == 0)
            {
                return "Specifications: Not specified";
            }

            List<string> lines = new List<string>();

            foreach (BsonElement element in specs.Elements)
            {
                if (element.Value == null || element.Value.IsBsonNull)
                {
                    continue;
                }

                string val = element.Value.IsString
                    ? element.Value.AsString.Trim()
                    : element.Value.ToString()?.Trim();

                if (!string.IsNullOrWhiteSpace(val))
                {
                    lines.Add($"{element.Name}: {val}");
                }
            }

            return lines.Count > 0
                ? string.Join(Environment.NewLine, lines)
                : "Specifications: Not specified";
        }

        // ==========================================
        // PRODUCT IMAGE HANDLING
        // ==========================================

        private void LoadProductImage(ProductDB product)
        {
            if (pbProductDetailsImage.Image != null)
            {
                Image oldImage = pbProductDetailsImage.Image;
                pbProductDetailsImage.Image = null;
                oldImage.Dispose();
            }

            pbProductDetailsImage.ImageLocation = null;
            pbProductDetailsImage.SizeMode = PictureBoxSizeMode.Zoom;

            if (product == null)
            {
                return;
            }

            if (product.ImageData != null && product.ImageData.Length > 0)
            {
                try
                {
                    using (MemoryStream ms = new MemoryStream(product.ImageData))
                    using (Image tempImage = Image.FromStream(ms))
                    {
                        pbProductDetailsImage.Image = new Bitmap(tempImage);
                    }
                    return;
                }
                catch
                {
                    // Fall back to ImageUrl if ImageData isn't a valid image stream
                }
            }

            if (!string.IsNullOrWhiteSpace(product.ImageUrl))
            {
                string pathOrUrl = product.ImageUrl.Trim();

                if (File.Exists(pathOrUrl))
                {
                    try
                    {
                        using (Image tempImage = Image.FromFile(pathOrUrl))
                        {
                            pbProductDetailsImage.Image = new Bitmap(tempImage);
                        }
                        return;
                    }
                    catch
                    {
                        // Leave empty if file cannot be read as an image
                    }
                }

                if (Uri.TryCreate(pathOrUrl, UriKind.Absolute, out Uri uri) &&
                    (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
                {
                    pbProductDetailsImage.Load(uri.ToString());
                }
            }
        }

        // ==========================================
        // NAVIGATION
        // ==========================================

        private void btnReturn_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}