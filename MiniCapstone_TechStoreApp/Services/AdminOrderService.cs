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
    public class AdminOrderRow
    {
        public string OrderNumber { get; set; }
        public string Id { get; set; }
        public string CustomerName { get; set; }
        public decimal TotalAmount { get; set; }
        public string PaymentMethod { get; set; }
        public string PaymentStatus { get; set; }
        public string OrderStatus { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class AdminOrderReceiptData
    {
        public OrderDB Order { get; set; }
        public string CustomerUsername { get; set; }
        public string CustomerEmail { get; set; }
    }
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

        public async Task<List<AdminOrderRow>> GetOrdersAsync(
            DateTime selectedDate,
            string selectedBrand,
            string selectedCategory,
            string selectedStatus,
            string searchKeyword)
        {
            DateTime startDate = selectedDate.Date;
            DateTime endDate = startDate.AddDays(1);

            // Initial date filter
            var filter = Builders<OrderDB>.Filter.And(
                Builders<OrderDB>.Filter.Gte(o => o.CreatedAt, startDate),
                Builders<OrderDB>.Filter.Lt(o => o.CreatedAt, endDate)
            );

            // Brand filter
            if (!string.IsNullOrWhiteSpace(selectedBrand) &&
                selectedBrand != "All Brands")
            {
                filter &= Builders<OrderDB>.Filter.ElemMatch(
                    o => o.Items,
                    item => item.Brand == selectedBrand
                );
            }

            // Category filter
            if (!string.IsNullOrWhiteSpace(selectedCategory) &&
                selectedCategory != "All Categories")
            {
                filter &= Builders<OrderDB>.Filter.ElemMatch(
                    o => o.Items,
                    item => item.Category == selectedCategory
                );
            }

            // Order status filter
            if (!string.IsNullOrWhiteSpace(selectedStatus) &&
                selectedStatus != "All Status")
            {
                filter &= Builders<OrderDB>.Filter.Eq(
                    o => o.OrderStatus,
                    selectedStatus
                );
            }

            // Retrieve filtered orders
            var orders = await db.Orders.Find(filter)
                .SortByDescending(o => o.CreatedAt)
                .ToListAsync();

            // Retrieve customer information
            var buyerIds = orders
                .Select(o => o.BuyerId)
                .Distinct()
                .ToList();

            var users = await db.Users.Find(
                u => buyerIds.Contains(u.Id)
            ).ToListAsync();

            var userDictionary = users.ToDictionary(
                u => u.Id,
                u => u.Username
            );

            List<AdminOrderRow> result = new List<AdminOrderRow>();

            foreach (var order in orders)
            {
                string customerName;

                if (!userDictionary.TryGetValue(order.BuyerId, out customerName))
                {
                    customerName = "Unknown Customer";
                }

                // Search filter
                if (!string.IsNullOrWhiteSpace(searchKeyword))
                {
                    string keyword = searchKeyword.Trim();

                    bool matchesOrderNumber =
                        order.OrderNumber != null &&
                        order.OrderNumber.IndexOf(
                            keyword,
                            StringComparison.OrdinalIgnoreCase) >= 0;

                    bool matchesCustomer =
                        customerName.IndexOf(
                            keyword,
                            StringComparison.OrdinalIgnoreCase) >= 0;

                    if (!matchesOrderNumber && !matchesCustomer)
                        continue;
                }

                result.Add(new AdminOrderRow
                {
                    OrderNumber = order.OrderNumber,
                    Id = order.Id,
                    CustomerName = customerName,
                    TotalAmount = order.TotalAmount,
                    PaymentMethod = order.PaymentMethod,
                    PaymentStatus = order.PaymentStatus,
                    OrderStatus = order.OrderStatus,
                    CreatedAt = order.CreatedAt
                });
            }

            return result;
        }

        public async Task<int> GetTotalOrderCountAsync()
        {
            return (int)await db.Orders.CountDocumentsAsync(
                Builders<OrderDB>.Filter.Empty
            );
        }


        public async Task<OrderDB> GetOrderByIdAsync(string orderId)
        {
            if (string.IsNullOrWhiteSpace(orderId))
                return null;

            return await db.Orders.Find(
                Builders<OrderDB>.Filter.Eq(o => o.Id, orderId)
            ).FirstOrDefaultAsync();
        }

        // ==========================================
        // UPDATE ORDER AND PAYMENT STATUS
        // ==========================================

        public async Task<bool> UpdateOrderStatusesAsync(
    string orderId,
    string newOrderStatus,
    string newPaymentStatus = null)
        {
            if (string.IsNullOrWhiteSpace(orderId))
                throw new ArgumentException("Order ID is required.");

            bool hasOrderInput = !string.IsNullOrWhiteSpace(newOrderStatus);
            bool hasPaymentInput = !string.IsNullOrWhiteSpace(newPaymentStatus);

            if (!hasOrderInput && !hasPaymentInput)
                throw new ArgumentException("Order status or payment status is required.");

            string requestedOrderStatus = hasOrderInput ? newOrderStatus.Trim() : null;
            string targetPaymentStatus = null;

            if (hasPaymentInput)
            {
                targetPaymentStatus = newPaymentStatus.Trim();

                if (targetPaymentStatus == "Paid (Simulated)")
                    targetPaymentStatus = "Paid";

                string[] validPaymentStatuses =
                {
            "Pending",
            "Paid",
            "Failed",
            "Refunded"
        };

                if (!validPaymentStatuses.Contains(targetPaymentStatus))
                {
                    throw new InvalidOperationException("Invalid payment status.");
                }
            }

            using (IClientSessionHandle session =
                await db.Client.StartSessionAsync())
            {
                session.StartTransaction();

                try
                {
                    var orderFilter =
                        Builders<OrderDB>.Filter.Eq(o => o.Id, orderId);

                    OrderDB order = await db.Orders
                        .Find(session, orderFilter)
                        .FirstOrDefaultAsync();

                    if (order == null)
                        throw new InvalidOperationException("Order not found.");

                    string currentStatus = order.OrderStatus;

                    // Resolve UI rejection labels into concrete target statuses.
                    string targetOrderStatus = currentStatus;
                    if (hasOrderInput)
                    {
                        if (requestedOrderStatus == "Reject Cancellation Request")
                        {
                            targetOrderStatus = !string.IsNullOrWhiteSpace(order.PreviousOrderStatus)
                                ? order.PreviousOrderStatus.Trim()
                                : "Processing";
                        }
                        else if (requestedOrderStatus == "Reject Return Request")
                        {
                            targetOrderStatus = "Delivered";
                        }
                        else
                        {
                            targetOrderStatus = requestedOrderStatus;
                        }
                    }

                    bool orderStatusChanged =
                        !string.Equals(currentStatus, targetOrderStatus, StringComparison.Ordinal);

                    bool paymentStatusChanged =
                        !string.IsNullOrWhiteSpace(targetPaymentStatus) &&
                        !string.Equals(order.PaymentStatus, targetPaymentStatus, StringComparison.Ordinal);

                    // Approved returns always set PaymentStatus to Refunded.
                    if (currentStatus == "Return Requested" && targetOrderStatus == "Returned")
                    {
                        targetPaymentStatus = "Refunded";
                        paymentStatusChanged =
                            !string.Equals(order.PaymentStatus, "Refunded", StringComparison.Ordinal);
                    }

                    if (!orderStatusChanged && !paymentStatusChanged)
                    {
                        throw new InvalidOperationException(
                            "No status changes were detected for this order.");
                    }

                    if (orderStatusChanged)
                    {
                        ValidateOrderTransition(order, targetOrderStatus);
                    }

                    if (paymentStatusChanged &&
                        targetPaymentStatus == "Refunded" &&
                        order.PaymentStatus != "Paid" &&
                        !(currentStatus == "Return Requested" && targetOrderStatus == "Returned"))
                    {
                        throw new InvalidOperationException(
                            "Only paid orders can be marked as Refunded.");
                    }

                    // ==================================
                    // SHIPPING: DEDUCT INVENTORY
                    // ==================================

                    if (currentStatus == "Processing" &&
                        targetOrderStatus == "Shipped")
                    {
                        if (order.StockDeducted)
                        {
                            throw new InvalidOperationException(
                                "Stock has already been deducted for this order.");
                        }

                        await DeductOrderStockAsync(session, order);
                    }

                    // ==================================
                    // CANCELLATION: RESTORE INVENTORY
                    // ==================================

                    if (orderStatusChanged &&
                        targetOrderStatus == "Cancelled" &&
                        order.StockDeducted)
                    {
                        await RestoreOrderStockAsync(
                            session,
                            order,
                            "Adjustment");
                    }

                    // ==================================
                    // RETURN: RESTORE INVENTORY
                    // ==================================

                    if (currentStatus == "Return Requested" &&
                        targetOrderStatus == "Returned")
                    {
                        if (!order.StockDeducted)
                        {
                            throw new InvalidOperationException(
                                "Cannot approve this return because the order's stock was not recorded as deducted.");
                        }

                        await RestoreOrderStockAsync(
                            session,
                            order,
                            "Return");
                    }

                    // ==================================
                    // PREPARE ORDER UPDATE
                    // ==================================

                    DateTime now = DateTime.UtcNow;

                    var update = Builders<OrderDB>.Update
                        .Set(o => o.OrderStatus, targetOrderStatus)
                        .Set(o => o.UpdatedAt, now);

                    if (targetOrderStatus == "Shipped")
                    {
                        update = update.Set(o => o.StockDeducted, true);
                    }
                    else if ((targetOrderStatus == "Cancelled" || targetOrderStatus == "Returned") &&
                             order.StockDeducted)
                    {
                        update = update.Set(o => o.StockDeducted, false);
                    }

                    if (paymentStatusChanged)
                    {
                        update = update.Set(o => o.PaymentStatus, targetPaymentStatus);
                    }

                    if (currentStatus == "Cancellation Requested" && orderStatusChanged)
                    {
                        update = update
                            .Unset(o => o.PreviousOrderStatus)
                            .Unset(o => o.CancellationRequestedAt);
                    }

                    var conditionalFilter = Builders<OrderDB>.Filter.And(
                        Builders<OrderDB>.Filter.Eq(o => o.Id, orderId),
                        Builders<OrderDB>.Filter.Eq(o => o.OrderStatus, currentStatus)
                    );

                    UpdateResult updateResult = await db.Orders.UpdateOneAsync(
                        session,
                        conditionalFilter,
                        update);

                    if (updateResult.ModifiedCount != 1)
                    {
                        throw new InvalidOperationException(
                            "The order was changed by another operation. Please refresh and try again.");
                    }

                    await session.CommitTransactionAsync();
                    return true;
                }
                catch
                {
                    await session.AbortTransactionAsync();
                    throw;
                }
            }
        }

        private void ValidateOrderTransition(
            OrderDB order,
            string newStatus)
        {
            string currentStatus = order.OrderStatus;

            if (currentStatus == newStatus)
            {
                throw new InvalidOperationException(
                    "The order already has this status.");
            }

            switch (currentStatus)
            {
                case "Pending":
                    if (newStatus != "Processing" && newStatus != "Cancelled")
                        throw InvalidTransition();
                    break;

                case "Processing":
                    if (newStatus != "Shipped" && newStatus != "Cancelled")
                        throw InvalidTransition();
                    break;

                case "Shipped":
                    if (newStatus != "Delivered")
                        throw InvalidTransition();
                    break;

                case "Delivered":
                    if (newStatus != "Return Requested")
                        throw InvalidTransition();
                    break;

                case "Cancellation Requested":
                    if (newStatus == "Cancelled")
                        break;

                    if (!string.IsNullOrWhiteSpace(order.PreviousOrderStatus) &&
                        string.Equals(newStatus, order.PreviousOrderStatus.Trim(), StringComparison.Ordinal) &&
                        (newStatus == "Pending" ||
                         newStatus == "Processing" ||
                         newStatus == "Shipped"))
                    {
                        break;
                    }

                    throw InvalidTransition();

                case "Return Requested":
                    if (newStatus != "Returned" && newStatus != "Delivered")
                        throw InvalidTransition();
                    break;

                default:
                    throw new InvalidOperationException(
                        "This order cannot be updated because its current status is " +
                        currentStatus + ".");
            }
        }

        private InvalidOperationException InvalidTransition()
        {
            return new InvalidOperationException(
                "The requested order status transition is not allowed.");
        }

        // ==========================================
        // DEDUCT ORDER STOCK
        // ==========================================

        private async Task DeductOrderStockAsync(
            IClientSessionHandle session,
            OrderDB order)
        {
            if (order.Items == null || order.Items.Count == 0)
            {
                throw new InvalidOperationException(
                    "Order contains no products.");
            }

            // Group duplicate product IDs so that each product
            // receives one stock adjustment and one history record.
            var groupedItems = order.Items
                .GroupBy(i => i.ProductId)
                .Select(g => new
                {
                    ProductId = g.Key,
                    Quantity = g.Sum(i => i.Quantity)
                })
                .ToList();

            foreach (var item in groupedItems)
            {
                if (string.IsNullOrWhiteSpace(item.ProductId))
                {
                    throw new InvalidOperationException(
                        "An order item has an invalid product ID.");
                }

                if (item.Quantity <= 0)
                {
                    throw new InvalidOperationException(
                        "An order item has an invalid quantity.");
                }

                await AdjustProductStockAsync(
                    session,
                    item.ProductId,
                    -item.Quantity,
                    "Sale",
                    order.Id);
            }
        }

        // ==========================================
        // RESTORE ORDER STOCK
        // ==========================================

        private async Task RestoreOrderStockAsync(
            IClientSessionHandle session,
            OrderDB order,
            string changeType)
        {
            if (order.Items == null || order.Items.Count == 0)
            {
                throw new InvalidOperationException(
                    "Order contains no products.");
            }

            var groupedItems = order.Items
                .GroupBy(i => i.ProductId)
                .Select(g => new
                {
                    ProductId = g.Key,
                    Quantity = g.Sum(i => i.Quantity)
                })
                .ToList();

            foreach (var item in groupedItems)
            {
                if (string.IsNullOrWhiteSpace(item.ProductId))
                {
                    throw new InvalidOperationException(
                        "An order item has an invalid product ID.");
                }

                if (item.Quantity <= 0)
                {
                    throw new InvalidOperationException(
                        "An order item has an invalid quantity.");
                }

                await AdjustProductStockAsync(
                    session,
                    item.ProductId,
                    item.Quantity,
                    changeType,
                    order.Id);
            }
        }

        // ==========================================
        // ADJUST PRODUCT STOCK + CREATE HISTORY
        // ==========================================

        private async Task AdjustProductStockAsync(
            IClientSessionHandle session,
            string productId,
            int quantityChanged,
            string changeType,
            string orderId = null)
        {
            if (quantityChanged == 0)
            {
                throw new InvalidOperationException(
                    "Stock adjustment cannot be zero.");
            }

            DateTime now = DateTime.UtcNow;

            var productFilter =
                Builders<ProductDB>.Filter.Eq(
                    p => p.Id, productId);

            // Prevent inventory from becoming negative.
            if (quantityChanged < 0)
            {
                productFilter = Builders<ProductDB>.Filter.And(
                    productFilter,
                    Builders<ProductDB>.Filter.Gte(
                        p => p.StockQuantity,
                        Math.Abs(quantityChanged))
                );
            }

            var productUpdate =
                Builders<ProductDB>.Update
                    .Inc(p => p.StockQuantity, quantityChanged)
                    .Set(p => p.UpdatedAt, now);

            UpdateResult result =
                await db.Products.UpdateOneAsync(
                    session,
                    productFilter,
                    productUpdate);

            if (result.MatchedCount == 0)
            {
                throw new InvalidOperationException(
                    quantityChanged < 0
                        ? "Product not found or insufficient stock."
                        : "Product not found. Stock adjustment failed.");
            }

            // Create corresponding stock history.
            StockHistoryDB history = new StockHistoryDB
            {
                ProductId = productId,
                ChangeType = changeType,
                QuantityChanged = quantityChanged,
                OrderReferenceId = orderId,
                CreatedAt = now
            };

            await db.StockHistory.InsertOneAsync(
                session,
                history);
        }


        public async Task<AdminOrderReceiptData> GetOrderReceiptAsync(string orderId)
        {
            if (string.IsNullOrWhiteSpace(orderId))
                throw new ArgumentException("Order ID is required.");

            OrderDB order = await db.Orders
                .Find(o => o.Id == orderId)
                .FirstOrDefaultAsync();

            if (order == null)
                return null;

            UserDB customer = await db.Users
                .Find(u => u.Id == order.BuyerId)
                .FirstOrDefaultAsync();

            return new AdminOrderReceiptData
            {
                Order = order,
                CustomerUsername = customer != null
                    ? customer.Username
                    : "Customer",

                CustomerEmail = customer != null
                    ? customer.Email
                    : "N/A"
            };
        }
    }
}
