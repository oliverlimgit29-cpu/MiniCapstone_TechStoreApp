using MiniCapstone_TechStoreApp.DatabaseMongoDB;
using MiniCapstone_TechStoreApp.Helper;
using MiniCapstone_TechStoreApp.Models;
using MiniCapstone_TechStoreApp.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniCapstone_TechStoreApp.FormsUI
{
    public partial class AdminDiscountContent : Form
    {
        private readonly AdminDiscountService discountService;
        private readonly ServiceHelper services;

        private const string NamePlaceholder = "Enter discount name";
        private const string ValuePlaceholder = "Enter discount value";

        private bool isLoading = false;
        private bool isUpdatingCheckboxes = false;

        private readonly HashSet<string> selectedProductIds = new HashSet<string>();
        private readonly HashSet<string> selectedDiscountIds = new HashSet<string>();

        private List<ProductDB> currentProducts = new List<ProductDB>();
        private List<DiscountDB> currentDiscounts = new List<DiscountDB>();

        private string productSortColumn = nameof(ProductDB.ProductName);
        private SortOrder productSortOrder = SortOrder.None;

        private string discountSortColumn = nameof(DiscountDB.DiscountName);
        private SortOrder discountSortOrder = SortOrder.None;

        private string generatedDiscountID;

        public AdminDiscountContent()
        {
            InitializeComponent();

            // Designer-compatible constructor.
        }

        public AdminDiscountContent(ServiceHelper services)
        {
            InitializeComponent();
            this.services = services;
            discountService = services.AdminDiscountService;

            ConfigureForm();
        }

        private bool IsFormOrGridDisposed()
        {
            return IsDisposed ||
                   Disposing ||
                   (dgvProducts != null && (dgvProducts.IsDisposed || dgvProducts.Disposing)) ||
                   (dgvDiscounts != null && (dgvDiscounts.IsDisposed || dgvDiscounts.Disposing));
        }

        private async Task<string> GenerateDiscountIDAsync()
        {
            if (IsFormOrGridDisposed() || discountService == null)
                return null;

            if (string.IsNullOrWhiteSpace(generatedDiscountID))
            {
                generatedDiscountID = await discountService.GenerateDiscountIDAsync();
            }

            if (!IsFormOrGridDisposed() &&
                lblDiscountID != null &&
                !lblDiscountID.IsDisposed &&
                !string.IsNullOrWhiteSpace(generatedDiscountID))
            {
                lblDiscountID.Text = generatedDiscountID;
            }

            return generatedDiscountID;
        }



        private void ConfigureForm()
        {
            ConfigurePlaceholders();
            ConfigureComboBoxes();
            ConfigureProductGrid();
            ConfigureDiscountGrid();

            // Button events.
            btnAdd.Click += btnAdd_Click;
            btnClear.Click += btnClear_Click;
            btnDelete.Click += btnDelete_Click;

            // Filter events.
            cmbCategory.SelectedIndexChanged += FilterProducts;
            cmbBrand.SelectedIndexChanged += FilterProducts;

            chkSelectAllProducts.CheckedChanged += chkSelectAllProducts_CheckedChanged;
            chkSelectAllDiscounts.CheckedChanged += chkSelectAllDiscounts_CheckedChanged;

            // Product DataGridView.
            dgvProducts.CurrentCellDirtyStateChanged += dgvProducts_CurrentCellDirtyStateChanged;
            dgvProducts.CellValueChanged += dgvProducts_CellValueChanged;
            dgvProducts.ColumnHeaderMouseClick += dgvProducts_ColumnHeaderMouseClick;

            // Discount DataGridView.
            dgvDiscounts.CurrentCellDirtyStateChanged += dgvDiscounts_CurrentCellDirtyStateChanged;
            dgvDiscounts.CellValueChanged += dgvDiscounts_CellValueChanged;
            dgvDiscounts.ColumnHeaderMouseClick += dgvDiscounts_ColumnHeaderMouseClick;

            nudUsageLimit.KeyPress += nudUsageLimit_KeyPress;
            nudUsageLimit.KeyDown += nudUsageLimit_KeyDown;
            nudUsageLimit.Leave += nudUsageLimit_Leave;

            txtDiscountValue.KeyPress += txtDiscountValue_KeyPress;
            txtDiscountValue.Leave += (s, e) => ValidateDiscountValueInput();

            cmbDiscountType.SelectedIndexChanged += (s, e) =>
            {
                ValidateDiscountValueInput();
            };
        }

        private void ConfigureComboBoxes()
        {
            cmbDiscountType.Items.Clear();
            cmbDiscountType.Items.Add("Percentage");
            cmbDiscountType.Items.Add("FixedAmount");
            cmbDiscountType.SelectedIndex = 0;

            cmbCategory.Items.Clear();
            cmbCategory.Items.Add("All Categories");
            cmbCategory.Items.AddRange(new object[]
            {
                "Mouse", "Phone", "Keyboard",
                "Laptop", "Desktop", "Monitor"
            });
            cmbCategory.SelectedIndex = 0;

            cmbBrand.Items.Clear();
            cmbBrand.Items.Add("All Brands");
            cmbBrand.Items.AddRange(new object[]
            {
                "Apple", "Lenovo", "Asus",
                "Xiaomi", "Huawei", "Samsung"
            });
            cmbBrand.SelectedIndex = 0;
        }

        private void ConfigurePlaceholders()
        {
            SetPlaceholder(txtDiscountName, NamePlaceholder);
            SetPlaceholder(txtDiscountValue, ValuePlaceholder);
        }

        private void SetPlaceholder(TextBox textBox, string placeholder)
        {
            textBox.Text = placeholder;
            textBox.ForeColor = Color.Gray;

            textBox.Enter += (sender, e) =>
            {
                if (textBox.Text == placeholder)
                {
                    textBox.Text = "";
                    textBox.ForeColor = Color.Black;
                }
            };

            textBox.Leave += (sender, e) =>
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    textBox.Text = placeholder;
                    textBox.ForeColor = Color.Gray;
                }
            };
        }

        private bool IsPlaceholder(TextBox textBox, string placeholder)
        {
            return string.IsNullOrWhiteSpace(textBox.Text) ||
                   textBox.Text == placeholder;
        }

        private void ConfigureProductGrid()
        {
            dgvProducts.Columns.Clear();

            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.AllowUserToOrderColumns = true;
            dgvProducts.ReadOnly = false;
            dgvProducts.MultiSelect = false;
            dgvProducts.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.RowHeadersVisible = false;

            dgvProducts.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "Select",
                HeaderText = "",
                Width = 35,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                ReadOnly = false,
                Frozen = true,
            });

            AddProductColumn("ProductName", "Product Name");
            AddProductColumn("SKU", "SKU");
            AddProductColumn("Category", "Category");
            AddProductColumn("Brand", "Brand");
            AddProductColumn("Price", "Price");
            AddProductColumn("StockQuantity", "Stock");

            dgvProducts.Columns["Price"].DefaultCellStyle.Format = "N2";
            dgvProducts.Columns["Select"].ReadOnly = false;

            dgvProducts.CellContentClick += dgvProducts_CellContentClick;
        }

        private void AddProductColumn(string property, string header)
        {
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = property,
                HeaderText = header,
                DataPropertyName = property,
                SortMode = DataGridViewColumnSortMode.Programmatic,
                ReadOnly = true,
            });
        }

        private void ConfigureDiscountGrid()
        {
            dgvDiscounts.Columns.Clear();

            dgvDiscounts.AllowUserToAddRows = false;
            dgvDiscounts.AllowUserToDeleteRows = false;
            dgvDiscounts.AllowUserToOrderColumns = true;
            dgvDiscounts.ReadOnly = false;
            dgvDiscounts.MultiSelect = false;
            dgvDiscounts.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvDiscounts.AutoGenerateColumns = false;
            dgvDiscounts.RowHeadersVisible = false;

            dgvDiscounts.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "Select",
                HeaderText = "",
                Width = 35,
                ReadOnly = false,
                Frozen = true,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });

            AddDiscountColumn("DiscountID", "Discount ID");
            AddDiscountColumn("DiscountName", "Discount Name");
            AddDiscountColumn("DiscountType", "Type");
            AddDiscountColumn("DiscountValue", "Value");
            AddDiscountColumn("StartAt", "Start Date");
            AddDiscountColumn("EndAt", "End Date");
            AddDiscountColumn("UsageLimit", "Usage Limit");
            AddDiscountColumn("UsageCount", "Used");

            AddDiscountedProductsColumn();

            dgvDiscounts.CellContentClick += dgvDiscounts_CellContentClick;
        }

        private void AddDiscountColumn(string property, string header)
        {
            dgvDiscounts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = property,
                HeaderText = header,
                DataPropertyName = property,
                ReadOnly = true,
                Frozen = false,
                SortMode = DataGridViewColumnSortMode.Programmatic
            });
        }

        private void AddDiscountedProductsColumn()
        {
            DataGridViewComboBoxColumn productsColumn =
                new DataGridViewComboBoxColumn();

            productsColumn.Name = "DiscountedProducts";
            productsColumn.HeaderText = "Discounted Products";
            productsColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            productsColumn.DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton;
            productsColumn.FlatStyle = FlatStyle.Flat;
            productsColumn.ReadOnly = false;
            productsColumn.Width = 180;

            dgvDiscounts.Columns.Add(productsColumn);
        }

        private async void AdminDiscountContent_Load(object sender, EventArgs e)
        {
            if (discountService == null || IsFormOrGridDisposed())
                return;
            await GenerateDiscountIDAsync();
            await RefreshGridsAsync();
        }

        private async Task RefreshGridsAsync()
        {
            if (isLoading || IsFormOrGridDisposed())
                return;

            isLoading = true;

            try
            {
                await LoadDiscountsAsync();
                await LoadProductsAsync();

                await GenerateDiscountIDAsync();
                //lblDiscountID.Text = "ID";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load discount data.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                isLoading = false;
            }
        }

        private async Task LoadProductsAsync()
        {
            if (IsFormOrGridDisposed())
                return;

            if (loadingIndicatorProduct != null && !loadingIndicatorProduct.IsDisposed)
                loadingIndicatorProduct.Visible = true;

            string category =
                cmbCategory.SelectedIndex > 0
                ? cmbCategory.SelectedItem.ToString()
                : null;

            string brand =
                cmbBrand.SelectedIndex > 0
                ? cmbBrand.SelectedItem.ToString()
                : null;

            // Ensure active discounts are available to check against.
            if (currentDiscounts == null || currentDiscounts.Count == 0)
            {
                List<DiscountDB> discounts =
                    await discountService.GetActiveDiscountsAsync()
                    ?? new List<DiscountDB>();

                if (IsFormOrGridDisposed())
                    return;

                currentDiscounts = discounts;
            }

            List<ProductDB> eligibleProducts =
                await discountService.GetEligibleProductsAsync(category, brand)
                ?? new List<ProductDB>();

            if (IsFormOrGridDisposed())
                return;

            GetDiscountedProductKeys(
                currentDiscounts,
                out HashSet<string> discountedIds,
                out HashSet<string> discountedSkus);

            currentProducts = eligibleProducts
                .Where(p =>
                {
                    bool hasDiscountById = !string.IsNullOrWhiteSpace(p.Id) &&
                                           discountedIds.Contains(p.Id.Trim());
                    bool hasDiscountBySku = !string.IsNullOrWhiteSpace(p.SKU) &&
                                            discountedSkus.Contains(p.SKU.Trim());
                    return !hasDiscountById && !hasDiscountBySku;
                })
                .ToList();

            // Remove any IDs that are no longer available for selection.
            HashSet<string> visibleIds = currentProducts
                .Where(p => !string.IsNullOrWhiteSpace(p.Id))
                .Select(p => p.Id)
                .ToHashSet();

            selectedProductIds.RemoveWhere(id => !visibleIds.Contains(id));

            BindProductsGrid();

            if (loadingIndicatorProduct != null && !loadingIndicatorProduct.IsDisposed)
                loadingIndicatorProduct.Visible = false;
        }

        private async Task LoadDiscountsAsync()
        {
            if (IsFormOrGridDisposed())
                return;

            loadingIndicatorDiscount.Visible = true;

            currentDiscounts = await discountService.GetActiveDiscountsAsync()
                ?? new List<DiscountDB>();

            if (IsFormOrGridDisposed())
                return;

            BindDiscountsGrid();

            loadingIndicatorDiscount.Visible = false;
        }

        private void BindProductsGrid()
        {
            List<ProductDB> sorted = SortList(
                currentProducts,
                productSortColumn,
                productSortOrder);

            dgvProducts.DataSource = null;
            dgvProducts.DataSource = sorted;

            UpdateSortGlyphs(dgvProducts, productSortColumn, productSortOrder);
            RestoreCheckedProducts();
        }

        private void BindDiscountsGrid()
        {
            List<DiscountDB> sorted = SortList(
                currentDiscounts,
                discountSortColumn,
                discountSortOrder);

            dgvDiscounts.DataSource = null;
            dgvDiscounts.DataSource = sorted;

            foreach (DataGridViewRow row in dgvDiscounts.Rows)
            {
                DiscountDB discount = row.DataBoundItem as DiscountDB;

                if (discount == null)
                    continue;

                List<DiscountItemDB> products =
                    discount.DiscountedProducts ?? new List<DiscountItemDB>();

                DataGridViewComboBoxCell cell =
                    row.Cells["DiscountedProducts"] as DataGridViewComboBoxCell;

                if (cell == null)
                    continue;

                cell.DataSource = products;
                cell.DisplayMember = "ProductName";
                cell.ValueMember = "ProductName";

                if (products.Count > 0)
                {
                    cell.Value = products[0].ProductName;
                }
            }

            UpdateSortGlyphs(dgvDiscounts, discountSortColumn, discountSortOrder);
            RestoreCheckedDiscounts();
        }

        private List<T> SortList<T>(
            List<T> items,
            string sortColumn,
            SortOrder sortOrder)
        {
            if (items == null || items.Count == 0 ||
                string.IsNullOrEmpty(sortColumn) ||
                sortOrder == SortOrder.None)
            {
                return items ?? new List<T>();
            }

            PropertyDescriptor prop = TypeDescriptor.GetProperties(typeof(T))
                .Find(sortColumn, ignoreCase: true);

            if (prop == null)
                return items;

            return sortOrder == SortOrder.Descending
                ? items.OrderByDescending(x => prop.GetValue(x)).ToList()
                : items.OrderBy(x => prop.GetValue(x)).ToList();
        }

        private void UpdateSortGlyphs(
            DataGridView dgv,
            string activeColumn,
            SortOrder sortOrder)
        {
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                if (string.IsNullOrEmpty(col.DataPropertyName))
                {
                    col.HeaderCell.SortGlyphDirection = SortOrder.None;
                    continue;
                }

                col.HeaderCell.SortGlyphDirection =
                    string.Equals(col.DataPropertyName, activeColumn, StringComparison.OrdinalIgnoreCase)
                        ? sortOrder
                        : SortOrder.None;
            }
        }

        private void dgvProducts_ColumnHeaderMouseClick(
            object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex < 0)
                return;

            DataGridViewColumn col = dgvProducts.Columns[e.ColumnIndex];
            if (string.IsNullOrEmpty(col.DataPropertyName))
                return;

            if (string.Equals(productSortColumn, col.DataPropertyName, StringComparison.OrdinalIgnoreCase))
            {
                productSortOrder = productSortOrder == SortOrder.Ascending
                    ? SortOrder.Descending
                    : SortOrder.Ascending;
            }
            else
            {
                productSortColumn = col.DataPropertyName;
                productSortOrder = SortOrder.Ascending;
            }

            BindProductsGrid();
        }

        private void dgvDiscounts_ColumnHeaderMouseClick(
            object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex < 0)
                return;

            DataGridViewColumn col = dgvDiscounts.Columns[e.ColumnIndex];
            if (string.IsNullOrEmpty(col.DataPropertyName))
                return;

            if (string.Equals(discountSortColumn, col.DataPropertyName, StringComparison.OrdinalIgnoreCase))
            {
                discountSortOrder = discountSortOrder == SortOrder.Ascending
                    ? SortOrder.Descending
                    : SortOrder.Ascending;
            }
            else
            {
                discountSortColumn = col.DataPropertyName;
                discountSortOrder = SortOrder.Ascending;
            }

            BindDiscountsGrid();
        }

        private void RestoreCheckedProducts()
        {
            isUpdatingCheckboxes = true;

            try
            {
                foreach (DataGridViewRow row in dgvProducts.Rows)
                {
                    if (row.DataBoundItem is ProductDB product &&
                        !string.IsNullOrEmpty(product.Id))
                    {
                        row.Cells["Select"].Value =
                            selectedProductIds.Contains(product.Id);
                    }
                    else
                    {
                        row.Cells["Select"].Value = false;
                    }
                }
            }
            finally
            {
                isUpdatingCheckboxes = false;
            }

            UpdateSelectAllCheckbox(dgvProducts, chkSelectAllProducts);
        }

        private void RestoreCheckedDiscounts()
        {
            isUpdatingCheckboxes = true;

            try
            {
                foreach (DataGridViewRow row in dgvDiscounts.Rows)
                {
                    if (row.DataBoundItem is DiscountDB discount &&
                        !string.IsNullOrEmpty(discount.Id))
                    {
                        row.Cells["Select"].Value =
                            selectedDiscountIds.Contains(discount.Id);
                    }
                    else
                    {
                        row.Cells["Select"].Value = false;
                    }
                }
            }
            finally
            {
                isUpdatingCheckboxes = false;
            }

            UpdateSelectAllCheckbox(dgvDiscounts, chkSelectAllDiscounts);
        }

        private async void FilterProducts(object sender, EventArgs e)
        {
            if (isLoading || discountService == null)
                return;

            try
            {
                await LoadProductsAsync();
            }
            catch (Exception ex)
            {
                if (IsFormOrGridDisposed())
                    return;
                MessageBox.Show(
                    "Unable to filter products.\n" + ex.Message);
            }
        }

        private void dgvProducts_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 ||
                dgvProducts.Columns[e.ColumnIndex].Name != "Select")
                return;

            dgvProducts.CommitEdit(
                DataGridViewDataErrorContexts.Commit);
        }

        private void dgvDiscounts_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 ||
                dgvDiscounts.Columns[e.ColumnIndex].Name != "Select")
                return;

            dgvDiscounts.CommitEdit(
                DataGridViewDataErrorContexts.Commit);
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (discountService == null || isLoading)
                return;

            try
            {
                // Validate discount name.
                if (IsPlaceholder(txtDiscountName, NamePlaceholder))
                {
                    MessageBox.Show("Enter a discount name.");
                    txtDiscountName.Focus();
                    return;
                }

                // Validate discount value placeholder before parsing.
                if (IsPlaceholder(txtDiscountValue, ValuePlaceholder))
                {
                    MessageBox.Show("Enter a discount value.");
                    txtDiscountValue.Focus();
                    return;
                }

                decimal discountValue;
                if (!decimal.TryParse(
                    txtDiscountValue.Text.Trim(),
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out discountValue))
                {
                    MessageBox.Show("Enter a valid discount value.");
                    txtDiscountValue.Focus();
                    return;
                }

                decimal maxLimit = GetDiscountValueLimit();
                if (discountValue <= 0 || discountValue > maxLimit)
                {
                    MessageBox.Show(
                        "Discount value must be between 0 and " + maxLimit + ".");
                    txtDiscountValue.Focus();
                    return;
                }

                string discountType = cmbDiscountType.SelectedItem.ToString();

                if (discountType == "Percentage" && discountValue > 100)
                {
                    MessageBox.Show(
                        "Percentage discount cannot exceed 100%.");
                    return;
                }

                // Validate dates.
                if (dtpEndDate.Value.Date < dtpStartDate.Value.Date)
                {
                    MessageBox.Show(
                        "End date cannot be earlier than start date.");
                    return;
                }

                // Collect selected products from preserved IDs.
                List<ProductDB> selectedProducts = currentProducts
                    .Where(p => !string.IsNullOrEmpty(p.Id) &&
                                selectedProductIds.Contains(p.Id))
                    .ToList();

                if (selectedProducts.Count == 0)
                {
                    MessageBox.Show("Select at least one product.");
                    return;
                }

                string activeDiscountId = await GenerateDiscountIDAsync();
                if (IsFormOrGridDisposed())
                    return;

                if (string.IsNullOrWhiteSpace(activeDiscountId))
                {
                    MessageBox.Show("Unable to generate a Discount ID.");
                    return;
                }

                DiscountDB discount = new DiscountDB
                {
                    DiscountID = activeDiscountId,
                    DiscountName = txtDiscountName.Text.Trim(),
                    DiscountType = discountType,
                    DiscountValue = discountValue,

                    StartAt = dtpStartDate.Value.Date,
                    EndAt = dtpEndDate.Value.Date
                        .AddDays(1).AddTicks(-1),

                    UsageLimit = (int)nudUsageLimit.Value,
                    UsageCount = 0,
                    IsActive = true,

                    DiscountedProducts = selectedProducts.Select(x =>
                        new DiscountItemDB
                        {
                            ProductID = x.Id,
                            ProductName = x.ProductName,
                            SKU = x.SKU
                        }).ToList()
                };

                btnAdd.Enabled = false;

                await discountService.AddDiscountAsync(discount);
                if (IsFormOrGridDisposed())
                    return;

                selectedProductIds.Clear();
                generatedDiscountID = null;

                MessageBox.Show(
                    "Discount added successfully!\nDiscount ID: " +
                    discount.DiscountID,
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                await RefreshGridsAsync();
                if (IsFormOrGridDisposed())
                    return;

                await GenerateDiscountIDAsync();
                if (IsFormOrGridDisposed())
                    return;

                ResetFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to add discount.\n" + ex.Message,
                    "Discount Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnAdd.Enabled = true;
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (discountService == null || isLoading)
                return;

            try
            {
                List<string> selectedIds = selectedDiscountIds
                    .Where(id => !string.IsNullOrEmpty(id))
                    .Distinct()
                    .ToList();

                if (selectedIds.Count == 0)
                {
                    MessageBox.Show("Select at least one discount to disable.");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to disable the selected discounts?",
                    "Confirm Disable",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result != DialogResult.Yes)
                    return;

                btnDelete.Enabled = false;

                await discountService.DisableDiscountsAsync(selectedIds);
                if (IsFormOrGridDisposed())
                    return;

                foreach (string id in selectedIds)
                {
                    selectedDiscountIds.Remove(id);
                }

                MessageBox.Show(
                    "Selected discounts have been disabled.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                await RefreshGridsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to disable discounts.\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnDelete.Enabled = true;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ResetFields();
        }

        private void ResetFields()
        {
            // Restore placeholders.
            txtDiscountName.Text = NamePlaceholder;
            txtDiscountName.ForeColor = Color.Gray;

            txtDiscountValue.Text = ValuePlaceholder;
            txtDiscountValue.ForeColor = Color.Gray;

            // Restore default discount type.
            cmbDiscountType.SelectedIndex = 0;

            // Reset dates.
            dtpStartDate.Value = DateTime.Today;
            dtpEndDate.Value = DateTime.Today;

            // Reset usage limit.
            nudUsageLimit.Value = 50;

            // Reset displayed ID.
            //lblDiscountID.Text = "ID";

            isUpdatingCheckboxes = true;

            try
            {
                selectedProductIds.Clear();
                selectedDiscountIds.Clear();

                foreach (DataGridViewRow row in dgvProducts.Rows)
                {
                    row.Cells["Select"].Value = false;
                }

                foreach (DataGridViewRow row in dgvDiscounts.Rows)
                {
                    row.Cells["Select"].Value = false;
                }
            }
            finally
            {
                isUpdatingCheckboxes = false;
            }

            dgvProducts.ClearSelection();
            dgvDiscounts.ClearSelection();

            chkSelectAllProducts.Checked = false;
            chkSelectAllDiscounts.Checked = false;
        }

        private void chkSelectAllProducts_CheckedChanged(object sender, EventArgs e)
        {
            if (isUpdatingCheckboxes)
                return;

            SetAllRowsChecked(
                dgvProducts,
                chkSelectAllProducts.Checked);
        }

        private void chkSelectAllDiscounts_CheckedChanged(object sender, EventArgs e)
        {
            if (isUpdatingCheckboxes)
                return;

            SetAllRowsChecked(
                dgvDiscounts,
                chkSelectAllDiscounts.Checked);
        }

        private void SetAllRowsChecked(DataGridView dgv, bool isChecked)
        {
            isUpdatingCheckboxes = true;

            try
            {
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    row.Cells["Select"].Value = isChecked;

                    if (dgv == dgvProducts &&
                        row.DataBoundItem is ProductDB product &&
                        !string.IsNullOrEmpty(product.Id))
                    {
                        if (isChecked)
                            selectedProductIds.Add(product.Id);
                        else
                            selectedProductIds.Remove(product.Id);
                    }
                    else if (dgv == dgvDiscounts &&
                             row.DataBoundItem is DiscountDB discount &&
                             !string.IsNullOrEmpty(discount.Id))
                    {
                        if (isChecked)
                            selectedDiscountIds.Add(discount.Id);
                        else
                            selectedDiscountIds.Remove(discount.Id);
                    }
                }
            }
            finally
            {
                isUpdatingCheckboxes = false;
            }
        }

        private void dgvProducts_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvProducts.IsCurrentCellDirty &&
                dgvProducts.CurrentCell is DataGridViewCheckBoxCell)
            {
                dgvProducts.CommitEdit(
                    DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dgvDiscounts_CurrentCellDirtyStateChanged(
            object sender, EventArgs e)
        {
            if (dgvDiscounts.IsCurrentCellDirty &&
                dgvDiscounts.CurrentCell is DataGridViewCheckBoxCell)
            {
                dgvDiscounts.CommitEdit(
                    DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dgvProducts_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || isUpdatingCheckboxes)
                return;

            if (dgvProducts.Columns[e.ColumnIndex].Name != "Select")
                return;

            if (dgvProducts.Rows[e.RowIndex].DataBoundItem is ProductDB product &&
                !string.IsNullOrEmpty(product.Id))
            {
                bool isChecked =
                    dgvProducts.Rows[e.RowIndex].Cells["Select"].Value != null &&
                    Convert.ToBoolean(dgvProducts.Rows[e.RowIndex].Cells["Select"].Value);

                if (isChecked)
                    selectedProductIds.Add(product.Id);
                else
                    selectedProductIds.Remove(product.Id);
            }

            UpdateSelectAllCheckbox(
                dgvProducts,
                chkSelectAllProducts);
        }

        private void dgvDiscounts_CellValueChanged(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || isUpdatingCheckboxes)
                return;

            if (dgvDiscounts.Columns[e.ColumnIndex].Name != "Select")
                return;

            if (dgvDiscounts.Rows[e.RowIndex].DataBoundItem is DiscountDB discount &&
                !string.IsNullOrEmpty(discount.Id))
            {
                bool isChecked =
                    dgvDiscounts.Rows[e.RowIndex].Cells["Select"].Value != null &&
                    Convert.ToBoolean(dgvDiscounts.Rows[e.RowIndex].Cells["Select"].Value);

                if (isChecked)
                    selectedDiscountIds.Add(discount.Id);
                else
                    selectedDiscountIds.Remove(discount.Id);
            }

            UpdateSelectAllCheckbox(
                dgvDiscounts,
                chkSelectAllDiscounts);
        }

        private void UpdateSelectAllCheckbox(DataGridView dgv, CheckBox selectAll)
        {
            if (isUpdatingCheckboxes)
                return;

            bool allChecked = dgv.Rows.Count > 0;

            foreach (DataGridViewRow row in dgv.Rows)
            {
                bool isChecked =
                    row.Cells["Select"].Value != null &&
                    Convert.ToBoolean(row.Cells["Select"].Value);

                if (!isChecked)
                {
                    allChecked = false;
                    break;
                }
            }

            isUpdatingCheckboxes = true;

            try
            {
                selectAll.Checked = allChecked;
            }
            finally
            {
                isUpdatingCheckboxes = false;
            }
        }

        private void nudUsageLimit_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;

            if (!char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                return;
            }

            TextBox textBox = nudUsageLimit.Controls[1] as TextBox;

            if (textBox == null)
                return;

            string currentText = textBox.Text;

            string newText = currentText.Remove(
                textBox.SelectionStart,
                textBox.SelectionLength
            ).Insert(
                textBox.SelectionStart,
                e.KeyChar.ToString()
            );

            decimal value;

            if (decimal.TryParse(newText, out value) && value > 9999)
                e.Handled = true;
        }

        private void nudUsageLimit_KeyDown(object sender, KeyEventArgs e)
        {
            // Prevent pasting unrestricted values.
            if (e.Control && e.KeyCode == Keys.V)
            {
                e.SuppressKeyPress = true;
            }
        }

        private void nudUsageLimit_Leave(object sender, EventArgs e)
        {
            if (nudUsageLimit.Value > 9999)
                nudUsageLimit.Value = 9999;

            if (nudUsageLimit.Value < 1)
                nudUsageLimit.Value = 1;
        }

        private decimal GetDiscountValueLimit()
        {
            if (cmbDiscountType.SelectedItem == null)
                return 99999.99m;

            return cmbDiscountType.SelectedItem.ToString() == "Percentage"
                ? 100m
                : 99999.99m;
        }

        private void ValidateDiscountValueInput()
        {
            decimal maxValue = GetDiscountValueLimit();

            decimal value;
            if (decimal.TryParse(txtDiscountValue.Text, out value) && value > maxValue)
            {
                txtDiscountValue.Text = maxValue.ToString();
                txtDiscountValue.SelectionStart = txtDiscountValue.Text.Length;
            }
        }

        private void txtDiscountValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;

            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
                return;
            }

            string currentText = txtDiscountValue.Text;

            string newText = currentText.Remove(
                txtDiscountValue.SelectionStart,
                txtDiscountValue.SelectionLength
            ).Insert(
                txtDiscountValue.SelectionStart,
                e.KeyChar.ToString()
            );

            // Allow only one decimal point.
            if (e.KeyChar == '.' && currentText.Contains("."))
            {
                e.Handled = true;
                return;
            }

            // Limit to 2 decimal places.
            int decimalIndex = newText.IndexOf('.');

            if (decimalIndex >= 0 &&
                newText.Length - decimalIndex - 1 > 2)
            {
                e.Handled = true;
                return;
            }

            decimal value;

            if (decimal.TryParse(newText, out value) &&
                value > GetDiscountValueLimit())
            {
                e.Handled = true;
            }
        }

        private void GetDiscountedProductKeys(
    IEnumerable<DiscountDB> discounts,
    out HashSet<string> discountedIds,
    out HashSet<string> discountedSkus)
        {
            discountedIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            discountedSkus = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (discounts == null)
                return;

            foreach (DiscountDB discount in discounts)
            {
                if (discount?.DiscountedProducts == null)
                    continue;

                foreach (DiscountItemDB item in discount.DiscountedProducts)
                {
                    if (!string.IsNullOrWhiteSpace(item.ProductID))
                        discountedIds.Add(item.ProductID.Trim());

                    if (!string.IsNullOrWhiteSpace(item.SKU))
                        discountedSkus.Add(item.SKU.Trim());
                }
            }
        }
    }
}




