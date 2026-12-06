using MiniCapstone_TechStoreApp.DatabaseMongoDB;
using MiniCapstone_TechStoreApp.Helper;
using MiniCapstone_TechStoreApp.Models;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace MiniCapstone_TechStoreApp.FormsUI
{
    public partial class UserDashboardForm : Form
    {
        private const string SearchPlaceholderText = "Search";

        private MongoDBConnector _db;
        private bool _productsLoaded;
        private List<ProductDB> _allProducts = new List<ProductDB>();
        private ServiceHelper _services;
        private FormNavigator navigator;
        private UserProductDetails _embeddedDetailsForm; // ---> ADDED: Tracks the detail form hosted inside pnlProductDetails
        private bool _isSearchPlaceholderActive;

        // Retained batching constants and page state for 10-product page navigation
        private List<ProductDB> _filteredProducts = new List<ProductDB>();
        private int _renderedCount = 0;
        private int _currentPage = 0;

        private const int RenderBatchSize = 5;
        private const int BatchesPerLoad = 2; // 5 * 2 = 10 products per rendered page

        public UserDashboardForm(FormNavigator navigator)
            : this(null, navigator)
        {
        }

        public UserDashboardForm(ServiceHelper services, FormNavigator navigator)
        {
            InitializeComponent();
            InitializeDetailsPanel(); // ---> ADDED: Keeps pnlProductDetails hidden initially
            DisplayLoggedInUser();
            WireUpFilterCheckboxes();
            InitializeSearchPlaceholder();
            WireUpSearchControls();
            WireUpPageControls();

            this.VisibleChanged += UserDashboardForm_VisibleChanged;
            this._services = services;
            this.navigator = navigator;
        }

        private bool IsDetailsDrawerOpen =>
            _embeddedDetailsForm != null && pnlProductDetails != null && pnlProductDetails.Visible;

        // ---> ADDED: Centralizes left/right and top/bottom card margins for open vs. closed drawer states
        private Padding GetCardMargin(bool drawerOpen)
        {
            return drawerOpen
                ? new Padding(43, 14, 43, 14)
                : new Padding(24, 16, 24, 16);
        }

        // ==========================================
        // SIDE PRODUCT DETAILS PANEL
        // ==========================================

        private void InitializeDetailsPanel() // ---> ADDED
        {
            if (pnlProductDetails != null)
            {
                pnlProductDetails.Dock = DockStyle.Right;
                pnlProductDetails.Visible = false;
            }

            if (flpProducts != null)
            {
                flpProducts.Dock = DockStyle.Fill;
                flpProducts.MaximumSize = Size.Empty;
                flpProducts.SizeChanged += FlpProducts_SizeChanged;
            }

            this.Resize += UserDashboardForm_Resize;
        }

        private void ShowProductDetailsInPanel(ProductDB product) // ---> ADDED
        {
            if (product == null || pnlProductDetails == null)
            {
                return;
            }

            CloseEmbeddedDetailsForm(hidePanel: false);

            // Give the drawer a comfortable width (e.g., 480px or 38% of available width)
            int targetWidth = Math.Max(460, (int)(this.ClientSize.Width * 0.38));
            pnlProductDetails.Width = Math.Min(targetWidth, Math.Max(460, this.ClientSize.Width - 260));

            UserProductDetails detailsForm = new UserProductDetails(product)
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };

            // ---> ADDED: Listen for new/updated feedback so cards update immediately while the drawer is open
            detailsForm.FeedbackSubmitted += EmbeddedDetailsForm_FeedbackSubmitted;
            detailsForm.FormClosing += EmbeddedDetailsForm_FormClosing;
            _embeddedDetailsForm = detailsForm;

            pnlProductDetails.Controls.Clear();
            pnlProductDetails.Controls.Add(detailsForm);
            pnlProductDetails.Dock = DockStyle.Right;
            pnlProductDetails.Visible = true;
            pnlProductDetails.SendToBack(); // ---> CHANGED: Claims Right dock space before Fill

            if (flpProducts != null)
            {
                flpProducts.MaximumSize = Size.Empty;
                flpProducts.Dock = DockStyle.Fill;
            }

            if (panel1 != null)
            {
                panel1.Dock = DockStyle.Top;
                panel1.SendToBack(); // Docks Top first so pnlProductDetails stays below the header
            }

            detailsForm.Show();
            CenterFlowLayoutProducts();
        }

        // ---> ADDED: Syncs the updated AverageRating into product lists and re-renders the current page
        private void EmbeddedDetailsForm_FeedbackSubmitted(object sender, ProductDB updatedProduct)
        {
            if (updatedProduct == null || string.IsNullOrWhiteSpace(updatedProduct.Id))
            {
                return;
            }

            ProductDB allMatch = _allProducts?.FirstOrDefault(p => p.Id == updatedProduct.Id);
            if (allMatch != null)
            {
                allMatch.AverageRating = updatedProduct.AverageRating;
            }

            ProductDB filteredMatch = _filteredProducts?.FirstOrDefault(p => p.Id == updatedProduct.Id);
            if (filteredMatch != null)
            {
                filteredMatch.AverageRating = updatedProduct.AverageRating;
            }

            RenderCurrentPage();
        }

        private void EmbeddedDetailsForm_FormClosing(object sender, FormClosingEventArgs e) // ---> ADDED
        {
            // Keep the embedded instance alive long enough to dispose cleanly after hiding the panel
            if (e.CloseReason == CloseReason.UserClosing)
            {
                BeginInvoke(new Action(() => CloseEmbeddedDetailsForm(hidePanel: true)));
            }
        }

        private void CloseEmbeddedDetailsForm(bool hidePanel) // ---> ADDED
        {
            if (_embeddedDetailsForm != null)
            {
                // ---> ADDED: Unsubscribe FeedbackSubmitted to prevent duplicate event handlers on future drawer openings
                _embeddedDetailsForm.FeedbackSubmitted -= EmbeddedDetailsForm_FeedbackSubmitted;
                _embeddedDetailsForm.FormClosing -= EmbeddedDetailsForm_FormClosing;
                if (!_embeddedDetailsForm.IsDisposed)
                {
                    _embeddedDetailsForm.Close();
                    _embeddedDetailsForm.Dispose();
                }
                _embeddedDetailsForm = null;
            }

            if (pnlProductDetails != null)
            {
                pnlProductDetails.Controls.Clear();
                if (hidePanel)
                {
                    pnlProductDetails.Visible = false;
                }
            }

            if (flpProducts != null)
            {
                flpProducts.MaximumSize = Size.Empty;
                flpProducts.Dock = DockStyle.Fill;

                // ADDED: Revert product card margins when closing ProductDetails.
                if (hidePanel)
                {
                    ResetCardsAfterDetailsClose();
                    CenterFlowLayoutProducts();
                }
            }
        }

        // ==========================================
        // USER DISPLAY
        // ==========================================

        private void DisplayLoggedInUser()
        {
            string username = UserSession.CurrentUser?.Username;

            if (!string.IsNullOrWhiteSpace(username))
            {
                btnUser.Text = "       " + username;
            }
            else
            {
                btnUser.Text = "       Account";
            }
        }

        private void UserDashboardForm_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                DisplayLoggedInUser();
                if (txtSearchBar != null && !txtSearchBar.Focused && string.IsNullOrWhiteSpace(txtSearchBar.Text))
                {
                    ShowSearchPlaceholder();
                }
            }
        }

        // ==========================================
        // SEARCH AND FILTER
        // ==========================================

        private void WireUpFilterCheckboxes()
        {
            cbFilterDesktop.CheckedChanged += FilterChanged;
            cbFilterKeyboard.CheckedChanged += FilterChanged;
            cbFilterMouse.CheckedChanged += FilterChanged;
            cbFilterLaptop.CheckedChanged += FilterChanged;
            cbFilterPhone.CheckedChanged += FilterChanged;
            cbFilterMonitor.CheckedChanged += FilterChanged;

            cbBrandSamsung.CheckedChanged += FilterChanged;
            cbBrandHuawei.CheckedChanged += FilterChanged;
            cbBrandApple.CheckedChanged += FilterChanged;
            cbBrandAsus.CheckedChanged += FilterChanged;
            cbBrandXiaomi.CheckedChanged += FilterChanged;
            cbBrandLenovo.CheckedChanged += FilterChanged;
        }

        private void InitializeSearchPlaceholder()
        {
            if (txtSearchBar == null)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSearchBar.Text) ||
                string.Equals(txtSearchBar.Text, SearchPlaceholderText, StringComparison.Ordinal))
            {
                ShowSearchPlaceholder();
            }
            else
            {
                _isSearchPlaceholderActive = false;
                txtSearchBar.ForeColor = Color.Black;
            }
        }

        private void ShowSearchPlaceholder()
        {
            if (txtSearchBar == null)
            {
                return;
            }

            _isSearchPlaceholderActive = true;
            txtSearchBar.Text = SearchPlaceholderText;
            txtSearchBar.ForeColor = Color.Gray;
        }

        private void ClearSearchPlaceholder()
        {
            if (txtSearchBar == null || !_isSearchPlaceholderActive)
            {
                return;
            }

            _isSearchPlaceholderActive = false;
            txtSearchBar.Text = string.Empty;
            txtSearchBar.ForeColor = Color.Black;
        }

        private string GetSearchKeyword()
        {
            if (txtSearchBar == null || _isSearchPlaceholderActive)
            {
                return string.Empty;
            }

            return txtSearchBar.Text?.Trim() ?? string.Empty;
        }

        private void WireUpSearchControls()
        {
            btnSearch.Click += btnSearch_Click;
            txtSearchBar.Enter += txtSearchBar_Enter;
            txtSearchBar.Leave += txtSearchBar_Leave;
            txtSearchBar.TextChanged += txtSearchBar_TextChanged;
            txtSearchBar.KeyDown += txtSearchBar_KeyDown;
        }

        private void txtSearchBar_Enter(object sender, EventArgs e)
        {
            ClearSearchPlaceholder();
        }

        private void txtSearchBar_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearchBar?.Text))
            {
                ShowSearchPlaceholder();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void txtSearchBar_TextChanged(object sender, EventArgs e)
        {
            if (_isSearchPlaceholderActive)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSearchBar.Text))
            {
                ApplyFilters();
            }
        }

        private void txtSearchBar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ApplyFilters();
            }
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            try
            {
                if (_allProducts == null)
                {
                    return;
                }

                List<string> selectedCategories = new List<string>();
                if (cbFilterDesktop.Checked) selectedCategories.Add("Desktop");
                if (cbFilterKeyboard.Checked) selectedCategories.Add("Keyboard");
                if (cbFilterMouse.Checked) selectedCategories.Add("Mouse");
                if (cbFilterLaptop.Checked) selectedCategories.Add("Laptop");
                if (cbFilterPhone.Checked) selectedCategories.Add("Phone");
                if (cbFilterMonitor.Checked) selectedCategories.Add("Monitor");

                List<string> selectedBrands = new List<string>();
                if (cbBrandSamsung.Checked) selectedBrands.Add("Samsung");
                if (cbBrandHuawei.Checked) selectedBrands.Add("Huawei");
                if (cbBrandApple.Checked) selectedBrands.Add("Apple");
                if (cbBrandAsus.Checked) selectedBrands.Add("Asus");
                if (cbBrandXiaomi.Checked) selectedBrands.Add("Xiaomi");
                if (cbBrandLenovo.Checked) selectedBrands.Add("Lenovo");

                IEnumerable<ProductDB> filtered = _allProducts;

                if (selectedCategories.Count > 0)
                {
                    filtered = filtered.Where(p =>
                        !string.IsNullOrWhiteSpace(p.Category) &&
                        selectedCategories.Any(c => string.Equals(
                            p.Category.Trim(), c,
                            StringComparison.OrdinalIgnoreCase)));
                }

                if (selectedBrands.Count > 0)
                {
                    filtered = filtered.Where(p =>
                        !string.IsNullOrWhiteSpace(p.Brand) &&
                        selectedBrands.Any(b => string.Equals(
                            p.Brand.Trim(), b,
                            StringComparison.OrdinalIgnoreCase)));
                }

                string searchText = GetSearchKeyword();

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    Regex searchRegex = new Regex(
                        Regex.Escape(searchText),
                        RegexOptions.IgnoreCase);

                    filtered = filtered.Where(p =>
                        !string.IsNullOrWhiteSpace(p.ProductName) &&
                        searchRegex.IsMatch(p.ProductName));
                }

                RenderProducts(filtered.ToList());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error applying filters: " + ex.Message,
                    "Filter Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // PRODUCT LOADING AND DISPLAY
        // ==========================================

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);

            DisplayLoggedInUser();
            if (txtSearchBar != null && !txtSearchBar.Focused && string.IsNullOrWhiteSpace(txtSearchBar.Text))
            {
                ShowSearchPlaceholder();
            }

            if (DesignMode || _productsLoaded)
            {
                return;
            }

            _productsLoaded = true;

            try
            {
                _db = new MongoDBConnector();

                _allProducts = await _db.Products
                    .Find(p => p.IsActive)
                    .ToListAsync();

                // ---> ADDED: Load visible feedbacks and populate AverageRating on each product since AverageRating is [BsonIgnore] on ProductDB
                List<FeedbackDB> visibleFeedbacks = await _db.Feedbacks
                    .Find(f => f.IsVisible)
                    .ToListAsync();

                var ratingsByProduct = visibleFeedbacks
                    .GroupBy(f => f.ProductId)
                    .ToDictionary(g => g.Key, g => g.Average(f => f.Rating));

                foreach (ProductDB product in _allProducts)
                {
                    product.AverageRating = ratingsByProduct.TryGetValue(product.Id, out double avg) ? avg : 0;
                }

                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading products: " + ex.Message,
                    "Loading Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void RenderProducts(IEnumerable<ProductDB> products)
        {
            _filteredProducts = products?.ToList() ?? new List<ProductDB>();
            _currentPage = 0;
            RenderCurrentPage();
        }

        // ==========================================
        // Product view and Page control
        // ==========================================

        private int PageSize => Math.Max(1, RenderBatchSize * BatchesPerLoad);

        private int TotalPages => _filteredProducts.Count == 0
            ? 0
            : (int)Math.Ceiling((double)_filteredProducts.Count / PageSize);

        private void WireUpPageControls()
        {
            if (btnStartArrow != null) btnStartArrow.Click += btnStartArrow_Click;
            if (btnBackOne != null) btnBackOne.Click += btnBackOne_Click;
            if (btnNextOne != null) btnNextOne.Click += btnNextOne_Click;
            if (btnEndArrow != null) btnEndArrow.Click += btnEndArrow_Click;
            UpdatePageIndicators();
        }

        private void RenderCurrentPage()
        {
            if (flpProducts == null)
            {
                return;
            }

            int totalPages = TotalPages;
            if (totalPages == 0)
            {
                _currentPage = 0;
                _renderedCount = 0;

                flpProducts.SuspendLayout();
                try
                {
                    DisposeExistingProductCards();
                    flpProducts.Controls.Clear();
                    flpProducts.AutoScrollPosition = new Point(0, 0);
                }
                finally
                {
                    flpProducts.ResumeLayout(true);
                }

                CenterFlowLayoutProducts();
                UpdatePageIndicators();
                return;
            }

            if (_currentPage < 0)
            {
                _currentPage = 0;
            }
            else if (_currentPage >= totalPages)
            {
                _currentPage = totalPages - 1;
            }

            int startIndex = _currentPage * PageSize;
            int endIndex = Math.Min(startIndex + PageSize, _filteredProducts.Count);
            // ---> CHANGED: Uses GetCardMargin so vertical spacing stays compact while horizontal margin adapts to the drawer
            Padding currentMargin = GetCardMargin(IsDetailsDrawerOpen);

            flpProducts.SuspendLayout();
            try
            {
                flpProducts.Visible = true;
                flpProducts.MaximumSize = Size.Empty;
                flpProducts.Dock = DockStyle.Fill;
                DisposeExistingProductCards();
                flpProducts.Controls.Clear();

                for (int i = startIndex; i < endIndex; i++)
                {
                    flpProducts.Controls.Add(CreateProductCard(_filteredProducts[i], currentMargin));
                }

                flpProducts.AutoScrollPosition = new Point(0, 0);
                _renderedCount = endIndex - startIndex;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error displaying products: " + ex.Message,
                    "Display Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                flpProducts.ResumeLayout(true);
            }

            CenterFlowLayoutProducts();
            UpdatePageIndicators();
        }

        private void UpdatePageIndicators()
        {
            int totalPages = TotalPages;
            int displayCurrent = totalPages == 0 ? 0 : _currentPage + 1;

            if (lblUserPageCount != null)
            {
                lblUserPageCount.Text = displayCurrent.ToString();
            }

            if (lblTotalPageCount != null)
            {
                lblTotalPageCount.Text = totalPages.ToString();
            }

            bool hasPages = totalPages > 0;
            bool isFirstPage = !hasPages || _currentPage <= 0;
            bool isLastPage = !hasPages || _currentPage >= totalPages - 1;

            if (btnStartArrow != null) btnStartArrow.Enabled = !isFirstPage;
            if (btnBackOne != null) btnBackOne.Enabled = !isFirstPage;
            if (btnNextOne != null) btnNextOne.Enabled = !isLastPage;
            if (btnEndArrow != null) btnEndArrow.Enabled = !isLastPage;
        }

        private void btnStartArrow_Click(object sender, EventArgs e)
        {
            if (TotalPages == 0 || _currentPage == 0)
            {
                return;
            }

            _currentPage = 0;
            RenderCurrentPage();
        }

        private void btnBackOne_Click(object sender, EventArgs e)
        {
            if (TotalPages == 0 || _currentPage <= 0)
            {
                return;
            }

            _currentPage--;
            RenderCurrentPage();
        }

        private void btnNextOne_Click(object sender, EventArgs e)
        {
            int totalPages = TotalPages;
            if (totalPages == 0 || _currentPage >= totalPages - 1)
            {
                return;
            }

            _currentPage++;
            RenderCurrentPage();
        }

        private void btnEndArrow_Click(object sender, EventArgs e)
        {
            int totalPages = TotalPages;
            if (totalPages == 0 || _currentPage == totalPages - 1)
            {
                return;
            }

            _currentPage = totalPages - 1;
            RenderCurrentPage();
        }

        // ---> CHANGED: Accepts a Padding margin so horizontal and vertical spacing can differ
        private ProductCard CreateProductCard(ProductDB product, Padding margin)
        {
            ProductCard card = new ProductCard();
            card.Margin = margin;
            card.BindProduct(product);
            card.AddToCartClicked += OnProductAddToCartClicked;
            card.ViewProductClicked += OnProductViewClicked;
            return card;
        }

        private void DisposeExistingProductCards()
        {
            if (flpProducts == null)
            {
                return;
            }

            foreach (Control ctrl in flpProducts.Controls.Cast<Control>().ToList())
            {
                ctrl.Dispose();
            }
        }

        private void FlpProducts_SizeChanged(object sender, EventArgs e)
        {
            CenterFlowLayoutProducts();
        }

        private void UserDashboardForm_Resize(object sender, EventArgs e)
        {
            CenterFlowLayoutProducts();
        }

        private void ResetCardsAfterDetailsClose()
        {
            if (flpProducts == null)
            {
                return;
            }

            // ---> CHANGED: Applies closed-drawer margin (24 horizontal, 16 vertical)
            Padding closedMargin = GetCardMargin(false);
            foreach (ProductCard card in flpProducts.Controls.OfType<ProductCard>())
            {
                card.Margin = closedMargin;
            }
        }

        // ---> CHANGED: Forces layout calculation first and uses ClientSize.Width directly to center card rows
        private void CenterFlowLayoutProducts()
        {
            if (flpProducts == null)
            {
                return;
            }

            // Reset horizontal padding first so it doesn't skew ClientSize/column math
            flpProducts.Padding = new Padding(0, flpProducts.Padding.Top, 0, flpProducts.Padding.Bottom);
            flpProducts.Parent?.PerformLayout();
            flpProducts.PerformLayout();

            if (flpProducts.Controls.Count == 0)
            {
                return;
            }

            Control sampleCard = flpProducts.Controls[0];
            int cardSlotWidth = sampleCard.Width + sampleCard.Margin.Left + sampleCard.Margin.Right;
            if (cardSlotWidth <= 0)
            {
                return;
            }

            int availableWidth = Math.Max(0, flpProducts.ClientSize.Width);
            int columns = Math.Max(1, availableWidth / cardSlotWidth);
            int usedRowWidth = columns * cardSlotWidth;
            int leftoverWidth = Math.Max(0, availableWidth - usedRowWidth);

            int centeredLeftPadding;

            if (IsDetailsDrawerOpen)
            {
                // ---> CHANGED: Negative offset nudges 2-column drawer cards left toward true center
                int drawerOffset = 8;
                centeredLeftPadding = Math.Max(0, (leftoverWidth / 2) + drawerOffset);
            }
            else
            {
                // Keep 5-column (closed-drawer) centering behavior as-is
                centeredLeftPadding = Math.Max(0, leftoverWidth / 2);
            }

            flpProducts.Padding = new Padding(
                centeredLeftPadding,
                flpProducts.Padding.Top,
                0,
                flpProducts.Padding.Bottom);
        }

        // ==========================================
        // PRODUCT CARD EVENTS
        // ==========================================

        private async void OnProductAddToCartClicked(object sender, ProductDB product)
        {
            try
            {
                if (product == null)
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

                if (product.StockQuantity <= 0)
                {
                    MessageBox.Show(
                        $"{product.ProductName} is currently out of stock.",
                        "Out of Stock",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                if (_db == null)
                {
                    _db = new MongoDBConnector();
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
                                ProductId = product.Id,
                                ProductName = product.ProductName,
                                Quantity = 1,
                                UnitPrice = product.Price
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

                    CartItemDB existingItem = cart.Items.FirstOrDefault(i => i.ProductId == product.Id);

                    if (existingItem != null)
                    {
                        if (existingItem.Quantity >= product.StockQuantity)
                        {
                            MessageBox.Show(
                                $"You already have the maximum available stock ({product.StockQuantity}) of {product.ProductName} in your cart.",
                                "Stock Limit Reached",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                            return;
                        }

                        existingItem.Quantity += 1;
                        existingItem.UnitPrice = product.Price;
                        existingItem.ProductName = product.ProductName;
                    }
                    else
                    {
                        cart.Items.Add(new CartItemDB
                        {
                            ProductId = product.Id,
                            ProductName = product.ProductName,
                            Quantity = 1,
                            UnitPrice = product.Price
                        });
                    }

                    cart.UpdatedAt = DateTime.UtcNow;

                    await _db.Carts.ReplaceOneAsync(c => c.Id == cart.Id, cart);
                }

                MessageBox.Show(
                    $"Added \"{product.ProductName}\" to cart.",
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

        private void OnProductViewClicked(object sender, ProductDB product) // ---> CHANGED: Opens inside pnlProductDetails on the right instead of a separate window
        {
            try
            {
                if (product == null)
                {
                    return;
                }

                if (flpProducts != null)
                {
                    // ---> CHANGED: Uses GetCardMargin(true) so horizontal margin is 43 while vertical margin stays 14
                    Padding openMargin = GetCardMargin(true);
                    foreach (ProductCard card in flpProducts.Controls.OfType<ProductCard>())
                    {
                        card.Margin = openMargin;
                    }
                }

                ShowProductDetailsInPanel(product);
            }
            catch (Exception ex)
            {
                ResetCardsAfterDetailsClose();
                CloseEmbeddedDetailsForm(hidePanel: true);
                MessageBox.Show(
                    "Error opening product details: " + ex.Message,
                    "Product Details Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================
        // Control
        // ==========================================

        private void UncheckAllCheckBoxes(Control parent)
        {
            if (parent == null)
            {
                return;
            }

            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is CheckBox cb)
                {
                    cb.Checked = false;
                }

                if (ctrl.HasChildren)
                {
                    UncheckAllCheckBoxes(ctrl);
                }
            }
        }

        // ==========================================
        // CART AND USER PROFILE NAVIGATION
        // ==========================================

        private void btnCart_Click(object sender, EventArgs e)
        {
            try
            {
                UserCart cartForm = new UserCart();

                cartForm.FormClosed += (s, args) =>
                {
                    this.Show();
                };

                this.Hide();
                cartForm.Show();
            }
            catch (Exception ex)
            {
                this.Show();

                MessageBox.Show(
                    "Error opening cart: " + ex.Message,
                    "Navigation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                ShowSearchPlaceholder();
                UncheckAllCheckBoxes(this);
                CloseEmbeddedDetailsForm(hidePanel: true); // ---> ADDED: Closes the product details panel when navigating away
                ApplyFilters();
            }
        }

        private void btnUser_Click(object sender, EventArgs e)
        {
            try
            {
                if (navigator != null)
                {
                    navigator.ShowUserProfile();
                }
                else
                {
                    UserProfile profileForm = new UserProfile(_services, navigator);
                    profileForm.FormClosed += (s, args) =>
                    {
                        DisplayLoggedInUser();
                        this.Show();
                    };

                    this.Hide();
                    profileForm.Show();
                }
            }
            catch (Exception ex)
            {
                this.Show();

                MessageBox.Show(
                    "Error opening user profile: " + ex.Message,
                    "Navigation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                ShowSearchPlaceholder();
                UncheckAllCheckBoxes(this);
                CloseEmbeddedDetailsForm(hidePanel: true);
                ApplyFilters();
            }
        }

        // ==========================================
        // LOGOUT AND CLOSE APPLICATION
        // ==========================================

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                CloseEmbeddedDetailsForm(hidePanel: true); // ---> ADDED
                UserSession.Logout();
                navigator.ShowLogin();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            CloseEmbeddedDetailsForm(hidePanel: true); // ---> ADDED
            Close();
        }
    }
}