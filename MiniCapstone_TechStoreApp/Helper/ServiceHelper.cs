using MiniCapstone_TechStoreApp.DatabaseMongoDB;
using MiniCapstone_TechStoreApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniCapstone_TechStoreApp.Helper
{
    public class ServiceHelper
    {
        public AuthenticatorService AuthService { get; private set; }
        public EmailService EmailService { get; private set; }
        public EmailVerificationService EmailVerificationService { get; private set; }
        public AdminInventoryService AdminInventoryService { get; private set; }
        public AdminProductService AdminProductService { get; private set; }
        public AdminStockService AdminStockService { get; private set; }
        public AdminDashboardService AdminDashboardService { get; private set; }
        public AdminFeedbackService AdminFeedbackService { get; private set; }
        public AdminCustomerService AdminCustomerService { get; private set; }
        public AdminOrderService AdminOrderService { get; private set; }
        public AdminDiscountService AdminDiscountService { get; private set; }

        public ServiceHelper(MongoDBConnector db)
        {
            EmailService = new EmailService();

            EmailVerificationService = new EmailVerificationService(db, EmailService);

            AuthService = new AuthenticatorService(db, EmailVerificationService);

            AdminInventoryService = new AdminInventoryService(db);

            AdminProductService = new AdminProductService(db);

            AdminStockService = new AdminStockService(db);

            AdminDashboardService = new AdminDashboardService(db);
            
            AdminFeedbackService = new AdminFeedbackService(db);

            AdminCustomerService = new AdminCustomerService(db);

            AdminOrderService = new AdminOrderService(db);

            AdminDiscountService = new AdminDiscountService(db);
        }
    }
}
