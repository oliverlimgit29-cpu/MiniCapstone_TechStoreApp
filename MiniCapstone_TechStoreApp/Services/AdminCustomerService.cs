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
    public class AdminCustomerService
    {
        private readonly IMongoCollection<UserDB> users;
        private readonly IMongoCollection<ProductDB> products;
        private readonly MongoDBConnector db;

        public AdminCustomerService(MongoDBConnector db)
        {
            this.db = db;
            users = db.Users;
            products = db.Products;
        }

        public async Task<List<UserDB>> GetAllCustomersAsync()
        {
            var filter = Builders<UserDB>.Filter.Eq(x => x.Role, "Buyer");

            return await users
                .Find(filter)
                .SortByDescending(x => x.CreatedAt)
                .ToListAsync();
        }

        public async Task<UserDB> GetCustomerByIdAsync(string customerId)
        {
            return await users.Find(x => x.Id == customerId).FirstOrDefaultAsync();
        }

        public async Task<bool> SetCustomerStatusAsync(string customerId, bool isActive, DateTime? expiryDate)
        {
            if (string.IsNullOrWhiteSpace(customerId))
                return false;

            var filter = Builders<UserDB>.Filter.And(
                Builders<UserDB>.Filter.Eq(x => x.Id, customerId),
                Builders<UserDB>.Filter.Eq(x => x.Role, "Buyer")
            );

            UpdateDefinition<UserDB> update;

            if (isActive)
            {
                update = Builders<UserDB>.Update
                    .Set(x => x.IsActive, true)
                    .Unset(x => x.DeactivatedAt)
                    .Unset(x => x.DeactivationExpiresAt);
            }
            else
            {
                update = Builders<UserDB>.Update
                    .Set(x => x.IsActive, false)
                    .Set(x => x.DeactivatedAt, DateTime.UtcNow);

                if (expiryDate.HasValue)
                {
                    update = update.Set(
                        x => x.DeactivationExpiresAt,
                        expiryDate.Value.ToUniversalTime());
                }
                else
                {
                    update = update.Unset(x => x.DeactivationExpiresAt);
                }
            }

            var result = await users.UpdateOneAsync(filter, update);

            return result.MatchedCount > 0;
        }

        public async Task<List<ProductDB>> GetProductsByIdsAsync(List<string> productIds)
        {
            if (productIds == null || productIds.Count == 0)
                return new List<ProductDB>();

            var filter = Builders<ProductDB>.Filter.In(
                x => x.Id,
                productIds);

            return await products.Find(filter).ToListAsync();
        }
    }
}
