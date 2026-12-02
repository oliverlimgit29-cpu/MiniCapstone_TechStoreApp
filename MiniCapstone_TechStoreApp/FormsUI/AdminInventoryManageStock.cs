using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using MiniCapstone_TechStoreApp.Services;

namespace MiniCapstone_TechStoreApp.FormsUI
{
    public partial class AdminInvetoryManageStock : Form
    {
        private readonly string productId;
        private readonly AdminStockService adminStockService;
        private bool isSaving;

        public int UpdatedStock { get; private set; }
        public string SelectedStockType { get; private set; }
        public int QuantityChange { get; private set; }

        public AdminInvetoryManageStock(
            AdminStockService adminStockService,
            string productId,
            string sku,
            string productName,
            string category,
            string brand,
            int currentStock)
        {
            InitializeComponent();

            if (adminStockService == null)
                throw new ArgumentNullException("adminStockService");

            this.adminStockService = adminStockService;
            this.productId = productId;

            lblSkuValue.Text = sku;
            lblNameValue.Text = productName;
            lblCategoryValue.Text = category;
            lblBrandValue.Text = brand;

            DisplayStock(currentStock);

            if (cbStockType.Items.Count > 0)
                cbStockType.SelectedIndex = 0;

            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;
        }

        private void DisplayStock(int stock)
        {
            lblCurrentStockValue.Text = stock.ToString();

            if (stock <= 0)
            {
                lblStockStatus.Text = "OUT OF STOCK";
                lblStockStatus.BackColor =
                    System.Drawing.Color.FromArgb(255, 220, 220);
                lblStockStatus.ForeColor = System.Drawing.Color.DarkRed;
            }
            else if (stock <= 5)
            {
                lblStockStatus.Text = "LOW STOCK";
                lblStockStatus.BackColor =
                    System.Drawing.Color.FromArgb(255, 239, 204);
                lblStockStatus.ForeColor =
                    System.Drawing.Color.FromArgb(150, 90, 0);
            }
            else
            {
                lblStockStatus.Text = "IN STOCK";
                lblStockStatus.BackColor =
                    System.Drawing.Color.FromArgb(218, 242, 225);
                lblStockStatus.ForeColor = System.Drawing.Color.DarkGreen;
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (isSaving)
                return;

            if (cbStockType.SelectedItem == null)
            {
                MessageBox.Show("Please select Stock In or Stock Out.");
                return;
            }

            int quantity = Convert.ToInt32(numQuantity.Value);

            if (quantity <= 0)
            {
                MessageBox.Show("Quantity must be greater than zero.");
                return;
            }

            string stockType = cbStockType.SelectedItem.ToString();

            try
            {
                isSaving = true;
                btnSave.Enabled = false;
                btnCancel.Enabled = false;

                StockAdjustmentResult result =
                    await adminStockService.AdjustStockAsync(
                        productId,
                        stockType,
                        quantity);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(
                        result.Message,
                        "Stock Adjustment",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                QuantityChange = result.QuantityChange;
                SelectedStockType = stockType;
                UpdatedStock = result.NewStock;

                MessageBox.Show(
                    result.Message,
                    "Stock Updated",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to update stock: " + ex.Message,
                    "Stock Adjustment Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                isSaving = false;

                if (!IsDisposed)
                {
                    btnSave.Enabled = true;
                    btnCancel.Enabled = true;
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void cbStockType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbStockType.SelectedItem.ToString() == "Stock In")
            {
                lblQuantity.Text = "Quantity (to add)";
            } 
            else if (cbStockType.SelectedItem.ToString() == "Stock Out")
            {
                lblQuantity.Text = "Quantity (to deduct)";
            }
        }
    }
}
