using MiniCapstone_TechStoreApp.DatabaseMongoDB; // ---> ADDED: for MongoDBConnector
using MiniCapstone_TechStoreApp.Helper; // ---> ADDED: for UserSession
using MiniCapstone_TechStoreApp.Models;
using MongoDB.Bson; // ---> ADDED: for BsonDocument and BsonValue
using MongoDB.Driver; // ---> ADDED: for MongoDB async queries/updates
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniCapstone_TechStoreApp
{
    public partial class UserProductDetails : Form
    {
        // ==========================================
        // FIELDS & DATABASE CONNECTION
        // ==========================================

        private readonly ProductDB _product;
        private readonly MongoDBConnector _db = new MongoDBConnector(); // ---> ADDED

        // ==========================================
        // FORM INITIALIZATION & EVENT SETUP
        // ==========================================

        public UserProductDetails()
        {
            InitializeComponent();
            cbRating.Items.AddRange(new object[] { 1, 2, 3, 4, 5 });
            cbRating.SelectedIndex = 4;
            btnAddCart.Click += btnAddCart_Click; // ---> ADDED: wires Add to Cart button
        }

        public UserProductDetails(ProductDB product) : this()
        {
            _product = product;
            this.Shown += UserProductDetails_Shown;
        }

        // ==========================================
        // PRODUCT DETAILS DISPLAY
        // ==========================================

        private void UserProductDetails_Shown(object sender, EventArgs e)
        {
            PopulateProductDetails();
        }

        private void PopulateProductDetails()
        {
            if (_product == null)
            {
                return;
            }

            lblProductName.Text = _product.ProductName ?? "N/A";
            lblProductBrand.Text = $"Brand: {(_product.Brand ?? "N/A")}";
            lblProductCategory.Text = $"Category: {(_product.Category ?? "N/A")}";
            lblStock.Text = $"Stock: {_product.StockQuantity}";
            lblRating.Text = "Rating: No ratings yet";
            lblProductPrice.Text = $"₱{_product.Price:N2}";
            lblProductDescription.Text = string.IsNullOrWhiteSpace(_product.Description)
                ? "No description available."
                : _product.Description;

            lblProductSpecification.Text = FormatSpecifications(_product);
            LoadProductImage(_product);
            btnAddCart.Enabled = _product.StockQuantity > 0; // ---> ADDED: disables button if out of stock
        }

        // ==========================================
        // ADD PRODUCT TO CART
        // ==========================================

        private async void btnAddCart_Click(object sender, EventArgs e) // ---> ADDED
        {
            try
            {
                if (_product == null)
                {
                    return;
                }

                string buyerId = UserSession.CurrentUser?.Id;
                if (string.IsNullOrWhiteSpace(buyerId))
                {
                    MessageBox.Show(
                        "Please log in again to add items to your cart.",
                        "Session Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (_product.StockQuantity <= 0)
                {
                    MessageBox.Show(
                        $"{_product.ProductName} is currently out of stock.",
                        "Out of Stock",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                CartDB cart = await _db.Carts
                    .Find(c => c.BuyerId == buyerId)
                    .FirstOrDefaultAsync();

                if (cart == null)
                {
                    cart = new CartDB
                    {
                        BuyerId = buyerId,
                        Items = new List<CartItemDB>
                        {
                            new CartItemDB
                            {
                                ProductId = _product.Id,
                                ProductName = _product.ProductName,
                                Quantity = 1,
                                UnitPrice = _product.Price
                            }
                        },
                        UpdatedAt = DateTime.UtcNow
                    };

                    await _db.Carts.InsertOneAsync(cart);
                }
                else
                {
                    if (cart.Items == null)
                    {
                        cart.Items = new List<CartItemDB>();
                    }

                    CartItemDB existingItem = cart.Items.FirstOrDefault(i => i.ProductId == _product.Id);

                    if (existingItem != null)
                    {
                        if (existingItem.Quantity >= _product.StockQuantity)
                        {
                            MessageBox.Show(
                                $"You already have the maximum available stock ({_product.StockQuantity}) of {_product.ProductName} in your cart.",
                                "Stock Limit Reached",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                            return;
                        }

                        existingItem.Quantity += 1;
                        existingItem.UnitPrice = _product.Price;
                        existingItem.ProductName = _product.ProductName;
                    }
                    else
                    {
                        cart.Items.Add(new CartItemDB
                        {
                            ProductId = _product.Id,
                            ProductName = _product.ProductName,
                            Quantity = 1,
                            UnitPrice = _product.Price
                        });
                    }

                    cart.UpdatedAt = DateTime.UtcNow;
                    await _db.Carts.ReplaceOneAsync(c => c.Id == cart.Id, cart);
                }

                MessageBox.Show(
                    $"Added \"{_product.ProductName}\" to cart.",
                    "Added to Cart",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error adding product to cart: " + ex.Message,
                    "Cart Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // PRODUCT SPECIFICATIONS HELPER
        // ==========================================

        private string FormatSpecifications(ProductDB product) // ---> CHANGED: reads BsonDocument safely
        {
            BsonDocument specs = product?.Specifications;
            if (specs == null || specs.ElementCount == 0)
            {
                return "Specifications: Not specified";
            }

            List<string> lines = new List<string>();

            foreach (BsonElement element in specs.Elements)
            {
                if (element.Value == null || element.Value.IsBsonNull)
                {
                    continue;
                }

                string val = element.Value.IsString
                    ? element.Value.AsString.Trim()
                    : element.Value.ToString()?.Trim();

                if (!string.IsNullOrWhiteSpace(val))
                {
                    lines.Add($"{element.Name}: {val}");
                }
            }

            return lines.Count > 0
                ? string.Join(Environment.NewLine, lines)
                : "Specifications: Not specified";
        }

        // ==========================================
        // PRODUCT IMAGE HANDLING
        // ==========================================

        private void LoadProductImage(ProductDB product) // ---> CHANGED: adapted for pbProductDetailsImage
        {
            if (pbProductDetailsImage.Image != null)
            {
                Image oldImage = pbProductDetailsImage.Image;
                pbProductDetailsImage.Image = null;
                oldImage.Dispose();
            }

            pbProductDetailsImage.ImageLocation = null;
            pbProductDetailsImage.SizeMode = PictureBoxSizeMode.Zoom;

            if (product == null)
            {
                return;
            }

            // 1. Prefer binary ImageData from MongoDB
            if (product.ImageData != null && product.ImageData.Length > 0)
            {
                try
                {
                    using (MemoryStream ms = new MemoryStream(product.ImageData))
                    using (Image tempImage = Image.FromStream(ms))
                    {
                        // Clone into a new Bitmap so the MemoryStream can be safely closed
                        pbProductDetailsImage.Image = new Bitmap(tempImage);
                    }
                    return;
                }
                catch
                {
                    // Fall back to ImageUrl if ImageData isn't a valid image stream
                }
            }

            // 2. Fallback to ImageUrl (local file path or web URL)
            if (!string.IsNullOrWhiteSpace(product.ImageUrl))
            {
                string pathOrUrl = product.ImageUrl.Trim();

                if (File.Exists(pathOrUrl))
                {
                    try
                    {
                        using (Image tempImage = Image.FromFile(pathOrUrl))
                        {
                            pbProductDetailsImage.Image = new Bitmap(tempImage);
                        }
                        return;
                    }
                    catch
                    {
                        // Leave empty if file cannot be read as an image
                    }
                }

                if (Uri.TryCreate(pathOrUrl, UriKind.Absolute, out Uri uri) &&
                    (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
                {
                    pbProductDetailsImage.Load(uri.ToString());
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
    }
}