using MiniCapstone_TechStoreApp.DatabaseMongoDB;
using MiniCapstone_TechStoreApp.Helper;
using MiniCapstone_TechStoreApp.Models;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading; // ---> ADDED
using System.Threading.Tasks; // ---> ADDED
using System.Windows.Forms;

namespace MiniCapstone_TechStoreApp.FormsUI
{
    public partial class UserDashboardForm : Form
    {
        private const string SearchPlaceholder = "Search";

        private MongoDBConnector _db;
        private bool _productsLoaded;
        private List<ProductDB> _allProducts = new List<ProductDB>();
        private ServiceHelper _services;
        private FormNavigator navigator;
        private UserProductDetails _embeddedDetailsForm; // ---> ADDED: Tracks the detail form hosted inside pnlProductDetails

        // Retained batching constants and page state for 10-product page navigation
        private List<ProductDB> _filteredProducts = new List<ProductDB>();
        private int _renderedCount = 0;
        private int _currentPage = 0;

        private const int RenderBatchSize = 5;
        private const int BatchesPerLoad = 2; // 5 * 2 = 10 products per rendered page

        // ---> ADDED: Lifecycle cancellation, closing flag, and one-time cleanup guard
        private CancellationTokenSource _loadCts;
        private bool _isClosing;
        private bool _isCleanedUp;

        public UserDashboardForm(FormNavigator navigator)
            : this(null, navigator)
        {
        }

        public UserDashboardForm(ServiceHelper services, FormNavigator navigator)
        {
            InitializeComponent();
            InitializeDetailsPanel(); // ---> ADDED: Keeps pnlProductDetails hidden initially
            InitializeLoadingIndicator();
            DisplayLoggedInUser();
            WireUpFilterCheckboxes();
            ConfigureSearchPlaceholder(txtSearchBar);
            WireUpSearchControls();
            WireUpPageControls();

            this.VisibleChanged += UserDashboardForm_VisibleChanged;
            this.FormClosing += UserDashboardForm_FormClosing; // ---> ADDED
            this.Disposed += UserDashboardForm_Disposed; // ---> ADDED
            this._services = services;
            this.navigator = navigator;
        }

        // ---> ADDED: Quick guard for form disposal/closing during or after async operations
        private bool IsSafeUi()
        {
            return !this.IsDisposed && !this.Disposing && !_isClosing;
        }

        private void UserDashboardForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _isClosing = true;
            CancelPendingLoad();
        }

        private void UserDashboardForm_Disposed(object sender, EventArgs e)
        {
            _isClosing = true;
            CleanupDashboardResources();
        }

        private void CancelPendingLoad()
        {
            if (_loadCts != null)
            {
                try
                {
                    _loadCts.Cancel();
                }
                catch (ObjectDisposedException)
                {
                    // Already disposed
                }
            }
        }

        // ---> ADDED: Clean up pending async token, embedded details form, and product cards without colliding with Designer.cs Dispose(bool)
        private void CleanupDashboardResources()
        {
            if (_isCleanedUp)
            {
                return;
            }
            _isCleanedUp = true;

            CancelPendingLoad();
            if (_loadCts != null)
            {
                _loadCts.Dispose();
                _loadCts = null;
            }

            if (_embeddedDetailsForm != null)
            {
                _embeddedDetailsForm.FeedbackSubmitted -= EmbeddedDetailsForm_FeedbackSubmitted;
                _embeddedDetailsForm.FormClosing -= EmbeddedDetailsForm_FormClosing;
                if (!_embeddedDetailsForm.IsDisposed)
                {
                    _embeddedDetailsForm.Dispose();
                }
                _embeddedDetailsForm = null;
            }

            DisposeExistingProductCards();

            if (_allProducts != null)
            {
                _allProducts.Clear();
            }

            if (_filteredProducts != null)
            {
                _filteredProducts.Clear();
            }
        }

        // ==========================================
        // LOADING INDICATOR CENTERING & STATE
        // ==========================================