//using MiniCapstone_TechStoreApp.DatabaseMongoDB;
//using MiniCapstone_TechStoreApp.Helper;
//using MiniCapstone_TechStoreApp.Models;
//using MiniCapstone_TechStoreApp.Services;
//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Drawing;
//using System.Globalization;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;

//namespace MiniCapstone_TechStoreApp.FormsUI
//{
//    public partial class AdminDiscountContent : Form
//    {
//        private readonly AdminDiscountService discountService;
//        private readonly ServiceHelper services;

//        private const string NamePlaceholder = "Enter discount name";
//        private const string ValuePlaceholder = "Enter discount value";

//        private bool isLoading = false;
//        private bool isUpdatingCheckboxes = false;

//        public AdminDiscountContent()
//        {
//            InitializeComponent();

//            // Designer-compatible constructor.
//        }

//        public AdminDiscountContent(ServiceHelper services)
//        {
//            InitializeComponent();
//            this.services = services;
//            discountService = services.AdminDiscountService;

//            ConfigureForm();
//        }


//        private void ConfigureForm()
//        {
//            ConfigurePlaceholders();
//            ConfigureComboBoxes();
//            ConfigureProductGrid();
//            ConfigureDiscountGrid();

//            // Button events.
//            btnAdd.Click += btnAdd_Click;
//            btnClear.Click += btnClear_Click;
//            btnDelete.Click += btnDelete_Click;

