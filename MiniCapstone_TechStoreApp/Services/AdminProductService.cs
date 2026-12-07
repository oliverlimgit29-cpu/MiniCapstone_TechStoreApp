
using MiniCapstone_TechStoreApp.DatabaseMongoDB;
using MiniCapstone_TechStoreApp.Models;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MiniCapstone_TechStoreApp.Services
{
    public class AdminProductService
    {
        private readonly MongoDBConnector db;

        public AdminProductService(MongoDBConnector db)
        {
            if (db == null)
                throw new ArgumentNullException("db");

            this.db = db;
        }

        // Generates the first available SKU number for a category and brand.
        public async Task<string> GenerateSKUAsync(
            string category,
            string brand)
        {
            if (string.IsNullOrWhiteSpace(category))
                throw new ArgumentException("Category is required.");

            if (string.IsNullOrWhiteSpace(brand))
                throw new ArgumentException("Brand is required.");

            string categoryCode = GetCategoryCode(category);
            string brandCode = NormalizeCode(brand);

            string prefix = categoryCode + "-" + brandCode + "-";

            var filter = Builders<ProductDB>.Filter.Regex(
                x => x.SKU,
                new BsonRegularExpression(
                    "^" + Regex.Escape(prefix) + "[0-9]+$",
                    "i"));

            List<string> existingSkus = await db.Products
                .Find(filter)
                .Project(x => x.SKU)
                .ToListAsync();

            HashSet<int> usedNumbers = new HashSet<int>();

            foreach (string existingSku in existingSkus)
            {
                if (string.IsNullOrWhiteSpace(existingSku) ||
                    existingSku.Length <= prefix.Length)
                    continue;

                string numberPart =
                    existingSku.Substring(prefix.Length);

                int number;

                if (int.TryParse(numberPart, out number))
                    usedNumbers.Add(number);
            }

            int nextNumber = 1;

            while (usedNumbers.Contains(nextNumber))
                nextNumber++;

            return prefix + nextNumber.ToString("D3");
        }

        // Adds a product to MongoDB.
        public async Task AddProductAsync(ProductDB product)
        {
            if (product == null)
                throw new ArgumentNullException("product");

            ValidateProduct(product);

            product.SKU = product.SKU.Trim().ToUpperInvariant();

            var skuFilter = Builders<ProductDB>.Filter.Eq(
                x => x.SKU,
                product.SKU);

            bool skuExists = await db.Products
                .Find(skuFilter)
                .AnyAsync();

            if (skuExists)
            {
                throw new InvalidOperationException("This SKU already exists. Generate a new SKU.");
            }

            product.CreatedAt = DateTime.Now;
            product.UpdatedAt = DateTime.Now;

            try
            {
                await db.Products.InsertOneAsync(product);
            }
            catch (MongoWriteException ex)
            {
                if (ex.WriteError != null &&
                    ex.WriteError.Category ==
                    ServerErrorCategory.DuplicateKey)
                {
                    throw new InvalidOperationException(
                        "This SKU already exists. Generate a new SKU.",
                        ex);
                }

                throw;
            }
        }

        public async Task UpdateProductAsync(string productId, ProductDB product)
        {
            if (string.IsNullOrWhiteSpace(productId))
                throw new ArgumentException("Invalid product ID.");

            if (product == null)
                throw new ArgumentNullException("product");

            var filter = Builders<ProductDB>.Filter.Eq(
                x => x.Id, productId);

            var update = Builders<ProductDB>.Update
                .Set(x => x.ProductName, product.ProductName)
                .Set(x => x.Description, product.Description)
                .Set(x => x.SKU, product.SKU)
                .Set(x => x.Category, product.Category)
                .Set(x => x.Brand, product.Brand)
                .Set(x => x.Price, product.Price)
                .Set(x => x.ImageData, product.ImageData)
                .Set(x => x.Specifications, product.Specifications)
                .Set(x => x.UpdatedAt, DateTime.Now);

            await db.Products.UpdateOneAsync(filter, update);
        }

        public async Task<bool> ArchiveProductAsync(string productId)
        {
            if (string.IsNullOrWhiteSpace(productId))
                throw new ArgumentException("Invalid product ID.");

            var filter = Builders<ProductDB>.Filter.And(
                Builders<ProductDB>.Filter.Eq(x => x.Id, productId),
                Builders<ProductDB>.Filter.Eq(x => x.IsActive, true)
            );

            var update = Builders<ProductDB>.Update
                .Set(x => x.IsActive, false)
                .Set(x => x.UpdatedAt, DateTime.Now);

            UpdateResult result = await db.Products.UpdateOneAsync(
                filter, update);

            return result.ModifiedCount > 0;
        }

        public async Task<bool> RestoreProductAsync(string productId)
        {
            if (string.IsNullOrWhiteSpace(productId))
                throw new ArgumentException("Invalid product ID.");

            var filter = Builders<ProductDB>.Filter.And(
                Builders<ProductDB>.Filter.Eq(x => x.Id, productId),
                Builders<ProductDB>.Filter.Eq(x => x.IsActive, false)
            );

            var update = Builders<ProductDB>.Update
                .Set(x => x.IsActive, true)
                .Set(x => x.UpdatedAt, DateTime.Now);

            UpdateResult result = await db.Products.UpdateOneAsync(
                filter, update);

            return result.ModifiedCount > 0;
        }

        public async Task<ProductDB> GetProductByIdAsync(string productId)
        {
            return await db.Products.Find(
                x => x.Id == productId
            ).FirstOrDefaultAsync();
        }

        private void ValidateProduct(ProductDB product)
        {
            if (string.IsNullOrWhiteSpace(product.ProductName))
                throw new InvalidOperationException(
                    "Product name is required.");

            if (string.IsNullOrWhiteSpace(product.Description))
                throw new InvalidOperationException(
                    "Product description is required.");

            if (string.IsNullOrWhiteSpace(product.SKU))
                throw new InvalidOperationException(
                    "Product SKU is required.");

            if (string.IsNullOrWhiteSpace(product.Category))
                throw new InvalidOperationException(
                    "Product category is required.");

            if (string.IsNullOrWhiteSpace(product.Brand))
                throw new InvalidOperationException(
                    "Product brand is required.");

            if (product.Price <= 0)
                throw new InvalidOperationException(
                    "Product price must be greater than zero.");

            if (product.StockQuantity < 0)
                throw new InvalidOperationException(
                    "Stock quantity cannot be negative.");

            if (product.ImageData == null ||
                product.ImageData.Length == 0)
                throw new InvalidOperationException(
                    "Product image is required.");

            ValidateSpecifications(product.Specifications);
        }

        private void ValidateSpecifications(BsonDocument specifications)
        {
            if (specifications == null)
                throw new InvalidOperationException(
                    "Product specifications are required.");

            foreach (BsonElement element in specifications.Elements)
            {
                if (string.IsNullOrWhiteSpace(element.Name))
                    throw new InvalidOperationException(
                        "Specification name cannot be empty.");

                if (element.Value == null ||
                    element.Value.IsBsonNull ||
                    string.IsNullOrWhiteSpace(element.Value.ToString()))
                {
                    throw new InvalidOperationException(
                        "Specification values cannot be empty.");
                }
            }
        }

        private string GetCategoryCode(string category)
        {
            switch (category.Trim().ToUpperInvariant())
            {
                case "LAPTOP":
                    return "LAP";

                case "DESKTOP":
                    return "DES";

                case "PHONE":
                    return "PHO";

                case "KEYBOARD":
                    return "KEY";

                case "MOUSE":
                    return "MOU";

                case "MONITOR":
                    return "MON";

                default:
                    throw new ArgumentException(
                        "Invalid product category.");
            }
        }

        private string NormalizeCode(string value)
        {
            return Regex.Replace(
                value.Trim().ToUpperInvariant(),
                "[^A-Z0-9]",
                "");
        }




       
    }
}