        private void InitializeLoadingIndicator()
        {
            if (loadingIndicatorFPLProduct == null || loadingIndicatorFPLProduct.IsDisposed)
            {
                return;
            }

            // If placed inside flpProducts in the Designer, move it to flpProducts.Parent so
            // FlowLayoutPanel doesn't force it to the top-left flow slot or affect card rows.
            if (flpProducts != null && !flpProducts.IsDisposed &&
                loadingIndicatorFPLProduct.Parent == flpProducts &&
                flpProducts.Parent != null && !flpProducts.Parent.IsDisposed)
            {
                flpProducts.Parent.Controls.Add(loadingIndicatorFPLProduct);
            }

            loadingIndicatorFPLProduct.Anchor = AnchorStyles.None;
            loadingIndicatorFPLProduct.Visible = false;
            SetLoadingIndicatorActive(false);
            CenterLoadingIndicator();
        }

        private void CenterLoadingIndicator()
        {
            if (!IsSafeUi() || loadingIndicatorFPLProduct == null || loadingIndicatorFPLProduct.IsDisposed)
            {
                return;
            }

            Control container = loadingIndicatorFPLProduct.Parent;
            if (container == null || container.IsDisposed)
            {
                return;
            }

            // If hosted over the same parent as flpProducts, center relative to flpProducts' bounds
            // so it stays centered even when pnlProductDetails is open on the right.
            if (flpProducts != null && !flpProducts.IsDisposed && flpProducts.Parent == container)
            {
                Rectangle area = flpProducts.Bounds;
                int x = area.Left + Math.Max(0, (area.Width - loadingIndicatorFPLProduct.Width) / 2);
                int y = area.Top + Math.Max(0, (area.Height - loadingIndicatorFPLProduct.Height) / 2);
                loadingIndicatorFPLProduct.Location = new Point(x, y);
            }
            else
            {
                int x = Math.Max(0, (container.ClientSize.Width - loadingIndicatorFPLProduct.Width) / 2);
                int y = Math.Max(0, (container.ClientSize.Height - loadingIndicatorFPLProduct.Height) / 2);
                loadingIndicatorFPLProduct.Location = new Point(x, y);
            }
        }

        private void SetProductsLoading(bool isLoading)
        {
            if (!IsSafeUi() || loadingIndicatorFPLProduct == null || loadingIndicatorFPLProduct.IsDisposed)
            {
                return;
            }

            if (isLoading)
            {
                CenterLoadingIndicator();
                loadingIndicatorFPLProduct.Visible = true;
                loadingIndicatorFPLProduct.BringToFront();
                SetLoadingIndicatorActive(true);
            }
            else
            {
                SetLoadingIndicatorActive(false);
                loadingIndicatorFPLProduct.Visible = false;
            }
        }

