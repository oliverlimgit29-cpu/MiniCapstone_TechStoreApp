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
        private List<ProductDB> allProducts = new List<ProductDB>();
        private ServiceHelper services;

        private CancellationTokenSource loadCts;
        private bool isLoading;
        private bool isClosing;

        public AdminInventoryContent(ServiceHelper services)
        {
            InitializeComponent();

            dgvInventory.AutoGenerateColumns = false;

            this.services = services;
            adminInventoryService = services.AdminInventoryService;
            adminProductService = services.AdminProductService;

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

            try
            {
                SetFormEnabled(false);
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
                SetFormEnabled(true);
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
                    if (token.IsCancellationRequested ||
                   IsDisposed ||
                   Disposing)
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

                    if (!p.IsActive)
                    {
                        row.DefaultCellStyle.BackColor = Color.LightGray;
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
                    row.Cells["Actions"].Value = "Edit";
                    row.Cells["ManageStock"].Value = "Manage Stock";
                    row.Cells["ArchiveRestoreProduct"].Value = p.IsActive ? "🗑️" : "↩";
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
                        "Failed to load products: " + ex.Message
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

        private async void AdminInventoryContent_Load(object sender, EventArgs e)
        {
            await LoadProductsAsync();
            InitializeFilters();
        }

        private void filterOrSearchChange(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private async void btnAddProduct_Click(object sender, EventArgs e)
        {
            using (AdminInventoryAddProduct form = new AdminInventoryAddProduct(services))
            {
                DialogResult result = form.ShowDialog(this);

                if (result == DialogResult.OK)
                {
                    await LoadProductsAsync();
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
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to archive product: " + ex.Message);
                }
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
                    }
                }
                dgvInventory.Enabled = true;
            }

        }
        //private void btnConvertImage_Click(object sender, EventArgs e)
        //{
        //    if (picProduct.Image == null)
        //    {
        //        MessageBox.Show("Please select an image first.");
        //        return;
        //    }

        //    using (MemoryStream ms = new MemoryStream())
        //    {
        //        picProduct.Image.Save(
        //            ms,
        //            System.Drawing.Imaging.ImageFormat.Png
        //        );

        //        string base64 = Convert.ToBase64String(ms.ToArray());

        //        Clipboard.SetText(base64);

        //        MessageBox.Show("Base64 image copied to clipboard!");
        //    }
        //}
    }
}
