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
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniCapstone_TechStoreApp
{
    public partial class UserProductDetails : Form
    {
        // ==========================================
        // FIELDS & DATABASE CONNECTION
        // ==========================================

        private const string LockedFeedbackMessage = "Order this item first to leave feedback.";

        private readonly ProductDB _product;
        private readonly MongoDBConnector _db = new MongoDBConnector();

        private string _editingFeedbackId = null;
        private string _editingOrderId = null;
        private List<string> _availableOrderIdsForFeedback = new List<string>();
        private bool _isFeedbackInputLocked = false;

        // ---> ADDED: Event raised after feedback is saved so parent forms (like UserDashboardForm) can refresh product cards with the updated average rating
        public event EventHandler<ProductDB> FeedbackSubmitted;

        // ==========================================
        // FORM INITIALIZATION & EVENT SETUP
        // ==========================================

        public UserProductDetails()
        {
            InitializeComponent();
            InitializeProductDetailsLoadingIndicator();
            cbRating.Items.AddRange(new object[] { 1, 2, 3, 4, 5 });
            cbRating.SelectedIndex = 4;
            btnAddCart.Click += btnAddCart_Click;
            this.Resize += UserProductDetails_Resize;
        }

        public UserProductDetails(ProductDB product) : this()
        {
            _product = product;
            this.Shown += UserProductDetails_Shown;
        }

        // ==========================================
        // PRODUCT DETAILS LOADING INDICATOR
        // ==========================================

        private void InitializeProductDetailsLoadingIndicator()
        {
            if (loadingIndicatorProductDetails == null || loadingIndicatorProductDetails.IsDisposed)
            {
                return;
            }

            if (flpFeedbacks != null && !flpFeedbacks.IsDisposed &&
                loadingIndicatorProductDetails.Parent == flpFeedbacks &&
                flpFeedbacks.Parent != null && !flpFeedbacks.Parent.IsDisposed)
            {
                flpFeedbacks.Parent.Controls.Add(loadingIndicatorProductDetails);
            }

            loadingIndicatorProductDetails.Anchor = AnchorStyles.None;
            loadingIndicatorProductDetails.Visible = false;
            SetProductDetailsLoadingIndicatorActive(false);
            CenterProductDetailsLoadingIndicator();
        }

        private void CenterProductDetailsLoadingIndicator()
        {
            if (this.IsDisposed || loadingIndicatorProductDetails == null || loadingIndicatorProductDetails.IsDisposed)
            {
                return;
            }

            Control container = loadingIndicatorProductDetails.Parent;
            if (container == null || container.IsDisposed)
            {
                return;
            }

            if (flpFeedbacks != null && !flpFeedbacks.IsDisposed && flpFeedbacks.Parent == container)
            {
                Rectangle area = flpFeedbacks.Bounds;
                int x = area.Left + Math.Max(0, (area.Width - loadingIndicatorProductDetails.Width) / 2);
                int y = area.Top + Math.Max(0, (area.Height - loadingIndicatorProductDetails.Height) / 2);
                loadingIndicatorProductDetails.Location = new Point(x, y);
            }
            else if (pnlScrollContent != null && !pnlScrollContent.IsDisposed && pnlScrollContent.Parent == container)
            {
                Rectangle area = pnlScrollContent.Bounds;
                int x = area.Left + Math.Max(0, (area.Width - loadingIndicatorProductDetails.Width) / 2);
                int y = area.Top + Math.Max(0, (area.Height - loadingIndicatorProductDetails.Height) / 2);
                loadingIndicatorProductDetails.Location = new Point(x, y);
            }
            else
            {
                int x = Math.Max(0, (container.ClientSize.Width - loadingIndicatorProductDetails.Width) / 2);
                int y = Math.Max(0, (container.ClientSize.Height - loadingIndicatorProductDetails.Height) / 2);
                loadingIndicatorProductDetails.Location = new Point(x, y);
            }
        }

        private void SetProductDetailsLoading(bool isLoading)
        {
            if (this.IsDisposed || loadingIndicatorProductDetails == null || loadingIndicatorProductDetails.IsDisposed)
            {
                return;
            }

            if (isLoading)
            {
                CenterProductDetailsLoadingIndicator();
                loadingIndicatorProductDetails.Visible = true;
                loadingIndicatorProductDetails.BringToFront();
                SetProductDetailsLoadingIndicatorActive(true);
            }
            else
            {
                SetProductDetailsLoadingIndicatorActive(false);
                loadingIndicatorProductDetails.Visible = false;
            }
        }

        private void SetProductDetailsLoadingIndicatorActive(bool active)
        {
            if (loadingIndicatorProductDetails == null || loadingIndicatorProductDetails.IsDisposed)
            {
                return;
            }

            try
            {
                Type t = loadingIndicatorProductDetails.GetType();
                string methodName = active ? "Start" : "Stop";
                MethodInfo method = t.GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public, null, Type.EmptyTypes, null);
                if (method != null)
                {
                    method.Invoke(loadingIndicatorProductDetails, null);
                    return;
                }

                PropertyInfo spinningProp = t.GetProperty("IsSpinning", BindingFlags.Instance | BindingFlags.Public);
                if (spinningProp != null && spinningProp.CanWrite && spinningProp.PropertyType == typeof(bool))
                {
                    spinningProp.SetValue(loadingIndicatorProductDetails, active);
                    return;
                }

                PropertyInfo activeProp = t.GetProperty("Active", BindingFlags.Instance | BindingFlags.Public);
                if (activeProp != null && activeProp.CanWrite && activeProp.PropertyType == typeof(bool))
                {
                    activeProp.SetValue(loadingIndicatorProductDetails, active);
                    return;
                }

                PropertyInfo enabledProp = t.GetProperty("Enabled", BindingFlags.Instance | BindingFlags.Public);
                if (enabledProp != null && enabledProp.CanWrite && enabledProp.PropertyType == typeof(bool))
                {
                    enabledProp.SetValue(loadingIndicatorProductDetails, active);
                }
            }
            catch
            {
                // Ignore if the custom spinner control animates automatically when Visible = true
            }
        }

        private void UserProductDetails_Resize(object sender, EventArgs e)
        {
            CenterProductDetailsLoadingIndicator();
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

            ResetFeedbackEditorState();
            LayoutDetailsSections();
            _ = LoadAndRenderFeedbacksAsync();
        }

        private void ResetFeedbackEditorState()
        {
            _editingFeedbackId = null;
            _editingOrderId = null;
            if (btnSubmitFeedback != null)
            {
                btnSubmitFeedback.Text = "Submit Feedback";
            }
        }

        private void SetFeedbackInputEnabled(bool canWriteFeedback)
        {
            if (txtFeedback == null)
            {
                return;
            }

            if (!canWriteFeedback)
            {
                _isFeedbackInputLocked = true;
                txtFeedback.ReadOnly = true;
                txtFeedback.Enabled = false;
                txtFeedback.ForeColor = Color.DimGray;
                txtFeedback.Text = LockedFeedbackMessage;
            }
            else
            {
                if (_isFeedbackInputLocked || string.Equals(txtFeedback.Text, LockedFeedbackMessage, StringComparison.Ordinal))
                {
                    txtFeedback.Clear();
                }

                _isFeedbackInputLocked = false;
                txtFeedback.ReadOnly = false;
                txtFeedback.Enabled = true;
                txtFeedback.ForeColor = SystemColors.WindowText;
            }
        }

        // ==========================================
        // ORDER ELIGIBILITY & FEEDBACK LOADING
        // ==========================================

        // Allows any order containing _product.Id (including "Pending") unless explicitly cancelled
        private async Task<List<string>> GetBuyerOrderIdsForProductAsync(string buyerId, string productId)
        {
            List<string> matchingOrderIds = new List<string>();
            if (string.IsNullOrWhiteSpace(buyerId) || string.IsNullOrWhiteSpace(productId))
            {
                return matchingOrderIds;
            }

            List<OrderDB> buyerOrders = await _db.Orders
                .Find(o => o.BuyerId == buyerId)
                .ToListAsync();

            foreach (OrderDB order in buyerOrders)
            {
                if (order == null)
                {
                    continue;
                }

                if (!string.IsNullOrWhiteSpace(order.OrderStatus) &&
                    (string.Equals(order.OrderStatus.Trim(), "Cancelled", StringComparison.OrdinalIgnoreCase) ||
                     string.Equals(order.OrderStatus.Trim(), "Canceled", StringComparison.OrdinalIgnoreCase)))
                {
                    continue;
                }

                bool hasProduct = order.Items != null && order.Items.Any(item =>
                    item != null &&
                    string.Equals(item.ProductId, productId, StringComparison.OrdinalIgnoreCase));

                if (!hasProduct)
                {
                    continue;
                }

                if (!string.IsNullOrWhiteSpace(order.Id) && !matchingOrderIds.Contains(order.Id))
                {
                    matchingOrderIds.Add(order.Id);
                }
            }

            return matchingOrderIds;
        }

        private async Task RefreshFeedbackEligibilityAsync()
        {
            string buyerId = UserSession.CurrentUser?.Id;
            if (_product == null || string.IsNullOrWhiteSpace(_product.Id) || string.IsNullOrWhiteSpace(buyerId))
            {
                _availableOrderIdsForFeedback = new List<string>();
                SetFeedbackInputEnabled(false);
                if (btnSubmitFeedback != null)
                {
                    btnSubmitFeedback.Enabled = false;
                }
                return;
            }

            List<string> orderIds = await GetBuyerOrderIdsForProductAsync(buyerId, _product.Id);
            List<FeedbackDB> buyerProductFeedbacks = await _db.Feedbacks
                .Find(f => f.ProductId == _product.Id && f.BuyerId == buyerId)
                .ToListAsync();

            HashSet<string> usedOrderIds = new HashSet<string>(
                buyerProductFeedbacks
                    .Where(f => !string.IsNullOrWhiteSpace(f.OrderId))
                    .Select(f => f.OrderId));

            _availableOrderIdsForFeedback = orderIds
                .Where(id => !usedOrderIds.Contains(id))
                .ToList();

            bool isEditing = !string.IsNullOrWhiteSpace(_editingFeedbackId);
            bool canInteract = isEditing || _availableOrderIdsForFeedback.Count > 0;

            SetFeedbackInputEnabled(canInteract);

            if (btnSubmitFeedback != null)
            {
                btnSubmitFeedback.Enabled = canInteract;
            }
        }

        private async Task LoadAndRenderFeedbacksAsync()
        {
            SetProductDetailsLoading(true);
            try
            {
                if (_product == null || string.IsNullOrWhiteSpace(_product.Id))
                {
                    RenderFeedbackList(Array.Empty<FeedbackDB>());
                    await RefreshFeedbackEligibilityAsync();
                    return;
                }

                List<FeedbackDB> productFeedbacks = (await _db.Feedbacks
                        .Find(f => f.ProductId == _product.Id && f.IsVisible)
                        .ToListAsync())
                    .OrderByDescending(f => f.UpdatedAt ?? f.CreatedAt)
                    .ToList();

                if (this.IsDisposed)
                {
                    return;
                }

                if (productFeedbacks.Count > 0)
                {
                    double avgRating = productFeedbacks.Average(f => f.Rating);
                    lblRating.Text = $"Rating: {avgRating:0.0}/5 ({productFeedbacks.Count})";
                }
                else
                {
                    lblRating.Text = "Rating: No ratings yet";
                }

                RenderFeedbackList(productFeedbacks);
                await RefreshFeedbackEligibilityAsync();
            }
            finally
            {
                SetProductDetailsLoading(false);
            }
        }

        private void BeginEditFeedback(FeedbackDB feedback)
        {
            if (feedback == null)
            {
                return;
            }

            _editingFeedbackId = feedback.Id;
            _editingOrderId = feedback.OrderId;

            SetFeedbackInputEnabled(true);

            int clampedRating = Math.Max(1, Math.Min(5, feedback.Rating));
            cbRating.SelectedItem = clampedRating;
            txtFeedback.Text = feedback.Comment ?? string.Empty;
            txtFeedback.Focus();

            if (btnSubmitFeedback != null)
            {
                btnSubmitFeedback.Text = "Update Feedback";
                btnSubmitFeedback.Enabled = true;
            }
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

                string comment = _isFeedbackInputLocked || string.Equals(txtFeedback.Text, LockedFeedbackMessage, StringComparison.Ordinal)
                    ? string.Empty
                    : (txtFeedback.Text?.Trim() ?? string.Empty);

                int rating = cbRating.SelectedItem is int selectedRating ? selectedRating : 5;
                DateTime now = DateTime.UtcNow;
                bool isEditing = !string.IsNullOrWhiteSpace(_editingFeedbackId);

                if (!isEditing)
                {
                    await RefreshFeedbackEligibilityAsync();
                    string nextOrderId = _availableOrderIdsForFeedback.FirstOrDefault();

                    if (string.IsNullOrWhiteSpace(nextOrderId))
                    {
                        MessageBox.Show(
                            "You can submit feedback once you have an eligible order for this product without an existing review.",
                            "Feedback Not Available",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                        return;
                    }

                    FeedbackDB newFeedback = new FeedbackDB
                    {
                        BuyerId = buyerId,
                        ProductId = _product.Id,
                        OrderId = nextOrderId,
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
                    FeedbackDB existingFeedback = await _db.Feedbacks
                        .Find(f => f.Id == _editingFeedbackId && f.BuyerId == buyerId)
                        .FirstOrDefaultAsync();

                    if (existingFeedback == null)
                    {
                        MessageBox.Show(
                            "Could not find the feedback entry to update.",
                            "Edit Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        ResetFeedbackEditorState();
                        await LoadAndRenderFeedbacksAsync();
                        return;
                    }

                    existingFeedback.OrderId = string.IsNullOrWhiteSpace(existingFeedback.OrderId)
                        ? _editingOrderId
                        : existingFeedback.OrderId;
                    existingFeedback.Rating = rating;
                    existingFeedback.Comment = comment;
                    existingFeedback.IsVisible = true;
                    existingFeedback.UpdatedAt = now;

                    await _db.Feedbacks.ReplaceOneAsync(f => f.Id == existingFeedback.Id, existingFeedback);
                }

                List<FeedbackDB> allVisibleFeedbacks = await _db.Feedbacks
                    .Find(f => f.ProductId == _product.Id && f.IsVisible)
                    .ToListAsync();

                double newAverage = allVisibleFeedbacks.Count > 0
                    ? allVisibleFeedbacks.Average(f => f.Rating)
                    : 0;

                _product.AverageRating = newAverage;
                FeedbackSubmitted?.Invoke(this, _product);

                ResetFeedbackEditorState();
                await LoadAndRenderFeedbacksAsync();

                if (!_isFeedbackInputLocked)
                {
                    txtFeedback.Clear();
                }

                MessageBox.Show(
                    isEditing
                        ? "Your feedback has been updated."
                        : "Thank you! Your rating and feedback have been saved.",
                    isEditing ? "Feedback Updated" : "Feedback Submitted",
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

        private void RenderFeedbackList(IEnumerable<FeedbackDB> feedbacks)
        {
            if (flpFeedbacks == null)
            {
                return;
            }

            string currentBuyerId = UserSession.CurrentUser?.Id;

            flpFeedbacks.SuspendLayout();
            try
            {
                flpFeedbacks.Controls.Clear();

                List<FeedbackDB> items = feedbacks?.Where(f => f != null).ToList()
                    ?? new List<FeedbackDB>();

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
                    foreach (FeedbackDB fb in items)
                    {
                        string comment = string.IsNullOrWhiteSpace(fb.Comment) ? "(No comment)" : fb.Comment.Trim();
                        string editedTag = fb.UpdatedAt.HasValue ? " (edited)" : string.Empty;
                        string dateText = (fb.UpdatedAt ?? fb.CreatedAt).ToLocalTime().ToString("MMM dd, yyyy");
                        string reviewText = $"★ {fb.Rating}/5  •  {dateText}{editedTag}\n{comment}";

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
                        int bottomY = bodyLabel.Bottom;

                        bool isOwnFeedback = !string.IsNullOrWhiteSpace(currentBuyerId) &&
                                           string.Equals(fb.BuyerId, currentBuyerId, StringComparison.Ordinal);

                        if (isOwnFeedback)
                        {
                            Button btnEdit = new Button
                            {
                                Text = "Edit",
                                Size = new Size(64, 24),
                                Location = new Point(8, bodyLabel.Bottom + 6),
                                Tag = fb
                            };
                            btnEdit.Click += (s, args) =>
                            {
                                if ((s as Control)?.Tag is FeedbackDB target)
                                {
                                    BeginEditFeedback(target);
                                }
                            };
                            itemPanel.Controls.Add(btnEdit);
                            bottomY = btnEdit.Bottom;
                        }

                        itemPanel.Height = bottomY + 10;
                        flpFeedbacks.Controls.Add(itemPanel);
                    }
                }
            }
            finally
            {
                flpFeedbacks.ResumeLayout();
                LayoutDetailsSections();
                CenterProductDetailsLoadingIndicator();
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