//            // Filter events.
//            cmbCategory.SelectedIndexChanged += FilterProducts;
//            cmbBrand.SelectedIndexChanged += FilterProducts;

//            chkSelectAllProducts.CheckedChanged += chkSelectAllProducts_CheckedChanged;
//            chkSelectAllDiscounts.CheckedChanged += chkSelectAllDiscounts_CheckedChanged;

//            //Product DataGridView

//            dgvProducts.CurrentCellDirtyStateChanged += dgvProducts_CurrentCellDirtyStateChanged;
//            dgvProducts.CellValueChanged += dgvProducts_CellValueChanged;

//            // Discount DataGridView
//            dgvDiscounts.CurrentCellDirtyStateChanged += dgvDiscounts_CurrentCellDirtyStateChanged;
//            dgvDiscounts.CellValueChanged += dgvDiscounts_CellValueChanged;

//            nudUsageLimit.KeyPress += nudUsageLimit_KeyPress;
//            nudUsageLimit.KeyDown += nudUsageLimit_KeyDown;
//            nudUsageLimit.Leave += nudUsageLimit_Leave;

//            txtDiscountValue.KeyPress += txtDiscountValue_KeyPress;
//            txtDiscountValue.Leave += (s, e) => ValidateDiscountValueInput();

//            cmbDiscountType.SelectedIndexChanged += (s, e) =>
//            {
//                ValidateDiscountValueInput();
//            };
//        }

