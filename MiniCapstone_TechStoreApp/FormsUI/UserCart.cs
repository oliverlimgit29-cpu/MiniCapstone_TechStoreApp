using MiniCapstone_TechStoreApp.DatabaseMongoDB;
using MiniCapstone_TechStoreApp.FormsUI;
using MiniCapstone_TechStoreApp.Helper;
using MiniCapstone_TechStoreApp.Models;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniCapstone_TechStoreApp
{
    public partial class UserCart : Form
    {
        private const decimal ShippingCostFee = 30.00m; // ---> ADDED: Flat shipping cost

        private readonly MongoDBConnector _db = new MongoDBConnector();
        private CartDB _currentCart;
        private Dictionary<string, ProductDB> _productsById = new Dictionary<string, ProductDB>();
        private List<DiscountDB> _activeDiscounts = new List<DiscountDB>(); // ---> ADDED: Cached active discounts
        private bool _isUpdatingGrid; // ---> ADDED: Prevents re-entrant cell/check events during refresh

        // ==========================================
        // FORM INITIALIZATION & SETUP
        // ==========================================

        public UserCart()
        {
            InitializeComponent();
            ConfigureCartGrid();
            InitializePaymentControls();
            WireUpCartEvents(); // ---> ADDED
            this.Shown += UserCart_Shown;
        }

        private void ConfigureCartGrid()
        {
            dgvUserCart.AllowUserToAddRows = false;
            dgvUserCart.RowHeadersVisible = false; // ---> ADDED: Hides blank left row-header strip
            dgvUserCart.RowTemplate.Height = 64;

            if (dgvUserCart.Columns["Image"] is DataGridViewImageColumn imgCol)
            {
                imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
            }

            if (dgvUserCart.Columns["ItemID"] != null)
            {
                dgvUserCart.Columns["ItemID"].Visible = false;
            }
        }

        private void InitializePaymentControls()
        {
            cbPaymentMethod.Items.Clear();
            cbPaymentMethod.Items.Add("Cash on Delivery");
            cbPaymentMethod.Items.Add("Credit Card");
            cbPaymentMethod.SelectedIndex = 0;

            cbExpiryMonth.Items.Clear();
            for (int month = 1; month <= 12; month++)
            {
                cbExpiryMonth.Items.Add(month.ToString("D2"));
            }

            cbExpiryYear.Items.Clear();
            int startYear = DateTime.Now.Year;
            for (int year = startYear; year <= startYear + 10; year++)
            {
                cbExpiryYear.Items.Add((year % 100).ToString("D2"));
            }

            cbExpiryMonth.SelectedIndex = 0;
            cbExpiryYear.SelectedIndex = 0;

            UpdateCardPaymentVisibility(); // ---> ADDED
        }

        private void WireUpCartEvents() // ---> ADDED
        {
            dgvUserCart.CellContentClick += dgvUserCart_CellContentClick;
            dgvUserCart.CurrentCellDirtyStateChanged += dgvUserCart_CurrentCellDirtyStateChanged;
            dgvUserCart.CellValueChanged += dgvUserCart_CellValueChanged;
            cbPaymentMethod.SelectedIndexChanged += cbPaymentMethod_SelectedIndexChanged;
            btnRemove.Click += btnRemoveSelected_Click; // ---> Rename if your Remove Selected button has another name
            txtSearchCart.TextChanged += txtSearchCart_TextChanged;
        }

        // ==========================================
        // CART LOADING & DATABASE RETRIEVAL
        // ==========================================

        private async void UserCart_Shown(object sender, EventArgs e)
        {
            await LoadCartAsync();
        }

        private async Task LoadCartAsync()
        {
            try
            {
                string buyerId = UserSession.CurrentUser?.Id;
                if (string.IsNullOrWhiteSpace(buyerId))
                {
                    dgvUserCart.Rows.Clear();
                    RecalculatePaymentDetails();
                    return;
                }

                _currentCart = await _db.Carts
                    .Find(c => c.BuyerId == buyerId)
                    .FirstOrDefaultAsync();

                List<CartItemDB> items = _currentCart?.Items ?? new List<CartItemDB>();

                List<string> productIds = items
                    .Where(i => !string.IsNullOrWhiteSpace(i.ProductId))
                    .Select(i => i.ProductId)
                    .Distinct()
                    .ToList();

                if (productIds.Count > 0)
                {
                    List<ProductDB> products = await _db.Products
                        .Find(p => productIds.Contains(p.Id))
                        .ToListAsync();

                    _productsById = products.ToDictionary(p => p.Id, p => p);
                }
                else
                {
                    _productsById.Clear();
                }

                // ---> ADDED: Only show items whose linked product is active
                List<CartItemDB> activeItems = items
                    .Where(i =>
                        !string.IsNullOrWhiteSpace(i.ProductId) &&
                        _productsById.TryGetValue(i.ProductId, out ProductDB prod) &&
                        prod.IsActive)
                    .ToList();

                List<string> activeProductIds = activeItems // ---> ADDED
                    .Select(i => i.ProductId)
                    .Distinct()
                    .ToList();

                await LoadActiveDiscountsAsync(activeProductIds); // ---> CHANGED: loads discounts for active items only
                PopulateCartGrid(activeItems); // ---> CHANGED: binds only active items to dgvUserCart
                RecalculatePaymentDetails();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading cart items: " + ex.Message,
                    "Cart Load Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async Task LoadActiveDiscountsAsync(List<string> productIds) // ---> ADDED
        {
            if (productIds == null || productIds.Count == 0)
            {
                _activeDiscounts = new List<DiscountDB>();
                return;
            }

            DateTime now = DateTime.UtcNow;
            List<DiscountDB> candidates = await _db.Discounts
                .Find(d => d.IsActive && productIds.Contains(d.TargetProductId))
                .ToListAsync();

            _activeDiscounts = candidates
                .Where(d =>
                    (d.StartAt == default(DateTime) || d.StartAt <= now) &&
                    (d.EndAt == default(DateTime) || d.EndAt >= now) &&
                    (d.UsageLimit <= 0 || d.UsageCount < d.UsageLimit))
                .ToList();
        }


        // ==========================================
        // CART GRID DISPLAY
        // ==========================================

        private void PopulateCartGrid(List<CartItemDB> items)
        {
            _isUpdatingGrid = true; // ---> ADDED
            try
            {
                DisposeExistingRowImages();
                dgvUserCart.Rows.Clear();

                foreach (CartItemDB item in items)
                {
                    _productsById.TryGetValue(item.ProductId ?? string.Empty, out ProductDB product);
                    System.Drawing.Image thumbnail = CreateProductThumbnail(product);
                    decimal ItemSubtotal = item.UnitPrice * item.Quantity;

                    int rowIndex = dgvUserCart.Rows.Add(
                        true,                   // Check Item
                        thumbnail,              // Image
                        item.ProductName,       // Item Name
                        $"₱{item.UnitPrice:N2}", // Item Price
                        "-",                    // MinusButton
                        item.Quantity,          // ItemQuantity (QTY)
                        "+",                    // AddButton
                        $"₱{ItemSubtotal:N2}",      // Subtotal
                        item.ProductId          // ItemID (hidden)
                    );

                    dgvUserCart.Rows[rowIndex].Tag = item;
                }
            }
            finally
            {
                _isUpdatingGrid = false; // ---> ADDED
            }
        }
        private void txtSearchCart_TextChanged(object sender, EventArgs e)
        {
            FilterCartGrid(txtSearchCart.Text);
        }

        //private void FilterCartGrid(string keyword)
        //{
        //    if (dgvUserCart == null)
        //    {
        //        return;
        //    }

        //    string search = keyword?.Trim() ?? string.Empty;

        //    CurrencyManager currencyManager = BindingContext[dgvUserCart.DataSource] as CurrencyManager;
        //    if (currencyManager != null)
        //    {
        //        currencyManager.SuspendBinding();
        //    }

        //    try
        //    {
        //        foreach (DataGridViewRow row in dgvUserCart.Rows)
        //        {
        //            if (row.IsNewRow)
        //            {
        //                continue;
        //            }

        //            if (string.IsNullOrEmpty(search))
        //            {
        //                row.Visible = true;
        //                continue;
        //            }

        //            bool matches = row.Cells
        //                .Cast<DataGridViewCell>()
        //                .Any(cell => cell.Value != null &&
        //                             cell.Value.ToString().IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0);

        //            row.Visible = matches;
        //        }
        //    }
        //    finally
        //    {
        //        if (currencyManager != null)
        //        {
        //            currencyManager.ResumeBinding();
        //        }
        //    }
        //}

        private void FilterCartGrid(string keyword)
        {
            if (dgvUserCart == null)
            {
                return;
            }

            string search = keyword?.Trim() ?? string.Empty;

            dgvUserCart.SuspendLayout();
            try
            {
                dgvUserCart.CurrentCell = null;

                foreach (DataGridViewRow row in dgvUserCart.Rows)
                {
                    if (row.IsNewRow)
                    {
                        continue;
                    }

                    if (string.IsNullOrEmpty(search))
                    {
                        row.Visible = true;
                        continue;
                    }

                    object nameValue = GetItemNameCellValue(row);
                    bool matches = nameValue != null &&
                                   nameValue.ToString().IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;

                    row.Visible = matches;
                }
            }
            finally
            {
                dgvUserCart.ResumeLayout();
            }
        }

        private object GetItemNameCellValue(DataGridViewRow row)
        {
            if (dgvUserCart.Columns.Contains("colItemName"))
            {
                return row.Cells["colItemName"].Value;
            }

            if (dgvUserCart.Columns.Contains("ItemName"))
            {
                return row.Cells["ItemName"].Value;
            }

            foreach (DataGridViewColumn col in dgvUserCart.Columns)
            {
                if (string.Equals(col.HeaderText?.Trim(), "Item Name", StringComparison.OrdinalIgnoreCase))
                {
                    return row.Cells[col.Index].Value;
                }
            }

            return row.Cells.Count > 1 ? row.Cells[1].Value : null;
        }


        // ==========================================
        // QUANTITY & CHECKBOX UPDATES
        // ==========================================

        // ==========================================
        // 1. PLUS / MINUS QUANTITY & CHECKBOX UPDATES
        // ==========================================

        private async void dgvUserCart_CellContentClick(object sender, DataGridViewCellEventArgs e) // ---> ADDED
        {
            if (_isUpdatingGrid || e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            string colName = dgvUserCart.Columns[e.ColumnIndex].Name;
            DataGridViewRow row = dgvUserCart.Rows[e.RowIndex];
            CartItemDB item = row.Tag as CartItemDB;

            if (item == null)
            {
                return;
            }

            if (colName == "AddButton")
            {
                int maxStock = GetMaxStockForProduct(item.ProductId);
                if (item.Quantity >= maxStock)
                {
                    MessageBox.Show(
                        $"Maximum available stock for {item.ProductName} is {maxStock}.",
                        "Stock Limit",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                item.Quantity += 1;
                UpdateRowQuantityAndSubtotal(row, item);
                await SaveCartToDatabaseAsync();
                RecalculatePaymentDetails();
            }
            else if (colName == "MinusButton")
            {
                if (item.Quantity <= 1)
                {
                    return;
                }

                item.Quantity -= 1;
                UpdateRowQuantityAndSubtotal(row, item);
                await SaveCartToDatabaseAsync();
                RecalculatePaymentDetails();
            }
        }

        private void dgvUserCart_CurrentCellDirtyStateChanged(object sender, EventArgs e) // ---> ADDED: Commits checkbox click immediately
        {
            if (dgvUserCart.IsCurrentCellDirty &&
                dgvUserCart.CurrentCell is DataGridViewCheckBoxCell)
            {
                dgvUserCart.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dgvUserCart_CellValueChanged(object sender, DataGridViewCellEventArgs e) // ---> ADDED
        {
            if (_isUpdatingGrid || e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            if (dgvUserCart.Columns[e.ColumnIndex].Name == "CheckItem")
            {
                RecalculatePaymentDetails();
            }
        }

        private int GetMaxStockForProduct(string productId) // ---> ADDED
        {
            if (!string.IsNullOrWhiteSpace(productId) &&
                _productsById.TryGetValue(productId, out ProductDB product) &&
                product.StockQuantity > 0)
            {
                return product.StockQuantity;
            }

            return int.MaxValue;
        }

        private void UpdateRowQuantityAndSubtotal(DataGridViewRow row, CartItemDB item) // ---> ADDED
        {
            decimal ItemSubtotal = item.UnitPrice * item.Quantity;
            row.Cells["ItemQuantity"].Value = item.Quantity;
            row.Cells["ItemSubtotal"].Value = $"₱{ItemSubtotal:N2}";
        }

        // ==========================================
        // PAYMENT DETAILS CALCULATION
        // ==========================================

        // ==========================================
        // 2. AUTOMATIC PAYMENT DETAILS CALCULATION
        // ==========================================

        private void RecalculatePaymentDetails() // ---> ADDED
        {
            decimal merchandiseCost = 0m;
            decimal itemDiscountTotal = 0m;

            foreach (DataGridViewRow row in dgvUserCart.Rows)
            {
                bool isChecked = row.Cells["CheckItem"]?.Value is bool b && b;
                if (!isChecked)
                {
                    continue;
                }

                CartItemDB item = row.Tag as CartItemDB;
                if (item == null)
                {
                    continue;
                }

                decimal rowSubtotal = item.UnitPrice * item.Quantity;
                merchandiseCost += rowSubtotal;

                DiscountDB discount = _activeDiscounts.FirstOrDefault(d => d.TargetProductId == item.ProductId);
                if (discount != null)
                {
                    string type = (discount.DiscountType ?? string.Empty).Trim();
                    decimal rowDiscount = 0m;

                    if (string.Equals(type, "Percentage", StringComparison.OrdinalIgnoreCase))
                    {
                        rowDiscount = rowSubtotal * (discount.DiscountValue / 100m);
                    }
                    else if (string.Equals(type, "FixedAmount", StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(type, "Flat", StringComparison.OrdinalIgnoreCase))
                    {
                        // Flat discount per item unit, capped at the row subtotal
                        rowDiscount = Math.Min(rowSubtotal, discount.DiscountValue * item.Quantity);
                    }

                    if (rowDiscount > 0m)
                    {
                        itemDiscountTotal += rowDiscount;
                    }
                }
            }

            decimal shippingCost = dgvUserCart.Rows.Cast<DataGridViewRow>().Any(r => r.Cells["CheckItem"]?.Value is bool c && c)
                ? ShippingCostFee
                : 0m;

            decimal totalPayment = Math.Max(0m, merchandiseCost - itemDiscountTotal + shippingCost);

            // ---> Rename these labels if your Designer names differ
            lblMerchendiseCost.Text = $"₱{merchandiseCost:N2}";
            lblItemDiscount.Text = $"₱{itemDiscountTotal:N2}";
            lblShippingCost.Text = $"₱{shippingCost:N2}";
            lblTotalPayment.Text = $"₱{totalPayment:N2}";
        }

        // =========================================
        // Credit Card Validation Helper
        // =========================================

        private bool IsCreditCardSelected()
        {
            string selected = cbPaymentMethod.SelectedItem?.ToString()?.Trim() ?? string.Empty;
            return selected.IndexOf("Credit", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private bool TryValidateSimulatedCard(out string cardLast4)
        {
            cardLast4 = null;

            if (!IsCreditCardSelected())
            {
                return true;
            }

            // Rename these control names if your Designer names differ
            string cardholder = txtCardholderName.Text?.Trim() ?? string.Empty;
            string digitsOnly = new string((txtCardNumber.Text ?? string.Empty).Where(char.IsDigit).ToArray());
            string cvv = txtCVV.Text?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(cardholder))
            {
                MessageBox.Show("Please enter a cardholder name.", "Simulated Card", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (digitsOnly.Length < 13 || digitsOnly.Length > 19)
            {
                MessageBox.Show("Enter 13 to 19 digits for the simulated card number.", "Simulated Card", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cbExpiryMonth.SelectedItem == null || cbExpiryYear.SelectedItem == null)
            {
                MessageBox.Show("Please select an expiry month and year.", "Simulated Card", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cvv.Length < 3 || cvv.Length > 4 || !cvv.All(char.IsDigit))
            {
                MessageBox.Show("Enter a 3- or 4-digit CVV/CVC.", "Simulated Card", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            cardLast4 = digitsOnly.Substring(digitsOnly.Length - 4);
            return true;
        }

        // ==========================================
        // REMOVE SELECTED ITEMS & SAVE CART
        // ==========================================

        // ==========================================
        // 3. REMOVE SELECTED ITEMS (GRID + CARTDB)
        // ==========================================

        private async void btnRemoveSelected_Click(object sender, EventArgs e) // ---> ADDED
        {
            try
            {
                List<DataGridViewRow> checkedRows = dgvUserCart.Rows
                    .Cast<DataGridViewRow>()
                    .Where(r => r.Cells["CheckItem"]?.Value is bool b && b)
                    .ToList();

                if (checkedRows.Count == 0)
                {
                    MessageBox.Show(
                        "Please check at least one item to remove.",
                        "No Item Selected",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    $"Remove {checkedRows.Count} selected item(s) from your cart?",
                    "Confirm Remove",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes)
                {
                    return;
                }

                List<CartItemDB> itemsToRemove = checkedRows
                    .Select(r => r.Tag as CartItemDB)
                    .Where(i => i != null)
                    .ToList();

                if (_currentCart?.Items != null)
                {
                    foreach (CartItemDB target in itemsToRemove)
                    {
                        _currentCart.Items.Remove(target);
                    }
                }

                _isUpdatingGrid = true;
                try
                {
                    foreach (DataGridViewRow row in checkedRows)
                    {
                        if (row.Cells["Image"]?.Value is System.Drawing.Image img)
                        {
                            row.Cells["Image"].Value = null;
                            img.Dispose();
                        }

                        dgvUserCart.Rows.Remove(row);
                    }
                }
                finally
                {
                    _isUpdatingGrid = false;
                }

                await SaveCartToDatabaseAsync();
                RecalculatePaymentDetails();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error removing selected items: " + ex.Message,
                    "Remove Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async Task SaveCartToDatabaseAsync() // ---> ADDED
        {
            string buyerId = UserSession.CurrentUser?.Id;
            if (string.IsNullOrWhiteSpace(buyerId))
            {
                return;
            }

            if (_currentCart == null)
            {
                _currentCart = new CartDB
                {
                    BuyerId = buyerId,
                    Items = new List<CartItemDB>(),
                    UpdatedAt = DateTime.UtcNow
                };
                await _db.Carts.InsertOneAsync(_currentCart);
                return;
            }

            if (_currentCart.Items == null)
            {
                _currentCart.Items = new List<CartItemDB>();
            }

            _currentCart.UpdatedAt = DateTime.UtcNow;
            await _db.Carts.ReplaceOneAsync(c => c.Id == _currentCart.Id, _currentCart);
        }

        // ==========================================
        // PAYMENT METHOD CONTROLS
        // ==========================================

        // ==========================================
        // 4. PAYMENT METHOD PANEL TOGGLE
        // ==========================================

        private void cbPaymentMethod_SelectedIndexChanged(object sender, EventArgs e) // ---> ADDED
        {
            UpdateCardPaymentVisibility();
        }

        private void UpdateCardPaymentVisibility() // ---> ADDED
        {
            string selected = cbPaymentMethod.SelectedItem?.ToString() ?? string.Empty;
            pnlCardPayment.Visible = selected.IndexOf("Credit", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        // ==========================================
        // IMAGE HELPERS & NAVIGATION
        // ==========================================

        // ==========================================
        // IMAGE HELPERS
        // ==========================================

        private System.Drawing.Image CreateProductThumbnail(ProductDB product)
        {
            if (product == null)
            {
                return null;
            }

            if (product.ImageData != null && product.ImageData.Length > 0)
            {
                try
                {
                    using (MemoryStream ms = new MemoryStream(product.ImageData))
                    using (System.Drawing.Image temp = System.Drawing.Image.FromStream(ms))
                    {
                        return new System.Drawing.Bitmap(temp);
                    }
                }
                catch
                {
                    // Fall back to ImageUrl
                }
            }

            if (!string.IsNullOrWhiteSpace(product.ImageUrl))
            {
                string pathOrUrl = product.ImageUrl.Trim();
                if (File.Exists(pathOrUrl))
                {
                    try
                    {
                        using (System.Drawing.Image temp = System.Drawing.Image.FromFile(pathOrUrl))
                        {
                            return new System.Drawing.Bitmap(temp);
                        }
                    }
                    catch
                    {
                        // Ignore unreadable image file
                    }
                }
            }

            return null;
        }

        private void DisposeExistingRowImages()
        {
            foreach (DataGridViewRow row in dgvUserCart.Rows)
            {
                if (row.Cells["Image"]?.Value is System.Drawing.Image img)
                {
                    row.Cells["Image"].Value = null;
                    img.Dispose();
                }
            }
        }

        // ==========================================
        // NAVIGATION
        // ==========================================

        private void btnReturn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSelectAddress_Click(object sender, EventArgs e)
        {
            using (UserAddress popup = new UserAddress())
            {
                if (popup.ShowDialog(this) == DialogResult.OK)
                {
                    // You can also access popup.SelectedRegion, popup.SelectedProvince,
                    // popup.SelectedCity, and popup.Barangay individually if needed
                    txtUserAddress.Text = popup.FormattedAddress;
                }
            }
        }

        private async void btnSaveAddress_Click(object sender, EventArgs e)
        {
            try
            {
                string userId = UserSession.CurrentUser?.Id;
                if (string.IsNullOrWhiteSpace(userId))
                {
                    MessageBox.Show(
                        "Please log in again to load your saved address.",
                        "Session Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                UserDB userDoc = await _db.Users
                    .Find(u => u.Id == userId)
                    .FirstOrDefaultAsync();

                string savedAddress = userDoc?.Address?.Trim() ?? string.Empty;

                if (string.IsNullOrWhiteSpace(savedAddress))
                {
                    MessageBox.Show(
                        "No saved address found in your profile yet.",
                        "No Saved Address",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                if (UserSession.CurrentUser != null)
                {
                    UserSession.CurrentUser.Address = savedAddress;
                }

                // Replace txtDeliveryAddress with the textbox/label that displays the address in UserCart
                txtUserAddress.Text = savedAddress;

                MessageBox.Show(
                    "Loaded your saved address.",
                    "Address Loaded",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading saved address: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}