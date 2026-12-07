using MiniCapstone_TechStoreApp.DatabaseMongoDB;
using MiniCapstone_TechStoreApp.FormsUI;
using MiniCapstone_TechStoreApp.Helper;
using MiniCapstone_TechStoreApp.Models;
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
    public partial class UserCart : Form
    {
        private const decimal ShippingCostFee = 300.00m; // ---> ADDED: Flat shipping cost
        private const string SearchPlaceholder = "Search";

        private readonly MongoDBConnector _db = new MongoDBConnector();
        private readonly CheckBox _chkSelectAll = new CheckBox();
        private CartDB _currentCart;
        private Dictionary<string, ProductDB> _productsById = new Dictionary<string, ProductDB>();
        private List<DiscountDB> _activeDiscounts = new List<DiscountDB>(); // ---> ADDED: Cached active discounts
        private bool _isUpdatingGrid; // ---> ADDED: Prevents re-entrant cell/check events during refresh
        private bool _isFormattingCardNumber; // ---> ADDED: Prevents re-entrant formatting during TextChanged
        private bool _isSyncingSelectAll;

        // ==========================================
        // FORM INITIALIZATION & SETUP
        // ==========================================

        public UserCart()
        {
            InitializeComponent();
            ConfigureCartGrid();
            InitializePaymentControls();
            ConfigureSearchPlaceholder(txtSearchCart);
            WireUpCartEvents(); // ---> ADDED
            this.Shown += UserCart_Shown;
        }

        private void ConfigureSearchPlaceholder(TextBox textBox)
        {
            if (textBox == null)
            {
                return;
            }

            textBox.ForeColor = Color.Gray;
            textBox.Text = SearchPlaceholder;

            textBox.Enter += (s, e) =>
            {
                if (string.Equals(textBox.Text, SearchPlaceholder, StringComparison.Ordinal))
                {
                    textBox.Text = string.Empty;
                    textBox.ForeColor = Color.Black;
                }
            };

            textBox.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    textBox.Text = SearchPlaceholder;
                    textBox.ForeColor = Color.Gray;
                }
            };
        }

        private static string GetEffectiveSearchText(TextBox textBox)
        {
            string raw = textBox?.Text?.Trim() ?? string.Empty;
            return string.Equals(raw, SearchPlaceholder, StringComparison.OrdinalIgnoreCase)
                ? string.Empty
                : raw;
        }

        private void ConfigureCartGrid()
        {
            dgvUserCart.AllowUserToAddRows = false;
            dgvUserCart.RowHeadersVisible = false;
            dgvUserCart.RowTemplate.Height = 64;

            if (dgvUserCart.Columns["Image"] is DataGridViewImageColumn imgCol)
            {
                imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
            }

            if (dgvUserCart.Columns["ItemID"] != null)
            {
                dgvUserCart.Columns["ItemID"].Visible = false;
            }

            ApplyUnselectedStyleToActionColumn("CheckItem");
            ApplyUnselectedStyleToActionColumn("MinusButton");
            ApplyUnselectedStyleToActionColumn("AddButton");

            InitializeSelectAllHeaderCheckBox();
        }

        private void ApplyUnselectedStyleToActionColumn(string columnName)
        {
            if (dgvUserCart?.Columns.Contains(columnName) == true)
            {
                DataGridViewColumn col = dgvUserCart.Columns[columnName];
                col.DefaultCellStyle.SelectionBackColor = Color.White;
                col.DefaultCellStyle.SelectionForeColor = Color.Black;
            }
        }

        private void InitializeSelectAllHeaderCheckBox()
        {
            if (dgvUserCart == null || _chkSelectAll.Parent == dgvUserCart)
            {
                return;
            }

            _chkSelectAll.Size = new Size(15, 15);
            _chkSelectAll.BackColor = Color.Transparent;
            _chkSelectAll.Cursor = Cursors.Hand;
            _chkSelectAll.CheckedChanged += chkSelectAll_CheckedChanged;

            dgvUserCart.Controls.Add(_chkSelectAll);
            dgvUserCart.ColumnWidthChanged += (s, e) => PositionSelectAllHeaderCheckBox();
            dgvUserCart.Scroll += (s, e) => PositionSelectAllHeaderCheckBox();
            dgvUserCart.SizeChanged += (s, e) => PositionSelectAllHeaderCheckBox();
            dgvUserCart.DataBindingComplete += (s, e) => PositionSelectAllHeaderCheckBox();

            PositionSelectAllHeaderCheckBox();
        }

        private void PositionSelectAllHeaderCheckBox()
        {
            if (dgvUserCart == null)
            {
                return;
            }

            if (!dgvUserCart.Columns.Contains("CheckItem"))
            {
                _chkSelectAll.Visible = false;
                return;
            }

            int colIndex = dgvUserCart.Columns["CheckItem"].Index;
            Rectangle headerRect = dgvUserCart.GetCellDisplayRectangle(colIndex, -1, true);

            if (headerRect.Width <= 0 || headerRect.Height <= 0)
            {
                _chkSelectAll.Visible = false;
                return;
            }

            _chkSelectAll.Visible = true;
            _chkSelectAll.Location = new Point(
                headerRect.X + (headerRect.Width - _chkSelectAll.Width) / 2,
                headerRect.Y + (headerRect.Height - _chkSelectAll.Height) / 2);
        }

        private void chkSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            if (_isSyncingSelectAll || _isUpdatingGrid || dgvUserCart == null || !dgvUserCart.Columns.Contains("CheckItem"))
            {
                return;
            }

            _isUpdatingGrid = true;
            try
            {
                bool targetState = _chkSelectAll.Checked;
                foreach (DataGridViewRow row in dgvUserCart.Rows)
                {
                    if (row.IsNewRow || !row.Visible)
                    {
                        continue;
                    }

                    if (row.Cells["CheckItem"] is DataGridViewCheckBoxCell)
                    {
                        row.Cells["CheckItem"].Value = targetState;
                    }
                }
            }
            finally
            {
                _isUpdatingGrid = false;
            }

            RecalculatePaymentDetails();
        }

        private void SyncSelectAllHeaderCheckBoxState()
        {
            if (_isSyncingSelectAll || dgvUserCart == null || !dgvUserCart.Columns.Contains("CheckItem"))
            {
                return;
            }

            List<DataGridViewRow> visibleRows = dgvUserCart.Rows
                .Cast<DataGridViewRow>()
                .Where(r => !r.IsNewRow && r.Visible)
                .ToList();

            _isSyncingSelectAll = true;
            try
            {
                if (visibleRows.Count == 0)
                {
                    _chkSelectAll.Checked = false;
                    return;
                }

                _chkSelectAll.Checked = visibleRows.All(r =>
                    r.Cells["CheckItem"]?.Value is bool b && b);
            }
            finally
            {
                _isSyncingSelectAll = false;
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

            if (txtCardNumber != null)
            {
                txtCardNumber.MaxLength = 22; // 19 digits + up to 3 spaces
            }

            if (txtCVV != null)
            {
                txtCVV.MaxLength = 4;
            }

            UpdateCardPaymentVisibility(); // ---> ADDED
        }

        private void WireUpCartEvents() // ---> ADDED
        {
            dgvUserCart.CellContentClick -= dgvUserCart_CellContentClick;
            dgvUserCart.CellContentClick += dgvUserCart_CellContentClick;
            dgvUserCart.CellMouseClick -= dgvUserCart_CellMouseClick;
            dgvUserCart.CellMouseClick += dgvUserCart_CellMouseClick;
            dgvUserCart.CurrentCellDirtyStateChanged -= dgvUserCart_CurrentCellDirtyStateChanged;
            dgvUserCart.CurrentCellDirtyStateChanged += dgvUserCart_CurrentCellDirtyStateChanged;
            dgvUserCart.CellValueChanged -= dgvUserCart_CellValueChanged;
            dgvUserCart.CellValueChanged += dgvUserCart_CellValueChanged;
            cbPaymentMethod.SelectedIndexChanged += cbPaymentMethod_SelectedIndexChanged;
            btnRemove.Click += btnRemoveSelected_Click; // ---> Rename if your Remove Selected button has another name
            btnOrder.Click += btnOrder_Click; // ---> Rename if your Order button has another name
            txtSearchCart.TextChanged += txtSearchCart_TextChanged;

            if (txtCardNumber != null)
            {
                txtCardNumber.KeyPress -= txtCardNumber_KeyPress;
                txtCardNumber.KeyPress += txtCardNumber_KeyPress;
                txtCardNumber.TextChanged -= txtCardNumber_TextChanged;
                txtCardNumber.TextChanged += txtCardNumber_TextChanged;
            }

            if (txtCVV != null)
            {
                txtCVV.KeyPress -= txtDigitsOnly_KeyPress;
                txtCVV.KeyPress += txtDigitsOnly_KeyPress;
            }
        }

        // ==========================================
        // CART LOADING & DATABASE RETRIEVAL
        // ==========================================

        private async void UserCart_Shown(object sender, EventArgs e)
        {
            PositionSelectAllHeaderCheckBox();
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
                    SyncSelectAllHeaderCheckBoxState();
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

        private async Task LoadActiveDiscountsAsync(List<string> productIds)
        {
            if (productIds == null || productIds.Count == 0)
            {
                _activeDiscounts = new List<DiscountDB>();
                return;
            }

            DateTime now = DateTime.UtcNow;

            // Find discounts containing at least one of the requested products
            List<DiscountDB> candidates = await _db.Discounts
                .Find(d => d.IsActive &&
                    d.DiscountedProducts.Any(p => productIds.Contains(p.ProductID)))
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
                    decimal itemSubtotal = item.UnitPrice * item.Quantity;

                    int rowIndex = dgvUserCart.Rows.Add(
                        false,                   // Check Item
                        thumbnail,               // Image
                        item.ProductName,        // Item Name
                        $"₱{item.UnitPrice:N2}",  // Item Price
                        "-",                     // MinusButton
                        item.Quantity,           // ItemQuantity (QTY)
                        "+",                     // AddButton
                        $"₱{itemSubtotal:N2}",   // Subtotal
                        item.ProductId           // ItemID (hidden)
                    );

                    dgvUserCart.Rows[rowIndex].Tag = item;
                }
            }
            finally
            {
                _isUpdatingGrid = false; // ---> ADDED
            }

            SyncSelectAllHeaderCheckBoxState();
            PositionSelectAllHeaderCheckBox();
        }

        private void txtSearchCart_TextChanged(object sender, EventArgs e)
        {
            FilterCartGrid(GetEffectiveSearchText(txtSearchCart));
        }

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

            SyncSelectAllHeaderCheckBoxState();
            PositionSelectAllHeaderCheckBox();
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
        // 1. PLUS / MINUS QUANTITY & CHECKBOX UPDATES
        // ==========================================

        private async void dgvUserCart_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (_isUpdatingGrid || e.RowIndex < 0 || e.ColumnIndex < 0 || dgvUserCart == null)
            {
                return;
            }

            string colName = dgvUserCart.Columns[e.ColumnIndex].Name;
            DataGridViewRow row = dgvUserCart.Rows[e.RowIndex];
            if (row.IsNewRow)
            {
                return;
            }

            if (colName == "CheckItem" && row.Cells["CheckItem"] is DataGridViewCheckBoxCell)
            {
                Rectangle cellRect = dgvUserCart.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
                Rectangle boxRect = new Rectangle(
                    cellRect.X + (cellRect.Width - 18) / 2,
                    cellRect.Y + (cellRect.Height - 18) / 2,
                    18,
                    18);

                if (boxRect.Contains(e.Location))
                {
                    return;
                }

                bool current = row.Cells["CheckItem"]?.Value is bool b && b;
                _isUpdatingGrid = true;
                try
                {
                    row.Cells["CheckItem"].Value = !current;
                    dgvUserCart.EndEdit();
                }
                finally
                {
                    _isUpdatingGrid = false;
                }

                SyncSelectAllHeaderCheckBoxState();
                RecalculatePaymentDetails();
                return;
            }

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
                dgvUserCart.ClearSelection();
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
                dgvUserCart.ClearSelection();
            }
        }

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
                SyncSelectAllHeaderCheckBoxState();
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
            decimal itemSubtotal = item.UnitPrice * item.Quantity;
            row.Cells["ItemQuantity"].Value = item.Quantity;
            row.Cells["ItemSubtotal"].Value = $"₱{itemSubtotal:N2}";
        }

        // ==========================================
        // 2. AUTOMATIC PAYMENT DETAILS CALCULATION
        // ==========================================

        private void RecalculatePaymentDetails()
        {
            decimal merchandiseCost = 0m;
            decimal itemDiscountTotal = 0m;

            foreach (DataGridViewRow row in dgvUserCart.Rows)
            {
                bool isChecked = row.Cells["CheckItem"]?.Value is bool b && b;

                if (!isChecked)
                    continue;

                CartItemDB item = row.Tag as CartItemDB;

                if (item == null)
                    continue;

                decimal rowSubtotal = item.UnitPrice * item.Quantity;
                merchandiseCost += rowSubtotal;

                // Find an active discount that includes this product
                DiscountDB discount = _activeDiscounts.FirstOrDefault(d =>
                    d.DiscountedProducts != null &&
                    d.DiscountedProducts.Any(p =>
                        p.ProductID == item.ProductId));

                if (discount == null)
                    continue;

                string type = (discount.DiscountType ?? string.Empty).Trim();
                decimal rowDiscount = 0m;

                if (string.Equals(type, "Percentage",
                    StringComparison.OrdinalIgnoreCase))
                {
                    rowDiscount = rowSubtotal * (discount.DiscountValue / 100m);
                }
                else if (string.Equals(type, "FixedAmount",
                    StringComparison.OrdinalIgnoreCase) ||
                         string.Equals(type, "Flat",
                    StringComparison.OrdinalIgnoreCase))
                {
                    // Fixed discount per unit, capped at row subtotal
                    rowDiscount = Math.Min(
                        rowSubtotal,
                        discount.DiscountValue * item.Quantity);
                }

                if (rowDiscount > 0m)
                    itemDiscountTotal += rowDiscount;
            }

            // Shipping is charged only when at least one item is selected
            bool hasSelectedItems = dgvUserCart.Rows
                .Cast<DataGridViewRow>()
                .Any(r => r.Cells["CheckItem"]?.Value is bool c && c);

            decimal shippingCost = hasSelectedItems ? ShippingCostFee : 0m;

            decimal totalPayment = Math.Max(
                0m,
                merchandiseCost - itemDiscountTotal + shippingCost);

            // Update payment summary
            lblMerchendiseCost.Text = $"₱{merchandiseCost:N2}";
            lblItemDiscount.Text = $"₱{itemDiscountTotal:N2}";
            lblShippingCost.Text = $"₱{shippingCost:N2}";
            lblTotalPayment.Text = $"₱{totalPayment:N2}";
        }

        // =========================================
        // Credit Card Formatting & Validation Helper
        // =========================================

        private void txtDigitsOnly_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtCardNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtCardNumber_TextChanged(object sender, EventArgs e)
        {
            if (_isFormattingCardNumber || txtCardNumber == null)
            {
                return;
            }

            _isFormattingCardNumber = true;
            try
            {
                string raw = txtCardNumber.Text ?? string.Empty;
                int selectionStart = Math.Max(0, Math.Min(txtCardNumber.SelectionStart, raw.Length));

                int digitsBeforeCaret = raw.Take(selectionStart).Count(char.IsDigit);
                string digitsOnly = new string(raw.Where(char.IsDigit).Take(19).ToArray());

                string formatted = FormatCardNumberGroups(digitsOnly);
                if (string.Equals(raw, formatted, StringComparison.Ordinal))
                {
                    return;
                }

                txtCardNumber.Text = formatted;

                int newCaretPos = 0;
                int seenDigits = 0;
                while (newCaretPos < formatted.Length && seenDigits < digitsBeforeCaret)
                {
                    if (char.IsDigit(formatted[newCaretPos]))
                    {
                        seenDigits++;
                    }
                    newCaretPos++;
                }

                if (newCaretPos < formatted.Length && formatted[newCaretPos] == ' ' && digitsBeforeCaret > 0)
                {
                    newCaretPos++;
                }

                txtCardNumber.SelectionStart = Math.Min(newCaretPos, formatted.Length);
                txtCardNumber.SelectionLength = 0;
            }
            finally
            {
                _isFormattingCardNumber = false;
            }
        }

        private static string FormatCardNumberGroups(string digitsOnly)
        {
            if (string.IsNullOrEmpty(digitsOnly))
            {
                return string.Empty;
            }

            List<string> groups = new List<string>();
            for (int i = 0; i < digitsOnly.Length; i += 4)
            {
                int len = Math.Min(4, digitsOnly.Length - i);
                groups.Add(digitsOnly.Substring(i, len));
            }

            return string.Join(" ", groups);
        }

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
                txtCardholderName.Focus();
                return false;
            }

            if (digitsOnly.Length < 13 || digitsOnly.Length > 19)
            {
                MessageBox.Show("Enter 13 to 19 digits for the simulated card number.", "Simulated Card", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCardNumber.Focus();
                return false;
            }

            if (cbExpiryMonth.SelectedItem == null || cbExpiryYear.SelectedItem == null ||
                !int.TryParse(cbExpiryMonth.SelectedItem.ToString(), out int expMonth) ||
                !int.TryParse(cbExpiryYear.SelectedItem.ToString(), out int expYear2Digit))
            {
                MessageBox.Show("Please select a valid expiry month and year.", "Simulated Card", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            int currentYear2Digit = DateTime.Now.Year % 100;
            int currentMonth = DateTime.Now.Month;
            if (expYear2Digit < currentYear2Digit || (expYear2Digit == currentYear2Digit && expMonth < currentMonth))
            {
                MessageBox.Show("The simulated card expiry date has passed.", "Simulated Card", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbExpiryMonth.Focus();
                return false;
            }

            if (cvv.Length < 3 || cvv.Length > 4 || !cvv.All(char.IsDigit))
            {
                MessageBox.Show("Enter a 3- or 4-digit CVV/CVC.", "Simulated Card", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCVV.Focus();
                return false;
            }

            cardLast4 = digitsOnly.Substring(digitsOnly.Length - 4);
            return true;
        }

        private void ClearSimulatedCardFields()
        {
            if (txtCardholderName != null)
            {
                txtCardholderName.Text = string.Empty;
            }

            if (txtCardNumber != null)
            {
                txtCardNumber.Text = string.Empty;
            }

            if (txtCVV != null)
            {
                txtCVV.Text = string.Empty;
            }

            if (cbExpiryMonth != null && cbExpiryMonth.Items.Count > 0)
            {
                cbExpiryMonth.SelectedIndex = 0;
            }

            if (cbExpiryYear != null && cbExpiryYear.Items.Count > 0)
            {
                cbExpiryYear.SelectedIndex = 0;
            }
        }

        // ==========================================
        // ORDER SIMULATION & MONGODB PERSISTENCE
        // ==========================================

        private async void btnOrder_Click(object sender, EventArgs e)
        {
            try
            {
                string buyerId = UserSession.CurrentUser?.Id;
                if (string.IsNullOrWhiteSpace(buyerId))
                {
                    MessageBox.Show(
                        "Please log in again before placing an order.",
                        "Session Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                string shippingAddress = txtUserAddress.Text?.Trim() ?? string.Empty;
                if (string.IsNullOrWhiteSpace(shippingAddress))
                {
                    MessageBox.Show(
                        "Please enter or select a delivery address before placing your order.",
                        "Delivery Address Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtUserAddress.Focus();
                    return;
                }

                List<DataGridViewRow> checkedRows = dgvUserCart.Rows
                    .Cast<DataGridViewRow>()
                    .Where(r => !r.IsNewRow && r.Cells["CheckItem"]?.Value is bool b && b)
                    .ToList();

                if (checkedRows.Count == 0)
                {
                    MessageBox.Show(
                        "Please select at least one item in your cart to place an order.",
                        "No Items Selected",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                string paymentMethod = cbPaymentMethod.SelectedItem?.ToString()?.Trim() ?? "Cash on Delivery";
                if (!TryValidateSimulatedCard(out string cardLast4))
                {
                    return;
                }

                List<OrderItemDB> orderItems = new List<OrderItemDB>();
                decimal subtotal = 0m;
                decimal discountAmount = 0m;
                DiscountSnapshotDB appliedDiscountSnapshot = null;
                DiscountDB appliedDiscountDoc = null;

                foreach (DataGridViewRow row in checkedRows)
                {
                    CartItemDB cartItem = row.Tag as CartItemDB;
                    if (cartItem == null)
                    {
                        continue;
                    }

                    _productsById.TryGetValue(cartItem.ProductId ?? string.Empty, out ProductDB product);
                    int availableStock = product?.StockQuantity ?? 0;

                    if (product == null || !product.IsActive || availableStock < cartItem.Quantity)
                    {
                        MessageBox.Show(
                            $"Insufficient stock for \"{cartItem.ProductName}\" (Available: {availableStock}, Requested: {cartItem.Quantity}).",
                            "Stock Unavailable",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    decimal unitPrice = product.Price > 0m ? product.Price : cartItem.UnitPrice;
                    decimal lineTotal = unitPrice * cartItem.Quantity;
                    subtotal += lineTotal;

                    decimal itemDiscount = 0m;
                    DiscountDB discount = _activeDiscounts.FirstOrDefault(d =>
                        d.DiscountedProducts != null &&
                        d.DiscountedProducts.Any(p =>
                            p.ProductID == cartItem.ProductId));
                    if (discount != null)
                    {
                        string type = (discount.DiscountType ?? string.Empty).Trim();
                        if (string.Equals(type, "Percentage", StringComparison.OrdinalIgnoreCase))
                        {
                            itemDiscount = lineTotal * (discount.DiscountValue / 100m);
                        }
                        else if (string.Equals(type, "FixedAmount", StringComparison.OrdinalIgnoreCase) ||
                                 string.Equals(type, "Flat", StringComparison.OrdinalIgnoreCase))
                        {
                            itemDiscount = Math.Min(lineTotal, discount.DiscountValue * cartItem.Quantity);
                        }

                        if (itemDiscount > 0m)
                        {
                            discountAmount += itemDiscount;
                            if (appliedDiscountSnapshot == null)
                            {
                                appliedDiscountDoc = discount;
                                appliedDiscountSnapshot = new DiscountSnapshotDB
                                {
                                    DiscountId = discount.Id,
                                    DiscountName = discount.DiscountName,
                                    DiscountType = discount.DiscountType,
                                    DiscountValue = discount.DiscountValue,
                                    AppliedAmount = itemDiscount
                                };
                            }
                            else
                            {
                                appliedDiscountSnapshot.AppliedAmount += itemDiscount;
                            }
                        }
                    }

                    orderItems.Add(new OrderItemDB
                    {
                        ProductId = product.Id,
                        ProductName = product.ProductName,
                        SKU = product.SKU,
                        Category = product.Category,
                        Brand = product.Brand,
                        Specifications = product.Specifications,
                        Quantity = cartItem.Quantity,
                        UnitPrice = unitPrice,
                        LineTotal = lineTotal
                    });
                }

                if (orderItems.Count == 0)
                {
                    return;
                }

                decimal shippingFee = ShippingCostFee;
                decimal totalAmount = Math.Max(0m, subtotal - discountAmount + shippingFee);
                DateTime now = DateTime.UtcNow;
                bool isCard = IsCreditCardSelected();

                string formattedPaymentMethod = isCard && !string.IsNullOrWhiteSpace(cardLast4)
                    ? $"Credit Card (**** {cardLast4})"
                    : paymentMethod;

                OrderDB newOrder = new OrderDB
                {
                    OrderNumber = $"ORD-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString("N").Substring(0, 6).ToUpperInvariant()}",
                    BuyerId = buyerId,
                    ShippingAddress = shippingAddress,
                    ShippingFee = shippingFee,
                    Items = orderItems,
                    Subtotal = subtotal,
                    DiscountAmount = discountAmount,
                    TotalAmount = totalAmount,
                    DiscountSnapshot = appliedDiscountSnapshot,
                    PaymentMethod = formattedPaymentMethod,
                    PaymentStatus = isCard ? "Paid (Simulated)" : "Pending",
                    OrderStatus = "Pending",
                    CreatedAt = now,
                    UpdatedAt = now
                };

                btnOrder.Enabled = false;
                this.Cursor = Cursors.WaitCursor;

                try
                {
                    await _db.Orders.InsertOneAsync(newOrder);

                    foreach (OrderItemDB orderedItem in orderItems)
                    {
                        var prodFilter = Builders<ProductDB>.Filter.Eq(p => p.Id, orderedItem.ProductId);
                        var prodUpdate = Builders<ProductDB>.Update
                            .Inc(p => p.StockQuantity, -orderedItem.Quantity)
                            .Set(p => p.UpdatedAt, now);
                        await _db.Products.UpdateOneAsync(prodFilter, prodUpdate);
                    }

                    if (appliedDiscountDoc != null && !string.IsNullOrWhiteSpace(appliedDiscountDoc.Id))
                    {
                        var discFilter = Builders<DiscountDB>.Filter.Eq(d => d.Id, appliedDiscountDoc.Id);
                        var discUpdate = Builders<DiscountDB>.Update.Inc(d => d.UsageCount, 1);
                        await _db.Discounts.UpdateOneAsync(discFilter, discUpdate);
                    }

                    if (_currentCart?.Items != null)
                    {
                        HashSet<string> orderedProductIds = orderItems
                            .Select(i => i.ProductId)
                            .Where(id => !string.IsNullOrWhiteSpace(id))
                            .ToHashSet();

                        _currentCart.Items.RemoveAll(i => !string.IsNullOrWhiteSpace(i.ProductId) && orderedProductIds.Contains(i.ProductId));
                        await SaveCartToDatabaseAsync();
                    }

                    ClearSimulatedCardFields();

                    OrderReceiptPdfHelper.OfferSaveAndOpenReceipt(
                        this,
                        newOrder,
                        UserSession.CurrentUser?.Username,
                        UserSession.CurrentUser?.Email);

                    await LoadCartAsync();
                }
                finally
                {
                    btnOrder.Enabled = true;
                    this.Cursor = Cursors.Default;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error placing order: " + ex.Message,
                    "Checkout Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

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
                SyncSelectAllHeaderCheckBoxState();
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