//        private void ConfigureComboBoxes()
//        {
//            cmbDiscountType.Items.Clear();
//            cmbDiscountType.Items.Add("Percentage");
//            cmbDiscountType.Items.Add("FixedAmount");
//            cmbDiscountType.SelectedIndex = 0;

//            cmbCategory.Items.Clear();
//            cmbCategory.Items.Add("All Categories");
//            cmbCategory.Items.AddRange(new object[]
//            {
//        "Mouse", "Phone", "Keyboard",
//        "Laptop", "Desktop", "Monitor"
//            });
//            cmbCategory.SelectedIndex = 0;

//            cmbBrand.Items.Clear();
//            cmbBrand.Items.Add("All Brands");
//            cmbBrand.Items.AddRange(new object[]
//            {
//        "Apple", "Lenovo", "Asus",
//        "Xiaomi", "Huawei", "Samsung"
//            });
//            cmbBrand.SelectedIndex = 0;
//        }

//        private void ConfigurePlaceholders()
//        {
//            SetPlaceholder(txtDiscountName, NamePlaceholder);
//            SetPlaceholder(txtDiscountValue, ValuePlaceholder);
//        }

//        private void SetPlaceholder(TextBox textBox, string placeholder)
//        {
//            textBox.Text = placeholder;
//            textBox.ForeColor = Color.Gray;

