
using MiniCapstone_TechStoreApp.Models;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MiniCapstone_TechStoreApp.DatabaseMongoDB;

namespace MiniCapstone_TechStoreApp.Services
{
    public class AdminDiscountService
    {
        private readonly MongoDBConnector db;

        public AdminDiscountService(MongoDBConnector connector)
        {
            db = connector ?? throw new ArgumentNullException(nameof(connector));
        }

        // Get active products with more than one stock.
        public async Task<List<ProductDB>> GetEligibleProductsAsync(
            string category = null,
            string brand = null)
        {
            FilterDefinition<ProductDB> filter =
                Builders<ProductDB>.Filter.And(
                    Builders<ProductDB>.Filter.Eq(x => x.IsActive, true),
                    Builders<ProductDB>.Filter.Gt(x => x.StockQuantity, 1)
                );

            List<ProductDB> products =
                await db.Products.Find(filter).ToListAsync();

            if (!string.IsNullOrWhiteSpace(category))
            {
                products = products.Where(x =>
                    string.Equals(x.Category, category,
                        StringComparison.OrdinalIgnoreCase)).ToList();
            }

            if (!string.IsNullOrWhiteSpace(brand))
            {
                products = products.Where(x =>
                    string.Equals(x.Brand, brand,
                        StringComparison.OrdinalIgnoreCase)).ToList();
            }

            return products;
        }

        // Get all enabled discounts.
        public async Task<List<DiscountDB>> GetActiveDiscountsAsync()
        {
            FilterDefinition<DiscountDB> filter =
                Builders<DiscountDB>.Filter.Eq(x => x.IsActive, true);

            return await db.Discounts.Find(filter)
                .SortByDescending(x => x.CreatedAt)
                .ToListAsync();
        }

        // Insert a new discount.
        public async Task AddDiscountAsync(DiscountDB discount)
        {
            if (discount == null)
                throw new ArgumentNullException(nameof(discount));

            if (discount.DiscountedProducts == null ||
                discount.DiscountedProducts.Count == 0)
            {
                throw new Exception("Select at least one product.");
            }

            // Get the actual products from MongoDB.
            List<string> selectedIds = discount.DiscountedProducts
                .Select(x => x.ProductID)
                .Distinct()
                .ToList();

            if (selectedIds.Count != discount.DiscountedProducts.Count)
                throw new Exception("Duplicate products were selected.");

            List<ProductDB> products = await db.Products.Find(
                Builders<ProductDB>.Filter.In(x => x.Id, selectedIds)
            ).ToListAsync();

            if (products.Count != selectedIds.Count)
                throw new Exception("One or more products no longer exist.");

            // Verify that products are still eligible.
            if (products.Any(x => !x.IsActive || x.StockQuantity <= 1))
                throw new Exception(
                    "One or more selected products are no longer eligible.");

            // Prevent overlapping active discounts.
            List<DiscountDB> activeDiscounts =
                await GetActiveDiscountsAsync();

            HashSet<string> alreadyDiscounted = new HashSet<string>(
                activeDiscounts
                    .Where(x => x.DiscountedProducts != null)
                    .SelectMany(x => x.DiscountedProducts)
                    .Where(x => !string.IsNullOrWhiteSpace(x.ProductID))
                    .Select(x => x.ProductID)
            );

            List<ProductDB> conflictingProducts = products
                .Where(x => alreadyDiscounted.Contains(x.Id))
                .ToList();

            if (conflictingProducts.Count > 0)
            {
                throw new Exception(
                    "These products already have an active discount: " +
                    string.Join(", ",
                        conflictingProducts.Select(x => x.ProductName)));
            }

            // Generate a unique discount ID.
            if (string.IsNullOrWhiteSpace(discount.DiscountID))
                throw new Exception("Discount ID has not been generated.");

            bool idExists = await db.Discounts
                .Find(x => x.DiscountID == discount.DiscountID)
                .AnyAsync();

            if (idExists)
                throw new Exception("Discount ID already exists. Generate a new ID.");

            // Store product information as a snapshot.
            discount.DiscountedProducts = products.Select(x =>
                new DiscountItemDB
                {
                    ProductID = x.Id,
                    ProductName = x.ProductName,
                    SKU = x.SKU
                }).ToList();

            discount.UsageCount = 0;
            discount.IsActive = true;
            discount.CreatedAt = DateTime.Now;
            discount.UpdatedAt = DateTime.Now;

            await db.Discounts.InsertOneAsync(discount);
        }

        // Disable selected discounts instead of deleting them.
        public async Task DisableDiscountsAsync(List<string> discountIds)
        {
            if (discountIds == null || discountIds.Count == 0)
                throw new Exception("Select at least one discount.");

            FilterDefinition<DiscountDB> filter =
                Builders<DiscountDB>.Filter.In(x => x.Id, discountIds);

            UpdateDefinition<DiscountDB> update =
                Builders<DiscountDB>.Update
                    .Set(x => x.IsActive, false)
                    .Set(x => x.UpdatedAt, DateTime.Now);

            await db.Discounts.UpdateManyAsync(filter, update);
        }

        // Generate a unique discount ID before saving.
        public async Task<string> GenerateDiscountIDAsync()
        {
            if (db?.Discounts == null)
                throw new InvalidOperationException("Database discounts collection is not initialized.");

            for (int attempt = 0; attempt < 20; attempt++)
            {
                string discountID =
                    "DISC-" + Guid.NewGuid().ToString("N")
                        .Substring(0, 8).ToUpperInvariant();

                bool exists = await db.Discounts
                    .Find(x => x.DiscountID == discountID)
                    .AnyAsync();

                if (!exists)
                    return discountID;
            }

            throw new Exception("Unable to generate a unique Discount ID after multiple attempts.");
        }
    }
}
