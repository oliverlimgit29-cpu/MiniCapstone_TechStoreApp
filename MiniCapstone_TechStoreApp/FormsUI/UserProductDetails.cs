using MiniCapstone_TechStoreApp.Models;
using MongoDB.Bson; // ---> ADDED: for BsonDocument and BsonValue
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace MiniCapstone_TechStoreApp
{
    public partial class UserProductDetails : Form
    {
        private readonly ProductDB _product;

        public UserProductDetails()
        {
            InitializeComponent();
            cbRating.Items.AddRange(new object[] { 1, 2, 3, 4, 5 });
            cbRating.SelectedIndex = 4;
        }

        public UserProductDetails(ProductDB product) : this()
        {
            _product = product;
            this.Shown += UserProductDetails_Shown;
        }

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
        }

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

        private void btnReturn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}