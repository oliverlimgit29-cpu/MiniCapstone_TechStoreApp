
using MiniCapstone_TechStoreApp.DatabaseMongoDB;
using MiniCapstone_TechStoreApp.Models;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MiniCapstone_TechStoreApp.Services
{
    public class RecentOrderRow
    {
        public string OrderID { get; set; }
        public string CustomerName { get; set; }
        public decimal TotalAmount { get; set; }
        public string OrderStatus { get; set; }
        public DateTime Date { get; set; }
    }

    public class MonthlySalesRow
    {
        public string Month { get; set; }
        public decimal TotalSales { get; set; }
    }

    public class AdminDashboardService
    {
        private readonly IMongoCollection<OrderDB> orders;
        private readonly IMongoCollection<UserDB> users;
        private readonly IMongoCollection<DiscountDB> discounts;

        public AdminDashboardService(MongoDBConnector db)
        {
            orders = db.Orders;
            users = db.Users;
            discounts = db.Discounts;
        }

        // TOTAL SALES
        // TOTAL SALES
        public async Task<decimal> GetTotalSalesAsync(int months)
        {
            DateTime currentMonth = new DateTime(
                DateTime.UtcNow.Year,
                DateTime.UtcNow.Month,
                1
            );

            DateTime startDate = currentMonth.AddMonths(-(months - 1));
            DateTime endDate = currentMonth.AddMonths(1);

            List<OrderDB> paidOrders = await orders.Find(
                x => (x.PaymentStatus == "Paid" ||
                      x.PaymentStatus == "Paid (Simulated)") &&
                     x.OrderStatus == "Delivered" &&
                     x.CreatedAt >= startDate &&
                     x.CreatedAt < endDate
            ).ToListAsync();

            return paidOrders.Sum(x => x.TotalAmount);
        }

        // TOTAL PENDING ORDERS
        public async Task<long> GetPendingOrdersAsync()
        {
            var pending = Builders<OrderDB>.Filter.Eq(
                x => x.OrderStatus, "Pending"
            );

            return await orders.CountDocumentsAsync(pending);
        }

        public async Task<long> GetNewCustomersAsync(int months)
        {
            DateTime threeMonthsAgo = DateTime.UtcNow.AddMonths(-months);
            DateTime now = DateTime.UtcNow;

            var filter = Builders<UserDB>.Filter.And(
                Builders<UserDB>.Filter.Eq(x => x.Role, "Buyer"),
                Builders<UserDB>.Filter.Eq(x => x.IsActive, true),
                Builders<UserDB>.Filter.Gte(x => x.CreatedAt, threeMonthsAgo),
                Builders<UserDB>.Filter.Lte(x => x.CreatedAt, now)
            );

            return await users.CountDocumentsAsync(filter);
        }

        public async Task<long> GetActiveDiscountsAsync()
        {
            DateTime now = DateTime.UtcNow;

            var filter = Builders<DiscountDB>.Filter.And(
                Builders<DiscountDB>.Filter.Eq(x => x.IsActive, true),
                Builders<DiscountDB>.Filter.Lte(x => x.StartAt, now),
                Builders<DiscountDB>.Filter.Gte(x => x.EndAt, now)
            );

            return await discounts.CountDocumentsAsync(filter);
        }

        // SALES OVERVIEW
        // SALES OVERVIEW
        public async Task<List<MonthlySalesRow>> GetSalesOverviewAsync(int months)
        {
            DateTime currentMonth = new DateTime(
                DateTime.UtcNow.Year,
                DateTime.UtcNow.Month,
                1
            );

            // Include current month.
            DateTime startDate = currentMonth.AddMonths(-(months - 1));
            DateTime endDate = currentMonth.AddMonths(1);

            List<OrderDB> paidOrders = await orders.Find(
                x => (x.PaymentStatus == "Paid" ||
                      x.PaymentStatus == "Paid (Simulated)") &&
                     x.OrderStatus == "Delivered" &&
                     x.CreatedAt >= startDate &&
                     x.CreatedAt < endDate
            ).ToListAsync();

            List<MonthlySalesRow> result =
                new List<MonthlySalesRow>();

            for (int i = 0; i < months; i++)
            {
                DateTime monthDate = startDate.AddMonths(i);

                decimal monthlySales = paidOrders
                    .Where(x => x.CreatedAt.Year == monthDate.Year &&
                                x.CreatedAt.Month == monthDate.Month)
                    .Sum(x => x.TotalAmount);

                result.Add(new MonthlySalesRow
                {
                    Month = monthDate.ToString("MMM"),
                    TotalSales = monthlySales
                });
            }

            return result;
        }

        // RECENT ORDERS
        public async Task<List<RecentOrderRow>> GetRecentOrdersAsync()
        {
            List<OrderDB> recentOrders = await orders
                .Find(FilterDefinition<OrderDB>.Empty)
                .SortByDescending(x => x.CreatedAt)
                .Limit(20)
                .ToListAsync();

            List<RecentOrderRow> result = new List<RecentOrderRow>();

            foreach (OrderDB order in recentOrders)
            {
                UserDB customer = await users.Find(
                    x => x.Id == order.BuyerId
                    ).FirstOrDefaultAsync();

                result.Add(new RecentOrderRow
                {
                    OrderID = order.OrderNumber,
                    CustomerName = customer == null
                        ? "Unknown Customer"
                        : customer.Username,
                    TotalAmount = order.TotalAmount,
                    OrderStatus = order.OrderStatus,
                    
                    Date = order.CreatedAt
                });
            }

            return result;
        }
    }
}
