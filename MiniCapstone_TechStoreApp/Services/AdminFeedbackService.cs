using MiniCapstone_TechStoreApp.DatabaseMongoDB;
using MiniCapstone_TechStoreApp.Models;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniCapstone_TechStoreApp.Services
{
    public class AdminFeedbackRow
    {
        public string OrderNumber { get; set; }
        public string FeedbackId { get; set; }
        public string ProductId { get; set; }
        public string ProductSKU { get; set; }
        public string Customer { get; set; }
        public string EmailAddress { get; set; }
        public string Comment { get; set; }
        public int Rating { get; set; }
        public DateTime DateSubmitted { get; set; }
        public bool IsVisible { get; set; }
    }
    public class AdminFeedbackService
    {
        private readonly IMongoCollection<OrderDB> orders;
        private readonly IMongoCollection<UserDB> users;
        private readonly IMongoCollection<ProductDB> products;
        private readonly IMongoCollection<FeedbackDB> feedbacks;
        private readonly MongoDBConnector db;

        public AdminFeedbackService(MongoDBConnector db)
        {
            this.db = db;
            orders = db.Orders;
            users = db.Users;
            products = db.Products;
            feedbacks = db.Feedbacks;
        }

        public async Task<List<AdminFeedbackRow>> GetFeedbackListAsync()
        {
            List<FeedbackDB> feedbackList = await feedbacks
                .Find(FilterDefinition<FeedbackDB>.Empty)
                .SortByDescending(x => x.CreatedAt)
                .ToListAsync();

            List<string> buyerIds = feedbackList
                .Where(x => !string.IsNullOrWhiteSpace(x.BuyerId))
                .Select(x => x.BuyerId)
                .Distinct()
                .ToList();

            List<string> productIds = feedbackList
                .Where(x => !string.IsNullOrWhiteSpace(x.ProductId))
                .Select(x => x.ProductId)
                .Distinct()
                .ToList();

            List<string> orderIds = feedbackList
                .Where(x => !string.IsNullOrWhiteSpace(x.OrderId))
                .Select(x => x.OrderId)
                .Distinct()
                .ToList();

            List<UserDB> userList = await users
                .Find(Builders<UserDB>.Filter.In(x => x.Id, buyerIds))
                .ToListAsync();

            // Retrieve products
            List<ProductDB> productList = await products
                .Find(Builders<ProductDB>.Filter.In(x => x.Id, productIds))
                .ToListAsync();

            // Retrieve orders
            List<OrderDB> orderList = await orders
                .Find(Builders<OrderDB>.Filter.In(x => x.Id, orderIds))
                .ToListAsync();

            // Create lookup dictionaries
            Dictionary<string, UserDB> userLookup =
                userList.ToDictionary(x => x.Id);

            Dictionary<string, ProductDB> productLookup =
                productList.ToDictionary(x => x.Id);

            Dictionary<string, OrderDB> orderLookup =
                orderList.ToDictionary(x => x.Id);

            // Map feedback records
            List<AdminFeedbackRow> result = new List<AdminFeedbackRow>();

            foreach (FeedbackDB feedback in feedbackList)
            {
                UserDB user = null;
                ProductDB product = null;
                OrderDB order = null;

                if (!string.IsNullOrWhiteSpace(feedback.BuyerId))
                    userLookup.TryGetValue(feedback.BuyerId, out user);

                if (!string.IsNullOrWhiteSpace(feedback.ProductId))
                    productLookup.TryGetValue(feedback.ProductId, out product);

                if (!string.IsNullOrWhiteSpace(feedback.OrderId))
                    orderLookup.TryGetValue(feedback.OrderId, out order);

                result.Add(new AdminFeedbackRow
                {
                    FeedbackId = feedback.Id,
                    ProductId = feedback.ProductId,

                    ProductSKU = product != null
                        ? product.SKU : "N/A",

                    Customer = user != null
                        ? user.Username : "Unknown",

                    EmailAddress = user != null
                        ? user.Email : "N/A",

                    Comment = feedback.Comment,
                    Rating = feedback.Rating,

                    OrderNumber = order != null
                        ? order.OrderNumber : "N/A",

                    DateSubmitted = feedback.CreatedAt,
                    IsVisible = feedback.IsVisible
                });
            }

            return result;
        }

        public async Task<bool> UpdateFeedbackVisibilityAsync(string feedbackId, bool isVisible)
        {
            var filter = Builders<FeedbackDB>.Filter.Eq(
                x => x.Id, feedbackId
            );

            var update = Builders<FeedbackDB>.Update
                .Set(x => x.IsVisible, isVisible)
                .Set(x => x.UpdatedAt, DateTime.UtcNow);

            UpdateResult result = await feedbacks.UpdateOneAsync(
                filter, update
            );

            return result.MatchedCount > 0;
        }

        public async Task<(int Visible, int Hidden)> GetFeedbackSummaryAsync()
        {
            var allFeedback = await feedbacks.Find(_ => true).ToListAsync();

            int visibleCount = allFeedback.Count(x => x.IsVisible);
            int hiddenCount = allFeedback.Count(x => !x.IsVisible);

            return (visibleCount, hiddenCount);
        }


        //get user feedback
        public async Task<List<FeedbackDB>> GetCustomerFeedbackAsync(string buyerId)
        {
            var filter = Builders<FeedbackDB>.Filter.Eq(
                x => x.BuyerId, buyerId);

            return await feedbacks.Find(filter)
                .SortByDescending(x => x.CreatedAt)
                .ToListAsync();
        }
    }
}
