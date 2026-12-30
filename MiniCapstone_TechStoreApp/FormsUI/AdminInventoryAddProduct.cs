using MiniCapstone_TechStoreApp.Helper;
using MiniCapstone_TechStoreApp.Models;
using MiniCapstone_TechStoreApp.Services;
using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Linq;

namespace MiniCapstone_TechStoreApp.FormsUI
{
    public partial class AdminInventoryAddProduct : Form
    {
        private readonly AdminProductService adminProductService;
        private Image selectedProductImage;

        private ServiceHelper services;
        private bool isEditMode;
        private string editingProductId;



        //add
        public AdminInventoryAddProduct(ServiceHelper services)
        {
            InitializeComponent();
            this.services = services;
            adminProductService = services.AdminProductService;
            isEditMode = false;
            numStock.Visible = true;
            lblStock.Visible = true;
            btnSaveProduct.Text = "Add Product";

            cbBrand.SelectedIndex = -1;
            cbCategory.SelectedIndex = -1;

            txtPrice.Leave += (s, e) => ValidateDiscountValueInput();
        }

        //edit
        public AdminInventoryAddProduct(ServiceHelper services, ProductDB product)
        {
            InitializeComponent();

            this.services = services;
            adminProductService = services.AdminProductService;
            isEditMode = true;
            numStock.Visible = false;
            lblStock.Visible = false;
            editingProductId = product.Id;

            LoadProductData(product);

            btnSaveProduct.Text = "Save Changes";

            txtPrice.Leave += (s, e) => ValidateDiscountValueInput();
        }

        public AdminInventoryAddProduct()
        {
            InitializeComponent();
        }


        private void LoadProductData(ProductDB product)
        {
            txtProductName.Text = product.ProductName;
            txtDescription.Text = product.Description;
            txtSKU.Text = product.SKU;

            cbCategory.SelectedItem = product.Category;
            cbBrand.SelectedItem = product.Brand;

            txtPrice.Text = product.Price.ToString();
            numStock.Value = product.StockQuantity;

            if (product.ImageData != null && product.ImageData.Length > 0)
            {
                selectedProductImage =
                    ImageHelper.ConvertBytesToImage(product.ImageData);

                picProduct.Image = selectedProductImage;
            }

            dgvSpecifications.Rows.Clear();

            if (product.Specifications != null)
            {
                foreach (var specification in product.Specifications)
                {
                    int rowIndex = dgvSpecifications.Rows.Add();

                    dgvSpecifications.Rows[rowIndex]
                        .Cells["colSpecName"].Value = specification.Name;

                    dgvSpecifications.Rows[rowIndex]
                        .Cells["colSpecValue"].Value = specification.Value;
                }
            }
        }

        private async Task GenerateSKUForSelectionAsync()
        {
            if (adminProductService == null)
                return;

            if (cbCategory.SelectedIndex < 0 ||
                cbBrand.SelectedIndex < 0)
            {
                txtSKU.Clear();
                return;
            }

            try
            {
                btnGenerateSKU.Enabled = false;

                string sku = await adminProductService.GenerateSKUAsync(
                    cbCategory.Text,
                    cbBrand.Text);

                txtSKU.Text = sku;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to generate SKU: " + ex.Message,
                    "SKU Generation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnGenerateSKU.Enabled = true;
            }
        }

        private void BtnBrowseImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Select Product Image";
                dialog.Filter = "Image Files|*.jpg;*.jpeg;*.png";
                dialog.Multiselect = false;

