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
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniCapstone_TechStoreApp.FormsUI
{
    public partial class AdminInventoryRevised: Form
    {

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern Int32 SendMessage(
    IntPtr hWnd, int msg, IntPtr wParam, string lParam);

    private const int EM_SETCUEBANNER = 0x1501;

    private void SetPlaceholder(TextBox textBox, string placeholder)
    {
        SendMessage(
            textBox.Handle,
            EM_SETCUEBANNER,
            (IntPtr)0,
            placeholder
        );
    }


    private readonly AdminInventoryService adminInventoryService;
        private readonly AdminProductService adminProductService;
        private readonly AdminStockService adminStockService;
        private List<ProductDB> allProducts = new List<ProductDB>();
        private ServiceHelper services;

        private CancellationTokenSource loadCts;
        private bool isLoading;
        private bool isClosing;

        public AdminInventoryRevised(ServiceHelper services)
        {
            InitializeComponent();

            dgvInventory.AutoGenerateColumns = false;

            this.services = services;
            adminInventoryService = services.AdminInventoryService;
            adminProductService = services.AdminProductService;
            adminStockService = services.AdminStockService;

            ConfigureEvents();

            SetPlaceholder(txtBoxSearch, "Search product name or SKU...");
        }

        private void SetFormEnabled(bool enabled)
        {
            foreach (Control control in this.Controls)
            {
                control.Enabled = enabled;
            }
        }

        private void ConfigureEvents()
        {
            // Form events
            this.Load += AdminInventoryContent_Load;
            //this.FormClosing += AdminInventoryContent_FormClosing;
            //this.Disposed += AdminInventoryContent_Disposed;

            // Filter events
            cmbCategories.SelectedIndexChanged += filterOrSearchChange;
            cmbBrands.SelectedIndexChanged += filterOrSearchChange;
            cmbStockStatus.SelectedIndexChanged += filterOrSearchChange;

            // Search events
            txtBoxSearch.TextChanged += txtBoxSearch_TextChanged;
            //btnSearch.Click += filterOrSearchChange;

            // Product events
            btnAddProduct.Click += btnAddProduct_Click;
            dgvInventory.CellContentClick += dgvInventory_CellContentClick;
        }

        private void InitializeFilters()
        {
            cmbCategories.SelectedIndex = 0;
            cmbBrands.SelectedIndex = 0;
            cmbStockStatus.SelectedIndex = 0;
        }

        private async Task LoadProductsAsync()
        {
            if (isLoading || isClosing)
                return;

            isLoading = true;

            loadCts = new CancellationTokenSource();
            CancellationToken token = loadCts.Token;

            loadingIndicatorInventory.Visible = true;
            try
            {
                //SetFormEnabled(false);
                allProducts = await adminInventoryService.GetAllProductsAsync();

                if (token.IsCancellationRequested ||
                    IsDisposed ||
                    Disposing ||
                    !IsHandleCreated)
                    return;

                allProducts = allProducts
                            .OrderByDescending(p => p.IsActive)
                            .ThenBy(p => p.ProductName)
                            .ToList();

                DisplayProducts(allProducts);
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
                if (!isClosing && !IsDisposed)
                {
                    MessageBox.Show(
                        "Failed to load products: " + ex.Message
                    );
                }
            }
            finally
            {
                isLoading = false;
                loadingIndicatorInventory.Visible = false;
                if (loadCts != null)
                {
                    loadCts.Dispose();
                    loadCts = null;
                }
            }
        }

        private void DisplayProducts(List<ProductDB> products)
        {
            loadCts = new CancellationTokenSource();
            CancellationToken token = loadCts.Token;

            try
            {
                dgvInventory.Rows.Clear();

                foreach (ProductDB p in products)
                {
                    if (token.IsCancellationRequested || IsDisposed || Disposing)
                        return;

                    Image productImage = ImageHelper.ConvertBytesToImage(p.ImageData);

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
                        row.DefaultCellStyle.ForeColor = Color.DimGray;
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
                if (!isClosing && !IsDisposed)
                {
                    MessageBox.Show(
                        "Failed to load products: " + ex.Message,
                        "Inventory Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            finally
            {
                isLoading = false;

                if (loadCts != null)
                {
                    loadCts.Dispose();
                    loadCts = null;
                }
            }
        }

        private void ApplyFilters()
        {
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
            if (isLoading || isClosing)
                return;

            isLoading = true;

            loadCts = new CancellationTokenSource();
            CancellationToken token = loadCts.Token;
            loadingIndicatorStockHistory.Visible = true;
            try
            {
                List<AdminStockHistoryRow> history = await adminStockService.GetStockHistoryAsync();

                if (token.IsCancellationRequested ||
                    IsDisposed ||
                    Disposing ||
                    !IsHandleCreated)
                    return;

                dgvStockHistory.Rows.Clear();

                foreach (AdminStockHistoryRow item in history)
                {
                    if (token.IsCancellationRequested ||
                   IsDisposed ||
                   Disposing)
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
                if (!isClosing && !IsDisposed)
                {
                    MessageBox.Show(
                        "Failed to load stock history: " + ex.Message,
                        "Stock History Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            finally
            {
                isLoading = false;
                loadingIndicatorStockHistory.Visible = false;
                if (loadCts != null)
                {
                    loadCts.Dispose();
                    loadCts = null;
                }
            }
        }

        private async void AdminInventoryContent_Load(object sender, EventArgs e)
        {
            InitializeFilters();

            await LoadProductsAsync();
            await LoadStockHistoryAsync();

            CountProductStock();
        }

        private void filterOrSearchChange(object sender, EventArgs e)
        {
            loadingIndicatorInventory.Visible = true;
            ApplyFilters();
            loadingIndicatorInventory.Visible = false;
        }

        private async void btnAddProduct_Click(object sender, EventArgs e)
        {
            using (AdminInventoryAddProduct form = new AdminInventoryAddProduct(services))
            {
                DialogResult result = form.ShowDialog(this);

                if (result == DialogResult.OK)
                {
                    await LoadProductsAsync();
                    CountProductStock();
                }
            }
        }

        private async void dgvInventory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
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
                        "Are you sure you want to restore this product?",
                        "Confirm Restore",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                        );

                    if (confirmation != DialogResult.Yes)
                        return;

                    try
                    {
                        bool restored = await adminProductService
                            .RestoreProductAsync(productId);

                        if (restored)
                        {
                            MessageBox.Show("Product restored successfully.");

                            await LoadProductsAsync();
                            CountProductStock();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Failed to restore product: " + ex.Message);
                    }
                }

                return;
            }

            if (isActive && columnName == "ArchiveRestoreProduct")
            {
                DialogResult confirmation = MessageBox.Show(
                    "Are you sure you want to archive this product?",
                    "Confirm Archive",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                    );

                if (confirmation != DialogResult.Yes)
                    return;

                try
                {
                    bool archived = await adminProductService.ArchiveProductAsync(productId);

                    if (archived)
                    {
                        MessageBox.Show("Product archived successfully.");

                        await LoadProductsAsync();
                        CountProductStock();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to archive product: " + ex.Message);
                }
            }

            if (columnName == "ManageStock")
            {
                try
                {
                    dgvInventory.Enabled = false;

                    ProductDB product =
                        await adminProductService.GetProductByIdAsync(productId);

                    if (product == null)
                    {
                        MessageBox.Show(
                            "Product not found.",
                            "Manage Stock",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    if (!product.IsActive)
                    {
                        MessageBox.Show(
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

                        if (result == DialogResult.OK)
                        {
                            // Refresh product quantities and stock status.
                            await LoadProductsAsync();

                            // Refresh the stock history table.
                            await LoadStockHistoryAsync();
                            CountProductStock();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Failed to open Manage Stock: " + ex.Message,
                        "Manage Stock Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
                finally
                {
                    if (!IsDisposed)
                        dgvInventory.Enabled = true;
                }

                return;
            }

            if (columnName == "Actions")
            {
                dgvInventory.Enabled = false;

                ProductDB product = await adminProductService.GetProductByIdAsync(productId);

                if (product == null)
                {
                    MessageBox.Show("Product not found.");
                    return;
                }

                using (AdminInventoryAddProduct form = new AdminInventoryAddProduct(services, product))
                {
                    DialogResult result = form.ShowDialog(this);

                    if (result == DialogResult.OK)
                    {
                        await LoadProductsAsync();
                        CountProductStock();
                    }
                }
                dgvInventory.Enabled = true;
            }

        }

        private void CountProductStock()
        {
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

            lblActiveProducts.Text = activeProducts.ToString();
            lblLowStock.Text = lowStock.ToString();
            lblOutOfStock.Text = outOfStock.ToString();
        }

        private void txtBoxSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }
    }
}
