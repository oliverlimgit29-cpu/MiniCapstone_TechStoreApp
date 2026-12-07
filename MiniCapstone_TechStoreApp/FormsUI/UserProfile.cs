using MiniCapstone_TechStoreApp.DatabaseMongoDB;
using MiniCapstone_TechStoreApp.Helper;
using MiniCapstone_TechStoreApp.Models;
using MiniCapstone_TechStoreApp.Services;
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

namespace MiniCapstone_TechStoreApp.FormsUI
{
    public partial class UserProfile : Form
    {
        private const string SearchPlaceholder = "Search";

        private readonly MongoDBConnector _db = new MongoDBConnector();
        private AuthenticatorService _authService;
        private readonly ServiceHelper _services;
        private readonly FormNavigator _navigator;
        private List<OrderDB> _allOrders = new List<OrderDB>();
        private bool _isRefreshingProfile;

        public UserProfile()
        {
            InitializeComponent();

            ConfigureOrderHistoryGrid();
            InitializeOrderFilterControls();
            ConfigureSearchPlaceholder(txtSearchOrder);
            PopulateAccountInformation(null);
            txtAddress.Text = UserSession.CurrentUser?.Address ?? string.Empty;

            WireUpOrderHistoryEvents();
            WireUpSecurityEvents();
            this.Shown += UserProfile_Shown;
            this.VisibleChanged += UserProfile_VisibleChanged;
        }

        public UserProfile(ServiceHelper services, FormNavigator navigator) : this()
        {
            _services = services;
            _authService = services?.AuthService;
            _navigator = navigator;
        }

