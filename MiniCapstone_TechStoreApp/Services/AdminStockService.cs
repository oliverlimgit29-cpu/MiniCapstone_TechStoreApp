
using MiniCapstone_TechStoreApp.DatabaseMongoDB;
using MiniCapstone_TechStoreApp.Models;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MiniCapstone_TechStoreApp.Services
{
    public class AdminStockHistoryRow
    {
        public DateTime Date { get; set; }
        public string SKU { get; set; }
        public string Type { get; set; }
        public string OrderReferenceID { get; set; }
        public int QuantityChanged { get; set; }
    }

    public class StockAdjustmentResult
    {
        public bool IsSuccess { get; private set; }
        public string Message { get; private set; }
        public int PreviousStock { get; private set; }
        public int NewStock { get; private set; }
        public int QuantityChange { get; private set; }

        public static StockAdjustmentResult Success(
            string message, int previousStock, int newStock, int quantityChange)
        {
            return new StockAdjustmentResult
            {
                IsSuccess = true,
                Message = message,
                PreviousStock = previousStock,
                NewStock = newStock,
                QuantityChange = quantityChange
            };
        }

        public static StockAdjustmentResult Fail(string message)
        {
            return new StockAdjustmentResult
            {
                IsSuccess = false,
                Message = message
            };
        }
    }

    public class AdminStockService
    {
        private readonly MongoDBConnector db;

        public AdminStockService(MongoDBConnector db)
        {
            if (db == null)
                throw new ArgumentNullException("db");

            this.db = db;
        }

        public async Task<StockAdjustmentResult> AdjustStockAsync(
            string productId,
            string stockType,
            int quantity)
        {
            if (string.IsNullOrWhiteSpace(productId))
                return StockAdjustmentResult.Fail("No product was selected.");

            if (quantity <= 0)
                return StockAdjustmentResult.Fail(
                    "Quantity must be greater than zero.");

            if (stockType != "Stock In" && stockType != "Stock Out")
                return StockAdjustmentResult.Fail(
                    "Please select Stock In or Stock Out.");

            int quantityChange =
                stockType == "Stock In" ? quantity : -quantity;

            FilterDefinition<ProductDB> filter =
                Builders<ProductDB>.Filter.And(
                    Builders<ProductDB>.Filter.Eq(p => p.Id, productId),
                    Builders<ProductDB>.Filter.Eq(p => p.IsActive, true));

            if (stockType == "Stock Out")
            {
                filter &= Builders<ProductDB>.Filter.Gte(
                    p => p.StockQuantity, quantity);
            }

            UpdateDefinition<ProductDB> update =
                Builders<ProductDB>.Update
                    .Inc(p => p.StockQuantity, quantityChange)
                    .Set(p => p.UpdatedAt, DateTime.Now);

            FindOneAndUpdateOptions<ProductDB> options =
                new FindOneAndUpdateOptions<ProductDB>
                {
                    ReturnDocument = ReturnDocument.Before
                };

            ProductDB before = await db.Products.FindOneAndUpdateAsync(
                filter,
                update,
                options);

            if (before == null)
            {
                ProductDB existingProduct = await db.Products
                    .Find(p => p.Id == productId)
                    .FirstOrDefaultAsync();

                if (existingProduct == null)
                    return StockAdjustmentResult.Fail(
                        "Product was not found.");

                if (!existingProduct.IsActive)
                    return StockAdjustmentResult.Fail(
                        "This product has been archived.");

                return StockAdjustmentResult.Fail(
                    "Insufficient stock. Current stock is " +
                    existingProduct.StockQuantity + ".");
            }

            int previousStock = before.StockQuantity;
            int newStock = previousStock + quantityChange;

            StockHistoryDB history = new StockHistoryDB
            {
                ProductId = before.Id,
                OrderReferenceId = null,
                ChangeType = stockType,
                QuantityChanged = quantityChange,
                CreatedAt = DateTime.Now
            };

            await db.StockHistory.InsertOneAsync(history);

            return StockAdjustmentResult.Success(
                "Stock updated successfully.",
                previousStock,
                newStock,
                quantityChange);
        }

        public async Task<List<AdminStockHistoryRow>> GetStockHistoryAsync()
        {
            List<StockHistoryDB> history = await db.StockHistory
                .Find(Builders<StockHistoryDB>.Filter.Empty)
                .SortByDescending(x => x.CreatedAt)
                .ToListAsync();

            List<AdminStockHistoryRow> result =
                new List<AdminStockHistoryRow>();

            if (history.Count == 0)
                return result;

            List<string> productIds = history
                .Where(x => !string.IsNullOrWhiteSpace(x.ProductId))
                .Select(x => x.ProductId)
                .Distinct()
                .ToList();

            Dictionary<string, string> skuByProductId =
                new Dictionary<string, string>();

            if (productIds.Count > 0)
            {
                List<ProductDB> products = await db.Products
                    .Find(Builders<ProductDB>.Filter.In(
                        x => x.Id, productIds))
                    .ToListAsync();

                skuByProductId = products
                    .Where(x => !string.IsNullOrWhiteSpace(x.Id))
                    .GroupBy(x => x.Id)
                    .ToDictionary(
                        group => group.Key,
                        group => group.First().SKU);
            }

            List<string> orderIds = history
                .Where(x => !string.IsNullOrWhiteSpace(x.OrderReferenceId))
                .Select(x => x.OrderReferenceId)
                .Distinct()
                .ToList();

            Dictionary<string, string> orderNumberByID =
                new Dictionary<string, string>();

            if (orderIds.Count > 0)
            {
                List<OrderDB> orders = await db.Orders
                    .Find(Builders<OrderDB>.Filter.In(
                        x => x.Id, orderIds))
                    .ToListAsync();

                orderNumberByID = orders
                    .Where(x => !string.IsNullOrWhiteSpace(x.Id))
                    .GroupBy(x => x.Id)
                    .ToDictionary(
                        group => group.Key,
                        group => group.First().OrderNumber);
            }

            foreach (StockHistoryDB item in history)
            {
                string sku;
                string orderReferenceID;

                if (string.IsNullOrWhiteSpace(item.ProductId) ||
                    !skuByProductId.TryGetValue(item.ProductId, out sku))
                {
                    sku = "N/A";
                }

                if (string.IsNullOrWhiteSpace(item.OrderReferenceId))
                {
                    orderReferenceID = "N/A";
                }
                else if (!orderNumberByID.TryGetValue(
                    item.OrderReferenceId, out orderReferenceID))
                {
                    orderReferenceID = "N/A";
                }

                result.Add(new AdminStockHistoryRow
                {
                    Date = item.CreatedAt,
                    SKU = sku,
                    Type = item.ChangeType,
                    OrderReferenceID = orderReferenceID,
                    QuantityChanged = item.QuantityChanged
                });
            }

            return result;
        }
    }
}
