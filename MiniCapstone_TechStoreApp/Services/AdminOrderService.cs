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
    public class AdminOrderService
    {
        private readonly IMongoCollection<OrderDB> orders;
        private readonly MongoDBConnector db;

        public AdminOrderService(MongoDBConnector db)
        {
            this.db = db;
            orders = db.Orders;
        }

        //get user orders
        public async Task<List<OrderDB>> GetCustomerOrdersAsync(string buyerId)
        {
            var filter = Builders<OrderDB>.Filter.Eq(
                x => x.BuyerId, buyerId);

            return await orders.Find(filter)
                .SortByDescending(x => x.CreatedAt)
                .ToListAsync();
        }
    }
}
