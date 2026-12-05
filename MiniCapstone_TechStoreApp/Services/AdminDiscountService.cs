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
    public class AdminDiscountService
    {
        private readonly IMongoCollection<DiscountDB> discounts;
        private readonly MongoDBConnector db;

        public AdminDiscountService(MongoDBConnector db)
        {
            this.db = db;
            discounts = db.Discounts;
        }
    }
}