                if (dialog.ShowDialog() == DialogResult.OK)
                    SetProductImage(dialog.FileName);
            }
        }

        private void PicProduct_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data != null &&
                e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files =
                    (string[])e.Data.GetData(DataFormats.FileDrop);

                if (files.Length > 0 && IsSupportedImage(files[0]))
                    e.Effect = DragDropEffects.Copy;
                else
                    e.Effect = DragDropEffects.None;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void PicProduct_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data == null ||
                !e.Data.GetDataPresent(DataFormats.FileDrop))
                return;

            string[] files =
                (string[])e.Data.GetData(DataFormats.FileDrop);

            if (files.Length > 0 && IsSupportedImage(files[0]))
                SetProductImage(files[0]);
        }

        private bool IsSupportedImage(string path)
        {
            string extension = Path.GetExtension(path).ToLowerInvariant();

            return extension == ".jpg" ||
                   extension == ".jpeg" ||
                   extension == ".png";
        }

        private void SetProductImage(string path)
        {
            try
            {
                Image newImage;

                using (Image original = Image.FromFile(path))
                {
                    newImage = new Bitmap(original);
                }

                if (selectedProductImage != null)
                    selectedProductImage.Dispose();

                selectedProductImage = newImage;
                picProduct.Image = selectedProductImage;
                //lblImageHint.Text = Path.GetFileName(path);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load image: " + ex.Message,
                    "Image Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BtnAddSpecification_Click(object sender, EventArgs e)
        {
            int rowIndex = dgvSpecifications.Rows.Add();

            dgvSpecifications.CurrentCell =
                dgvSpecifications.Rows[rowIndex].Cells["colSpecName"];

            dgvSpecifications.BeginEdit(true);
        }

        private void BtnRemoveSpecification_Click(object sender, EventArgs e)
        {
            if (dgvSpecifications.CurrentRow == null ||
                dgvSpecifications.CurrentRow.IsNewRow)
                return;

            dgvSpecifications.Rows.Remove(dgvSpecifications.CurrentRow);
        }

        private BsonDocument BuildSpecifications()
        {
            BsonDocument specifications = new BsonDocument();

            foreach (DataGridViewRow row in dgvSpecifications.Rows)
            {
                if (row.IsNewRow)
                    continue;

                string name = Convert.ToString(
                    row.Cells["colSpecName"].Value);

                string value = Convert.ToString(
                    row.Cells["colSpecValue"].Value);

                if (string.IsNullOrWhiteSpace(name) &&
                    string.IsNullOrWhiteSpace(value))
                    continue;

                if (string.IsNullOrWhiteSpace(name) ||
                    string.IsNullOrWhiteSpace(value))
                {
                    throw new InvalidOperationException(
                        "Each specification must have both a name and a value.");
                }

                name = name.Trim();
                value = value.Trim();

                if (specifications.Contains(name))
                {
                    throw new InvalidOperationException(
                        "Duplicate specification name: " + name);
                }

                specifications.Add(name, value);
            }

            return specifications;
        }

        private bool TryGetPrice(out decimal price)
        {
            string value = txtPrice.Text.Trim();

            return decimal.TryParse(
                       value,
                       NumberStyles.Number,
                       CultureInfo.CurrentCulture,
                       out price) ||
                   decimal.TryParse(
                       value,
                       NumberStyles.Number,
                       CultureInfo.InvariantCulture,
                       out price);
        }

        private bool ValidateProduct(decimal price)
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Enter the product name.");
                txtProductName.Focus();
                return false;
            }

            if (cbCategory.SelectedIndex < 0)
            {
                MessageBox.Show("Select a product category.");
                cbCategory.Focus();
                return false;
            }

            if (cbBrand.SelectedIndex < 0)
            {
                MessageBox.Show("Select a product brand.");
                cbBrand.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSKU.Text))
            {
                MessageBox.Show("Generate the product SKU first.");
                btnGenerateSKU.Focus();
                return false;
            }

            if (price <= 0)
            {
                MessageBox.Show("Enter a valid price greater than zero.");
                txtPrice.Focus();
                return false;
            }

            if (numStock.Value < 0)
            {
                MessageBox.Show("Stock quantity cannot be negative.");
                numStock.Focus();
                return false;
            }

            if (selectedProductImage == null)
            {
                MessageBox.Show("Select or drag and drop a product image.");
                return false;
            }

            return true;
        }

        private async Task SaveProductAsync()
        {
            if (adminProductService == null)
            {
                MessageBox.Show(
                    "The AdminProductService was not supplied to this form.",
                    "Configuration Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            decimal price;

            if (!TryGetPrice(out price))
            {
                MessageBox.Show("Enter a valid product price.");
                txtPrice.Focus();
                return;
            }

            if (!ValidateProduct(price))
                return;

            btnSaveProduct.Enabled = false;
            btnCancel.Enabled = false;

            try
            {
                BsonDocument specifications = BuildSpecifications();

                ProductDB product = new ProductDB
                {
                    ProductName = txtProductName.Text.Trim(),
                    Description = txtDescription.Text.Trim(),
                    SKU = txtSKU.Text.Trim().ToUpperInvariant(),
                    Category = cbCategory.Text,
                    Brand = cbBrand.Text,
                    Price = price,
                    StockQuantity = Decimal.ToInt32(numStock.Value),

                    // Reuse existing ImageHelper.
                    ImageData = ImageHelper.ConvertImageToBytes(selectedProductImage),

                    Specifications = specifications,
                    IsActive = true,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                SetLoadingState(true);
                loadingIndicator.Visible = true;
                if (isEditMode)
                {
                    await adminProductService.UpdateProductAsync(
                        editingProductId,
                        product);
                }
                else
                {
                    await adminProductService.AddProductAsync(product);
                }

                SetLoadingState(false);
                loadingIndicator.Visible = false;

                this.DialogResult = DialogResult.OK;
                this.Close();

                if (isEditMode)
                {
                    MessageBox.Show(
                        "Product updated successfully.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                } else
                {
                    MessageBox.Show(
                        "Product added successfully.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Invalid Product",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to save product: " + ex.Message,
                    "Save Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                {
                    btnSaveProduct.Enabled = true;
                    btnCancel.Enabled = true;
                }
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (selectedProductImage != null)
            {
                selectedProductImage.Dispose();
                selectedProductImage = null;
            }

            picProduct.Image = null;

            base.OnFormClosed(e);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private async void btnSaveProduct_Click(object sender, EventArgs e)
        {
            await SaveProductAsync();
        }

        private async void btnGenerateSKU_Click(object sender, EventArgs e)
        {
            await GenerateSKUForSelectionAsync();
        }
        private async void cbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbCategory.SelectedIndex > 0)
            {
                GenerateDefaultSpecifications();
                await GenerateSKUForSelectionAsync();
            }
        }

        private async void cbBrand_SelectedIndexChanged(object sender, EventArgs e)
        {
            await GenerateSKUForSelectionAsync();
        }

        private void GenerateDefaultSpecifications()
        {
            try
            {
                dgvSpecifications.Rows.Clear();

                string category = cbCategory.SelectedItem.ToString();

                List<string> specifications =
                    ProductSpecificationHelper.GetSpecifications(category);

                foreach (string specification in specifications)
                {
                    dgvSpecifications.Rows.Add(specification, "");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.ToString(),
                    "Detailed Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        private void SetLoadingState(bool loading)
        {
            SetControlsEnabledRecursive(this, !loading);
        }

        private void SetControlsEnabledRecursive(Control parent, bool enabled)
        {
            foreach (Control control in parent.Controls)
            {
                if (control == loadingIndicator)
                {
                    control.Enabled = true;
                    continue;
                }

                // Keep parent containers of the progress indicator enabled.
                if (control.Contains(loadingIndicator))
                {
                    control.Enabled = true;
                    SetControlsEnabledRecursive(control, enabled);
                }
                else
                {
                    control.Enabled = enabled;
                }
            }
        }

        private void ValidateDiscountValueInput()
        {
            decimal maxValue = 999999.99m;

            decimal value;
            if (decimal.TryParse(txtPrice.Text, out value) && value > maxValue)
            {
                txtPrice.Text = maxValue.ToString();
                txtPrice.SelectionStart = txtPrice.Text.Length;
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

            string currentText = txtPrice.Text;

            string newText = currentText.Remove(
                txtPrice.SelectionStart,
                txtPrice.SelectionLength
            ).Insert(
                txtPrice.SelectionStart,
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
                value > 999999.99m)
            {
                e.Handled = true;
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

            TextBox textBox = numStock.Controls[1] as TextBox;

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
            if (numStock.Value > 999999)
                numStock.Value = 999999;

            if (numStock.Value < 1)
                numStock.Value = 1;
        }
    }
}
