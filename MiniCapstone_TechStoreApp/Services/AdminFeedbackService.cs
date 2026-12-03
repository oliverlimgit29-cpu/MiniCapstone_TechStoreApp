using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniCapstone_TechStoreApp.DatabaseMongoDB;

namespace MiniCapstone_TechStoreApp.Services
{
    public class AdminFeedbackService
    {
        private readonly MongoDBConnector db;

        public AdminFeedbackService(MongoDBConnector db)
        {
            this.db = db;
        }


    }
}