        private void ConfigureSearchPlaceholder(TextBox textBox)
        {
            if (textBox == null)
            {
                return;
            }

            textBox.ForeColor = Color.Gray;
            textBox.Text = SearchPlaceholder;

            textBox.Enter += (s, e) =>
            {
                if (string.Equals(textBox.Text, SearchPlaceholder, StringComparison.Ordinal))
                {
                    textBox.Text = string.Empty;
                    textBox.ForeColor = Color.Black;
                }
            };

            textBox.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    textBox.Text = SearchPlaceholder;
                    textBox.ForeColor = Color.Gray;
                }
            };
        }

        private static string GetEffectiveSearchText(TextBox textBox)
        {
            string raw = textBox?.Text?.Trim() ?? string.Empty;
            return string.Equals(raw, SearchPlaceholder, StringComparison.OrdinalIgnoreCase)
                ? string.Empty
                : raw;
        }

        private AuthenticatorService EnsureAuthService()
        {
            if (_authService != null)
            {
                return _authService;
            }

            if (_services?.AuthService != null)
            {
                _authService = _services.AuthService;
                return _authService;
            }

            EmailService emailService = new EmailService();
            EmailVerificationService verificationService = new EmailVerificationService(_db, emailService);
            _authService = new AuthenticatorService(_db, verificationService);
            return _authService;
        }

        private void WireUpSecurityEvents()
        {
            if (txtVerify != null)
            {
                txtVerify.MaxLength = 6;
                txtVerify.KeyPress -= txtVerify_KeyPress;
                txtVerify.KeyPress += txtVerify_KeyPress;
            }

            if (lblSendCode != null)
            {
                lblSendCode.LinkClicked -= lblSendCode_LinkClicked;
                lblSendCode.LinkClicked += lblSendCode_LinkClicked;
            }

            if (btnUpdatePassword != null)
            {
                btnUpdatePassword.Click -= btnUpdatePassword_Click;
                btnUpdatePassword.Click += btnUpdatePassword_Click;
            }
        }

        private void txtVerify_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private async void lblSendCode_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string email = UserSession.CurrentUser?.Email?.Trim();
            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show(
                    "Please log in again to receive a verification code.",
                    "Session Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                AuthenticatorService authService = EnsureAuthService();
                if (lblSendCode != null) lblSendCode.Enabled = false;
                if (btnUpdatePassword != null) btnUpdatePassword.Enabled = false;

                await authService.SendForgotPasswordCodeAsync(email);

                MessageBox.Show(
                    "Verification code has been successfully sent to your email.",
                    "Verification Code Sent",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                txtVerify?.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Send Code Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (lblSendCode != null) lblSendCode.Enabled = true;
                if (btnUpdatePassword != null) btnUpdatePassword.Enabled = true;
            }
        }

        private async void btnUpdatePassword_Click(object sender, EventArgs e)
        {
            string userId = UserSession.CurrentUser?.Id;
            string userEmail = UserSession.CurrentUser?.Email?.Trim();

            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(userEmail))
            {
                MessageBox.Show(
                    "Please log in again to update your password.",
                    "Session Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string code = txtVerify?.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(code))
            {
                MessageBox.Show(
                    "Please enter the verification code.",
                    "Verification Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtVerify?.Focus();
                return;
            }

            if (_navigator == null)
            {
                MessageBox.Show(
                    "Form navigator is not initialized.",
                    "Initialization Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            try
            {
                AuthenticatorService authService = EnsureAuthService();
                if (btnUpdatePassword != null) btnUpdatePassword.Enabled = false;
                if (lblSendCode != null) lblSendCode.Enabled = false;

                await authService.VerifyForgotPasswordCodeAsync(userEmail, code);

                if (txtVerify != null)
                {
                    txtVerify.Text = string.Empty;
                }

                MessageBox.Show(
                    "Verification code verified.",
                    "Verified",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                _navigator.ShowChangePassword(_services, userEmail, isLoggedInChange: true);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Verification Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (btnUpdatePassword != null) btnUpdatePassword.Enabled = true;
                if (lblSendCode != null) lblSendCode.Enabled = true;
            }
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

            if (cbSearchFilter != null)
            {
                if (cbSearchFilter.Items.Count == 0)
                {
                    cbSearchFilter.Items.AddRange(new object[]
                    {
                        "Order Number",
                        "Date",
                        "Items",
                        "Total"
                    });
                }

                if (cbSearchFilter.SelectedIndex < 0)
                {
                    cbSearchFilter.SelectedIndex = 0;
                }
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

            if (cbSearchFilter != null)
            {
                cbSearchFilter.SelectedIndexChanged += OrderFilterChanged;
            }

            if (dgvOrderHistory != null)
            {
                dgvOrderHistory.CellContentClick += dgvOrderHistory_CellContentClick;
            }
        }

        private async void UserProfile_Shown(object sender, EventArgs e)
        {
            await RefreshUserProfileAsync();
        }

        private async void UserProfile_VisibleChanged(object sender, EventArgs e)
        {
            if (!this.Visible || DesignMode)
            {
                return;
            }

            await RefreshUserProfileAsync();
        }

        private async Task RefreshUserProfileAsync()
        {
            if (_isRefreshingProfile)
            {
                return;
            }

            _isRefreshingProfile = true;
            try
            {
                UserDB sessionUser = UserSession.CurrentUser;
                string userId = sessionUser?.Id;

                if (string.IsNullOrWhiteSpace(userId))
                {
                    PopulateAccountInformation(null);
                    if (txtAddress != null)
                    {
                        txtAddress.Text = string.Empty;
                    }
                    _allOrders = new List<OrderDB>();
                    PopulateOrderHistoryGrid(_allOrders);
                    return;
                }

                PopulateAccountInformation(sessionUser);
                if (txtAddress != null)
                {
                    txtAddress.Text = sessionUser.Address ?? string.Empty;
                }

                UserDB freshUser = await _db.Users
                    .Find(u => u.Id == userId)
                    .FirstOrDefaultAsync();

                if (freshUser != null)
                {
                    sessionUser.Username = freshUser.Username;
                    sessionUser.Email = freshUser.Email;
                    sessionUser.Role = freshUser.Role;
                    sessionUser.Address = freshUser.Address;

                    PopulateAccountInformation(freshUser);
                    if (txtAddress != null && !txtAddress.Focused)
                    {
                        txtAddress.Text = freshUser.Address ?? string.Empty;
                    }
                }

                await LoadOrderHistoryAsync();
            }
            finally
            {
                _isRefreshingProfile = false;
            }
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

            string keyword = GetEffectiveSearchText(txtSearchOrder);
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string searchField = (cbSearchFilter?.SelectedItem?.ToString() ?? "Order Number")
                    .Trim()
                    .TrimEnd(',');

                if (string.Equals(searchField, "Date", StringComparison.OrdinalIgnoreCase))
                {
                    filtered = filtered.Where(o =>
                    {
                        DateTime displayDate = o.CreatedAt == default(DateTime)
                            ? DateTime.Now
                            : o.CreatedAt.ToLocalTime();

                        return displayDate.ToString("yyyy-MM-dd HH:mm")
                            .IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0;
                    });
                }
                else if (string.Equals(searchField, "Items", StringComparison.OrdinalIgnoreCase))
                {
                    filtered = filtered.Where(o =>
                        o.Items != null && o.Items.Any(item =>
                            !string.IsNullOrWhiteSpace(item.ProductName) &&
                            item.ProductName.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0));
                }
                else if (string.Equals(searchField, "Total", StringComparison.OrdinalIgnoreCase))
                {
                    string normalizedKeyword = keyword.Replace("₱", string.Empty)
                                                      .Replace(",", string.Empty)
                                                      .Trim();

                    filtered = filtered.Where(o =>
                    {
                        string formattedTotal = $"₱{o.TotalAmount:N2}";
                        string plainTotal = o.TotalAmount.ToString("F2");

                        return formattedTotal.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0 ||
                               (!string.IsNullOrWhiteSpace(normalizedKeyword) &&
                                plainTotal.IndexOf(normalizedKeyword, StringComparison.OrdinalIgnoreCase) >= 0);
                    });
                }
                else
                {
                    filtered = filtered.Where(o =>
                        !string.IsNullOrWhiteSpace(o.OrderNumber) &&
                        o.OrderNumber.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0);
                }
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
                    .Set(o => o.PreviousOrderStatus, currentStatus)
                    .Set(o => o.CancellationRequestedAt, now)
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
            if (_navigator != null)
            {
                string role = string.IsNullOrWhiteSpace(UserSession.CurrentUser?.Role)
                    ? "Buyer"
                    : UserSession.CurrentUser.Role;
                _navigator.ShowDashboard(role);
            }
            else
            {
                this.Close();
            }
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

        private void PopulateAccountInformation(UserDB user)
        {
            UserDB current = user ?? UserSession.CurrentUser;
            if (current == null)
            {
                lblUserName.Text = "N/A";
                lblEmail.Text = "N/A";
                return;
            }

            lblUserName.Text = string.IsNullOrWhiteSpace(current.Username) ? "N/A" : current.Username;
            lblEmail.Text = string.IsNullOrWhiteSpace(current.Email) ? "N/A" : current.Email;
        }
    }
}