//            textBox.Enter += (sender, e) =>
//            {
//                if (textBox.Text == placeholder)
//                {
//                    textBox.Text = "";
//                    textBox.ForeColor = Color.Black;
//                }
//            };

//            textBox.Leave += (sender, e) =>
//            {
//                if (string.IsNullOrWhiteSpace(textBox.Text))
//                {
//                    textBox.Text = placeholder;
//                    textBox.ForeColor = Color.Gray;
//                }
//            };
//        }

//        private bool IsPlaceholder(TextBox textBox, string placeholder)
//        {
//            return string.IsNullOrWhiteSpace(textBox.Text) ||
//                   textBox.Text == placeholder;
//        }


//        private void ConfigureProductGrid()
//        {
//            dgvProducts.Columns.Clear();


//            dgvProducts.AllowUserToAddRows = false;
//            dgvProducts.AllowUserToDeleteRows = false;
//            dgvProducts.AllowUserToOrderColumns = true;
//            dgvProducts.ReadOnly = false;
//            dgvProducts.MultiSelect = false;
//            dgvProducts.SelectionMode =
//                DataGridViewSelectionMode.FullRowSelect;
//            dgvProducts.AutoGenerateColumns = false;
//            dgvProducts.RowHeadersVisible = false;

//            dgvProducts.Columns.Add(new DataGridViewCheckBoxColumn
//            {
//                Name = "Select",
//                HeaderText = "",
//                Width = 35,
//                SortMode = DataGridViewColumnSortMode.NotSortable,
//                ReadOnly = false,
//                Frozen = true,
//            });

