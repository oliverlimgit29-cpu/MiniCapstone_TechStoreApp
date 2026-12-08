using MiniCapstone_TechStoreApp.DatabaseMongoDB;
using MiniCapstone_TechStoreApp.Helper;
using MiniCapstone_TechStoreApp.Models;
using MiniCapstone_TechStoreApp.Services;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniCapstone_TechStoreApp.FormsUI
{
    public partial class AdminInventoryContent : Form
    {
        private readonly AdminInventoryService adminInventoryService;
        private readonly AdminProductService adminProductService;
        private readonly AdminStockService adminStockService;
        private List<ProductDB> allProducts = new List<ProductDB>();
        private ServiceHelper services;

        // ---> ADDED: Per-product image cache and separate loading flags for products vs. stock history
        private readonly Dictionary<string, Image> _imageCache = new Dictionary<string, Image>();
        private CancellationTokenSource loadCts;
        private bool isLoadingProducts;
        private bool isLoadingStockHistory;
        private bool isClosing;
        private bool isCleanedUp;

        public AdminInventoryContent(ServiceHelper services)
        {
            InitializeComponent();

            dgvInventory.AutoGenerateColumns = false;

            this.services = services;
            adminInventoryService = services.AdminInventoryService;
            adminProductService = services.AdminProductService;
            adminStockService = services.AdminStockService;

            // ---> ADDED: Initialize filter defaults before wiring Load so default selection doesn't trigger an early filter pass
            InitializeFilters();
            this.Load += AdminInventoryContent_Load;
            this.FormClosing += AdminInventoryContent_FormClosing;
            this.Disposed += AdminInventoryContent_Disposed;
        }

        // ---> ADDED: Quick guard for form disposal/closing during or after async operations
        private bool IsSafeUi()
        {
            return !this.IsDisposed && !this.Disposing && !isClosing;
        }

        private void AdminInventoryContent_FormClosing(object sender, FormClosingEventArgs e)
        {
            isClosing = true;
            CancelPendingLoad();
        }

        private void AdminInventoryContent_Disposed(object sender, EventArgs e)
        {
            isClosing = true;
            CleanupInventoryResources();
        }

        private void CancelPendingLoad()
        {
            if (loadCts != null)
            {
                try
                {
                    loadCts.Cancel();
                }
                catch (ObjectDisposedException)
                {
                    // Already disposed
                }
            }
        }

        // ---> CHANGED: Avoid duplicate Dispose(bool) override with Designer.cs; clean up resources safely instead
        // protected override void Dispose(bool disposing)
        private void CleanupInventoryResources()
        {
            if (isCleanedUp)
            {
                return;
            }
            isCleanedUp = true;

            CancelPendingLoad();
            if (loadCts != null)
            {
                loadCts.Dispose();
                loadCts = null;
            }

            foreach (Image cachedImage in _imageCache.Values)
            {
                if (cachedImage != null)
                {
                    cachedImage.Dispose();
                }
            }
            _imageCache.Clear();
        }

        // ---> ADDED: Cache decoded product images by product Id to avoid repeated byte-array decoding
        private Image GetCachedProductImage(ProductDB product)
        {
            if (product == null || product.ImageData == null || product.ImageData.Length == 0)
            {
                return null;
            }

            Image existing;
            if (!string.IsNullOrWhiteSpace(product.Id) && _imageCache.TryGetValue(product.Id, out existing))
            {
                return existing;
            }

            Image decoded = ImageHelper.ConvertBytesToImage(product.ImageData);
            if (decoded != null && !string.IsNullOrWhiteSpace(product.Id))
            {
                _imageCache[product.Id] = decoded;
            }

            return decoded;
        }

        private void SetFormEnabled(bool enabled)
        {
            foreach (Control control in this.Controls)
            {
                control.Enabled = enabled;
            }
        }

        private void InitializeFilters()
        {
            if (cmbCategories.Items.Count > 0) cmbCategories.SelectedIndex = 0;
            if (cmbBrands.Items.Count > 0) cmbBrands.SelectedIndex = 0;
            if (cmbStockStatus.Items.Count > 0) cmbStockStatus.SelectedIndex = 0;
        }

        private async Task LoadProductsAsync()
        {
            // ---> CHANGED: Use dedicated isLoadingProducts flag instead of shared isLoading
            // if (isLoading || isClosing)
            //     return;
            if (isLoadingProducts || !IsSafeUi())
                return;

            isLoadingProducts = true;

            // ---> ADDED: Cancel and dispose any prior CancellationTokenSource before creating a new one
            if (loadCts != null)
            {
                try
                {
                    loadCts.Cancel();
                }
                catch (ObjectDisposedException)
                {
                    // Already disposed
                }
                loadCts.Dispose();
                loadCts = null;
            }

            loadCts = new CancellationTokenSource();
            CancellationToken token = loadCts.Token;

            // ---> CHANGED: Guard loadingIndicatorInventory before accessing
            // loadingIndicatorInventory.Visible = true;
            if (loadingIndicatorInventory != null && !loadingIndicatorInventory.IsDisposed)
                loadingIndicatorInventory.Visible = true;
            try
            {
                //SetFormEnabled(false);
                allProducts = await adminInventoryService.GetAllProductsAsync();

                if (token.IsCancellationRequested ||
                    !IsSafeUi() ||
                    !IsHandleCreated ||
                    allProducts == null)
                    return;

                allProducts = allProducts
                            .OrderByDescending(p => p.IsActive)
                            .ThenBy(p => p.ProductName)
                            .ToList();

                DisplayProducts(allProducts, token);
                //SetFormEnabled(true);
            }
            catch (OperationCanceledException)
            {
                // Expected when the form closes
            }
            catch (ObjectDisposedException)
            {
                // The form or its controls were disposed
            }
            catch (Exception ex)
            {
                // ---> CHANGED: Pass owner 'this' and guard before showing MessageBox
                // if (!isClosing && !IsDisposed)
                // {
                //     MessageBox.Show(
                //         "Failed to load products: " + ex.Message
                //     );
                // }
                if (IsSafeUi())
                {
                    MessageBox.Show(
                        this,
                        "Failed to load products: " + ex.Message
                    );
                }
            }
            finally
            {
                isLoadingProducts = false;
                // ---> CHANGED: Guard loadingIndicatorInventory in finally
                // loadingIndicatorInventory.Visible = false;
                if (!this.IsDisposed && !this.Disposing &&
                    loadingIndicatorInventory != null && !loadingIndicatorInventory.IsDisposed)
                    loadingIndicatorInventory.Visible = false;
            }
        }

        // ---> CHANGED: Accept token without creating/disposing loadCts inside a synchronous render method
        // private void DisplayProducts(List<ProductDB> products)
        private void DisplayProducts(List<ProductDB> products)
        {
            DisplayProducts(products, CancellationToken.None);
        }

        private void DisplayProducts(List<ProductDB> products, CancellationToken token)
        {
            if (!IsSafeUi() || dgvInventory == null || dgvInventory.IsDisposed || dgvInventory.Columns.Count == 0 || products == null)
                return;

            try
            {
                // ---> ADDED: Suspend grid layout during bulk row updates to reduce layout passes
                dgvInventory.SuspendLayout();
                try
                {
                    dgvInventory.Rows.Clear();

                    foreach (ProductDB p in products)
                    {
                        // ---> CHANGED: Include !IsSafeUi() check during row population
                        // if (token.IsCancellationRequested || IsDisposed || Disposing)
                        //     return;
                        if (token.IsCancellationRequested || !IsSafeUi() || dgvInventory.IsDisposed)
                            return;

                        // ---> CHANGED: Reuse cached decoded image per product instead of re-decoding every time
                        // Image productImage = ImageHelper.ConvertBytesToImage(p.ImageData);
                        Image productImage = GetCachedProductImage(p);

                        string stockStatus = p.StockQuantity <= 0
                            ? "Out of Stock"
                            : p.StockQuantity <= 5
                                ? "Low Stock"
                                : "In Stock";

                        int rowIndex = dgvInventory.Rows.Add();

                        DataGridViewRow row = dgvInventory.Rows[rowIndex];

                        row.Cells["IsActive"].Value = p.IsActive;

                        if (stockStatus == "Out of Stock")
                        {
                            row.Cells["Status"].Style.ForeColor = Color.Red;
                            row.Cells["Status"].Style.SelectionForeColor = Color.Red;
                        }
                        else if (stockStatus == "Low Stock")
                        {
                            row.Cells["Status"].Style.ForeColor = Color.Goldenrod;
                            row.Cells["Status"].Style.SelectionForeColor = Color.Goldenrod;
                        }
                        else if (stockStatus == "In Stock")
                        {
                            row.Cells["Status"].Style.ForeColor = Color.Green;
                            row.Cells["Status"].Style.SelectionForeColor = Color.Green;
                        }

                        if (!p.IsActive)
                        {
                            row.DefaultCellStyle.BackColor = Color.Gainsboro;
                            row.DefaultCellStyle.ForeColor = Color.DarkGray;
                            row.DefaultCellStyle.SelectionBackColor = Color.Gray;
                            row.DefaultCellStyle.SelectionForeColor = Color.White;
                        }

                        row.Cells["ProductImage"].Value = productImage;
                        row.Cells["ProductName"].Value = p.ProductName;
                        row.Cells["SKU"].Value = p.SKU;
                        row.Cells["Category"].Value = p.Category;
                        row.Cells["Brand"].Value = p.Brand;
                        row.Cells["Price"].Value = p.Price;
                        row.Cells["Stock"].Value = p.StockQuantity;
                        row.Cells["Status"].Value = stockStatus;
                        row.Cells["Actions"].Value = "🖉";
                        row.Cells["ManageStock"].Value = "📦";
                        row.Cells["ArchiveRestoreProduct"].Value = p.IsActive ? "🗑️" : "↩";

                        row.Cells["Actions"].ToolTipText = "Edit Product";
                        row.Cells["ManageStock"].ToolTipText = "Manage Stock";
                        row.Cells["ArchiveRestoreProduct"].ToolTipText = p.IsActive
                            ? "Archive Product"
                            : "Restore Product";

                        row.Tag = p.Id;
                    }
                }
                finally
                {
                    if (!dgvInventory.IsDisposed)
                    {
                        dgvInventory.ResumeLayout();
                    }
                }
            }
            catch (OperationCanceledException)
            {
                // Expected when the form closes
            }
            catch (ObjectDisposedException)
            {
                // The form or its controls were disposed
            }
            catch (Exception ex)
            {
                // ---> CHANGED: Pass owner 'this' and use IsSafeUi()
                // if (!isClosing && !IsDisposed)
                // {
                //     MessageBox.Show(
                //         "Failed to load products: " + ex.Message,
                //         "Inventory Error",
                //         MessageBoxButtons.OK,
                //         MessageBoxIcon.Error
                //     );
                // }
                if (IsSafeUi())
                {
                    MessageBox.Show(
                        this,
                        "Failed to load products: " + ex.Message,
                        "Inventory Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        private void ApplyFilters()
        {
            if (!IsSafeUi() || allProducts == null)
                return;

            string search = txtBoxSearch.Text.Trim();
            string category = cmbCategories.Text;
            string brand = cmbBrands.Text;
            string status = cmbStockStatus.Text;

            List<ProductDB> filteredProducts =
                adminInventoryService.FilterProducts(
                    allProducts,
                    search,
                    category,
                    brand,
                    status
                );

            // ---> ADDED: Toggle row visibility directly when all rows are already present in dgvInventory
            if (dgvInventory != null && !dgvInventory.IsDisposed && dgvInventory.Rows.Count == allProducts.Count && allProducts.Count > 0)
            {
                HashSet<string> matchingIds = new HashSet<string>(
                    filteredProducts.Where(p => !string.IsNullOrWhiteSpace(p.Id)).Select(p => p.Id));

                dgvInventory.SuspendLayout();
                try
                {
                    foreach (DataGridViewRow row in dgvInventory.Rows)
                    {
                        if (row.IsNewRow) continue;
                        string id = Convert.ToString(row.Tag);
                        bool shouldShow = !string.IsNullOrWhiteSpace(id) && matchingIds.Contains(id);
                        if (row.Visible != shouldShow)
                        {
                            row.Visible = shouldShow;
                        }
                    }
                }
                finally
                {
                    if (!dgvInventory.IsDisposed)
                    {
                        dgvInventory.ResumeLayout();
                    }
                }
                return;
            }

            DisplayProducts(filteredProducts);
        }

        private async Task LoadStockHistoryAsync()
        {
            // ---> CHANGED: Use dedicated isLoadingStockHistory flag so products and history can load in parallel
            // if (isLoading || isClosing)
            //     return;
            if (isLoadingStockHistory || !IsSafeUi())
                return;

            isLoadingStockHistory = true;

            CancellationToken token = loadCts != null ? loadCts.Token : CancellationToken.None;
            // ---> CHANGED: Guard loadingIndicatorStockHistory before setting Visible
            // loadingIndicatorStockHistory.Visible = true;
            if (loadingIndicatorStockHistory != null && !loadingIndicatorStockHistory.IsDisposed)
                loadingIndicatorStockHistory.Visible = true;
            try
            {
                List<AdminStockHistoryRow> history = await adminStockService.GetStockHistoryAsync();

                // ---> CHANGED: Also verify stock history grid has columns and history is non-null
                // if (token.IsCancellationRequested ||
                //     IsDisposed ||
                //     Disposing ||
                //     !IsHandleCreated)
                //     return;
                if (token.IsCancellationRequested ||
                    !IsSafeUi() ||
                    !IsHandleCreated ||
                    dgvStockHistory == null ||
                    dgvStockHistory.IsDisposed ||
                    dgvStockHistory.Columns.Count == 0 ||
                    history == null)
                    return;

                dgvStockHistory.SuspendLayout(); // ---> ADDED
                try // ---> ADDED
                {
                    dgvStockHistory.Rows.Clear();

                    foreach (AdminStockHistoryRow item in history)
                    {
                        // ---> CHANGED: Include !IsSafeUi() check during row addition
                        // if (token.IsCancellationRequested ||
                        // IsDisposed ||
                        // Disposing)
                        //     return;
                        if (token.IsCancellationRequested ||
                            !IsSafeUi() ||
                            dgvStockHistory.IsDisposed)
                            return;

                        int rowIndex = dgvStockHistory.Rows.Add();
                        DataGridViewRow row = dgvStockHistory.Rows[rowIndex];

                        row.Cells["Date"].Value = item.Date.ToString("MMM dd, yyyy hh:mm tt");

                        // The designer's existing Product column is relabeled SKU.
                        row.Cells["SKUStock"].Value = item.SKU;
                        row.Cells["Type"].Value = item.Type;
                        row.Cells["OrderReferenceID"].Value = item.OrderReferenceID;
                        row.Cells["Quantity"].Value = item.QuantityChanged > 0
                            ? "+" + item.QuantityChanged
                            : item.QuantityChanged.ToString();
                    }
                }
                finally // ---> ADDED
                {
                    if (!dgvStockHistory.IsDisposed)
                    {
                        dgvStockHistory.ResumeLayout();
                    }
                }
            }
            catch (OperationCanceledException)
            {
                // Expected when the form closes
            }
            catch (ObjectDisposedException)
            {
                // The form or its controls were disposed
            }
            catch (Exception ex)
            {
                // ---> CHANGED: Pass owner 'this' and use IsSafeUi()
                // if (!isClosing && !IsDisposed)
                // {
                //     MessageBox.Show(
                //         "Failed to load stock history: " + ex.Message,
                //         "Stock History Error",
                //         MessageBoxButtons.OK,
                //         MessageBoxIcon.Error);
                // }
                if (IsSafeUi())
                {
                    MessageBox.Show(
                        this,
                        "Failed to load stock history: " + ex.Message,
                        "Stock History Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            finally
            {
                isLoadingStockHistory = false;
                // ---> CHANGED: Guard loadingIndicatorStockHistory in finally
                // loadingIndicatorStockHistory.Visible = false;
                if (!this.IsDisposed && !this.Disposing &&
                    loadingIndicatorStockHistory != null && !loadingIndicatorStockHistory.IsDisposed)
                    loadingIndicatorStockHistory.Visible = false;
            }
        }

        private async void AdminInventoryContent_Load(object sender, EventArgs e)
        {
            if (!IsSafeUi()) return; // ---> ADDED
            InitializeFilters();

            // ---> CHANGED: Load products and stock history concurrently instead of sequentially
            // await LoadProductsAsync();
            // await LoadStockHistoryAsync();
            Task productsTask = LoadProductsAsync();
            Task historyTask = LoadStockHistoryAsync();
            await Task.WhenAll(productsTask, historyTask);
            if (!IsSafeUi()) return; // ---> ADDED

            CountProductStock();
        }

        private void filterOrSearchChange(object sender, EventArgs e)
        {
            if (!IsSafeUi()) return; // ---> ADDED
            if (loadingIndicatorInventory != null && !loadingIndicatorInventory.IsDisposed) // ---> ADDED
                loadingIndicatorInventory.Visible = true;
            ApplyFilters();
            if (loadingIndicatorInventory != null && !loadingIndicatorInventory.IsDisposed) // ---> ADDED
                loadingIndicatorInventory.Visible = false;
        }

        private async void btnAddProduct_Click(object sender, EventArgs e)
        {
            if (!IsSafeUi()) return; // ---> ADDED
            using (AdminInventoryAddProduct form = new AdminInventoryAddProduct(services))
            {
                DialogResult result = form.ShowDialog(this);

                if (result == DialogResult.OK && IsSafeUi()) // ---> CHANGED: added IsSafeUi() guard
                {
                    await LoadProductsAsync();
                    if (!IsSafeUi()) return; // ---> ADDED
                    CountProductStock();
                }
            }
        }

        private async void dgvInventory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (!IsSafeUi() || e.RowIndex < 0 || e.ColumnIndex < 0) // ---> CHANGED: added !IsSafeUi()
                return;

            DataGridViewRow row = dgvInventory.Rows[e.RowIndex];

            string productId = Convert.ToString(row.Tag);

            bool isActive = Convert.ToBoolean(dgvInventory.Rows[e.RowIndex].Cells["isActive"].Value);

            string columnName = dgvInventory.Columns[e.ColumnIndex].Name;

            if (!isActive)
            {
                if (columnName == "ArchiveRestoreProduct")
                {
                    DialogResult confirmation = MessageBox.Show(
                        this, // ---> ADDED: owner form
                        "Are you sure you want to restore this product?",
                        "Confirm Restore",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                        );

                    if (confirmation != DialogResult.Yes || !IsSafeUi()) // ---> CHANGED: added !IsSafeUi()
                        return;

                    try
                    {
                        bool restored = await adminProductService
                            .RestoreProductAsync(productId);

                        if (!IsSafeUi()) return; // ---> ADDED

                        if (restored)
                        {
                            MessageBox.Show(this, "Product restored successfully."); // ---> CHANGED: added owner 'this'

                            await LoadProductsAsync();
                            if (!IsSafeUi()) return; // ---> ADDED
                            CountProductStock();
                        }
                    }
                    catch (Exception ex)
                    {
                        if (IsSafeUi()) // ---> ADDED
                            MessageBox.Show(this, "Failed to restore product: " + ex.Message); // ---> CHANGED: added owner 'this'
                    }
                }

                return;
            }

            if (isActive && columnName == "ArchiveRestoreProduct")
            {
                DialogResult confirmation = MessageBox.Show(
                    this, // ---> ADDED: owner form
                    "Are you sure you want to archive this product?",
                    "Confirm Archive",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                    );

                if (confirmation != DialogResult.Yes || !IsSafeUi()) // ---> CHANGED: added !IsSafeUi()
                    return;

                try
                {
                    bool archived = await adminProductService.ArchiveProductAsync(productId);

                    if (!IsSafeUi()) return; // ---> ADDED

                    if (archived)
                    {
                        MessageBox.Show(this, "Product archived successfully."); // ---> CHANGED: added owner 'this'

                        await LoadProductsAsync();
                        if (!IsSafeUi()) return; // ---> ADDED
                        CountProductStock();
                    }
                }
                catch (Exception ex)
                {
                    if (IsSafeUi()) // ---> ADDED
                        MessageBox.Show(this, "Failed to archive product: " + ex.Message); // ---> CHANGED: added owner 'this'
                }
            }

            if (columnName == "ManageStock")
            {
                try
                {
                    dgvInventory.Enabled = false;

                    ProductDB product =
                        await adminProductService.GetProductByIdAsync(productId);

                    if (!IsSafeUi()) return; // ---> ADDED

                    if (product == null)
                    {
                        MessageBox.Show(
                            this, // ---> ADDED: owner form
                            "Product not found.",
                            "Manage Stock",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    if (!product.IsActive)
                    {
                        MessageBox.Show(
                            this, // ---> ADDED: owner form
                            "This product has been archived and cannot be adjusted.",
                            "Manage Stock",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    using (AdminInvetoryManageStock form =
                        new AdminInvetoryManageStock(
                            adminStockService,
                            product.Id,
                            product.SKU,
                            product.ProductName,
                            product.Category,
                            product.Brand,
                            product.StockQuantity))
                    {
                        DialogResult result = form.ShowDialog(this);

                        if (result == DialogResult.OK && IsSafeUi()) // ---> CHANGED: added IsSafeUi()
                        {
                            // Refresh product quantities and stock status.
                            await LoadProductsAsync();
                            if (!IsSafeUi()) return; // ---> ADDED

                            // Refresh the stock history table.
                            await LoadStockHistoryAsync();
                            if (!IsSafeUi()) return; // ---> ADDED
                            CountProductStock();
                        }
                    }
                }
                catch (Exception ex)
                {
                    if (IsSafeUi()) // ---> ADDED
                    {
                        MessageBox.Show(
                            this, // ---> ADDED: owner form
                            "Failed to open Manage Stock: " + ex.Message,
                            "Manage Stock Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
                finally
                {
                    if (!IsDisposed && !Disposing && dgvInventory != null && !dgvInventory.IsDisposed) // ---> CHANGED: added safety checks
                        dgvInventory.Enabled = true;
                }

                return;
            }

            if (columnName == "Actions")
            {
                dgvInventory.Enabled = false;

                try // ---> ADDED: ensures dgvInventory.Enabled is restored even if GetProductByIdAsync throws
                {
                    ProductDB product = await adminProductService.GetProductByIdAsync(productId);

                    if (!IsSafeUi()) return; // ---> ADDED

                    if (product == null)
                    {
                        MessageBox.Show(this, "Product not found."); // ---> CHANGED: added owner 'this'
                        return;
                    }

                    using (AdminInventoryAddProduct form = new AdminInventoryAddProduct(services, product))
                    {
                        DialogResult result = form.ShowDialog(this);

                        if (result == DialogResult.OK && IsSafeUi()) // ---> CHANGED: added IsSafeUi()
                        {
                            await LoadProductsAsync();
                            if (!IsSafeUi()) return; // ---> ADDED
                            CountProductStock();
                        }
                    }
                }
                finally // ---> ADDED
                {
                    if (!IsDisposed && !Disposing && dgvInventory != null && !dgvInventory.IsDisposed)
                        dgvInventory.Enabled = true;
                }
            }

        }

        private void CountProductStock()
        {
            // ---> ADDED: Guard grid and summary labels before reading/updating
            if (!IsSafeUi() || dgvInventory == null || dgvInventory.IsDisposed)
                return;

            int activeProducts = 0;
            int lowStock = 0;
            int outOfStock = 0;

            foreach (DataGridViewRow row in dgvInventory.Rows)
            {
                if (row.IsNewRow)
                    continue;

                bool isActive = Convert.ToBoolean(
                    row.Cells["IsActive"].Value);

                if (!isActive)
                    continue;

                int stock = Convert.ToInt32(
                    row.Cells["Stock"].Value);

                activeProducts++;

                if (stock <= 0)
                    outOfStock++;
                else if (stock <= 5)
                    lowStock++;
            }

            if (lblActiveProducts != null && !lblActiveProducts.IsDisposed) // ---> ADDED
                lblActiveProducts.Text = activeProducts.ToString();
            if (lblLowStock != null && !lblLowStock.IsDisposed) // ---> ADDED
                lblLowStock.Text = lowStock.ToString();
            if (lblOutOfStock != null && !lblOutOfStock.IsDisposed) // ---> ADDED
                lblOutOfStock.Text = outOfStock.ToString();
        }

        private void txtBoxSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }
    }
}