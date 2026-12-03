using MiniCapstone_TechStoreApp.DatabaseMongoDB;
using MiniCapstone_TechStoreApp.Helper;
using MiniCapstone_TechStoreApp.Models;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BCrypt.Net;

namespace MiniCapstone_TechStoreApp.FormsUI
{
    public partial class UserProfile : Form
    {
        private readonly MongoDBConnector _db = new MongoDBConnector();
        private List<OrderDB> _allOrders = new List<OrderDB>();

        public UserProfile()
        {
            InitializeComponent();
            ConfigureOrderHistoryGrid();
            InitializeOrderFilterControls();
            PopulateAccountInformation(null);
            txtAddress.Text = UserSession.CurrentUser?.Address ?? string.Empty;

            // Only keep this line if btnChangePassword.Click is NOT already wired in UserProfile.Designer.cs
            btnChangePassword.Click += btnChangePassword_Click;

            WireUpOrderHistoryEvents();
            this.Shown += UserProfile_Shown;
        }

        private void ConfigureOrderHistoryGrid()
        {
            if (dgvOrderHistory == null)
            {
                return;
            }

            dgvOrderHistory.AllowUserToAddRows = false;
            dgvOrderHistory.ReadOnly = true;
            dgvOrderHistory.RowHeadersVisible = false;
            dgvOrderHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void InitializeOrderFilterControls()
        {
            if (cbOrderStatus != null && cbOrderStatus.Items.Count == 0)
            {
                cbOrderStatus.Items.AddRange(new object[]
                {
                    "All Orders",
                    "Pending",
                    "Processing",
                    "Shipped",
                    "Delivered",
                    "Cancellation Requested",
                    "Cancelled",
                    "Return Requested",
                    "Returned"
                });
            }

            if (cbOrderStatus != null && cbOrderStatus.SelectedIndex < 0)
            {
                cbOrderStatus.SelectedIndex = 0;
            }
        }

        private void WireUpOrderHistoryEvents()
        {
            if (txtSearchOrder != null)
            {
                txtSearchOrder.TextChanged += OrderFilterChanged;
            }

            if (cbOrderStatus != null)
            {
                cbOrderStatus.SelectedIndexChanged += OrderFilterChanged;
            }

            if (dgvOrderHistory != null)
            {
                dgvOrderHistory.CellContentClick += dgvOrderHistory_CellContentClick;
            }
        }

        private async void UserProfile_Shown(object sender, EventArgs e)
        {
            await LoadOrderHistoryAsync();
        }

        private async Task LoadOrderHistoryAsync()
        {
            try
            {
                string userId = UserSession.CurrentUser?.Id;
                if (string.IsNullOrWhiteSpace(userId))
                {
                    _allOrders = new List<OrderDB>();
                    PopulateOrderHistoryGrid(_allOrders);
                    return;
                }

                List<OrderDB> orders = await _db.Orders
                    .Find(o => o.BuyerId == userId)
                    .ToListAsync();

                _allOrders = orders
                    .OrderByDescending(o => o.CreatedAt)
                    .ToList();

                ApplyOrderFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading order history: " + ex.Message,
                    "Order History Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void OrderFilterChanged(object sender, EventArgs e)
        {
            ApplyOrderFilters();
        }

        private void ApplyOrderFilters()
        {
            if (_allOrders == null)
            {
                return;
            }

            IEnumerable<OrderDB> filtered = _allOrders;

            string selectedStatus = cbOrderStatus?.SelectedItem?.ToString()?.Trim();
            if (!string.IsNullOrWhiteSpace(selectedStatus) &&
                !string.Equals(selectedStatus, "All Orders", StringComparison.OrdinalIgnoreCase))
            {
                filtered = filtered.Where(o =>
                    !string.IsNullOrWhiteSpace(o.OrderStatus) &&
                    string.Equals(o.OrderStatus.Trim(), selectedStatus, StringComparison.OrdinalIgnoreCase));
            }

            string keyword = txtSearchOrder?.Text?.Trim();
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                filtered = filtered.Where(o =>
                    (!string.IsNullOrWhiteSpace(o.OrderNumber) &&
                     o.OrderNumber.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (!string.IsNullOrWhiteSpace(o.OrderStatus) &&
                     o.OrderStatus.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (o.Items != null && o.Items.Any(item =>
                        !string.IsNullOrWhiteSpace(item.ProductName) &&
                        item.ProductName.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)));
            }

            PopulateOrderHistoryGrid(filtered.ToList());
        }

        private void PopulateOrderHistoryGrid(List<OrderDB> orders)
        {
            if (dgvOrderHistory == null)
            {
                return;
            }

            dgvOrderHistory.Rows.Clear();

            foreach (OrderDB order in orders)
            {
                DateTime displayDate = order.CreatedAt == default(DateTime)
                    ? DateTime.Now
                    : order.CreatedAt.ToLocalTime();

                string itemsSummary = BuildOrderItemsSummary(order.Items);
                string formattedTotal = $"₱{order.TotalAmount:N2}";
                string statusText = string.IsNullOrWhiteSpace(order.OrderStatus) ? "Pending" : order.OrderStatus;
                string actionText = GetActionLabelForStatus(statusText);

                int rowIndex = dgvOrderHistory.Rows.Add(
                    order.OrderNumber ?? "N/A",
                    displayDate.ToString("yyyy-MM-dd HH:mm"),
                    itemsSummary,
                    formattedTotal,
                    statusText,
                    actionText
                );

                dgvOrderHistory.Rows[rowIndex].Tag = order;
            }
        }

        private bool CanCancelOrder(string status)
        {
            string s = (status ?? string.Empty).Trim();
            return string.Equals(s, "Pending", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(s, "Processing", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(s, "Shipped", StringComparison.OrdinalIgnoreCase);
        }

        private bool CanReturnOrder(string status)
        {
            string s = (status ?? string.Empty).Trim();
            return string.Equals(s, "Delivered", StringComparison.OrdinalIgnoreCase);
        }

        private string GetActionLabelForStatus(string status)
        {
            if (CanCancelOrder(status))
            {
                return "Details / Cancel";
            }

            if (CanReturnOrder(status))
            {
                return "Details / Return";
            }

            return "View Details";
        }

        private string BuildOrderItemsSummary(List<OrderItemDB> items)
        {
            if (items == null || items.Count == 0)
            {
                return "No items";
            }

            if (items.Count == 1)
            {
                return $"{items[0].ProductName} (x{items[0].Quantity})";
            }

            return $"{items[0].ProductName} (x{items[0].Quantity}) +{items.Count - 1} more";
        }

        private async void dgvOrderHistory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || dgvOrderHistory == null)
            {
                return;
            }

            DataGridViewRow row = dgvOrderHistory.Rows[e.RowIndex];
            OrderDB order = row.Tag as OrderDB;
            if (order == null)
            {
                return;
            }

            // Last column corresponds to "Action"
            if (e.ColumnIndex == dgvOrderHistory.Columns.Count - 1)
            {
                string status = (order.OrderStatus ?? "Pending").Trim();
                string actionChoice = PromptOrderAction(status);

                if (string.IsNullOrEmpty(actionChoice))
                {
                    return;
                }

                if (string.Equals(actionChoice, "ViewDetails", StringComparison.OrdinalIgnoreCase))
                {
                    ShowOrderDetailsAndReceipt(order);
                }
                else if (string.Equals(actionChoice, "CancelOrder", StringComparison.OrdinalIgnoreCase))
                {
                    await RequestOrderCancellationAsync(order);
                }
                else if (string.Equals(actionChoice, "ReturnOrder", StringComparison.OrdinalIgnoreCase))
                {
                    await RequestOrProcessReturnAsync(order);
                }
            }
        }

        private string PromptOrderAction(string status)
        {
            bool canCancel = CanCancelOrder(status);
            bool canReturn = CanReturnOrder(status);

            string secondaryLabel = canCancel ? "Cancel Order" : (canReturn ? "Return Order" : null);
            string secondaryKey = canCancel ? "CancelOrder" : (canReturn ? "ReturnOrder" : null);

            using (Form popup = new Form())
            {
                popup.Text = "Choose Action";
                popup.FormBorderStyle = FormBorderStyle.FixedDialog;
                popup.StartPosition = FormStartPosition.CenterParent;
                popup.ClientSize = new Size(340, secondaryLabel != null ? 155 : 130);
                popup.MaximizeBox = false;
                popup.MinimizeBox = false;
                popup.ShowInTaskbar = false;

                Label lblPrompt = new Label
                {
                    Text = $"Order Status: {status}\nWhat would you like to do?",
                    Location = new Point(16, 14),
                    Size = new Size(308, 42),
                    TextAlign = ContentAlignment.MiddleLeft
                };

                Button btnView = new Button
                {
                    Text = "View Details",
                    Location = new Point(16, 66),
                    Size = new Size(146, 32)
                };

                string chosen = null;
                btnView.Click += (s, args) =>
                {
                    chosen = "ViewDetails";
                    popup.DialogResult = DialogResult.OK;
                    popup.Close();
                };

                popup.Controls.Add(lblPrompt);
                popup.Controls.Add(btnView);

                if (secondaryLabel != null)
                {
                    Button btnSecondary = new Button
                    {
                        Text = secondaryLabel,
                        Location = new Point(176, 66),
                        Size = new Size(148, 32)
                    };

                    btnSecondary.Click += (s, args) =>
                    {
                        chosen = secondaryKey;
                        popup.DialogResult = DialogResult.OK;
                        popup.Close();
                    };

                    popup.Controls.Add(btnSecondary);
                }

                popup.ShowDialog(this);
                return chosen;
            }
        }

        private void ShowOrderDetailsAndReceipt(OrderDB order)
        {
            try
            {
                string pdfPath = OrderReceiptPdfHelper.SaveReceiptPdf(
                    order,
                    UserSession.CurrentUser?.Username,
                    UserSession.CurrentUser?.Email);

                string itemsText = (order.Items != null && order.Items.Count > 0)
                    ? string.Join("\n", order.Items.Select(i => $"• {i.ProductName} x{i.Quantity} — ₱{i.LineTotal:N2}"))
                    : "• No items";

                DialogResult openChoice = MessageBox.Show(
                    this,
                    $"Order: {order.OrderNumber}\n" +
                    $"Status: {order.OrderStatus}\n" +
                    $"Payment: {order.PaymentMethod} ({order.PaymentStatus})\n" +
                    $"Address: {order.ShippingAddress}\n\n" +
                    $"Items:\n{itemsText}\n\n" +
                    $"Total: ₱{order.TotalAmount:N2}\n\n" +
                    $"Receipt saved to:\n{pdfPath}\n\n" +
                    "Open the PDF receipt now?",
                    "Order Details & Receipt",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (openChoice == DialogResult.Yes)
                {
                    OrderReceiptPdfHelper.OpenReceiptPdf(pdfPath);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error opening receipt: " + ex.Message,
                    "Receipt Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async Task RequestOrderCancellationAsync(OrderDB order)
        {
            try
            {
                string currentStatus = (order.OrderStatus ?? string.Empty).Trim();
                if (!CanCancelOrder(currentStatus))
                {
                    MessageBox.Show(
                        "Only Pending, Processing, or Shipped orders can request cancellation.",
                        "Cannot Cancel",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    this,
                    $"Request cancellation for order {order.OrderNumber}?\n" +
                    "Admin approval is required before the order is cancelled and items are returned to stock.",
                    "Request Order Cancellation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes)
                {
                    return;
                }

                DateTime now = DateTime.UtcNow;
                var filter = Builders<OrderDB>.Filter.And(
                    Builders<OrderDB>.Filter.Eq(o => o.Id, order.Id),
                    Builders<OrderDB>.Filter.In(o => o.OrderStatus, new[] { "Pending", "Processing", "Shipped" }));

                var update = Builders<OrderDB>.Update
                    .Set(o => o.OrderStatus, "Cancellation Requested")
                    .Set(o => o.UpdatedAt, now);

                UpdateResult result = await _db.Orders.UpdateOneAsync(filter, update);
                if (result.ModifiedCount == 0)
                {
                    MessageBox.Show(
                        "This order could no longer be requested for cancellation (its status may have changed).",
                        "Request Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    await LoadOrderHistoryAsync();
                    return;
                }

                MessageBox.Show(
                    this,
                    $"Cancellation request sent for order {order.OrderNumber}. Stock will only be restored once an admin approves it.",
                    "Cancellation Requested",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                await LoadOrderHistoryAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error requesting cancellation: " + ex.Message,
                    "Cancel Request Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async Task RequestOrProcessReturnAsync(OrderDB order)
        {
            try
            {
                if (!CanReturnOrder(order.OrderStatus))
                {
                    MessageBox.Show(
                        "Returns are only available for delivered orders.",
                        "Cannot Return",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    this,
                    $"Request a return for delivered order {order.OrderNumber}?",
                    "Confirm Order Return",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes)
                {
                    return;
                }

                DateTime now = DateTime.UtcNow;
                var filter = Builders<OrderDB>.Filter.And(
                    Builders<OrderDB>.Filter.Eq(o => o.Id, order.Id),
                    Builders<OrderDB>.Filter.Eq(o => o.OrderStatus, "Delivered"));

                var update = Builders<OrderDB>.Update
                    .Set(o => o.OrderStatus, "Return Requested")
                    .Set(o => o.UpdatedAt, now);

                UpdateResult result = await _db.Orders.UpdateOneAsync(filter, update);
                if (result.ModifiedCount == 0)
                {
                    MessageBox.Show(
                        "Unable to request return for this order. Please refresh and try again.",
                        "Return Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    await LoadOrderHistoryAsync();
                    return;
                }

                MessageBox.Show(
                    this,
                    $"Return request submitted for order {order.OrderNumber}.",
                    "Return Requested",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                await LoadOrderHistoryAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error requesting return: " + ex.Message,
                    "Return Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnReturn_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSelectAddress_Click(object sender, EventArgs e)
        {
            using (UserAddress popup = new UserAddress())
            {
                if (popup.ShowDialog(this) == DialogResult.OK)
                {
                    // You can also access popup.SelectedRegion, popup.SelectedProvince,
                    // popup.SelectedCity, and popup.Barangay individually if needed
                    txtAddress.Text = popup.FormattedAddress;
                }
            }
        }

        private async void btnSaveAddress_Click(object sender, EventArgs e)
        {
            try
            {
                string userId = UserSession.CurrentUser?.Id;
                if (string.IsNullOrWhiteSpace(userId))
                {
                    MessageBox.Show(
                        "Please log in again to save your address.",
                        "Session Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                string addressToSave = txtAddress.Text?.Trim() ?? string.Empty;
                if (string.IsNullOrWhiteSpace(addressToSave))
                {
                    MessageBox.Show(
                        "Please select or enter an address before saving.",
                        "Address Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                FilterDefinition<UserDB> filter = Builders<UserDB>.Filter.Eq(u => u.Id, userId);
                UpdateDefinition<UserDB> update = Builders<UserDB>.Update.Set(u => u.Address, addressToSave);

                UpdateResult result = await _db.Users.UpdateOneAsync(filter, update);

                if (result.MatchedCount == 0)
                {
                    MessageBox.Show(
                        "User account could not be found in the database.",
                        "Save Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                UserSession.CurrentUser.Address = addressToSave;

                MessageBox.Show(
                    "Address saved successfully!",
                    "Saved",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error saving address: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnChangePassword_Click(object sender, EventArgs e)
        {
            try
            {
                string userId = UserSession.CurrentUser?.Id;
                if (string.IsNullOrWhiteSpace(userId))
                {
                    MessageBox.Show(
                        "Please log in again to change your password.",
                        "Session Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                string oldPassword = txtOldPassword.Text ?? string.Empty;
                string newPassword = txtNewPassword.Text ?? string.Empty;
                string confirmPassword = txtConfirmPassword.Text ?? string.Empty;

                if (string.IsNullOrWhiteSpace(oldPassword) ||
                    string.IsNullOrWhiteSpace(newPassword) ||
                    string.IsNullOrWhiteSpace(confirmPassword))
                {
                    MessageBox.Show(
                        "Please fill in Old Password, New Password, and Confirm Password.",
                        "Fields Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                // ---> CHANGED: Enforced an 8-character minimum password length.
                if (newPassword.Length < 8)
                {
                    MessageBox.Show(
                        "New password must be at least 8 characters long.",
                        "Weak Password",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtNewPassword.Focus();
                    return;
                }

                if (newPassword != confirmPassword)
                {
                    MessageBox.Show(
                        "New Password and Confirm Password do not match.",
                        "Password Mismatch",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtConfirmPassword.Focus();
                    return;
                }

                if (oldPassword == newPassword)
                {
                    MessageBox.Show(
                        "New password must be different from your old password.",
                        "Same Password",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    txtNewPassword.Focus();
                    return;
                }

                UserDB userDoc = await _db.Users
                    .Find(u => u.Id == userId)
                    .FirstOrDefaultAsync();

                if (userDoc == null || string.IsNullOrWhiteSpace(userDoc.PasswordHash))
                {
                    MessageBox.Show(
                        "User account or password record could not be found.",
                        "Account Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                bool isOldPasswordValid = false;
                try
                {
                    isOldPasswordValid = BCrypt.Net.BCrypt.Verify(oldPassword, userDoc.PasswordHash);
                }
                catch (SaltParseException)
                {
                    isOldPasswordValid = false;
                }

                if (!isOldPasswordValid)
                {
                    MessageBox.Show(
                        "Old password is incorrect.",
                        "Verification Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtOldPassword.Focus();
                    return;
                }

                string newPasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);

                FilterDefinition<UserDB> filter = Builders<UserDB>.Filter.Eq(u => u.Id, userId);
                UpdateDefinition<UserDB> update = Builders<UserDB>.Update.Set(u => u.PasswordHash, newPasswordHash);

                await _db.Users.UpdateOneAsync(filter, update);

                UserSession.CurrentUser.PasswordHash = newPasswordHash;

                txtOldPassword.Clear();
                txtNewPassword.Clear();
                txtConfirmPassword.Clear();

                MessageBox.Show(
                    "Password updated successfully!",
                    "Password Changed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error changing password: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void PopulateAccountInformation(UserDB user)
        {
            UserDB current = user ?? UserSession.CurrentUser;
            if (current == null)
            {
                return;
            }

            lblUserName.Text = string.IsNullOrWhiteSpace(current.Username) ? "N/A" : current.Username;
            lblEmail.Text = string.IsNullOrWhiteSpace(current.Email) ? "N/A" : current.Email;
        }
    }
}