//            AddProductColumn("ProductName", "Product Name");
//            AddProductColumn("SKU", "SKU");
//            AddProductColumn("Category", "Category");
//            AddProductColumn("Brand", "Brand");
//            AddProductColumn("Price", "Price");
//            AddProductColumn("StockQuantity", "Stock");

//            dgvProducts.Columns["Price"].DefaultCellStyle.Format = "N2";

//            dgvProducts.Columns["Select"].ReadOnly = false;

//            dgvProducts.CellContentClick +=
//                dgvProducts_CellContentClick;
//        }

//        private void AddProductColumn(string property, string header)
//        {
//            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
//            {
//                Name = property,
//                HeaderText = header,
//                DataPropertyName = property,
//                SortMode = DataGridViewColumnSortMode.Automatic,
//                ReadOnly = true,
//            });
//        }

//        private void ConfigureDiscountGrid()
//        {
//            dgvDiscounts.Columns.Clear();

//            dgvDiscounts.AllowUserToAddRows = false;
//            dgvDiscounts.AllowUserToDeleteRows = false;
//            dgvDiscounts.AllowUserToOrderColumns = true;
//            dgvDiscounts.ReadOnly = false;
//            dgvDiscounts.MultiSelect = false;
//            dgvDiscounts.SelectionMode =
//                DataGridViewSelectionMode.FullRowSelect;
//            dgvDiscounts.AutoGenerateColumns = false;
//            dgvDiscounts.RowHeadersVisible = false;

//            dgvDiscounts.Columns.Add(new DataGridViewCheckBoxColumn
//            {
//                Name = "Select",
//                HeaderText = "",
//                Width = 35,
//                ReadOnly = false,
//                SortMode = DataGridViewColumnSortMode.NotSortable
//            });

//            AddDiscountColumn("DiscountID", "Discount ID");
//            AddDiscountColumn("DiscountName", "Discount Name");
//            AddDiscountColumn("DiscountType", "Type");
//            AddDiscountColumn("DiscountValue", "Value");
//            AddDiscountColumn("StartAt", "Start Date");
//            AddDiscountColumn("EndAt", "End Date");
//            AddDiscountColumn("UsageLimit", "Usage Limit");
//            AddDiscountColumn("UsageCount", "Used");

//            AddDiscountedProductsColumn();


//            dgvDiscounts.CellContentClick +=
//                dgvDiscounts_CellContentClick;
//        }

//        private void AddDiscountColumn(string property, string header)
//        {
//            dgvDiscounts.Columns.Add(new DataGridViewTextBoxColumn
//            {
//                Name = property,
//                HeaderText = header,
//                DataPropertyName = property,
//                ReadOnly = true,
//                Frozen = false,
//                SortMode = DataGridViewColumnSortMode.Automatic
//            });
//        }



//        private async void AdminDiscountContent_Load(
//            object sender, EventArgs e)
//        {
//            if (discountService == null)
//                return;

//            await RefreshGridsAsync();
//        }

//        private async Task RefreshGridsAsync()
//        {
//            if (isLoading)
//                return;

//            isLoading = true;

//            try
//            {
//                await LoadProductsAsync();
//                await LoadDiscountsAsync();

