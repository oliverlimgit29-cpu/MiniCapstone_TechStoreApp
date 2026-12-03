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
        private MongoDBConnector _db;
        private bool _productsLoaded;
        private List<ProductDB> _allProducts = new List<ProductDB>();
        private FormNavigator navigator;
        private UserProductDetails _embeddedDetailsForm; // ---> ADDED: Tracks the detail form hosted inside pnlProductDetails

        // ---> ADDED: Batching and sliding-window fields so cards load in 2 batches of 10 (20 total)
        // and far-above batches unload/reload cleanly as you scroll.
        private List<ProductDB> _filteredProducts = new List<ProductDB>();
        private int _renderedCount = 0;
        private bool _isAppendingBatch = false;
        private int _lastScrollValue = 0;

        private const int RenderBatchSize = 5;
        private const int BatchesPerLoad = 3;
        private int _windowStartIndex = 0; // ---> ADDED: First index from _filteredProducts currently in flpProducts
        private int _windowEndIndex = 0;   // ---> ADDED: Exclusive end index currently in flpProducts

        public UserDashboardForm(FormNavigator navigator)
        {
            InitializeComponent();
            InitializeDetailsPanel(); // ---> ADDED: Keeps pnlProductDetails hidden initially
            DisplayLoggedInUser();
            WireUpFilterCheckboxes();
            WireUpSearchControls();

            // ---> ADDED: Load/unload product batches when scrolling flpProducts.
            if (flpProducts != null)
            {
                flpProducts.Scroll += FlpProducts_ScrollOrWheel;
                flpProducts.MouseWheel += FlpProducts_ScrollOrWheel;
            }

            this.VisibleChanged += UserDashboardForm_VisibleChanged;
            this.navigator = navigator;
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
            }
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

            detailsForm.FormClosing += EmbeddedDetailsForm_FormClosing;
            _embeddedDetailsForm = detailsForm;

            pnlProductDetails.Controls.Clear();
            pnlProductDetails.Controls.Add(detailsForm);
            pnlProductDetails.Dock = DockStyle.Right;
            pnlProductDetails.Visible = true;
            pnlProductDetails.SendToBack(); // ---> CHANGED: Claims Right dock space before Fill

            if (flpProducts != null)
            {
                flpProducts.Dock = DockStyle.Fill;
            }

            if (panel1 != null)
            {
                panel1.Dock = DockStyle.Top;
                panel1.SendToBack(); // Docks Top first so pnlProductDetails stays below the header
            }

            detailsForm.Show();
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
                flpProducts.Dock = DockStyle.Fill;

                // ADDED: Revert product card margins back to 24px when closing ProductDetails.
                if (hidePanel)
                {
                    foreach (ProductCard card in flpProducts.Controls.OfType<ProductCard>())
                    {
                        card.Margin = new Padding(24);
                    }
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

        private void WireUpSearchControls()
        {
            btnSearch.Click += btnSearch_Click;
            txtSearchBar.TextChanged += txtSearchBar_TextChanged;
            txtSearchBar.KeyDown += txtSearchBar_KeyDown;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void txtSearchBar_TextChanged(object sender, EventArgs e)
        {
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

                string searchText = txtSearchBar.Text.Trim();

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
            _windowStartIndex = 0; // ---> ADDED
            _windowEndIndex = 0;   // ---> ADDED
            _renderedCount = 0;
            _lastScrollValue = 0;

            flpProducts.SuspendLayout();

            try
            {
                flpProducts.Visible = true;
                flpProducts.Dock = DockStyle.Fill;
                flpProducts.Controls.Clear();

                // ---> ADDED: Load 2 batches (20 items) initially.
                AppendNextProductBatch(RenderBatchSize * BatchesPerLoad);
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
        }

        // ---> ADDED: Centralizes ProductCard creation and event wiring.
        private ProductCard CreateProductCard(ProductDB product, int margin)
        {
            ProductCard card = new ProductCard();
            card.Margin = new Padding(margin);
            card.BindProduct(product);
            card.AddToCartClicked += OnProductAddToCartClicked;
            card.ViewProductClicked += OnProductViewClicked;
            return card;
        }

        private void AppendNextProductBatch(int count)
        {
            if (_filteredProducts == null || _windowEndIndex >= _filteredProducts.Count)
            {
                return;
            }

            int endIndex = Math.Min(_windowEndIndex + count, _filteredProducts.Count);
            int currentMargin = (_embeddedDetailsForm != null && pnlProductDetails != null && pnlProductDetails.Visible)
                ? 14
                : 24;

            flpProducts.SuspendLayout();
            try
            {
                for (int i = _windowEndIndex; i < endIndex; i++)
                {
                    flpProducts.Controls.Add(CreateProductCard(_filteredProducts[i], currentMargin));
                }

                _windowEndIndex = endIndex;
                _renderedCount = _windowEndIndex;
            }
            finally
            {
                flpProducts.ResumeLayout(true);
            }
        }

        // ---> CHANGED: Uses exact DisplayRectangle.Height delta when trimming top cards.
        private void TrimTopBatchIfFarScrolled(int currentScroll)
        {
            int maxWindowCards = RenderBatchSize * BatchesPerLoad; // 5 * 3 = 15 cards
            int keepThreshold = Math.Max(200, flpProducts.ClientSize.Height);

            if (currentScroll > keepThreshold && flpProducts.Controls.Count > maxWindowCards)
            {
                flpProducts.SuspendLayout();
                try
                {
                    int beforeHeight = flpProducts.DisplayRectangle.Height;

                    for (int i = 0; i < RenderBatchSize && flpProducts.Controls.Count > maxWindowCards; i++)
                    {
                        Control ctrl = flpProducts.Controls[0];
                        flpProducts.Controls.RemoveAt(0);
                        ctrl.Dispose();
                    }

                    flpProducts.PerformLayout();
                    int afterHeight = flpProducts.DisplayRectangle.Height;
                    int removedHeight = Math.Max(0, beforeHeight - afterHeight);

                    _windowStartIndex += RenderBatchSize;
                    int newScroll = Math.Max(0, currentScroll - removedHeight);
                    newScroll = Math.Min(newScroll, flpProducts.VerticalScroll.Maximum);

                    flpProducts.AutoScrollPosition = new Point(0, newScroll);
                    _lastScrollValue = -flpProducts.AutoScrollPosition.Y;
                }
                finally
                {
                    flpProducts.ResumeLayout(true);
                }
            }
        }

        // ---> CHANGED: Uses exact DisplayRectangle.Height delta when prepending earlier cards,
        // with a tighter 100px top threshold to prevent bounce-back.
        private void PrependPreviousBatchIfNeeded(int currentScroll)
        {
            if (_windowStartIndex <= 0 || currentScroll > 100)
            {
                return;
            }

            int startIndex = Math.Max(0, _windowStartIndex - RenderBatchSize);
            int countToPrepend = _windowStartIndex - startIndex;
            int currentMargin = (_embeddedDetailsForm != null && pnlProductDetails != null && pnlProductDetails.Visible)
                ? 14
                : 24;

            flpProducts.SuspendLayout();
            try
            {
                int beforeHeight = flpProducts.DisplayRectangle.Height;

                for (int i = startIndex; i < startIndex + countToPrepend; i++)
                {
                    ProductCard card = CreateProductCard(_filteredProducts[i], currentMargin);
                    flpProducts.Controls.Add(card);
                    flpProducts.Controls.SetChildIndex(card, i - startIndex);
                }

                flpProducts.PerformLayout();
                int afterHeight = flpProducts.DisplayRectangle.Height;
                int addedHeight = Math.Max(0, afterHeight - beforeHeight);

                _windowStartIndex = startIndex;
                int restoredScroll = Math.Min(currentScroll + addedHeight, flpProducts.VerticalScroll.Maximum);
                restoredScroll = Math.Max(0, restoredScroll);

                flpProducts.AutoScrollPosition = new Point(0, restoredScroll);
                _lastScrollValue = -flpProducts.AutoScrollPosition.Y;
            }
            finally
            {
                flpProducts.ResumeLayout(true);
            }
        }

        // ---> CHANGED: Explicit _windowEndIndex < _filteredProducts.Count check and _isAppendingBatch lock
        // so layout updates during trim/prepend don't re-enter immediately.
        private void FlpProducts_ScrollOrWheel(object sender, EventArgs e)
        {
            if (_isAppendingBatch || flpProducts == null || _filteredProducts.Count == 0)
            {
                return;
            }

            int currentScroll = -flpProducts.AutoScrollPosition.Y;
            bool scrollingDown = currentScroll >= _lastScrollValue;
            _lastScrollValue = currentScroll;

            if (!flpProducts.VerticalScroll.Visible)
            {
                return;
            }

            _isAppendingBatch = true;
            try
            {
                if (scrollingDown)
                {
                    int remainingScroll = flpProducts.VerticalScroll.Maximum - currentScroll - flpProducts.ClientSize.Height;
                    if (remainingScroll <= 120 && _windowEndIndex < _filteredProducts.Count)
                    {
                        AppendNextProductBatch(RenderBatchSize * BatchesPerLoad);
                    }

                    TrimTopBatchIfFarScrolled(currentScroll);
                }
                else
                {
                    PrependPreviousBatchIfNeeded(currentScroll);
                }
            }
            finally
            {
                _isAppendingBatch = false;
            }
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

                // ADDED: Adjust flpProducts card margins when the side details drawer opens so cards sit cleanly in the narrower area.
                if (flpProducts != null)
                {
                    foreach (ProductCard card in flpProducts.Controls.OfType<ProductCard>())
                    {
                        card.Margin = new Padding(14);
                    }
                }

                ShowProductDetailsInPanel(product);
            }
            catch (Exception ex)
            {
                // ADDED: Reset card margin back to 24px if opening details fails.
                if (flpProducts != null)
                {
                    foreach (ProductCard card in flpProducts.Controls.OfType<ProductCard>())
                    {
                        card.Margin = new Padding(24);
                    }
                }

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
                txtSearchBar.Text = string.Empty;
                UncheckAllCheckBoxes(this);
                CloseEmbeddedDetailsForm(hidePanel: true); // ---> ADDED: Closes the product details panel when navigating away
            }
        }

        private void btnUser_Click(object sender, EventArgs e)
        {
            try
            {
                UserProfile profileForm = new UserProfile();

                profileForm.FormClosed += (s, args) =>
                {
                    DisplayLoggedInUser();
                    this.Show();
                };

                this.Hide();
                profileForm.Show();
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
                txtSearchBar.Text = string.Empty;
                UncheckAllCheckBoxes(this);
                CloseEmbeddedDetailsForm(hidePanel: true);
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