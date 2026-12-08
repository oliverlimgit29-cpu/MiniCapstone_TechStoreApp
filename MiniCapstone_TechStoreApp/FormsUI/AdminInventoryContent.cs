using MiniCapstone_TechStoreApp.Helper;
using MiniCapstone_TechStoreApp.Models;
using MiniCapstone_TechStoreApp.Services;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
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

        private bool isLoadingProducts;
        private bool isLoadingStockHistory;
        private bool isClosing;
        private bool isCleanedUp;

        private readonly System.Windows.Forms.Timer searchDebounceTimer = new System.Windows.Forms.Timer { Interval = 200 };

        public AdminInventoryContent()
        {
            InitializeComponent();

            dgvInventory.AutoGenerateColumns = false;
        }

        public AdminInventoryContent(ServiceHelper services) : this()
        {
            if (services == null)
                throw new ArgumentNullException(nameof(services));

            this.services = services;

            adminInventoryService = services.AdminInventoryService;
            adminProductService = services.AdminProductService;
            adminStockService = services.AdminStockService;

            InitializeFilters();

            this.FormClosing += AdminInventoryContent_FormClosing;
            this.Disposed += AdminInventoryContent_Disposed;
        }

        private bool IsFormOrGridDisposed()
        {
            return IsDisposed ||
                   Disposing ||
                   isClosing ||
                   (dgvInventory != null && (dgvInventory.IsDisposed || dgvInventory.Disposing)) ||
                   (dgvStockHistory != null && (dgvStockHistory.IsDisposed || dgvStockHistory.Disposing));
        }

        private void AdminInventoryContent_FormClosing(object sender, FormClosingEventArgs e)
        {
            isClosing = true;
            searchDebounceTimer.Stop();
        }

        private void AdminInventoryContent_Disposed(object sender, EventArgs e)
        {
            isClosing = true;
            CleanupResources();
        }

        private void CleanupResources()
        {
            if (isCleanedUp)
                return;

            isCleanedUp = true;
            searchDebounceTimer.Stop();
            searchDebounceTimer.Tick -= SearchDebounceTimer_Tick;
            searchDebounceTimer.Dispose();
        }

        private void SearchDebounceTimer_Tick(object sender, EventArgs e)
        {
            searchDebounceTimer.Stop();

            if (IsFormOrGridDisposed())
                return;

            if (loadingIndicatorInventory != null && !loadingIndicatorInventory.IsDisposed)
                loadingIndicatorInventory.Visible = true;

            try
            {
                ApplyFilters();
            }
            finally
            {
                if (!IsDisposed && !Disposing &&
                    loadingIndicatorInventory != null && !loadingIndicatorInventory.IsDisposed)
                {
                    loadingIndicatorInventory.Visible = false;
                }
            }
        }

        private void txtBoxSearch_TextChanged(object sender, EventArgs e)
        {
            if (IsFormOrGridDisposed())
                return;

            searchDebounceTimer.Stop();
            searchDebounceTimer.Start();
        }

        private void SetFormEnabled(bool enabled)
        {
            if (IsDisposed || Disposing)
                return;

            foreach (Control control in this.Controls)
            {
                if (control != null && !control.IsDisposed)
                {
                    control.Enabled = enabled;
                }
            }
        }

        private void InitializeFilters()
        {
            if (IsFormOrGridDisposed())
                return;

            if (cmbCategories.Items.Count > 0) cmbCategories.SelectedIndex = 0;
            if (cmbBrands.Items.Count > 0) cmbBrands.SelectedIndex = 0;
            if (cmbStockStatus.Items.Count > 0) cmbStockStatus.SelectedIndex = 0;
        }

        private async Task LoadProductsAsync()
        {
            if (isLoadingProducts || IsFormOrGridDisposed() || adminInventoryService == null)
                return;

            isLoadingProducts = true;

            if (loadingIndicatorInventory != null && !loadingIndicatorInventory.IsDisposed)
                loadingIndicatorInventory.Visible = true;

            try
            {
                SetFormEnabled(false);

                List<ProductDB> fetched = await adminInventoryService.GetAllProductsAsync();

                if (IsFormOrGridDisposed() || fetched == null)
                    return;

                allProducts = fetched
                    .OrderByDescending(p => p.IsActive)
                    .ThenBy(p => p.ProductName)
                    .ToList();

                DisplayProducts(allProducts);
            }
            catch (ObjectDisposedException)
            {
                // The form or its controls were disposed
            }
            catch (Exception ex)
            {
                if (!IsFormOrGridDisposed())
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

                if (!IsDisposed && !Disposing)
                {
                    SetFormEnabled(true);

                    if (loadingIndicatorInventory != null && !loadingIndicatorInventory.IsDisposed)
                        loadingIndicatorInventory.Visible = false;
                }
            }
        }

        private void DisplayProducts(List<ProductDB> products)
        {
            if (IsFormOrGridDisposed() || products == null)
                return;

            try
            {
                dgvInventory.Rows.Clear();

                foreach (ProductDB p in products)
                {
                    if (IsFormOrGridDisposed())
                        return;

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
            catch (ObjectDisposedException)
            {
                // The form or its controls were disposed
            }
            catch (Exception ex)
            {
                if (!IsFormOrGridDisposed())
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
            if (IsFormOrGridDisposed() || allProducts == null)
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

            DisplayProducts(filteredProducts);
        }

        private async Task LoadStockHistoryAsync()
        {
            if (isLoadingStockHistory || IsFormOrGridDisposed() || adminStockService == null)
                return;

            isLoadingStockHistory = true;

            if (loadingIndicatorStockHistory != null && !loadingIndicatorStockHistory.IsDisposed)
                loadingIndicatorStockHistory.Visible = true;

            try
            {
                SetFormEnabled(false);
                List<AdminStockHistoryRow> history = await adminStockService.GetStockHistoryAsync();

                if (IsFormOrGridDisposed() || history == null)
                    return;

                dgvStockHistory.Rows.Clear();

                foreach (AdminStockHistoryRow item in history)
                {
                    if (IsFormOrGridDisposed())
                        return;

                    int rowIndex = dgvStockHistory.Rows.Add();
                    DataGridViewRow row = dgvStockHistory.Rows[rowIndex];

                    row.Cells["Date"].Value = item.Date.ToString("MMM dd, yyyy hh:mm tt");
                    row.Cells["SKUStock"].Value = item.SKU;
                    row.Cells["Type"].Value = item.Type;
                    row.Cells["OrderReferenceID"].Value = item.OrderReferenceID;
                    row.Cells["Quantity"].Value = item.QuantityChanged > 0
                        ? "+" + item.QuantityChanged
                        : item.QuantityChanged.ToString();
                }
            }
            catch (ObjectDisposedException)
            {
                // The form or its controls were disposed
            }
            catch (Exception ex)
            {
                if (!IsFormOrGridDisposed())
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
                SetFormEnabled(true);
                loadingIndicatorStockHistory.Visible = false;
                //if (!IsDisposed && !Disposing &&
                //    loadingIndicatorStockHistory != null && !loadingIndicatorStockHistory.IsDisposed)
                //{


                //}
            }
        }

        private async void AdminInventoryContent_Load(object sender, EventArgs e)
        {
            if (IsFormOrGridDisposed())
                return;

            InitializeFilters();
            CountProductStock();

            await LoadStockHistoryAsync();
            if (IsFormOrGridDisposed())
                return;

            await LoadProductsAsync();
            if (IsFormOrGridDisposed())
                return;
        }

        private void filterOrSearchChange(object sender, EventArgs e)
        {
            if (IsFormOrGridDisposed())
                return;

            searchDebounceTimer.Stop();

            if (loadingIndicatorInventory != null && !loadingIndicatorInventory.IsDisposed)
                loadingIndicatorInventory.Visible = true;

            try
            {
                ApplyFilters();
            }
            finally
            {
                if (!IsDisposed && !Disposing &&
                    loadingIndicatorInventory != null && !loadingIndicatorInventory.IsDisposed)
                {
                    loadingIndicatorInventory.Visible = false;
                }
            }
        }

        private async void btnAddProduct_Click(object sender, EventArgs e)
        {
            if (IsFormOrGridDisposed())
                return;

            using (AdminInventoryAddProduct form = new AdminInventoryAddProduct(services))
            {
                DialogResult result = form.ShowDialog(this);

                if (result == DialogResult.OK && !IsFormOrGridDisposed())
                {
                    await LoadProductsAsync();
                    if (!IsFormOrGridDisposed())
                        CountProductStock();
                }
            }
        }

        private async void dgvInventory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (IsFormOrGridDisposed() || e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            DataGridViewRow row = dgvInventory.Rows[e.RowIndex];
            string productId = Convert.ToString(row.Tag);
            bool isActive = Convert.ToBoolean(row.Cells["isActive"].Value);
            string columnName = dgvInventory.Columns[e.ColumnIndex].Name;

            if (!isActive)
            {
                if (columnName == "ArchiveRestoreProduct")
                {
                    DialogResult confirmation = MessageBox.Show(
                        this,
                        "Are you sure you want to restore this product?",
                        "Confirm Restore",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );

                    if (confirmation != DialogResult.Yes || IsFormOrGridDisposed())
                        return;

                    try
                    {
                        bool restored = await adminProductService.RestoreProductAsync(productId);
                        if (IsFormOrGridDisposed())
                            return;

                        if (restored)
                        {
                            MessageBox.Show(this, "Product restored successfully.");
                            await LoadProductsAsync();
                            if (!IsFormOrGridDisposed())
                                CountProductStock();
                        }
                    }
                    catch (Exception ex)
                    {
                        if (!IsFormOrGridDisposed())
                            MessageBox.Show(this, "Failed to restore product: " + ex.Message);
                    }
                }

                return;
            }

            if (columnName == "ArchiveRestoreProduct")
            {
                DialogResult confirmation = MessageBox.Show(
                    this,
                    "Are you sure you want to archive this product?",
                    "Confirm Archive",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (confirmation != DialogResult.Yes || IsFormOrGridDisposed())
                    return;

                try
                {
                    bool archived = await adminProductService.ArchiveProductAsync(productId);
                    if (IsFormOrGridDisposed())
                        return;

                    if (archived)
                    {
                        MessageBox.Show(this, "Product archived successfully.");
                        await LoadProductsAsync();
                        if (!IsFormOrGridDisposed())
                            CountProductStock();
                    }
                }
                catch (Exception ex)
                {
                    if (!IsFormOrGridDisposed())
                        MessageBox.Show(this, "Failed to archive product: " + ex.Message);
                }
            }

            if (columnName == "ManageStock")
            {
                try
                {
                    dgvInventory.Enabled = false;

                    ProductDB product = await adminProductService.GetProductByIdAsync(productId);
                    if (IsFormOrGridDisposed())
                        return;

                    if (product == null)
                    {
                        MessageBox.Show(
                            this,
                            "Product not found.",
                            "Manage Stock",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    if (!product.IsActive)
                    {
                        MessageBox.Show(
                            this,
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

                        if (result == DialogResult.OK && !IsFormOrGridDisposed())
                        {
                            await LoadProductsAsync();
                            if (IsFormOrGridDisposed())
                                return;

                            await LoadStockHistoryAsync();
                            if (!IsFormOrGridDisposed())
                                CountProductStock();
                        }
                    }
                }
                catch (Exception ex)
                {
                    if (!IsFormOrGridDisposed())
                    {
                        MessageBox.Show(
                            this,
                            "Failed to open Manage Stock: " + ex.Message,
                            "Manage Stock Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
                finally
                {
                    if (!IsDisposed && !Disposing && dgvInventory != null && !dgvInventory.IsDisposed)
                        dgvInventory.Enabled = true;
                }

                return;
            }

            if (columnName == "Actions")
            {
                dgvInventory.Enabled = false;

                try
                {
                    ProductDB product = await adminProductService.GetProductByIdAsync(productId);
                    if (IsFormOrGridDisposed())
                        return;

                    if (product == null)
                    {
                        MessageBox.Show(this, "Product not found.");
                        return;
                    }

                    using (AdminInventoryAddProduct form = new AdminInventoryAddProduct(services, product))
                    {
                        DialogResult result = form.ShowDialog(this);

                        if (result == DialogResult.OK && !IsFormOrGridDisposed())
                        {
                            await LoadProductsAsync();
                            if (!IsFormOrGridDisposed())
                                CountProductStock();
                        }
                    }
                }
                finally
                {
                    if (!IsDisposed && !Disposing && dgvInventory != null && !dgvInventory.IsDisposed)
                        dgvInventory.Enabled = true;
                }
            }
        }

        private void CountProductStock()
        {
            if (IsFormOrGridDisposed())
                return;

            int activeProducts = 0;
            int lowStock = 0;
            int outOfStock = 0;

            foreach (DataGridViewRow row in dgvInventory.Rows)
            {
                if (row.IsNewRow)
                    continue;

                bool isActive = Convert.ToBoolean(row.Cells["IsActive"].Value);
                if (!isActive)
                    continue;

                int stock = Convert.ToInt32(row.Cells["Stock"].Value);
                activeProducts++;

                if (stock <= 0)
                    outOfStock++;
                else if (stock <= 5)
                    lowStock++;
            }

            if (!IsDisposed && !Disposing)
            {
                if (lblActiveProducts != null && !lblActiveProducts.IsDisposed)
                    lblActiveProducts.Text = activeProducts.ToString();
                if (lblLowStock != null && !lblLowStock.IsDisposed)
                    lblLowStock.Text = lowStock.ToString();
                if (lblOutOfStock != null && !lblOutOfStock.IsDisposed)
                    lblOutOfStock.Text = outOfStock.ToString();
            }
        }
    }
}




//using MiniCapstone_TechStoreApp.DatabaseMongoDB;
//using MiniCapstone_TechStoreApp.Helper;
//using MiniCapstone_TechStoreApp.Models;
//using MiniCapstone_TechStoreApp.Services;
//using MongoDB.Driver;
//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Drawing;
//using System.IO;
//using System.Linq;
//using System.Text;
//using System.Threading;
//using System.Threading.Tasks;
//using System.Windows.Forms;

//namespace MiniCapstone_TechStoreApp.FormsUI
//{
//    public partial class AdminInventoryContent : Form
//    {
//        private readonly AdminInventoryService adminInventoryService;
//        private readonly AdminProductService adminProductService;
//        private readonly AdminStockService adminStockService;
//        private List<ProductDB> allProducts = new List<ProductDB>();
//        private ServiceHelper services;

//        private CancellationTokenSource loadCts;
//        private bool isLoading;
//        private bool isClosing;

//        private readonly System.Windows.Forms.Timer searchDebounceTimer = new System.Windows.Forms.Timer { Interval = 200 };

//        public AdminInventoryContent(ServiceHelper services)
//        {
//            InitializeComponent();
//            this.DoubleBuffered = true;
//            dgvInventory.AutoGenerateColumns = false;

//            this.services = services;
//            adminInventoryService = services.AdminInventoryService;
//            adminProductService = services.AdminProductService;
//            adminStockService = services.AdminStockService;

//            searchDebounceTimer.Tick += SearchDebounceTimer_Tick;

//        }

//        private void SearchDebounceTimer_Tick(object sender, EventArgs e)
//        {
//            searchDebounceTimer.Stop();

//            if (loadingIndicatorInventory != null && !loadingIndicatorInventory.IsDisposed)
//                loadingIndicatorInventory.Visible = true;

//            try
//            {
//                ApplyFilters();
//            }
//            finally
//            {
//                    loadingIndicatorInventory.Visible = false;
//            }
//        }

//        private void txtBoxSearch_TextChanged(object sender, EventArgs e)
//        {
//            searchDebounceTimer.Stop();
//            searchDebounceTimer.Start();
//        }

//        private void SetFormEnabled(bool enabled)
//        {
//            foreach (Control control in this.Controls)
//            {
//                control.Enabled = enabled;
//            }
//        }

//        private void InitializeFilters()
//        {
//            cmbCategories.SelectedIndex = 0;
//            cmbBrands.SelectedIndex = 0;
//            cmbStockStatus.SelectedIndex = 0;
//        }

//        private async Task LoadProductsAsync()
//        {
//            if (isLoading || isClosing)
//                return;

//            isLoading = true;

//            loadCts = new CancellationTokenSource();
//            CancellationToken token = loadCts.Token;

//            loadingIndicatorInventory.Visible = true;

//            try
//            {
//                SetFormEnabled(false);
//                allProducts = await adminInventoryService.GetAllProductsAsync();

//                if (token.IsCancellationRequested ||
//                    IsDisposed ||
//                    Disposing ||
//                    !IsHandleCreated)
//                    return;

//                allProducts = allProducts
//                            .OrderByDescending(p => p.IsActive)
//                            .ThenBy(p => p.ProductName)
//                            .ToList();

//                DisplayProducts(allProducts);
//                SetFormEnabled(true);
//            }
//            catch (OperationCanceledException)
//            {
//                // Expected when the form closes
//            }
//            catch (ObjectDisposedException)
//            {
//                // The form or its controls were disposed
//            }
//            catch (Exception ex)
//            {
//                if (!isClosing && !IsDisposed)
//                {
//                    MessageBox.Show(
//                        "Failed to load products: " + ex.Message
//                    );
//                }
//            }
//            finally
//            {
//                isLoading = false;
//                loadingIndicatorInventory.Visible = false;
//                if (loadCts != null)
//                {
//                    loadCts.Dispose();
//                    loadCts = null;
//                }
//            }
//        }

//        private void DisplayProducts(List<ProductDB> products)
//        {
//            //loadCts = new CancellationTokenSource();
//            //CancellationToken token = loadCts.Token;

//            try
//            {
//                dgvInventory.Rows.Clear();

//                foreach (ProductDB p in products)
//                {
//                    //if (token.IsCancellationRequested || IsDisposed || Disposing)
//                    //    return;

//                    //Image productImage = ImageHelper.ConvertBytesToImage(p.ImageData);

//                    string stockStatus = p.StockQuantity <= 0
//                        ? "Out of Stock"
//                        : p.StockQuantity <= 5
//                            ? "Low Stock"
//                            : "In Stock";

//                    int rowIndex = dgvInventory.Rows.Add();

//                    DataGridViewRow row = dgvInventory.Rows[rowIndex];

//                    row.Cells["IsActive"].Value = p.IsActive;

//                    if (stockStatus == "Out of Stock")
//                    {
//                        row.Cells["Status"].Style.ForeColor = Color.Red;
//                        row.Cells["Status"].Style.SelectionForeColor = Color.Red;
//                    }
//                    else if (stockStatus == "Low Stock")
//                    {
//                        row.Cells["Status"].Style.ForeColor = Color.Goldenrod;
//                        row.Cells["Status"].Style.SelectionForeColor = Color.Goldenrod;
//                    }
//                    else if (stockStatus == "In Stock")
//                    {
//                        row.Cells["Status"].Style.ForeColor = Color.Green;
//                        row.Cells["Status"].Style.SelectionForeColor = Color.Green;
//                    }

//                    if (!p.IsActive)
//                    {
//                        row.DefaultCellStyle.BackColor = Color.Gainsboro;
//                        row.DefaultCellStyle.ForeColor = Color.DarkGray;
//                        row.DefaultCellStyle.SelectionBackColor = Color.Gray;
//                        row.DefaultCellStyle.SelectionForeColor = Color.White;
//                    }

//                    //row.Cells["ProductImage"].Value = productImage;
//                    row.Cells["ProductName"].Value = p.ProductName;
//                    row.Cells["SKU"].Value = p.SKU;
//                    row.Cells["Category"].Value = p.Category;
//                    row.Cells["Brand"].Value = p.Brand;
//                    row.Cells["Price"].Value = p.Price;
//                    row.Cells["Stock"].Value = p.StockQuantity;
//                    row.Cells["Status"].Value = stockStatus;
//                    row.Cells["Actions"].Value = "🖉";
//                    row.Cells["ManageStock"].Value = "📦";
//                    row.Cells["ArchiveRestoreProduct"].Value = p.IsActive ? "🗑️" : "↩";

//                    row.Cells["Actions"].ToolTipText = "Edit Product";
//                    row.Cells["ManageStock"].ToolTipText = "Manage Stock";
//                    row.Cells["ArchiveRestoreProduct"].ToolTipText = p.IsActive
//                        ? "Archive Product"
//                        : "Restore Product";


//                    row.Tag = p.Id;
//                }
//            }
//            catch (OperationCanceledException)
//            {
//                // Expected when the form closes
//            }
//            catch (ObjectDisposedException)
//            {
//                // The form or its controls were disposed
//            }
//            catch (Exception ex)
//            {
//                if (!isClosing && !IsDisposed)
//                {
//                    MessageBox.Show(
//                        "Failed to load products: " + ex.Message,
//                        "Inventory Error",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Error
//                    );
//                }
//            }
//            finally
//            {
//                //isLoading = false;

//                //if (loadCts != null)
//                //{
//                //    loadCts.Dispose();
//                //    loadCts = null;
//                //}
//            }
//        }

//        private void ApplyFilters()
//        {
//            string search = txtBoxSearch.Text.Trim();
//            string category = cmbCategories.Text;
//            string brand = cmbBrands.Text;
//            string status = cmbStockStatus.Text;

//            List<ProductDB> filteredProducts =
//                adminInventoryService.FilterProducts(
//                    allProducts,
//                    search,
//                    category,
//                    brand,
//                    status
//                );

//            DisplayProducts(filteredProducts);
//        }

//        private async Task LoadStockHistoryAsync()
//        {
//            if (isLoading || isClosing)
//                return;

//            isLoading = true;

//            loadCts = new CancellationTokenSource();
//            CancellationToken token = loadCts.Token;

//            loadingIndicatorStockHistory.Visible = true;
//            try
//            {
//                List<AdminStockHistoryRow> history = await adminStockService.GetStockHistoryAsync();

//                if (token.IsCancellationRequested ||
//                    IsDisposed ||
//                    Disposing ||
//                    !IsHandleCreated)
//                    return;

//                dgvStockHistory.Rows.Clear();

//                foreach (AdminStockHistoryRow item in history)
//                {
//                    if (token.IsCancellationRequested ||
//                   IsDisposed ||
//                   Disposing)
//                        return;

//                    int rowIndex = dgvStockHistory.Rows.Add();
//                    DataGridViewRow row = dgvStockHistory.Rows[rowIndex];



//                    row.Cells["Date"].Value = item.Date.ToString("MMM dd, yyyy hh:mm tt");

//                    // The designer's existing Product column is relabeled SKU.
//                    row.Cells["SKUStock"].Value = item.SKU;
//                    row.Cells["Type"].Value = item.Type;
//                    row.Cells["OrderReferenceID"].Value = item.OrderReferenceID;
//                    row.Cells["Quantity"].Value = item.QuantityChanged > 0
//                        ? "+" + item.QuantityChanged
//                        : item.QuantityChanged.ToString();
//                }
//            }
//            catch (OperationCanceledException)
//            {
//                // Expected when the form closes
//            }
//            catch (ObjectDisposedException)
//            {
//                // The form or its controls were disposed
//            }
//            catch (Exception ex)
//            {
//                if (!isClosing && !IsDisposed)
//                {
//                    MessageBox.Show(
//                        "Failed to load stock history: " + ex.Message,
//                        "Stock History Error",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Error);
//                }
//            }
//            finally
//            {
//                isLoading = false;
//                loadingIndicatorStockHistory.Visible = false;
//                if (loadCts != null)
//                {
//                    loadCts.Dispose();
//                    loadCts = null;
//                }
//            }
//        }

//        private async void AdminInventoryContent_Load(object sender, EventArgs e)
//        {
//            InitializeFilters();

//            await LoadProductsAsync();

//            await LoadStockHistoryAsync();

//            CountProductStock();
//        }

//        private void filterOrSearchChange(object sender, EventArgs e)
//        {
//            loadingIndicatorInventory.Visible = true;
//            ApplyFilters();
//            loadingIndicatorInventory.Visible = false;
//        }

//        private async void btnAddProduct_Click(object sender, EventArgs e)
//        {
//            using (AdminInventoryAddProduct form = new AdminInventoryAddProduct(services))
//            {
//                DialogResult result = form.ShowDialog(this);

//                if (result == DialogResult.OK)
//                {
//                    await LoadProductsAsync();
//                    CountProductStock();
//                }
//            }
//        }

//        private async void dgvInventory_CellContentClick(object sender, DataGridViewCellEventArgs e)
//        {
//            if (e.RowIndex < 0 || e.ColumnIndex < 0)
//                return;

//            DataGridViewRow row = dgvInventory.Rows[e.RowIndex];

//            string productId = Convert.ToString(row.Tag);

//            bool isActive = Convert.ToBoolean(dgvInventory.Rows[e.RowIndex].Cells["isActive"].Value);

//            string columnName = dgvInventory.Columns[e.ColumnIndex].Name;

//            if (!isActive)
//            {
//                if (columnName == "ArchiveRestoreProduct")
//                {
//                    DialogResult confirmation = MessageBox.Show(
//                        "Are you sure you want to restore this product?",
//                        "Confirm Restore",
//                        MessageBoxButtons.YesNo,
//                        MessageBoxIcon.Question
//                        );

//                    if (confirmation != DialogResult.Yes)
//                        return;

//                    try
//                    {
//                        bool restored = await adminProductService
//                            .RestoreProductAsync(productId);

//                        if (restored)
//                        {
//                            MessageBox.Show("Product restored successfully.");

//                            await LoadProductsAsync();
//                            CountProductStock();
//                        }
//                    }
//                    catch (Exception ex)
//                    {
//                        MessageBox.Show("Failed to restore product: " + ex.Message);
//                    }
//                }

//                return;
//            }

//            if (isActive && columnName == "ArchiveRestoreProduct")
//            {
//                DialogResult confirmation = MessageBox.Show(
//                    "Are you sure you want to archive this product?",
//                    "Confirm Archive",
//                    MessageBoxButtons.YesNo,
//                    MessageBoxIcon.Warning
//                    );

//                if (confirmation != DialogResult.Yes)
//                    return;

//                try
//                {
//                    bool archived = await adminProductService.ArchiveProductAsync(productId);

//                    if (archived)
//                    {
//                        MessageBox.Show("Product archived successfully.");

//                        await LoadProductsAsync();
//                        CountProductStock();
//                    }
//                }
//                catch (Exception ex)
//                {
//                    MessageBox.Show("Failed to archive product: " + ex.Message);
//                }
//            }

//            if (columnName == "ManageStock")
//            {
//                try
//                {
//                    dgvInventory.Enabled = false;

//                    ProductDB product =
//                        await adminProductService.GetProductByIdAsync(productId);

//                    if (product == null)
//                    {
//                        MessageBox.Show(
//                            "Product not found.",
//                            "Manage Stock",
//                            MessageBoxButtons.OK,
//                            MessageBoxIcon.Warning);
//                        return;
//                    }

//                    if (!product.IsActive)
//                    {
//                        MessageBox.Show(
//                            "This product has been archived and cannot be adjusted.",
//                            "Manage Stock",
//                            MessageBoxButtons.OK,
//                            MessageBoxIcon.Warning);
//                        return;
//                    }

//                    using (AdminInvetoryManageStock form =
//                        new AdminInvetoryManageStock(
//                            adminStockService,
//                            product.Id,
//                            product.SKU,
//                            product.ProductName,
//                            product.Category,
//                            product.Brand,
//                            product.StockQuantity))
//                    {
//                        DialogResult result = form.ShowDialog(this);

//                        if (result == DialogResult.OK)
//                        {
//                            // Refresh product quantities and stock status.
//                            await LoadProductsAsync();

//                            // Refresh the stock history table.
//                            await LoadStockHistoryAsync();
//                            CountProductStock();
//                        }
//                    }
//                }
//                catch (Exception ex)
//                {
//                    MessageBox.Show(
//                        "Failed to open Manage Stock: " + ex.Message,
//                        "Manage Stock Error",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Error);
//                }
//                finally
//                {
//                    if (!IsDisposed)
//                        dgvInventory.Enabled = true;
//                }

//                return;
//            }

//            if (columnName == "Actions")
//            {
//                dgvInventory.Enabled = false;

//                ProductDB product = await adminProductService.GetProductByIdAsync(productId);

//                if (product == null)
//                {
//                    MessageBox.Show("Product not found.");
//                    return;
//                }

//                using (AdminInventoryAddProduct form = new AdminInventoryAddProduct(services, product))
//                {
//                    DialogResult result = form.ShowDialog(this);

//                    if (result == DialogResult.OK)
//                    {
//                        await LoadProductsAsync();
//                        CountProductStock();
//                    }
//                }
//                dgvInventory.Enabled = true;
//            }

//        }

//        private void CountProductStock()
//        {
//            int activeProducts = 0;
//            int lowStock = 0;
//            int outOfStock = 0;

//            foreach (DataGridViewRow row in dgvInventory.Rows)
//            {
//                if (row.IsNewRow)
//                    continue;

//                bool isActive = Convert.ToBoolean(
//                    row.Cells["IsActive"].Value);

//                if (!isActive)
//                    continue;

//                int stock = Convert.ToInt32(
//                    row.Cells["Stock"].Value);

//                activeProducts++;

//                if (stock <= 0)
//                    outOfStock++;
//                else if (stock <= 5)
//                    lowStock++;
//            }

//            lblActiveProducts.Text = activeProducts.ToString();
//            lblLowStock.Text = lowStock.ToString();
//            lblOutOfStock.Text = outOfStock.ToString();
//        }

//        //private void txtBoxSearch_TextChanged(object sender, EventArgs e)
//        //{
//        //    ApplyFilters();
//        //}
//    }
//}





//using MiniCapstone_TechStoreApp.DatabaseMongoDB;
//using MiniCapstone_TechStoreApp.Helper;
//using MiniCapstone_TechStoreApp.Models;
//using MiniCapstone_TechStoreApp.Services;
//using MongoDB.Driver;
//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Drawing;
//using System.IO;
//using System.Linq;
//using System.Text;
//using System.Threading;
//using System.Threading.Tasks;
//using System.Windows.Forms;

//namespace MiniCapstone_TechStoreApp.FormsUI
//{
//    public partial class AdminInventoryContent : Form
//    {
//        private readonly AdminInventoryService adminInventoryService;
//        private readonly AdminProductService adminProductService;
//        private readonly AdminStockService adminStockService;
//        private List<ProductDB> allProducts = new List<ProductDB>();
//        private ServiceHelper services;

//        // ---> ADDED: Per-product image cache and separate loading flags for products vs. stock history
//        private readonly Dictionary<string, Image> _imageCache = new Dictionary<string, Image>();
//        private CancellationTokenSource loadCts;
//        private bool isLoadingProducts;
//        private bool isLoadingStockHistory;
//        private bool isClosing;
//        private bool isCleanedUp;

//        public AdminInventoryContent(ServiceHelper services)
//        {
//            InitializeComponent();

//            dgvInventory.AutoGenerateColumns = false;

//            this.services = services;
//            adminInventoryService = services.AdminInventoryService;
//            adminProductService = services.AdminProductService;
//            adminStockService = services.AdminStockService;

//            // ---> ADDED: Initialize filter defaults before wiring Load so default selection doesn't trigger an early filter pass
//            InitializeFilters();
//            this.Load += AdminInventoryContent_Load;
//            this.FormClosing += AdminInventoryContent_FormClosing;
//            this.Disposed += AdminInventoryContent_Disposed;
//        }

//        // ---> ADDED: Quick guard for form disposal/closing during or after async operations
//        private bool IsSafeUi()
//        {
//            return !this.IsDisposed && !this.Disposing && !isClosing;
//        }

//        private void AdminInventoryContent_FormClosing(object sender, FormClosingEventArgs e)
//        {
//            isClosing = true;
//            CancelPendingLoad();
//        }

//        private void AdminInventoryContent_Disposed(object sender, EventArgs e)
//        {
//            isClosing = true;
//            CleanupInventoryResources();
//        }

//        private void CancelPendingLoad()
//        {
//            if (loadCts != null)
//            {
//                try
//                {
//                    loadCts.Cancel();
//                }
//                catch (ObjectDisposedException)
//                {
//                    // Already disposed
//                }
//            }
//        }

//        // ---> CHANGED: Avoid duplicate Dispose(bool) override with Designer.cs; clean up resources safely instead
//        // protected override void Dispose(bool disposing)
//        private void CleanupInventoryResources()
//        {
//            if (isCleanedUp)
//            {
//                return;
//            }
//            isCleanedUp = true;

//            CancelPendingLoad();
//            if (loadCts != null)
//            {
//                loadCts.Dispose();
//                loadCts = null;
//            }

//            foreach (Image cachedImage in _imageCache.Values)
//            {
//                if (cachedImage != null)
//                {
//                    cachedImage.Dispose();
//                }
//            }
//            _imageCache.Clear();
//        }

//        // ---> ADDED: Cache decoded product images by product Id to avoid repeated byte-array decoding
//        private Image GetCachedProductImage(ProductDB product)
//        {
//            if (product == null || product.ImageData == null || product.ImageData.Length == 0)
//            {
//                return null;
//            }

//            Image existing;
//            if (!string.IsNullOrWhiteSpace(product.Id) && _imageCache.TryGetValue(product.Id, out existing))
//            {
//                return existing;
//            }

//            Image decoded = ImageHelper.ConvertBytesToImage(product.ImageData);
//            if (decoded != null && !string.IsNullOrWhiteSpace(product.Id))
//            {
//                _imageCache[product.Id] = decoded;
//            }

//            return decoded;
//        }

//        private void SetFormEnabled(bool enabled)
//        {
//            foreach (Control control in this.Controls)
//            {
//                control.Enabled = enabled;
//            }
//        }

//        private void InitializeFilters()
//        {
//            if (cmbCategories.Items.Count > 0) cmbCategories.SelectedIndex = 0;
//            if (cmbBrands.Items.Count > 0) cmbBrands.SelectedIndex = 0;
//            if (cmbStockStatus.Items.Count > 0) cmbStockStatus.SelectedIndex = 0;
//        }

//        private async Task LoadProductsAsync()
//        {
//            // ---> CHANGED: Use dedicated isLoadingProducts flag instead of shared isLoading
//            // if (isLoading || isClosing)
//            //     return;
//            if (isLoadingProducts || !IsSafeUi())
//                return;

//            isLoadingProducts = true;

//            // ---> ADDED: Cancel and dispose any prior CancellationTokenSource before creating a new one
//            if (loadCts != null)
//            {
//                try
//                {
//                    loadCts.Cancel();
//                }
//                catch (ObjectDisposedException)
//                {
//                    // Already disposed
//                }
//                loadCts.Dispose();
//                loadCts = null;
//            }

//            loadCts = new CancellationTokenSource();
//            CancellationToken token = loadCts.Token;

//            // ---> CHANGED: Guard loadingIndicatorInventory before accessing
//            // loadingIndicatorInventory.Visible = true;
//            if (loadingIndicatorInventory != null && !loadingIndicatorInventory.IsDisposed)
//                loadingIndicatorInventory.Visible = true;
//            try
//            {
//                //SetFormEnabled(false);
//                allProducts = await adminInventoryService.GetAllProductsAsync();

//                if (token.IsCancellationRequested ||
//                    !IsSafeUi() ||
//                    !IsHandleCreated ||
//                    allProducts == null)
//                    return;

//                allProducts = allProducts
//                            .OrderByDescending(p => p.IsActive)
//                            .ThenBy(p => p.ProductName)
//                            .ToList();

//                DisplayProducts(allProducts, token);
//                //SetFormEnabled(true);
//            }
//            catch (OperationCanceledException)
//            {
//                // Expected when the form closes
//            }
//            catch (ObjectDisposedException)
//            {
//                // The form or its controls were disposed
//            }
//            catch (Exception ex)
//            {
//                // ---> CHANGED: Pass owner 'this' and guard before showing MessageBox
//                // if (!isClosing && !IsDisposed)
//                // {
//                //     MessageBox.Show(
//                //         "Failed to load products: " + ex.Message
//                //     );
//                // }
//                if (IsSafeUi())
//                {
//                    MessageBox.Show(
//                        this,
//                        "Failed to load products: " + ex.Message
//                    );
//                }
//            }
//            finally
//            {
//                isLoadingProducts = false;
//                // ---> CHANGED: Guard loadingIndicatorInventory in finally
//                // loadingIndicatorInventory.Visible = false;
//                if (!this.IsDisposed && !this.Disposing &&
//                    loadingIndicatorInventory != null && !loadingIndicatorInventory.IsDisposed)
//                    loadingIndicatorInventory.Visible = false;
//            }
//        }

//        // ---> CHANGED: Accept token without creating/disposing loadCts inside a synchronous render method
//        // private void DisplayProducts(List<ProductDB> products)
//        private void DisplayProducts(List<ProductDB> products)
//        {
//            DisplayProducts(products, CancellationToken.None);
//        }

//        private void DisplayProducts(List<ProductDB> products, CancellationToken token)
//        {
//            if (!IsSafeUi() || dgvInventory == null || dgvInventory.IsDisposed || dgvInventory.Columns.Count == 0 || products == null)
//                return;

//            try
//            {
//                // ---> ADDED: Suspend grid layout during bulk row updates to reduce layout passes
//                dgvInventory.SuspendLayout();
//                try
//                {
//                    dgvInventory.Rows.Clear();

//                    foreach (ProductDB p in products)
//                    {
//                        // ---> CHANGED: Include !IsSafeUi() check during row population
//                        // if (token.IsCancellationRequested || IsDisposed || Disposing)
//                        //     return;
//                        if (token.IsCancellationRequested || !IsSafeUi() || dgvInventory.IsDisposed)
//                            return;

//                        // ---> CHANGED: Reuse cached decoded image per product instead of re-decoding every time
//                        // Image productImage = ImageHelper.ConvertBytesToImage(p.ImageData);
//                        Image productImage = GetCachedProductImage(p);

//                        string stockStatus = p.StockQuantity <= 0
//                            ? "Out of Stock"
//                            : p.StockQuantity <= 5
//                                ? "Low Stock"
//                                : "In Stock";

//                        int rowIndex = dgvInventory.Rows.Add();

//                        DataGridViewRow row = dgvInventory.Rows[rowIndex];

//                        row.Cells["IsActive"].Value = p.IsActive;

//                        if (stockStatus == "Out of Stock")
//                        {
//                            row.Cells["Status"].Style.ForeColor = Color.Red;
//                            row.Cells["Status"].Style.SelectionForeColor = Color.Red;
//                        }
//                        else if (stockStatus == "Low Stock")
//                        {
//                            row.Cells["Status"].Style.ForeColor = Color.Goldenrod;
//                            row.Cells["Status"].Style.SelectionForeColor = Color.Goldenrod;
//                        }
//                        else if (stockStatus == "In Stock")
//                        {
//                            row.Cells["Status"].Style.ForeColor = Color.Green;
//                            row.Cells["Status"].Style.SelectionForeColor = Color.Green;
//                        }

//                        if (!p.IsActive)
//                        {
//                            row.DefaultCellStyle.BackColor = Color.Gainsboro;
//                            row.DefaultCellStyle.ForeColor = Color.DarkGray;
//                            row.DefaultCellStyle.SelectionBackColor = Color.Gray;
//                            row.DefaultCellStyle.SelectionForeColor = Color.White;
//                        }

//                        row.Cells["ProductImage"].Value = productImage;
//                        row.Cells["ProductName"].Value = p.ProductName;
//                        row.Cells["SKU"].Value = p.SKU;
//                        row.Cells["Category"].Value = p.Category;
//                        row.Cells["Brand"].Value = p.Brand;
//                        row.Cells["Price"].Value = p.Price;
//                        row.Cells["Stock"].Value = p.StockQuantity;
//                        row.Cells["Status"].Value = stockStatus;
//                        row.Cells["Actions"].Value = "🖉";
//                        row.Cells["ManageStock"].Value = "📦";
//                        row.Cells["ArchiveRestoreProduct"].Value = p.IsActive ? "🗑️" : "↩";

//                        row.Cells["Actions"].ToolTipText = "Edit Product";
//                        row.Cells["ManageStock"].ToolTipText = "Manage Stock";
//                        row.Cells["ArchiveRestoreProduct"].ToolTipText = p.IsActive
//                            ? "Archive Product"
//                            : "Restore Product";

//                        row.Tag = p.Id;
//                    }
//                }
//                finally
//                {
//                    if (!dgvInventory.IsDisposed)
//                    {
//                        dgvInventory.ResumeLayout();
//                    }
//                }
//            }
//            catch (OperationCanceledException)
//            {
//                // Expected when the form closes
//            }
//            catch (ObjectDisposedException)
//            {
//                // The form or its controls were disposed
//            }
//            catch (Exception ex)
//            {
//                // ---> CHANGED: Pass owner 'this' and use IsSafeUi()
//                // if (!isClosing && !IsDisposed)
//                // {
//                //     MessageBox.Show(
//                //         "Failed to load products: " + ex.Message,
//                //         "Inventory Error",
//                //         MessageBoxButtons.OK,
//                //         MessageBoxIcon.Error
//                //     );
//                // }
//                if (IsSafeUi())
//                {
//                    MessageBox.Show(
//                        this,
//                        "Failed to load products: " + ex.Message,
//                        "Inventory Error",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Error
//                    );
//                }
//            }
//        }

//        private void ApplyFilters()
//        {
//            if (!IsSafeUi() || allProducts == null)
//                return;

//            string search = txtBoxSearch.Text.Trim();
//            string category = cmbCategories.Text;
//            string brand = cmbBrands.Text;
//            string status = cmbStockStatus.Text;

//            List<ProductDB> filteredProducts =
//                adminInventoryService.FilterProducts(
//                    allProducts,
//                    search,
//                    category,
//                    brand,
//                    status
//                );

//            // ---> ADDED: Toggle row visibility directly when all rows are already present in dgvInventory
//            if (dgvInventory != null && !dgvInventory.IsDisposed && dgvInventory.Rows.Count == allProducts.Count && allProducts.Count > 0)
//            {
//                HashSet<string> matchingIds = new HashSet<string>(
//                    filteredProducts.Where(p => !string.IsNullOrWhiteSpace(p.Id)).Select(p => p.Id));

//                dgvInventory.SuspendLayout();
//                try
//                {
//                    foreach (DataGridViewRow row in dgvInventory.Rows)
//                    {
//                        if (row.IsNewRow) continue;
//                        string id = Convert.ToString(row.Tag);
//                        bool shouldShow = !string.IsNullOrWhiteSpace(id) && matchingIds.Contains(id);
//                        if (row.Visible != shouldShow)
//                        {
//                            row.Visible = shouldShow;
//                        }
//                    }
//                }
//                finally
//                {
//                    if (!dgvInventory.IsDisposed)
//                    {
//                        dgvInventory.ResumeLayout();
//                    }
//                }
//                return;
//            }

//            DisplayProducts(filteredProducts);
//        }

//        private async Task LoadStockHistoryAsync()
//        {
//            // ---> CHANGED: Use dedicated isLoadingStockHistory flag so products and history can load in parallel
//            // if (isLoading || isClosing)
//            //     return;
//            if (isLoadingStockHistory || !IsSafeUi())
//                return;

//            isLoadingStockHistory = true;

//            CancellationToken token = loadCts != null ? loadCts.Token : CancellationToken.None;
//            // ---> CHANGED: Guard loadingIndicatorStockHistory before setting Visible
//            // loadingIndicatorStockHistory.Visible = true;
//            if (loadingIndicatorStockHistory != null && !loadingIndicatorStockHistory.IsDisposed)
//                loadingIndicatorStockHistory.Visible = true;
//            try
//            {
//                List<AdminStockHistoryRow> history = await adminStockService.GetStockHistoryAsync();

//                // ---> CHANGED: Also verify stock history grid has columns and history is non-null
//                // if (token.IsCancellationRequested ||
//                //     IsDisposed ||
//                //     Disposing ||
//                //     !IsHandleCreated)
//                //     return;
//                if (token.IsCancellationRequested ||
//                    !IsSafeUi() ||
//                    !IsHandleCreated ||
//                    dgvStockHistory == null ||
//                    dgvStockHistory.IsDisposed ||
//                    dgvStockHistory.Columns.Count == 0 ||
//                    history == null)
//                    return;

//                dgvStockHistory.SuspendLayout(); // ---> ADDED
//                try // ---> ADDED
//                {
//                    dgvStockHistory.Rows.Clear();

//                    foreach (AdminStockHistoryRow item in history)
//                    {
//                        // ---> CHANGED: Include !IsSafeUi() check during row addition
//                        // if (token.IsCancellationRequested ||
//                        // IsDisposed ||
//                        // Disposing)
//                        //     return;
//                        if (token.IsCancellationRequested ||
//                            !IsSafeUi() ||
//                            dgvStockHistory.IsDisposed)
//                            return;

//                        int rowIndex = dgvStockHistory.Rows.Add();
//                        DataGridViewRow row = dgvStockHistory.Rows[rowIndex];

//                        row.Cells["Date"].Value = item.Date.ToString("MMM dd, yyyy hh:mm tt");

//                        // The designer's existing Product column is relabeled SKU.
//                        row.Cells["SKUStock"].Value = item.SKU;
//                        row.Cells["Type"].Value = item.Type;
//                        row.Cells["OrderReferenceID"].Value = item.OrderReferenceID;
//                        row.Cells["Quantity"].Value = item.QuantityChanged > 0
//                            ? "+" + item.QuantityChanged
//                            : item.QuantityChanged.ToString();
//                    }
//                }
//                finally // ---> ADDED
//                {
//                    if (!dgvStockHistory.IsDisposed)
//                    {
//                        dgvStockHistory.ResumeLayout();
//                    }
//                }
//            }
//            catch (OperationCanceledException)
//            {
//                // Expected when the form closes
//            }
//            catch (ObjectDisposedException)
//            {
//                // The form or its controls were disposed
//            }
//            catch (Exception ex)
//            {
//                // ---> CHANGED: Pass owner 'this' and use IsSafeUi()
//                // if (!isClosing && !IsDisposed)
//                // {
//                //     MessageBox.Show(
//                //         "Failed to load stock history: " + ex.Message,
//                //         "Stock History Error",
//                //         MessageBoxButtons.OK,
//                //         MessageBoxIcon.Error);
//                // }
//                if (IsSafeUi())
//                {
//                    MessageBox.Show(
//                        this,
//                        "Failed to load stock history: " + ex.Message,
//                        "Stock History Error",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Error);
//                }
//            }
//            finally
//            {
//                isLoadingStockHistory = false;
//                // ---> CHANGED: Guard loadingIndicatorStockHistory in finally
//                // loadingIndicatorStockHistory.Visible = false;
//                if (!this.IsDisposed && !this.Disposing &&
//                    loadingIndicatorStockHistory != null && !loadingIndicatorStockHistory.IsDisposed)
//                    loadingIndicatorStockHistory.Visible = false;
//            }
//        }

//        private async void AdminInventoryContent_Load(object sender, EventArgs e)
//        {
//            if (!IsSafeUi()) return; // ---> ADDED
//            InitializeFilters();

//            // ---> CHANGED: Load products and stock history concurrently instead of sequentially
//            // await LoadProductsAsync();
//            // await LoadStockHistoryAsync();
//            Task productsTask = LoadProductsAsync();
//            Task historyTask = LoadStockHistoryAsync();
//            await Task.WhenAll(productsTask, historyTask);
//            if (!IsSafeUi()) return; // ---> ADDED

//            CountProductStock();
//        }

//        private void filterOrSearchChange(object sender, EventArgs e)
//        {
//            if (!IsSafeUi()) return; // ---> ADDED
//            if (loadingIndicatorInventory != null && !loadingIndicatorInventory.IsDisposed) // ---> ADDED
//                loadingIndicatorInventory.Visible = true;
//            ApplyFilters();
//            if (loadingIndicatorInventory != null && !loadingIndicatorInventory.IsDisposed) // ---> ADDED
//                loadingIndicatorInventory.Visible = false;
//        }

//        private async void btnAddProduct_Click(object sender, EventArgs e)
//        {
//            if (!IsSafeUi()) return; // ---> ADDED
//            using (AdminInventoryAddProduct form = new AdminInventoryAddProduct(services))
//            {
//                DialogResult result = form.ShowDialog(this);

//                if (result == DialogResult.OK && IsSafeUi()) // ---> CHANGED: added IsSafeUi() guard
//                {
//                    await LoadProductsAsync();
//                    if (!IsSafeUi()) return; // ---> ADDED
//                    CountProductStock();
//                }
//            }
//        }

//        private async void dgvInventory_CellContentClick(object sender, DataGridViewCellEventArgs e)
//        {
//            if (!IsSafeUi() || e.RowIndex < 0 || e.ColumnIndex < 0) // ---> CHANGED: added !IsSafeUi()
//                return;

//            DataGridViewRow row = dgvInventory.Rows[e.RowIndex];

//            string productId = Convert.ToString(row.Tag);

//            bool isActive = Convert.ToBoolean(dgvInventory.Rows[e.RowIndex].Cells["isActive"].Value);

//            string columnName = dgvInventory.Columns[e.ColumnIndex].Name;

//            if (!isActive)
//            {
//                if (columnName == "ArchiveRestoreProduct")
//                {
//                    DialogResult confirmation = MessageBox.Show(
//                        this, // ---> ADDED: owner form
//                        "Are you sure you want to restore this product?",
//                        "Confirm Restore",
//                        MessageBoxButtons.YesNo,
//                        MessageBoxIcon.Question
//                        );

//                    if (confirmation != DialogResult.Yes || !IsSafeUi()) // ---> CHANGED: added !IsSafeUi()
//                        return;

//                    try
//                    {
//                        bool restored = await adminProductService
//                            .RestoreProductAsync(productId);

//                        if (!IsSafeUi()) return; // ---> ADDED

//                        if (restored)
//                        {
//                            MessageBox.Show(this, "Product restored successfully."); // ---> CHANGED: added owner 'this'

//                            await LoadProductsAsync();
//                            if (!IsSafeUi()) return; // ---> ADDED
//                            CountProductStock();
//                        }
//                    }
//                    catch (Exception ex)
//                    {
//                        if (IsSafeUi()) // ---> ADDED
//                            MessageBox.Show(this, "Failed to restore product: " + ex.Message); // ---> CHANGED: added owner 'this'
//                    }
//                }

//                return;
//            }

//            if (isActive && columnName == "ArchiveRestoreProduct")
//            {
//                DialogResult confirmation = MessageBox.Show(
//                    this, // ---> ADDED: owner form
//                    "Are you sure you want to archive this product?",
//                    "Confirm Archive",
//                    MessageBoxButtons.YesNo,
//                    MessageBoxIcon.Warning
//                    );

//                if (confirmation != DialogResult.Yes || !IsSafeUi()) // ---> CHANGED: added !IsSafeUi()
//                    return;

//                try
//                {
//                    bool archived = await adminProductService.ArchiveProductAsync(productId);

//                    if (!IsSafeUi()) return; // ---> ADDED

//                    if (archived)
//                    {
//                        MessageBox.Show(this, "Product archived successfully."); // ---> CHANGED: added owner 'this'

//                        await LoadProductsAsync();
//                        if (!IsSafeUi()) return; // ---> ADDED
//                        CountProductStock();
//                    }
//                }
//                catch (Exception ex)
//                {
//                    if (IsSafeUi()) // ---> ADDED
//                        MessageBox.Show(this, "Failed to archive product: " + ex.Message); // ---> CHANGED: added owner 'this'
//                }
//            }

//            if (columnName == "ManageStock")
//            {
//                try
//                {
//                    dgvInventory.Enabled = false;

//                    ProductDB product =
//                        await adminProductService.GetProductByIdAsync(productId);

//                    if (!IsSafeUi()) return; // ---> ADDED

//                    if (product == null)
//                    {
//                        MessageBox.Show(
//                            this, // ---> ADDED: owner form
//                            "Product not found.",
//                            "Manage Stock",
//                            MessageBoxButtons.OK,
//                            MessageBoxIcon.Warning);
//                        return;
//                    }

//                    if (!product.IsActive)
//                    {
//                        MessageBox.Show(
//                            this, // ---> ADDED: owner form
//                            "This product has been archived and cannot be adjusted.",
//                            "Manage Stock",
//                            MessageBoxButtons.OK,
//                            MessageBoxIcon.Warning);
//                        return;
//                    }

//                    using (AdminInvetoryManageStock form =
//                        new AdminInvetoryManageStock(
//                            adminStockService,
//                            product.Id,
//                            product.SKU,
//                            product.ProductName,
//                            product.Category,
//                            product.Brand,
//                            product.StockQuantity))
//                    {
//                        DialogResult result = form.ShowDialog(this);

//                        if (result == DialogResult.OK && IsSafeUi()) // ---> CHANGED: added IsSafeUi()
//                        {
//                            // Refresh product quantities and stock status.
//                            await LoadProductsAsync();
//                            if (!IsSafeUi()) return; // ---> ADDED

//                            // Refresh the stock history table.
//                            await LoadStockHistoryAsync();
//                            if (!IsSafeUi()) return; // ---> ADDED
//                            CountProductStock();
//                        }
//                    }
//                }
//                catch (Exception ex)
//                {
//                    if (IsSafeUi()) // ---> ADDED
//                    {
//                        MessageBox.Show(
//                            this, // ---> ADDED: owner form
//                            "Failed to open Manage Stock: " + ex.Message,
//                            "Manage Stock Error",
//                            MessageBoxButtons.OK,
//                            MessageBoxIcon.Error);
//                    }
//                }
//                finally
//                {
//                    if (!IsDisposed && !Disposing && dgvInventory != null && !dgvInventory.IsDisposed) // ---> CHANGED: added safety checks
//                        dgvInventory.Enabled = true;
//                }

//                return;
//            }

//            if (columnName == "Actions")
//            {
//                dgvInventory.Enabled = false;

//                try // ---> ADDED: ensures dgvInventory.Enabled is restored even if GetProductByIdAsync throws
//                {
//                    ProductDB product = await adminProductService.GetProductByIdAsync(productId);

//                    if (!IsSafeUi()) return; // ---> ADDED

//                    if (product == null)
//                    {
//                        MessageBox.Show(this, "Product not found."); // ---> CHANGED: added owner 'this'
//                        return;
//                    }

//                    using (AdminInventoryAddProduct form = new AdminInventoryAddProduct(services, product))
//                    {
//                        DialogResult result = form.ShowDialog(this);

//                        if (result == DialogResult.OK && IsSafeUi()) // ---> CHANGED: added IsSafeUi()
//                        {
//                            await LoadProductsAsync();
//                            if (!IsSafeUi()) return; // ---> ADDED
//                            CountProductStock();
//                        }
//                    }
//                }
//                finally // ---> ADDED
//                {
//                    if (!IsDisposed && !Disposing && dgvInventory != null && !dgvInventory.IsDisposed)
//                        dgvInventory.Enabled = true;
//                }
//            }

//        }

//        private void CountProductStock()
//        {
//            // ---> ADDED: Guard grid and summary labels before reading/updating
//            if (!IsSafeUi() || dgvInventory == null || dgvInventory.IsDisposed)
//                return;

//            int activeProducts = 0;
//            int lowStock = 0;
//            int outOfStock = 0;

//            foreach (DataGridViewRow row in dgvInventory.Rows)
//            {
//                if (row.IsNewRow)
//                    continue;

//                bool isActive = Convert.ToBoolean(
//                    row.Cells["IsActive"].Value);

//                if (!isActive)
//                    continue;

//                int stock = Convert.ToInt32(
//                    row.Cells["Stock"].Value);

//                activeProducts++;

//                if (stock <= 0)
//                    outOfStock++;
//                else if (stock <= 5)
//                    lowStock++;
//            }

//            if (lblActiveProducts != null && !lblActiveProducts.IsDisposed) // ---> ADDED
//                lblActiveProducts.Text = activeProducts.ToString();
//            if (lblLowStock != null && !lblLowStock.IsDisposed) // ---> ADDED
//                lblLowStock.Text = lowStock.ToString();
//            if (lblOutOfStock != null && !lblOutOfStock.IsDisposed) // ---> ADDED
//                lblOutOfStock.Text = outOfStock.ToString();
//        }

//        private void txtBoxSearch_TextChanged(object sender, EventArgs e)
//        {
//            ApplyFilters();
//        }
//    }
//}