//                lblDiscountID.Text = "ID";
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show(
//                    "Unable to load discount data.\n" + ex.Message,
//                    "Database Error",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Error);
//            }
//            finally
//            {
//                isLoading = false;
//            }
//        }

//        private async Task LoadProductsAsync()
//        {
//            loadingIndicatorProduct.Visible = true;

//            string category =
//                cmbCategory.SelectedIndex > 0
//                ? cmbCategory.SelectedItem.ToString()
//                : null;

//            string brand =
//                cmbBrand.SelectedIndex > 0
//                ? cmbBrand.SelectedItem.ToString()
//                : null;

//            List<ProductDB> products =
//                await discountService.GetEligibleProductsAsync(
//                    category, brand);

//            dgvProducts.DataSource = null;
//            dgvProducts.DataSource = products;

//            // All newly loaded products start unchecked.
//            foreach (DataGridViewRow row in dgvProducts.Rows)
//            {
//                row.Cells["Select"].Value = false;
//            }

//            chkSelectAllProducts.Checked = false;
//            chkSelectAllDiscounts.Checked = false;

//            loadingIndicatorProduct.Visible = false;
//        }

//        private async Task LoadDiscountsAsync()
//        {
//            loadingIndicatorDiscount.Visible = true;

//            List<DiscountDB> discounts = await discountService.GetActiveDiscountsAsync();

//            dgvDiscounts.DataSource = null;
//            dgvDiscounts.DataSource = discounts;

//            foreach (DataGridViewRow row in dgvDiscounts.Rows)
//            {
//                row.Cells["Select"].Value = false;
//            }

//            foreach (DataGridViewRow row in dgvDiscounts.Rows)
//            {
//                DiscountDB discount = row.DataBoundItem as DiscountDB;

//                if (discount == null)
//                    continue;

//                List<DiscountItemDB> products =
//                    discount.DiscountedProducts ?? new List<DiscountItemDB>();

//                DataGridViewComboBoxCell cell =
//                    row.Cells["DiscountedProducts"] as DataGridViewComboBoxCell;

//                if (cell == null)
//                    continue;

//                cell.DataSource = products;
//                cell.DisplayMember = "ProductName";
//                cell.ValueMember = "ProductName";

//                if (products.Count > 0)
//                {
//                    cell.Value = products[0].ProductName;
//                }
//            }

//            chkSelectAllProducts.Checked = false;
//            chkSelectAllDiscounts.Checked = false;

//            loadingIndicatorDiscount.Visible = false;
//        }



//        private async void FilterProducts(object sender, EventArgs e)
//        {
//            if (isLoading || discountService == null)
//                return;

//            try
//            {
//                await LoadProductsAsync();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show(
//                    "Unable to filter products.\n" + ex.Message);
//            }
//        }




//        private void dgvProducts_CellContentClick(
//            object sender, DataGridViewCellEventArgs e)
//        {
//            if (e.RowIndex < 0 ||
//                dgvProducts.Columns[e.ColumnIndex].Name != "Select")
//                return;

//            dgvProducts.CommitEdit(
//                DataGridViewDataErrorContexts.Commit);
//        }

//        private void dgvDiscounts_CellContentClick(
//            object sender, DataGridViewCellEventArgs e)
//        {
//            if (e.RowIndex < 0 ||
//                dgvDiscounts.Columns[e.ColumnIndex].Name != "Select")
//                return;

//            dgvDiscounts.CommitEdit(
//                DataGridViewDataErrorContexts.Commit);
//        }



//        private async void btnAdd_Click(object sender, EventArgs e)
//        {
//            if (discountService == null || isLoading)
//                return;

//            decimal discountValueCheck;

//            if (!decimal.TryParse(txtDiscountValue.Text, out discountValueCheck))
//            {
//                MessageBox.Show("Enter a valid discount value.");
//                return;
//            }

//            if (discountValueCheck <= 0 || discountValueCheck > GetDiscountValueLimit())
//            {
//                MessageBox.Show(
//                    "Discount value must be between 0 and " +
//                    GetDiscountValueLimit() + "."
//                );
//                return;
//            }

//            try
//            {
//                // Validate discount name.
//                if (IsPlaceholder(txtDiscountName, NamePlaceholder))
//                {
//                    MessageBox.Show("Enter a discount name.");
//                    txtDiscountName.Focus();
//                    return;
//                }

//                // Validate discount value.
//                if (IsPlaceholder(txtDiscountValue, ValuePlaceholder))
//                {
//                    MessageBox.Show("Enter a discount value.");
//                    txtDiscountValue.Focus();
//                    return;
//                }

//                decimal discountValue;

//                if (!decimal.TryParse(
//                    txtDiscountValue.Text.Trim(),
//                    NumberStyles.Number,
//                    CultureInfo.CurrentCulture,
//                    out discountValue))
//                {
//                    MessageBox.Show("Enter a valid discount value.");
//                    txtDiscountValue.Focus();
//                    return;
//                }

//                string discountType = cmbDiscountType.SelectedItem.ToString();

//                if (discountValue <= 0)
//                {
//                    MessageBox.Show("Discount value must be greater than zero.");
//                    return;
//                }

//                if (discountType == "Percentage" && discountValue > 100)
//                {
//                    MessageBox.Show(
//                        "Percentage discount cannot exceed 100%.");
//                    return;
//                }

//                // Validate dates.
//                if (dtpEndDate.Value.Date < dtpStartDate.Value.Date)
//                {
//                    MessageBox.Show(
//                        "End date cannot be earlier than start date.");
//                    return;
//                }

//                // Get selected products.
//                List<ProductDB> selectedProducts =
//                    new List<ProductDB>();

//                foreach (DataGridViewRow row in dgvProducts.Rows)
//                {
//                    bool selected =
//                        row.Cells["Select"].Value != null &&
//                        Convert.ToBoolean(row.Cells["Select"].Value);

//                    if (selected && row.DataBoundItem is ProductDB)
//                    {
//                        selectedProducts.Add(
//                            (ProductDB)row.DataBoundItem);
//                    }
//                }

//                if (selectedProducts.Count == 0)
//                {
//                    MessageBox.Show("Select at least one product.");
//                    return;
//                }

//                // Construct discount.
//                DiscountDB discount = new DiscountDB
//                {
//                    DiscountName = txtDiscountName.Text.Trim(),
//                    DiscountType = discountType,
//                    DiscountValue = discountValue,

//                    StartAt = dtpStartDate.Value.Date,
//                    EndAt = dtpEndDate.Value.Date
//                        .AddDays(1).AddTicks(-1),

//                    UsageLimit = (int)nudUsageLimit.Value,
//                    UsageCount = 0,
//                    IsActive = true,

//                    DiscountedProducts = selectedProducts.Select(x =>
//                        new DiscountItemDB
//                        {
//                            ProductID = x.Id,
//                            ProductName = x.ProductName,
//                            SKU = x.SKU
//                        }).ToList()
//                };

//                btnAdd.Enabled = false;

//                await discountService.AddDiscountAsync(discount);

//                MessageBox.Show(
//                    "Discount added successfully!\nDiscount ID: " +
//                    discount.DiscountID,
//                    "Success",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Information);

//                await RefreshGridsAsync();

//                ResetFields();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show(
//                    "Unable to add discount.\n" + ex.Message,
//                    "Discount Error",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Error);
//            }
//            finally
//            {
//                btnAdd.Enabled = true;
//            }
//        }




//        private async void btnDelete_Click(object sender, EventArgs e)
//        {
//            if (discountService == null || isLoading)
//                return;

//            try
//            {
//                List<string> selectedIds = new List<string>();

//                foreach (DataGridViewRow row in dgvDiscounts.Rows)
//                {
//                    bool selected =
//                        row.Cells["Select"].Value != null &&
//                        Convert.ToBoolean(row.Cells["Select"].Value);

//                    if (selected && row.DataBoundItem is DiscountDB)
//                    {
//                        DiscountDB discount =
//                            (DiscountDB)row.DataBoundItem;

//                        selectedIds.Add(discount.Id);
//                    }
//                }

//                if (selectedIds.Count == 0)
//                {
//                    MessageBox.Show("Select at least one discount to disable.");
//                    return;
//                }

//                DialogResult result = MessageBox.Show(
//                    "Are you sure you want to disable the selected discounts?",
//                    "Confirm Disable",
//                    MessageBoxButtons.YesNo,
//                    MessageBoxIcon.Warning);

//                if (result != DialogResult.Yes)
//                    return;

//                btnDelete.Enabled = false;

//                await discountService.DisableDiscountsAsync(selectedIds);

//                MessageBox.Show(
//                    "Selected discounts have been disabled.",
//                    "Success",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Information);

//                await RefreshGridsAsync();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show(
//                    "Unable to disable discounts.\n" + ex.Message,
//                    "Error",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Error);
//            }
//            finally
//            {
//                btnDelete.Enabled = true;
//            }
//        }




//        private void btnClear_Click(object sender, EventArgs e)
//        {
//            ResetFields();
//        }

//        private void ResetFields()
//        {
//            // Restore placeholders.
//            txtDiscountName.Text = NamePlaceholder;
//            txtDiscountName.ForeColor = Color.Gray;

//            txtDiscountValue.Text = ValuePlaceholder;
//            txtDiscountValue.ForeColor = Color.Gray;

//            // Restore default discount type.
//            cmbDiscountType.SelectedIndex = 0;

//            // Reset dates.
//            dtpStartDate.Value = DateTime.Today;
//            dtpEndDate.Value = DateTime.Today;

//            // Reset usage limit.
//            nudUsageLimit.Value = 50;

//            // Reset displayed ID.
//            lblDiscountID.Text = "ID";

//            // Uncheck products.
//            foreach (DataGridViewRow row in dgvProducts.Rows)
//            {
//                row.Cells["Select"].Value = false;
//            }

//            // Uncheck discounts.
//            foreach (DataGridViewRow row in dgvDiscounts.Rows)
//            {
//                row.Cells["Select"].Value = false;
//            }

//            dgvProducts.ClearSelection();
//            dgvDiscounts.ClearSelection();

//            chkSelectAllProducts.Checked = false;
//            chkSelectAllDiscounts.Checked = false;
//        }



//        private void chkSelectAllProducts_CheckedChanged(object sender, EventArgs e)
//        {
//            if (isUpdatingCheckboxes)
//                return;

//            SetAllRowsChecked(
//                dgvProducts,
//                chkSelectAllProducts.Checked);
//        }

//        private void chkSelectAllDiscounts_CheckedChanged(object sender, EventArgs e)
//        {
//            if (isUpdatingCheckboxes)
//                return;

//            SetAllRowsChecked(
//                dgvDiscounts,
//                chkSelectAllDiscounts.Checked);
//        }

//        private void SetAllRowsChecked(DataGridView dgv, bool isChecked)
//        {
//            isUpdatingCheckboxes = true;

//            try
//            {
//                foreach (DataGridViewRow row in dgv.Rows)
//                {
//                    row.Cells["Select"].Value = isChecked;
//                }
//            }
//            finally
//            {
//                isUpdatingCheckboxes = false;
//            }
//        }

//        private void dgvProducts_CurrentCellDirtyStateChanged(object sender, EventArgs e)
//        {
//            if (dgvProducts.IsCurrentCellDirty &&
//                dgvProducts.CurrentCell is DataGridViewCheckBoxCell)
//            {
//                dgvProducts.CommitEdit(
//                    DataGridViewDataErrorContexts.Commit);
//            }
//        }

//        private void dgvDiscounts_CurrentCellDirtyStateChanged(
//            object sender, EventArgs e)
//        {
//            if (dgvDiscounts.IsCurrentCellDirty &&
//                dgvDiscounts.CurrentCell is DataGridViewCheckBoxCell)
//            {
//                dgvDiscounts.CommitEdit(
//                    DataGridViewDataErrorContexts.Commit);
//            }
//        }

//        private void dgvProducts_CellValueChanged(object sender, DataGridViewCellEventArgs e)
//        {
//            if (e.RowIndex < 0 ||
//                e.ColumnIndex < 0 ||
//                dgvProducts.Columns[e.ColumnIndex].Name != "Select")
//                return;

//            UpdateSelectAllCheckbox(
//                dgvProducts,
//                chkSelectAllProducts);
//        }

//        private void dgvDiscounts_CellValueChanged(
//            object sender, DataGridViewCellEventArgs e)
//        {
//            if (e.RowIndex < 0 ||
//                e.ColumnIndex < 0 ||
//                dgvDiscounts.Columns[e.ColumnIndex].Name != "Select")
//                return;

//            UpdateSelectAllCheckbox(
//                dgvDiscounts,
//                chkSelectAllDiscounts);
//        }


//        private void UpdateSelectAllCheckbox(DataGridView dgv, CheckBox selectAll)
//        {
//            if (isUpdatingCheckboxes)
//                return;

//            bool allChecked = dgv.Rows.Count > 0;

//            foreach (DataGridViewRow row in dgv.Rows)
//            {
//                bool isChecked =
//                    row.Cells["Select"].Value != null &&
//                    Convert.ToBoolean(row.Cells["Select"].Value);

//                if (!isChecked)
//                {
//                    allChecked = false;
//                    break;
//                }
//            }

//            isUpdatingCheckboxes = true;

//            try
//            {
//                selectAll.Checked = allChecked;
//            }
//            finally
//            {
//                isUpdatingCheckboxes = false;
//            }
//        }


//        private void nudUsageLimit_KeyPress(object sender, KeyPressEventArgs e)
//        {
//            if (char.IsControl(e.KeyChar))
//                return;

//            if (!char.IsDigit(e.KeyChar))
//            {
//                e.Handled = true;
//                return;
//            }

//            TextBox textBox = nudUsageLimit.Controls[1] as TextBox;

//            if (textBox == null)
//                return;

//            string currentText = textBox.Text;

//            string newText = currentText.Remove(
//                textBox.SelectionStart,
//                textBox.SelectionLength
//            ).Insert(
//                textBox.SelectionStart,
//                e.KeyChar.ToString()
//            );

//            decimal value;

//            if (decimal.TryParse(newText, out value) && value > 9999)
//                e.Handled = true;
//        }

//        private void nudUsageLimit_KeyDown(object sender, KeyEventArgs e)
//        {
//            // Prevent pasting unrestricted values.
//            if (e.Control && e.KeyCode == Keys.V)
//            {
//                e.SuppressKeyPress = true;
//            }
//        }

//        private void nudUsageLimit_Leave(object sender, EventArgs e)
//        {
//            if (nudUsageLimit.Value > 9999)
//                nudUsageLimit.Value = 9999;

//            if (nudUsageLimit.Value < 1)
//                nudUsageLimit.Value = 1;
//        }



//        private decimal GetDiscountValueLimit()
//        {
//            if (cmbDiscountType.SelectedItem == null)
//                return 99999m;

//            return cmbDiscountType.SelectedItem.ToString() == "Percentage"
//                ? 100m
//                : 99999m;
//        }

//        private void ValidateDiscountValueInput()
//        {
//            decimal maxValue = GetDiscountValueLimit();

//            decimal value;
//            if (decimal.TryParse(txtDiscountValue.Text, out value) && value > maxValue)
//            {
//                txtDiscountValue.Text = maxValue.ToString();
//                txtDiscountValue.SelectionStart = txtDiscountValue.Text.Length;
//            }
//        }



//        private void txtDiscountValue_KeyPress(object sender, KeyPressEventArgs e)
//        {
//            if (char.IsControl(e.KeyChar))
//                return;

//            // Allow digits and one decimal point.
//            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.')
//            {
//                e.Handled = true;
//                return;
//            }

//            string currentText = txtDiscountValue.Text;

//            string newText = currentText.Remove(
//                txtDiscountValue.SelectionStart,
//                txtDiscountValue.SelectionLength
//            ).Insert(
//                txtDiscountValue.SelectionStart,
//                e.KeyChar.ToString()
//            );

//            decimal value;

//            if (!decimal.TryParse(newText, out value) ||
//                value > GetDiscountValueLimit())
//            {
//                e.Handled = true;
//            }
//        }


//        private void AddDiscountedProductsColumn()
//        {
//            DataGridViewComboBoxColumn productsColumn =
//                new DataGridViewComboBoxColumn();

//            productsColumn.Name = "DiscountedProducts";
//            productsColumn.HeaderText = "Discounted Products";

//            // Remove DataPropertyName because each row has its own product list.
//            productsColumn.DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton;

//            productsColumn.FlatStyle = FlatStyle.Flat;
//            productsColumn.ReadOnly = false;
//            productsColumn.Width = 180;

//            dgvDiscounts.Columns.Add(productsColumn);
//        }




//    }
//}