        private void SetLoadingIndicatorActive(bool active)
        {
            if (loadingIndicatorFPLProduct == null || loadingIndicatorFPLProduct.IsDisposed)
            {
                return;
            }

            try
            {
                Type t = loadingIndicatorFPLProduct.GetType();
                string methodName = active ? "Start" : "Stop";
                MethodInfo method = t.GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public, null, Type.EmptyTypes, null);
                if (method != null)
                {
                    method.Invoke(loadingIndicatorFPLProduct, null);
                    return;
                }

                PropertyInfo spinningProp = t.GetProperty("IsSpinning", BindingFlags.Instance | BindingFlags.Public);
                if (spinningProp != null && spinningProp.CanWrite && spinningProp.PropertyType == typeof(bool))
                {
                    spinningProp.SetValue(loadingIndicatorFPLProduct, active);
                    return;
                }

                PropertyInfo activeProp = t.GetProperty("Active", BindingFlags.Instance | BindingFlags.Public);
                if (activeProp != null && activeProp.CanWrite && activeProp.PropertyType == typeof(bool))
                {
                    activeProp.SetValue(loadingIndicatorFPLProduct, active);
                    return;
                }

                PropertyInfo enabledProp = t.GetProperty("Enabled", BindingFlags.Instance | BindingFlags.Public);
                if (enabledProp != null && enabledProp.CanWrite && enabledProp.PropertyType == typeof(bool))
                {
                    enabledProp.SetValue(loadingIndicatorFPLProduct, active);
                }
            }
            catch
            {
                // Ignore if the custom spinner control manages animation automatically when Visible = true
            }
        }

        private void ConfigureSearchPlaceholder(TextBox textBox)
        {
            if (textBox == null || textBox.IsDisposed)
            {
                return;
            }

            textBox.ForeColor = Color.Gray;
            textBox.Text = SearchPlaceholder;

            textBox.Enter += (s, e) =>
            {
                if (!IsSafeUi() || textBox.IsDisposed)
                {
                    return;
                }

                if (string.Equals(textBox.Text, SearchPlaceholder, StringComparison.Ordinal))
                {
                    textBox.Text = string.Empty;
                    textBox.ForeColor = Color.Black;
                }
            };

            textBox.Leave += (s, e) =>
            {
                if (!IsSafeUi() || textBox.IsDisposed)
                {
                    return;
                }

                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    textBox.Text = SearchPlaceholder;
                    textBox.ForeColor = Color.Gray;
                }
            };
        }

        private static string GetEffectiveSearchText(TextBox textBox)
        {
            if (textBox == null || textBox.IsDisposed)
            {
                return string.Empty;
            }

            string raw = textBox.Text != null ? textBox.Text.Trim() : string.Empty;
            return string.Equals(raw, SearchPlaceholder, StringComparison.OrdinalIgnoreCase)
                ? string.Empty
                : raw;
        }

        private void ResetSearchPlaceholder(TextBox textBox)
        {
            if (!IsSafeUi() || textBox == null || textBox.IsDisposed)
            {
                return;
            }

            textBox.ForeColor = Color.Gray;
            textBox.Text = SearchPlaceholder;
        }

        private bool IsDetailsDrawerOpen
        {
            get
            {
                return IsSafeUi() &&
                       _embeddedDetailsForm != null &&
                       !_embeddedDetailsForm.IsDisposed &&
                       pnlProductDetails != null &&
                       !pnlProductDetails.IsDisposed &&
                       pnlProductDetails.Visible;
            }
        }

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
            if (pnlProductDetails != null && !pnlProductDetails.IsDisposed)
            {
                pnlProductDetails.Dock = DockStyle.Right;
                pnlProductDetails.Visible = false;
            }

            if (flpProducts != null && !flpProducts.IsDisposed)
            {
                flpProducts.Dock = DockStyle.Fill;
                flpProducts.MaximumSize = Size.Empty;
                flpProducts.SizeChanged += FlpProducts_SizeChanged;
            }

            this.Resize += UserDashboardForm_Resize;
        }

        private void ShowProductDetailsInPanel(ProductDB product) // ---> ADDED
        {
            if (!IsSafeUi() || product == null || pnlProductDetails == null || pnlProductDetails.IsDisposed)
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

            pnlProductDetails.SuspendLayout();
            try
            {
                pnlProductDetails.Controls.Clear();
                pnlProductDetails.Controls.Add(detailsForm);
                pnlProductDetails.Dock = DockStyle.Right;
                pnlProductDetails.Visible = true;
                pnlProductDetails.SendToBack(); // ---> CHANGED: Claims Right dock space before Fill
            }
            finally
            {
                if (!pnlProductDetails.IsDisposed)
                {
                    pnlProductDetails.ResumeLayout(true);
                }
            }

            if (flpProducts != null && !flpProducts.IsDisposed)
            {
                flpProducts.MaximumSize = Size.Empty;
                flpProducts.Dock = DockStyle.Fill;
            }

            if (panel1 != null && !panel1.IsDisposed)
            {
                panel1.Dock = DockStyle.Top;
                panel1.SendToBack(); // Docks Top first so pnlProductDetails stays below the header
            }

            detailsForm.Show();
            CenterFlowLayoutProducts();
            CenterLoadingIndicator();
        }

        // ---> ADDED: Syncs the updated AverageRating into product lists and re-renders the current page
        private void EmbeddedDetailsForm_FeedbackSubmitted(object sender, ProductDB updatedProduct)
        {
            if (!IsSafeUi() || updatedProduct == null || string.IsNullOrWhiteSpace(updatedProduct.Id))
            {
                return;
            }

            ProductDB allMatch = _allProducts != null ? _allProducts.FirstOrDefault(p => p.Id == updatedProduct.Id) : null;
            if (allMatch != null)
            {
                allMatch.AverageRating = updatedProduct.AverageRating;
            }

            ProductDB filteredMatch = _filteredProducts != null ? _filteredProducts.FirstOrDefault(p => p.Id == updatedProduct.Id) : null;
            if (filteredMatch != null)
            {
                filteredMatch.AverageRating = updatedProduct.AverageRating;
            }

            RenderCurrentPage();
        }

        private void EmbeddedDetailsForm_FormClosing(object sender, FormClosingEventArgs e) // ---> ADDED
        {
            // Keep the embedded instance alive long enough to dispose cleanly after hiding the panel
            if (e.CloseReason == CloseReason.UserClosing && IsSafeUi() && this.IsHandleCreated)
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

            if (pnlProductDetails != null && !pnlProductDetails.IsDisposed)
            {
                pnlProductDetails.Controls.Clear();
                if (hidePanel)
                {
                    pnlProductDetails.Visible = false;
                }
            }

            if (IsSafeUi() && flpProducts != null && !flpProducts.IsDisposed)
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

            CenterLoadingIndicator();
        }

        // ==========================================
        // USER DISPLAY
        // ==========================================

        private void DisplayLoggedInUser()
        {
            if (!IsSafeUi() || btnUser == null || btnUser.IsDisposed)
            {
                return;
            }

            string username = UserSession.CurrentUser != null ? UserSession.CurrentUser.Username : null;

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
            if (IsSafeUi() && this.Visible)
            {
                DisplayLoggedInUser();
                CenterLoadingIndicator();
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
            if (!IsSafeUi())
            {
                return;
            }

            ApplyFilters();
        }

        private void txtSearchBar_TextChanged(object sender, EventArgs e)
        {
            // Filtering runs on btnSearch click or Enter key so typing/clearing does not
            // dispose active ProductCard controls mid-click.
        }

        private void txtSearchBar_KeyDown(object sender, KeyEventArgs e)
        {
            if (!IsSafeUi())
            {
                return;
            }

            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ApplyFilters();
            }
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            if (!IsSafeUi())
            {
                return;
            }

            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (!IsSafeUi() || _allProducts == null)
            {
                return;
            }

            try
            {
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

                string searchText = GetEffectiveSearchText(txtSearchBar);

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
                if (IsSafeUi())
                {
                    MessageBox.Show(
                        this,
                        "Error applying filters: " + ex.Message,
                        "Filter Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // ==========================================
        // PRODUCT LOADING AND DISPLAY
        // ==========================================

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);

            DisplayLoggedInUser();
            CenterLoadingIndicator();

            if (DesignMode || _productsLoaded || !IsSafeUi())
            {
                return;
            }

            _productsLoaded = true;

            if (_loadCts != null)
            {
                try { _loadCts.Cancel(); } catch (ObjectDisposedException) { }
                _loadCts.Dispose();
                _loadCts = null;
            }
            _loadCts = new CancellationTokenSource();
            CancellationToken token = _loadCts.Token;

            SetProductsLoading(true);

            try
            {
                _db = new MongoDBConnector();

                Task<List<ProductDB>> productsTask = _db.Products
                    .Find(p => p.IsActive)
                    .ToListAsync(token);

                // ---> ADDED: Load visible feedbacks concurrently and populate AverageRating on each product
                Task<List<FeedbackDB>> feedbacksTask = _db.Feedbacks
                    .Find(f => f.IsVisible)
                    .ToListAsync(token);

                await Task.WhenAll(productsTask, feedbacksTask);

                if (token.IsCancellationRequested || !IsSafeUi())
                {
                    return;
                }

                _allProducts = productsTask.Result ?? new List<ProductDB>();
                List<FeedbackDB> visibleFeedbacks = feedbacksTask.Result ?? new List<FeedbackDB>();

                var ratingsByProduct = visibleFeedbacks
                    .GroupBy(f => f.ProductId)
                    .ToDictionary(g => g.Key, g => g.Average(f => f.Rating));

                foreach (ProductDB product in _allProducts)
                {
                    double avg;
                    product.AverageRating = ratingsByProduct.TryGetValue(product.Id, out avg) ? avg : 0;
                }

                if (IsSafeUi())
                {
                    ApplyFilters();
                }
            }
            catch (OperationCanceledException)
            {
                // Expected when form closes or navigates away
            }
            catch (ObjectDisposedException)
            {
                // Form or controls were disposed
            }
            catch (Exception ex)
            {
                if (IsSafeUi())
                {
                    MessageBox.Show(
                        this,
                        "Error loading products: " + ex.Message,
                        "Loading Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            finally
            {
                SetProductsLoading(false);
            }
        }

        private void RenderProducts(IEnumerable<ProductDB> products)
        {
            if (!IsSafeUi())
            {
                return;
            }

            _filteredProducts = products != null ? products.ToList() : new List<ProductDB>();
            _currentPage = 0;
            RenderCurrentPage();
        }

        // ==========================================
        // Product view and Page control
        // ==========================================

        private int PageSize
        {
            get { return Math.Max(1, RenderBatchSize * BatchesPerLoad); }
        }

        private int TotalPages
        {
            get
            {
                return _filteredProducts.Count == 0
                    ? 0
                    : (int)Math.Ceiling((double)_filteredProducts.Count / PageSize);
            }
        }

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
            if (!IsSafeUi() || flpProducts == null || flpProducts.IsDisposed)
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
                    if (!flpProducts.IsDisposed)
                    {
                        flpProducts.ResumeLayout(true);
                    }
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
                    if (!IsSafeUi() || flpProducts.IsDisposed)
                    {
                        return;
                    }
                    flpProducts.Controls.Add(CreateProductCard(_filteredProducts[i], currentMargin));
                }

                flpProducts.AutoScrollPosition = new Point(0, 0);
                _renderedCount = endIndex - startIndex;
            }
            catch (Exception ex)
            {
                if (IsSafeUi())
                {
                    MessageBox.Show(
                        this,
                        "Error displaying products: " + ex.Message,
                        "Display Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            finally
            {
                if (!flpProducts.IsDisposed)
                {
                    flpProducts.ResumeLayout(true);
                }
            }

            CenterFlowLayoutProducts();
            UpdatePageIndicators();
        }

        private void UpdatePageIndicators()
        {
            if (!IsSafeUi())
            {
                return;
            }

            int totalPages = TotalPages;
            int displayCurrent = totalPages == 0 ? 0 : _currentPage + 1;

            if (lblUserPageCount != null && !lblUserPageCount.IsDisposed)
            {
                lblUserPageCount.Text = displayCurrent.ToString();
            }

            if (lblTotalPageCount != null && !lblTotalPageCount.IsDisposed)
            {
                lblTotalPageCount.Text = totalPages.ToString();
            }

            bool hasPages = totalPages > 0;
            bool isFirstPage = !hasPages || _currentPage <= 0;
            bool isLastPage = !hasPages || _currentPage >= totalPages - 1;

            if (btnStartArrow != null && !btnStartArrow.IsDisposed) btnStartArrow.Enabled = !isFirstPage;
            if (btnBackOne != null && !btnBackOne.IsDisposed) btnBackOne.Enabled = !isFirstPage;
            if (btnNextOne != null && !btnNextOne.IsDisposed) btnNextOne.Enabled = !isLastPage;
            if (btnEndArrow != null && !btnEndArrow.IsDisposed) btnEndArrow.Enabled = !isLastPage;
        }

        private void btnStartArrow_Click(object sender, EventArgs e)
        {
            if (!IsSafeUi() || TotalPages == 0 || _currentPage == 0)
            {
                return;
            }

            _currentPage = 0;
            RenderCurrentPage();
        }

        private void btnBackOne_Click(object sender, EventArgs e)
        {
            if (!IsSafeUi() || TotalPages == 0 || _currentPage <= 0)
            {
                return;
            }

            _currentPage--;
            RenderCurrentPage();
        }

        private void btnNextOne_Click(object sender, EventArgs e)
        {
            if (!IsSafeUi())
            {
                return;
            }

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
            if (!IsSafeUi())
            {
                return;
            }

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
            if (flpProducts == null || flpProducts.IsDisposed)
            {
                return;
            }

            foreach (Control ctrl in flpProducts.Controls.Cast<Control>().ToList())
            {
                ProductCard card = ctrl as ProductCard;
                if (card != null)
                {
                    card.AddToCartClicked -= OnProductAddToCartClicked;
                    card.ViewProductClicked -= OnProductViewClicked;
                }

                if (ctrl != null && !ctrl.IsDisposed)
                {
                    ctrl.Dispose();
                }
            }
        }

        private void FlpProducts_SizeChanged(object sender, EventArgs e)
        {
            if (!IsSafeUi()) return;
            CenterFlowLayoutProducts();
            CenterLoadingIndicator();
        }

        private void UserDashboardForm_Resize(object sender, EventArgs e)
        {
            if (!IsSafeUi()) return;
            CenterFlowLayoutProducts();
            CenterLoadingIndicator();
        }

        private void ResetCardsAfterDetailsClose()
        {
            if (!IsSafeUi() || flpProducts == null || flpProducts.IsDisposed)
            {
                return;
            }

            // ---> CHANGED: Applies closed-drawer margin (24 horizontal, 16 vertical)
            Padding closedMargin = GetCardMargin(false);
            foreach (ProductCard card in flpProducts.Controls.OfType<ProductCard>())
            {
                if (!card.IsDisposed)
                {
                    card.Margin = closedMargin;
                }
            }
        }

        // ---> CHANGED: Forces layout calculation first and uses ClientSize.Width directly to center card rows
        private void CenterFlowLayoutProducts()
        {
            if (!IsSafeUi() || flpProducts == null || flpProducts.IsDisposed)
            {
                return;
            }

            // Reset horizontal padding first so it doesn't skew ClientSize/column math
            flpProducts.Padding = new Padding(0, flpProducts.Padding.Top, 0, flpProducts.Padding.Bottom);
            if (flpProducts.Parent != null && !flpProducts.Parent.IsDisposed)
            {
                flpProducts.Parent.PerformLayout();
            }
            flpProducts.PerformLayout();

            if (flpProducts.Controls.Count == 0)
            {
                return;
            }

            Control sampleCard = flpProducts.Controls[0];
            if (sampleCard == null || sampleCard.IsDisposed)
            {
                return;
            }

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
            if (!IsSafeUi() || product == null)
            {
                return;
            }

            Control ctrl = sender as Control;
            if (ctrl != null && (ctrl.IsDisposed || ctrl.Disposing))
            {
                return;
            }

            try
            {
                string buyerId = UserSession.CurrentUser != null ? UserSession.CurrentUser.Id : null;
                if (string.IsNullOrWhiteSpace(buyerId))
                {
                    MessageBox.Show(
                        this,
                        "Please log in again to add items to your cart.",
                        "Session Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (product.StockQuantity <= 0)
                {
                    MessageBox.Show(
                        this,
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

                if (!IsSafeUi())
                {
                    return;
                }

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
                            if (IsSafeUi())
                            {
                                MessageBox.Show(
                                    this,
                                    $"You already have the maximum available stock ({product.StockQuantity}) of {product.ProductName} in your cart.",
                                    "Stock Limit Reached",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                            }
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

                if (IsSafeUi())
                {
                    MessageBox.Show(
                        this,
                        $"Added \"{product.ProductName}\" to cart.",
                        "Added to Cart",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (OperationCanceledException)
            {
                // Expected when form closes
            }
            catch (ObjectDisposedException)
            {
                // Form or controls were disposed
            }
            catch (Exception ex)
            {
                if (IsSafeUi())
                {
                    MessageBox.Show(
                        this,
                        "Error adding product to cart: " + ex.Message,
                        "Cart Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void OnProductViewClicked(object sender, ProductDB product) // ---> CHANGED: Opens inside pnlProductDetails on the right instead of a separate window
        {
            if (!IsSafeUi() || product == null)
            {
                return;
            }

            Control ctrl = sender as Control;
            if (ctrl != null && (ctrl.IsDisposed || ctrl.Disposing))
            {
                return;
            }

            try
            {
                if (flpProducts != null && !flpProducts.IsDisposed)
                {
                    // ---> CHANGED: Uses GetCardMargin(true) so horizontal margin is 43 while vertical margin stays 14
                    Padding openMargin = GetCardMargin(true);
                    foreach (ProductCard card in flpProducts.Controls.OfType<ProductCard>())
                    {
                        if (!card.IsDisposed)
                        {
                            card.Margin = openMargin;
                        }
                    }
                }

                ShowProductDetailsInPanel(product);
            }
            catch (Exception ex)
            {
                ResetCardsAfterDetailsClose();
                CloseEmbeddedDetailsForm(hidePanel: true);
                if (IsSafeUi())
                {
                    MessageBox.Show(
                        this,
                        "Error opening product details: " + ex.Message,
                        "Product Details Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // =========================================
        // Control
        // ==========================================

        private void UncheckAllCheckBoxes(Control parent)
        {
            if (parent == null || parent.IsDisposed)
            {
                return;
            }

            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl == null || ctrl.IsDisposed)
                {
                    continue;
                }

                CheckBox cb = ctrl as CheckBox;
                if (cb != null)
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
            if (!IsSafeUi())
            {
                return;
            }

            try
            {
                navigator.ShowUserCart();
                //UserCart cartForm = new UserCart(navigator);

                //cartForm.FormClosed += (s, args) =>
                //{
                //    if (IsSafeUi())
                //    {
                //        this.Show();
                //    }
                //};

                //this.Hide();
                //cartForm.Show();
            }
            catch (Exception ex)
            {
                if (IsSafeUi())
                {
                    this.Show();

                    MessageBox.Show(
                        this,
                        "Error opening cart: " + ex.Message,
                        "Navigation Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            finally
            {
                if (IsSafeUi())
                {
                    ResetSearchPlaceholder(txtSearchBar);
                    UncheckAllCheckBoxes(this);
                    CloseEmbeddedDetailsForm(hidePanel: true); // ---> ADDED: Closes the product details panel when navigating away
                }
            }
        }

        private void btnUser_Click(object sender, EventArgs e)
        {
            if (!IsSafeUi())
            {
                return;
            }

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
                        if (IsSafeUi())
                        {
                            DisplayLoggedInUser();
                            this.Show();
                        }
                    };

                    this.Hide();
                    profileForm.Show();
                }
            }
            catch (Exception ex)
            {
                if (IsSafeUi())
                {
                    this.Show();

                    MessageBox.Show(
                        this,
                        "Error opening user profile: " + ex.Message,
                        "Navigation Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            finally
            {
                if (IsSafeUi())
                {
                    ResetSearchPlaceholder(txtSearchBar);
                    UncheckAllCheckBoxes(this);
                    CloseEmbeddedDetailsForm(hidePanel: true);
                }
            }
        }

        // ==========================================
        // LOGOUT AND CLOSE APPLICATION
        // ==========================================

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            if (!IsSafeUi())
            {
                return;
            }

            DialogResult result = MessageBox.Show(
                this,
                "Are you sure you want to logout?",
                "Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes && IsSafeUi())
            {
                CloseEmbeddedDetailsForm(hidePanel: true); // ---> ADDED
                UserSession.Logout();
                if (navigator != null)
                {
                    navigator.ShowLogin();
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            if (!IsSafeUi())
            {
                return;
            }

            _isClosing = true;
            CancelPendingLoad();
            CloseEmbeddedDetailsForm(hidePanel: true); // ---> ADDED
            Close();
        }
    }
}