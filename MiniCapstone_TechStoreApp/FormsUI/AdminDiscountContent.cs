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

            //Product DataGridView

            dgvProducts.CurrentCellDirtyStateChanged += dgvProducts_CurrentCellDirtyStateChanged;
            dgvProducts.CellValueChanged += dgvProducts_CellValueChanged;

            // Discount DataGridView
            dgvDiscounts.CurrentCellDirtyStateChanged += dgvDiscounts_CurrentCellDirtyStateChanged;
            dgvDiscounts.CellValueChanged += dgvDiscounts_CellValueChanged;

            nudUsageLimit.KeyPress += nudUsageLimit_KeyPress;
            nudUsageLimit.KeyDown += nudUsageLimit_KeyDown;
            nudUsageLimit.Leave += nudUsageLimit_Leave;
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
                ReadOnly = false
            });

            AddProductColumn("ProductName", "Product Name");
            AddProductColumn("SKU", "SKU");
            AddProductColumn("Category", "Category");
            AddProductColumn("Brand", "Brand");
            AddProductColumn("Price", "Price");
            AddProductColumn("StockQuantity", "Stock");

            dgvProducts.Columns["Price"].DefaultCellStyle.Format = "N2";

            dgvProducts.Columns["Select"].ReadOnly = false;

            dgvProducts.CellContentClick +=
                dgvProducts_CellContentClick;
        }

        private void AddProductColumn(string property, string header)
        {
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = property,
                HeaderText = header,
                DataPropertyName = property,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.Automatic
            });
        }

        private void ConfigureDiscountGrid()
        {
            dgvDiscounts.Columns.Clear();

            dgvDiscounts.AllowUserToAddRows = false;
            dgvDiscounts.AllowUserToDeleteRows = false;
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
                ReadOnly = false
            });

            AddDiscountColumn("DiscountID", "Discount ID");
            AddDiscountColumn("DiscountName", "Discount Name");
            AddDiscountColumn("DiscountType", "Type");
            AddDiscountColumn("DiscountValue", "Value");
            AddDiscountColumn("StartAt", "Start Date");
            AddDiscountColumn("EndAt", "End Date");
            AddDiscountColumn("UsageLimit", "Usage Limit");
            AddDiscountColumn("UsageCount", "Used");

            dgvDiscounts.CellContentClick +=
                dgvDiscounts_CellContentClick;
        }

        private void AddDiscountColumn(string property, string header)
        {
            dgvDiscounts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = property,
                HeaderText = header,
                DataPropertyName = property,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.Automatic
            });
        }



        private async void AdminDiscountContent_Load(
            object sender, EventArgs e)
        {
            if (discountService == null)
                return;

            await RefreshGridsAsync();
        }

        private async Task RefreshGridsAsync()
        {
            if (isLoading)
                return;

            isLoading = true;

            try
            {
                await LoadProductsAsync();
                await LoadDiscountsAsync();

                lblDiscountID.Text = "ID";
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
            loadingIndicatorProduct.Visible = true;

            string category =
                cmbCategory.SelectedIndex > 0
                ? cmbCategory.SelectedItem.ToString()
                : null;

            string brand =
                cmbBrand.SelectedIndex > 0
                ? cmbBrand.SelectedItem.ToString()
                : null;

            List<ProductDB> products =
                await discountService.GetEligibleProductsAsync(
                    category, brand);

            dgvProducts.DataSource = null;
            dgvProducts.DataSource = products;

            // All newly loaded products start unchecked.
            foreach (DataGridViewRow row in dgvProducts.Rows)
            {
                row.Cells["Select"].Value = false;
            }

            chkSelectAllProducts.Checked = false;
            chkSelectAllDiscounts.Checked = false;

            loadingIndicatorProduct.Visible = false;
        }

        private async Task LoadDiscountsAsync()
        {
            loadingIndicatorDiscount.Visible = true;

            List<DiscountDB> discounts = await discountService.GetActiveDiscountsAsync();

            dgvDiscounts.DataSource = null;
            dgvDiscounts.DataSource = discounts;

            foreach (DataGridViewRow row in dgvDiscounts.Rows)
            {
                row.Cells["Select"].Value = false;
            }

            chkSelectAllProducts.Checked = false;
            chkSelectAllDiscounts.Checked = false;

            loadingIndicatorDiscount.Visible = false;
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

                // Validate discount value.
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

                string discountType = cmbDiscountType.SelectedItem.ToString();

                if (discountValue <= 0)
                {
                    MessageBox.Show("Discount value must be greater than zero.");
                    return;
                }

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

                // Get selected products.
                List<ProductDB> selectedProducts =
                    new List<ProductDB>();

                foreach (DataGridViewRow row in dgvProducts.Rows)
                {
                    bool selected =
                        row.Cells["Select"].Value != null &&
                        Convert.ToBoolean(row.Cells["Select"].Value);

                    if (selected && row.DataBoundItem is ProductDB)
                    {
                        selectedProducts.Add(
                            (ProductDB)row.DataBoundItem);
                    }
                }

                if (selectedProducts.Count == 0)
                {
                    MessageBox.Show("Select at least one product.");
                    return;
                }

                // Construct discount.
                DiscountDB discount = new DiscountDB
                {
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

                MessageBox.Show(
                    "Discount added successfully!\nDiscount ID: " +
                    discount.DiscountID,
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                await RefreshGridsAsync();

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
                List<string> selectedIds = new List<string>();

                foreach (DataGridViewRow row in dgvDiscounts.Rows)
                {
                    bool selected =
                        row.Cells["Select"].Value != null &&
                        Convert.ToBoolean(row.Cells["Select"].Value);

                    if (selected && row.DataBoundItem is DiscountDB)
                    {
                        DiscountDB discount =
                            (DiscountDB)row.DataBoundItem;

                        selectedIds.Add(discount.Id);
                    }
                }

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
            lblDiscountID.Text = "ID";

            // Uncheck products.
            foreach (DataGridViewRow row in dgvProducts.Rows)
            {
                row.Cells["Select"].Value = false;
            }

            // Uncheck discounts.
            foreach (DataGridViewRow row in dgvDiscounts.Rows)
            {
                row.Cells["Select"].Value = false;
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
            if (e.RowIndex < 0 ||
                e.ColumnIndex < 0 ||
                dgvProducts.Columns[e.ColumnIndex].Name != "Select")
                return;

            UpdateSelectAllCheckbox(
                dgvProducts,
                chkSelectAllProducts);
        }

        private void dgvDiscounts_CellValueChanged(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 ||
                e.ColumnIndex < 0 ||
                dgvDiscounts.Columns[e.ColumnIndex].Name != "Select")
                return;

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
    }
}
