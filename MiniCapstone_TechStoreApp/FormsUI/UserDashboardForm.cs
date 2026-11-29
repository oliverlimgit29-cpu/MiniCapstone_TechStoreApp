
using MiniCapstone_TechStoreApp.DatabaseMongoDB;
using MiniCapstone_TechStoreApp.Helper;
using MiniCapstone_TechStoreApp.Models;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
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
        private bool _isExitingApp = false;

        public UserDashboardForm()
        {
            InitializeComponent();
            DisplayLoggedInUser();
            WireUpFilterCheckboxes();
            WireUpSearchControls();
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
            // ---> ADDED: Exception handling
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
            // ---> ADDED: Catches errors during searching and filtering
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

                MessageBox.Show("Products loaded: " + _allProducts.Count);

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
            // ---> ADDED: Exception handling
            flpProducts.SuspendLayout();

            try
            {
                flpProducts.Visible = true;
                flpProducts.BringToFront();

                flpProducts.Controls.Clear();

                foreach (ProductDB product in products)
                {
                    ProductCard card = new ProductCard();
                    card.Margin = new Padding(8);
                    card.BindProduct(product);
                    card.AddToCartClicked += OnProductAddToCartClicked;
                    card.ViewProductClicked += OnProductViewClicked;

                    flpProducts.Controls.Add(card);
                }
            }
            // ---> ADDED: Catches errors during product card creation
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
                // ---> ADDED: Ensures layout updates resume even if an error occurs
                flpProducts.ResumeLayout();
            }
        }

        // ==========================================
        // PRODUCT CARD EVENTS
        // ==========================================

        private void OnProductAddToCartClicked(object sender, ProductDB product)
        {
            // ---> ADDED: Exception handling
            try
            {
                MessageBox.Show("Added to cart: " + product.ProductName);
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

        private void OnProductViewClicked(object sender, ProductDB product)
        {
            try
            {
                if (product == null)
                {
                    return;
                }

                UserProductDetails detailsForm = new UserProductDetails(product); // ---> CHANGED: passes clicked product

                detailsForm.FormClosed += (s, args) =>
                {
                    this.Show();
                };

                this.Hide();
                detailsForm.Show();
            }
            catch (Exception ex)
            {
                this.Show();
                MessageBox.Show(
                    "Error opening product details: " + ex.Message,
                    "Product Details Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // CART AND USER PROFILE NAVIGATION
        // ==========================================

        private void btnCart_Click(object sender, EventArgs e)
        {
            // ---> ADDED: Exception handling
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
                this.Show(); // ---> ADDED: Restores dashboard if navigation fails

                MessageBox.Show(
                    "Error opening cart: " + ex.Message,
                    "Navigation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnUser_Click(object sender, EventArgs e)
        {
            // ---> ADDED: Exception handling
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
                this.Show(); // ---> ADDED: Restores dashboard if navigation fails

                MessageBox.Show(
                    "Error opening user profile: " + ex.Message,
                    "Navigation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // LOGOUT AND CLOSE APPLICATION
        // ==========================================

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            // ---> ADDED: Exception handling
            try
            {
                DialogResult confirm = MessageBox.Show(
                    "Do you want to log out?",
                    "Confirm Logout",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    UserSession.Logout();
                    _isExitingApp = false;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error logging out: " + ex.Message,
                    "Logout Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            // ---> ADDED: Exception handling
            try
            {
                DialogResult confirm = MessageBox.Show(
                    "Are you sure you want to exit the application?",
                    "Exit App",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    _isExitingApp = true;
                    UserSession.Logout();
                    Application.Exit();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error closing application: " + ex.Message,
                    "Exit Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
