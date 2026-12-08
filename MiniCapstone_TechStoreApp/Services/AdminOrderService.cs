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

            if (string.IsNullOrWhiteSpace(newOrderStatus))
                throw new ArgumentException("Order status is required.");

            newOrderStatus = newOrderStatus.Trim();

            if (newPaymentStatus != null)
            {
                newPaymentStatus = newPaymentStatus.Trim();

                if (newPaymentStatus == "Paid (Simulated)")
                    newPaymentStatus = "Paid";

                string[] validPaymentStatuses =
                {
                    "Pending",
                    "Paid",
                    "Failed",
                    "Refunded"
                };

                if (!validPaymentStatuses.Contains(newPaymentStatus))
                {
                    throw new InvalidOperationException(
                        "Invalid payment status.");
                }
            }

            using (IClientSessionHandle session =
                await db.Client.StartSessionAsync())
            {
                session.StartTransaction();

                try
                {
                    var orderFilter =
                        Builders<OrderDB>.Filter.Eq(
                            o => o.Id, orderId);

                    OrderDB order = await db.Orders
                        .Find(session, orderFilter)
                        .FirstOrDefaultAsync();

                    if (order == null)
                        throw new InvalidOperationException(
                            "Order not found.");

                    string currentStatus = order.OrderStatus;

                    // Validate the requested transition.
                    ValidateOrderTransition(
                        order,
                        newOrderStatus);

                    // ==================================
                    // SHIPPING: DEDUCT INVENTORY
                    // ==================================

                    if (currentStatus == "Processing" &&
                        newOrderStatus == "Shipped")
                    {
                        if (order.StockDeducted)
                        {
                            throw new InvalidOperationException(
                                "Stock has already been deducted for this order.");
                        }

                        await DeductOrderStockAsync(
                            session, order);
                    }

                    // ==================================
                    // CANCELLATION: RESTORE INVENTORY
                    // ==================================

                    if (currentStatus == "Cancellation Requested" &&
                        newOrderStatus == "Cancelled")
                    {
                        bool wasShipped =
                            order.PreviousOrderStatus == "Shipped";

                        if (wasShipped)
                        {
                            if (!order.StockDeducted)
                            {
                                throw new InvalidOperationException(
                                    "Cannot restore stock because this order's stock was not recorded as deducted.");
                            }

                            await RestoreOrderStockAsync(
                                session,
                                order,
                                "Adjustment");
                        }
                    }

                    // ==================================
                    // RETURN: RESTORE INVENTORY
                    // ==================================

                    if (currentStatus == "Return Requested" &&
                        newOrderStatus == "Returned")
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

                    var update =
                        Builders<OrderDB>.Update
                            .Set(o => o.OrderStatus, newOrderStatus)
                            .Set(o => o.UpdatedAt, now);

                    // Mark stock as deducted after shipping.
                    if (newOrderStatus == "Shipped")
                    {
                        update = update.Set(
                            o => o.StockDeducted, true);
                    }

                    // Mark stock as restored after cancellation.
                    if (newOrderStatus == "Cancelled" &&
                        order.StockDeducted &&
                        order.PreviousOrderStatus == "Shipped")
                    {
                        update = update.Set(
                            o => o.StockDeducted, false);
                    }

                    // Mark stock as restored after return.
                    if (newOrderStatus == "Returned")
                    {
                        update = update.Set(
                            o => o.StockDeducted, false);
                    }

                    // Automatically refund approved returns.
                    if (newOrderStatus == "Returned")
                    {
                        update = update.Set(
                            o => o.PaymentStatus, "Refunded");
                    }
                    else if (!string.IsNullOrWhiteSpace(newPaymentStatus))
                    {
                        if (newPaymentStatus == "Refunded")
                        {
                            throw new InvalidOperationException(
                                "Payment can only be marked Refunded when the order is returned.");
                        }

                        update = update.Set(
                            o => o.PaymentStatus,
                            newPaymentStatus);
                    }

                    // Clear cancellation request information.
                    if (currentStatus == "Cancellation Requested")
                    {
                        update = update
                            .Unset(o => o.PreviousOrderStatus)
                            .Unset(o => o.CancellationRequestedAt);
                    }

                    // Clear request information after return approval/rejection.
                    // Return requests do not use PreviousOrderStatus.
                    var conditionalFilter =
                        Builders<OrderDB>.Filter.And(
                            Builders<OrderDB>.Filter.Eq(
                                o => o.Id, orderId),
                            Builders<OrderDB>.Filter.Eq(
                                o => o.OrderStatus, currentStatus)
                        );

                    UpdateResult updateResult =
                        await db.Orders.UpdateOneAsync(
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

        // ==========================================
        // VALIDATE ORDER STATUS TRANSITIONS
        // ==========================================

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

                    if (newStatus != "Processing")
                        throw InvalidTransition();

                    break;

                case "Processing":

                    if (newStatus != "Shipped")
                        throw InvalidTransition();

                    break;

                case "Shipped":

                    if (newStatus != "Delivered")
                        throw InvalidTransition();

                    break;

                case "Cancellation Requested":

                    if (newStatus == "Cancelled")
                        break;

                    // Reject cancellation and restore the previous status.
                    if (newStatus == order.PreviousOrderStatus &&
                        (newStatus == "Pending" ||
                         newStatus == "Processing" ||
                         newStatus == "Shipped"))
                    {
                        break;
                    }

                    throw InvalidTransition();

                case "Return Requested":

                    if (newStatus != "Returned" &&
                        newStatus != "Delivered")
                    {
                        throw InvalidTransition();
                    }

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

        //public async Task<bool> UpdateOrderStatusesAsync(
        //    string orderId,
        //    string newOrderStatus,
        //    string newPaymentStatus)
        //{
        //    if (string.IsNullOrWhiteSpace(orderId))
        //        throw new ArgumentException("Invalid order ID.");

        //    var order = await db.Orders.Find(
        //        o => o.Id == orderId
        //    ).FirstOrDefaultAsync();

        //    if (order == null)
        //        throw new Exception("Order not found.");

        //    string currentStatus = order.OrderStatus;
        //    string currentPaymentStatus = order.PaymentStatus;

        //    // Validate order status transition
        //    bool validTransition = false;

        //    switch (currentStatus)
        //    {
        //        case "Pending":
        //            validTransition =
        //                newOrderStatus == "Processing" ||
        //                newOrderStatus == "Cancellation Requested";
        //            break;

        //        case "Processing":
        //            validTransition =
        //                newOrderStatus == "Shipped" ||
        //                newOrderStatus == "Cancellation Requested";
        //            break;

        //        case "Shipped":
        //            validTransition =
        //                newOrderStatus == "Delivered" ||
        //                newOrderStatus == "Cancellation Requested";
        //            break;

        //        case "Delivered":
        //            validTransition =
        //                newOrderStatus == "Return Requested";
        //            break;

        //        case "Cancellation Requested";

        //            if (newOrderStatus == "Cancelled")
        //            {
        //                // Approve cancellation
        //                // Restore stock exactly once.
        //            }
        //            else if (newOrderStatus == order.PreviousOrderStatus)
        //            {
        //                // Reject cancellation
        //                // Restore the original order status.
        //            }
        //            else
        //            {
        //                throw new Exception("Invalid cancellation action.");
        //            }

        //            break;

        //        case "Return Requested":

        //            if (newOrderStatus == "Returned")
        //            {
        //                // Approve return.
        //                // Process returned items and refund if applicable.
        //            }
        //            else if (newOrderStatus == "Delivered")
        //            {
        //                // Reject return request.
        //            }
        //            else
        //            {
        //                throw new Exception("Invalid return action.");
        //            }

        //            break;
        //    }

        //    if (!validTransition && newOrderStatus != currentStatus)
        //        throw new Exception("Invalid order status transition.");

        //    // Validate payment status
        //    string[] allowedPaymentStatuses =
        //    {
        //        "Pending",
        //        "Paid",
        //        "Failed",
        //        "Refunded"
        //    };

        //    if (!allowedPaymentStatuses.Contains(newPaymentStatus))
        //        throw new Exception("Invalid payment status.");

        //    // Cancellation approval requires refund if already paid.
        //    if (newOrderStatus == "Cancelled" &&
        //        currentPaymentStatus == "Paid" &&
        //        newPaymentStatus != "Refunded")
        //    {
        //        throw new Exception(
        //            "A paid order must be refunded before cancellation is completed."
        //        );
        //    }

        //    // Returned orders must be refunded if payment was received.
        //    if (newOrderStatus == "Returned" &&
        //        currentPaymentStatus == "Paid" &&
        //        newPaymentStatus != "Refunded")
        //    {
        //        throw new Exception(
        //            "A paid returned order must be refunded."
        //        );
        //    }

        //    var update = Builders<OrderDB>.Update
        //        .Set(o => o.OrderStatus, newOrderStatus)
        //        .Set(o => o.PaymentStatus, newPaymentStatus)
        //        .Set(o => o.UpdatedAt, DateTime.UtcNow)
        //        .Unset(o => o.PreviousOrderStatus)
        //        .Unset(o => o.CancellationRequestedAt);

        //    // Clear previous status after resolving cancellation request.
        //    if (currentStatus == "Cancellation Requested" &&
        //        newOrderStatus != "Cancellation Requested")
        //    {
        //        update = update
        //            .Unset(o => o.PreviousOrderStatus)
        //            .Unset(o => o.CancellationRequestedAt);
        //    }

        //    // Restore stock when cancellation is approved.
        //    if (newOrderStatus == "Cancelled" &&
        //        currentStatus == "Cancellation Requested")
        //    {
        //        await RestoreCancelledOrderStockAsync(order);
        //    }

        //    var result = await db.Orders.UpdateOneAsync(
        //        o => o.Id == orderId &&
        //             o.OrderStatus == currentStatus &&
        //             o.PaymentStatus == currentPaymentStatus,
        //        update
        //    );

        //    return result.ModifiedCount > 0;
        //}





        //private async Task AdjustProductStockAsync(
        //   IClientSessionHandle session,
        //   string productId,
        //   int quantityChanged,
        //   string changeType,
        //   string orderId = null)
        //{
        //    if (string.IsNullOrWhiteSpace(productId))
        //        throw new ArgumentException("Product ID is required.");

        //    if (quantityChanged == 0)
        //        throw new ArgumentException("Stock adjustment cannot be zero.");

        //    DateTime now = DateTime.UtcNow;

        //    var productFilter = Builders<ProductDB>.Filter.And(
        //        Builders<ProductDB>.Filter.Eq(p => p.Id, productId),
        //        quantityChanged < 0
        //            ? Builders<ProductDB>.Filter.Gte(
        //                p => p.StockQuantity,
        //                Math.Abs(quantityChanged))
        //            : Builders<ProductDB>.Filter.Gte(p => p.StockQuantity, 0)
        //    );

        //    var productUpdate = Builders<ProductDB>.Update
        //        .Inc(p => p.StockQuantity, quantityChanged)
        //        .Set(p => p.UpdatedAt, now);

        //    UpdateResult result = await db.Products.UpdateOneAsync(
        //        session,
        //        productFilter,
        //        productUpdate);

        //    if (result.MatchedCount == 0)
        //    {
        //        throw new InvalidOperationException(
        //            "Product not found or insufficient stock.");
        //    }

        //    StockHistoryDB history = new StockHistoryDB
        //    {
        //        ProductId = productId,
        //        ChangeType = changeType,
        //        QuantityChanged = quantityChanged,
        //        OrderReferenceId = orderId,
        //        CreatedAt = now
        //    };

        //    await db.StockHistory.InsertOneAsync(session, history);
        //}


        //private async Task DeductOrderStockAsync(
        //    IClientSessionHandle session,
        //    OrderDB order)
        //{
        //    if (order.Items == null || order.Items.Count == 0)
        //        throw new InvalidOperationException(
        //            "Order has no items.");

        //    foreach (OrderItemDB item in order.Items)
        //    {
        //        if (item.Quantity <= 0)
        //            throw new InvalidOperationException(
        //                "Invalid order item quantity.");

        //        await AdjustProductStockAsync(
        //            session,
        //            item.ProductId,
        //            -item.Quantity,
        //            "Sale",
        //            order.Id);
        //    }
        //}


        //private async Task RestoreCancelledOrderStockAsync(
        //    IClientSessionHandle session,
        //    OrderDB order)
        //{
        //    if (order.Items == null || order.Items.Count == 0)
        //        throw new InvalidOperationException(
        //            "Order has no items.");

        //    foreach (OrderItemDB item in order.Items)
        //    {
        //        await AdjustProductStockAsync(
        //            session,
        //            item.ProductId,
        //            item.Quantity,
        //            "Adjustment",
        //            order.Id);
        //    }
        //}


        //private async Task RestoreReturnedOrderStockAsync(
        //    IClientSessionHandle session,
        //    OrderDB order)
        //{
        //    if (order.Items == null || order.Items.Count == 0)
        //        throw new InvalidOperationException(
        //            "Order has no items.");

        //    foreach (OrderItemDB item in order.Items)
        //    {
        //        await AdjustProductStockAsync(
        //            session,
        //            item.ProductId,
        //            item.Quantity,
        //            "Return",
        //            order.Id);
        //    }
        //}
    }
}
