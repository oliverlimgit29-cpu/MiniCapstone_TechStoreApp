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
using System.Reflection;
using System.Text;
using System.Threading; // ---> ADDED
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

        // ---> ADDED: Lifecycle cancellation, closing flag, and one-time cleanup guard
        private CancellationTokenSource _loadCts;
        private bool _isClosing;
        private bool _isCleanedUp;

        public UserProfile()
        {
            InitializeComponent();

            InitializeOrderHistoryLoadingIndicator();
            ConfigureOrderHistoryGrid();
            InitializeOrderFilterControls();
            ConfigureSearchPlaceholder(txtSearchOrder);
            PopulateAccountInformation(null);
            txtAddress.Text = UserSession.CurrentUser != null && UserSession.CurrentUser.Address != null
                ? UserSession.CurrentUser.Address
                : string.Empty;

            WireUpOrderHistoryEvents();
            WireUpSecurityEvents();
            this.Shown += UserProfile_Shown;
            this.VisibleChanged += UserProfile_VisibleChanged;
            this.Resize += UserProfile_Resize;
            this.FormClosing += UserProfile_FormClosing; // ---> ADDED
            this.Disposed += UserProfile_Disposed; // ---> ADDED
        }

        public UserProfile(ServiceHelper services, FormNavigator navigator) : this()
        {
            _services = services;
            _authService = services != null ? services.AuthService : null;
            _navigator = navigator;
        }

        // ---> ADDED: Quick guard for form disposal/closing during or after async operations
        private bool IsSafeUi()
        {
            return !this.IsDisposed && !this.Disposing && !_isClosing;
        }

        private void UserProfile_FormClosing(object sender, FormClosingEventArgs e)
        {
            _isClosing = true;
            CancelPendingLoad();
        }

        private void UserProfile_Disposed(object sender, EventArgs e)
        {
            _isClosing = true;
            CleanupProfileResources();
        }

        private void CancelPendingLoad()
        {
            if (_loadCts != null)
            {
                try
                {
                    _loadCts.Cancel();
                }
                catch (ObjectDisposedException)
                {
                    // Already disposed
                }
            }
        }

        // ---> ADDED: Clean up pending async token and cached order list without colliding with Designer.cs Dispose(bool)
        private void CleanupProfileResources()
        {
            if (_isCleanedUp)
            {
                return;
            }
            _isCleanedUp = true;

            CancelPendingLoad();
            if (_loadCts != null)
            {
                _loadCts.Dispose();
                _loadCts = null;
            }

            if (_allOrders != null)
            {
                _allOrders.Clear();
            }
        }

        // ==========================================
        // ORDER HISTORY LOADING INDICATOR
        // ==========================================

        private void InitializeOrderHistoryLoadingIndicator()
        {
            if (loadingIndicatorOrderHistory == null || loadingIndicatorOrderHistory.IsDisposed)
            {
                return;
            }

            if (dgvOrderHistory != null && !dgvOrderHistory.IsDisposed &&
                loadingIndicatorOrderHistory.Parent == dgvOrderHistory &&
                dgvOrderHistory.Parent != null && !dgvOrderHistory.Parent.IsDisposed)
            {
                dgvOrderHistory.Parent.Controls.Add(loadingIndicatorOrderHistory);
            }

            loadingIndicatorOrderHistory.Anchor = AnchorStyles.None;
            loadingIndicatorOrderHistory.Visible = false;
            SetOrderHistoryLoadingIndicatorActive(false);
            CenterOrderHistoryLoadingIndicator();
        }

        private void CenterOrderHistoryLoadingIndicator()
        {
            if (!IsSafeUi() || loadingIndicatorOrderHistory == null || loadingIndicatorOrderHistory.IsDisposed)
            {
                return;
            }

            Control container = loadingIndicatorOrderHistory.Parent;
            if (container == null || container.IsDisposed)
            {
                return;
            }

            if (dgvOrderHistory != null && !dgvOrderHistory.IsDisposed && dgvOrderHistory.Parent == container)
            {
                Rectangle area = dgvOrderHistory.Bounds;
                int x = area.Left + Math.Max(0, (area.Width - loadingIndicatorOrderHistory.Width) / 2);
                int y = area.Top + Math.Max(0, (area.Height - loadingIndicatorOrderHistory.Height) / 2);
                loadingIndicatorOrderHistory.Location = new Point(x, y);
            }
            else
            {
                int x = Math.Max(0, (container.ClientSize.Width - loadingIndicatorOrderHistory.Width) / 2);
                int y = Math.Max(0, (container.ClientSize.Height - loadingIndicatorOrderHistory.Height) / 2);
                loadingIndicatorOrderHistory.Location = new Point(x, y);
            }
        }

        private void SetOrderHistoryLoading(bool isLoading)
        {
            if (!IsSafeUi() || loadingIndicatorOrderHistory == null || loadingIndicatorOrderHistory.IsDisposed)
            {
                return;
            }

            if (isLoading)
            {
                CenterOrderHistoryLoadingIndicator();
                loadingIndicatorOrderHistory.Visible = true;
                loadingIndicatorOrderHistory.BringToFront();
                SetOrderHistoryLoadingIndicatorActive(true);
            }
            else
            {
                SetOrderHistoryLoadingIndicatorActive(false);
                loadingIndicatorOrderHistory.Visible = false;
            }
        }

        private void SetOrderHistoryLoadingIndicatorActive(bool active)
        {
            if (loadingIndicatorOrderHistory == null || loadingIndicatorOrderHistory.IsDisposed)
            {
                return;
            }

            try
            {
                Type t = loadingIndicatorOrderHistory.GetType();
                string methodName = active ? "Start" : "Stop";
                MethodInfo method = t.GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public, null, Type.EmptyTypes, null);
                if (method != null)
                {
                    method.Invoke(loadingIndicatorOrderHistory, null);
                    return;
                }

                PropertyInfo spinningProp = t.GetProperty("IsSpinning", BindingFlags.Instance | BindingFlags.Public);
                if (spinningProp != null && spinningProp.CanWrite && spinningProp.PropertyType == typeof(bool))
                {
                    spinningProp.SetValue(loadingIndicatorOrderHistory, active);
                    return;
                }

                PropertyInfo activeProp = t.GetProperty("Active", BindingFlags.Instance | BindingFlags.Public);
                if (activeProp != null && activeProp.CanWrite && activeProp.PropertyType == typeof(bool))
                {
                    activeProp.SetValue(loadingIndicatorOrderHistory, active);
                    return;
                }

                PropertyInfo enabledProp = t.GetProperty("Enabled", BindingFlags.Instance | BindingFlags.Public);
                if (enabledProp != null && enabledProp.CanWrite && enabledProp.PropertyType == typeof(bool))
                {
                    enabledProp.SetValue(loadingIndicatorOrderHistory, active);
                }
            }
            catch
            {
                // Ignore if the custom spinner control animates automatically when Visible = true
            }
        }

        private void UserProfile_Resize(object sender, EventArgs e)
        {
            if (!IsSafeUi()) return; // ---> ADDED
            CenterOrderHistoryLoadingIndicator();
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
                if (!IsSafeUi()) return;
                if (string.Equals(textBox.Text, SearchPlaceholder, StringComparison.Ordinal))
                {
                    textBox.Text = string.Empty;
                    textBox.ForeColor = Color.Black;
                }
            };

            textBox.Leave += (s, e) =>
            {
                if (!IsSafeUi()) return;
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    textBox.Text = SearchPlaceholder;
                    textBox.ForeColor = Color.Gray;
                }
            };
        }

        private static string GetEffectiveSearchText(TextBox textBox)
        {
            string raw = textBox != null && textBox.Text != null ? textBox.Text.Trim() : string.Empty;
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

            if (_services != null && _services.AuthService != null)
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
            if (!IsSafeUi()) return; // ---> ADDED

            string email = UserSession.CurrentUser != null && UserSession.CurrentUser.Email != null
                ? UserSession.CurrentUser.Email.Trim()
                : null;
            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show(
                    this,
                    "Please log in again to receive a verification code.",
                    "Session Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                AuthenticatorService authService = EnsureAuthService();
                if (lblSendCode != null && !lblSendCode.IsDisposed) lblSendCode.Enabled = false;
                if (btnUpdatePassword != null && !btnUpdatePassword.IsDisposed) btnUpdatePassword.Enabled = false;


                SetLoadingState(true);
                loadingIndicator.Visible = true;
                
                await authService.SendForgotPasswordCodeAsync(email);

                if (!IsSafeUi()) return;

                MessageBox.Show(
                    this,
                    "Verification code has been successfully sent to your email.",
                    "Verification Code Sent",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                if (txtVerify != null && !txtVerify.IsDisposed) txtVerify.Focus();
            }
            catch (OperationCanceledException)
            {
                // Expected when form closes
            }
            catch (ObjectDisposedException)
            {
                // Form or controls were disposed
            }
            catch (Exception ex)
            {
                if (IsSafeUi())
                    MessageBox.Show(this, ex.Message, "Send Code Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!this.IsDisposed && !this.Disposing)
                {
                    if (lblSendCode != null && !lblSendCode.IsDisposed) lblSendCode.Enabled = true;
                    if (btnUpdatePassword != null && !btnUpdatePassword.IsDisposed) btnUpdatePassword.Enabled = true;
                }

                SetLoadingState(false);
                loadingIndicator.Visible = false;
            }
        }

        private async void btnUpdatePassword_Click(object sender, EventArgs e)
        {
            if (!IsSafeUi()) return; // ---> ADDED

            string userId = UserSession.CurrentUser != null ? UserSession.CurrentUser.Id : null;
            string userEmail = UserSession.CurrentUser != null && UserSession.CurrentUser.Email != null
                ? UserSession.CurrentUser.Email.Trim()
                : null;

            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(userEmail))
            {
                MessageBox.Show(
                    this,
                    "Please log in again to update your password.",
                    "Session Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string code = txtVerify != null && txtVerify.Text != null ? txtVerify.Text.Trim() : string.Empty;
            if (string.IsNullOrWhiteSpace(code))
            {
                MessageBox.Show(
                    this,
                    "Please enter the verification code.",
                    "Verification Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                if (txtVerify != null && !txtVerify.IsDisposed) txtVerify.Focus();
                return;
            }

            if (_navigator == null)
            {
                MessageBox.Show(
                    this,
                    "Form navigator is not initialized.",
                    "Initialization Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            try
            {
                AuthenticatorService authService = EnsureAuthService();
                if (btnUpdatePassword != null && !btnUpdatePassword.IsDisposed) btnUpdatePassword.Enabled = false;
                if (lblSendCode != null && !lblSendCode.IsDisposed) lblSendCode.Enabled = false;

                await authService.VerifyForgotPasswordCodeAsync(userEmail, code);

                if (!IsSafeUi()) return;

                if (txtVerify != null && !txtVerify.IsDisposed)
                {
                    txtVerify.Text = string.Empty;
                }

                MessageBox.Show(
                    this,
                    "Verification code verified.",
                    "Verified",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                if (!IsSafeUi()) return;

                _navigator.ShowChangePassword(_services, userEmail, isLoggedInChange: true);
            }
            catch (OperationCanceledException)
            {
                // Expected when form closes
            }
            catch (ObjectDisposedException)
            {
                // Form or controls were disposed
            }
            catch (Exception ex)
            {
                if (IsSafeUi())
                    MessageBox.Show(this, ex.Message, "Verification Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!this.IsDisposed && !this.Disposing)
                {
                    if (btnUpdatePassword != null && !btnUpdatePassword.IsDisposed) btnUpdatePassword.Enabled = true;
                    if (lblSendCode != null && !lblSendCode.IsDisposed) lblSendCode.Enabled = true;
                }
            }
        }

        private void ConfigureOrderHistoryGrid()
        {
            if (dgvOrderHistory == null || dgvOrderHistory.IsDisposed)
            {
                return;
            }

            dgvOrderHistory.AllowUserToAddRows = false;
            dgvOrderHistory.ReadOnly = true;
            dgvOrderHistory.RowHeadersVisible = false;
            dgvOrderHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrderHistory.SizeChanged += (s, e) => CenterOrderHistoryLoadingIndicator();
        }

        private void InitializeOrderFilterControls()
        {
            if (cbOrderStatus != null && !cbOrderStatus.IsDisposed && cbOrderStatus.Items.Count == 0)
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

            if (cbOrderStatus != null && !cbOrderStatus.IsDisposed && cbOrderStatus.SelectedIndex < 0)
            {
                cbOrderStatus.SelectedIndex = 0;
            }

            if (cbSearchFilter != null && !cbSearchFilter.IsDisposed)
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
                txtSearchOrder.TextChanged -= OrderFilterChanged;
                txtSearchOrder.TextChanged += OrderFilterChanged;
            }

            if (cbOrderStatus != null)
            {
                cbOrderStatus.SelectedIndexChanged -= OrderFilterChanged;
                cbOrderStatus.SelectedIndexChanged += OrderFilterChanged;
            }

            if (cbSearchFilter != null)
            {
                cbSearchFilter.SelectedIndexChanged -= OrderFilterChanged;
                cbSearchFilter.SelectedIndexChanged += OrderFilterChanged;
            }

            if (dgvOrderHistory != null)
            {
                dgvOrderHistory.CellContentClick -= dgvOrderHistory_CellContentClick;
                dgvOrderHistory.CellContentClick += dgvOrderHistory_CellContentClick;
            }
        }

        private async void UserProfile_Shown(object sender, EventArgs e)
        {
            if (!IsSafeUi()) return; // ---> ADDED
            CenterOrderHistoryLoadingIndicator();
            await RefreshUserProfileAsync();
        }

        private async void UserProfile_VisibleChanged(object sender, EventArgs e)
        {
            if (!IsSafeUi() || !this.Visible || DesignMode) // ---> CHANGED: added IsSafeUi()
            {
                return;
            }

            CenterOrderHistoryLoadingIndicator();
            await RefreshUserProfileAsync();
        }

        private async Task RefreshUserProfileAsync()
        {
            if (_isRefreshingProfile || !IsSafeUi()) // ---> CHANGED: added IsSafeUi()
            {
                return;
            }

            if (_loadCts != null) // ---> ADDED
            {
                try { _loadCts.Cancel(); } catch (ObjectDisposedException) { }
                _loadCts.Dispose();
                _loadCts = null;
            }
            _loadCts = new CancellationTokenSource(); // ---> ADDED
            CancellationToken token = _loadCts.Token; // ---> ADDED

            _isRefreshingProfile = true;
            try
            {
                UserDB sessionUser = UserSession.CurrentUser;
                string userId = sessionUser != null ? sessionUser.Id : null;

                if (string.IsNullOrWhiteSpace(userId))
                {
                    if (token.IsCancellationRequested || !IsSafeUi()) return;
                    PopulateAccountInformation(null);
                    if (txtAddress != null && !txtAddress.IsDisposed)
                    {
                        txtAddress.Text = string.Empty;
                    }
                    _allOrders = new List<OrderDB>();
                    PopulateOrderHistoryGrid(_allOrders);
                    return;
                }

                PopulateAccountInformation(sessionUser);
                if (txtAddress != null && !txtAddress.IsDisposed)
                {
                    txtAddress.Text = sessionUser.Address ?? string.Empty;
                }

                UserDB freshUser = await _db.Users
                    .Find(u => u.Id == userId)
                    .FirstOrDefaultAsync(token);

                if (token.IsCancellationRequested || !IsSafeUi()) return;

                if (freshUser != null)
                {
                    sessionUser.Username = freshUser.Username;
                    sessionUser.Email = freshUser.Email;
                    sessionUser.Role = freshUser.Role;
                    sessionUser.Address = freshUser.Address;

                    PopulateAccountInformation(freshUser);
                    if (txtAddress != null && !txtAddress.IsDisposed && !txtAddress.Focused)
                    {
                        txtAddress.Text = freshUser.Address ?? string.Empty;
                    }
                }

                await LoadOrderHistoryAsync(token);
            }
            catch (OperationCanceledException) // ---> ADDED
            {
                // Expected when form closes or reloads
            }
            catch (ObjectDisposedException) // ---> ADDED
            {
                // Form or controls were disposed
            }
            catch (Exception ex) // ---> ADDED
            {
                if (IsSafeUi())
                {
                    MessageBox.Show(
                        this,
                        "Error refreshing profile: " + ex.Message,
                        "Profile Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            finally
            {
                _isRefreshingProfile = false;
            }
        }

        private async Task LoadOrderHistoryAsync(CancellationToken token = default(CancellationToken))
        {
            if (!IsSafeUi()) return; // ---> ADDED

            SetOrderHistoryLoading(true);
            try
            {
                string userId = UserSession.CurrentUser != null ? UserSession.CurrentUser.Id : null;
                if (string.IsNullOrWhiteSpace(userId))
                {
                    if (token.IsCancellationRequested || !IsSafeUi()) return;
                    _allOrders = new List<OrderDB>();
                    PopulateOrderHistoryGrid(_allOrders);
                    return;
                }

                List<OrderDB> orders = await _db.Orders
                    .Find(o => o.BuyerId == userId)
                    .ToListAsync(token);

                if (token.IsCancellationRequested || !IsSafeUi() || orders == null) return;

                _allOrders = orders
                    .OrderByDescending(o => o.CreatedAt)
                    .ToList();

                ApplyOrderFilters();
            }
            catch (OperationCanceledException) // ---> ADDED
            {
                // Expected when form closes
            }
            catch (ObjectDisposedException) // ---> ADDED
            {
                // Form or controls were disposed
            }
            catch (Exception ex)
            {
                if (IsSafeUi()) // ---> CHANGED: guarded and passed owner 'this'
                {
                    MessageBox.Show(
                        this,
                        "Error loading order history: " + ex.Message,
                        "Order History Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            finally
            {
                SetOrderHistoryLoading(false);
            }
        }

        private void OrderFilterChanged(object sender, EventArgs e)
        {
            if (!IsSafeUi()) return; // ---> ADDED
            ApplyOrderFilters();
        }

        private void ApplyOrderFilters()
        {
            if (!IsSafeUi() || _allOrders == null)
            {
                return;
            }

            IEnumerable<OrderDB> filtered = _allOrders;

            string selectedStatus = cbOrderStatus != null && cbOrderStatus.SelectedItem != null
                ? cbOrderStatus.SelectedItem.ToString().Trim()
                : null;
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
                string searchField = (cbSearchFilter != null && cbSearchFilter.SelectedItem != null
                    ? cbSearchFilter.SelectedItem.ToString()
                    : "Order Number")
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
            // ---> ADDED: Guard grid, columns, and UI safety before adding rows
            if (!IsSafeUi() || dgvOrderHistory == null || dgvOrderHistory.IsDisposed || dgvOrderHistory.Columns.Count == 0 || orders == null)
            {
                return;
            }

            dgvOrderHistory.SuspendLayout(); // ---> ADDED
            try // ---> ADDED
            {
                dgvOrderHistory.Rows.Clear();

                foreach (OrderDB order in orders)
                {
                    if (!IsSafeUi() || dgvOrderHistory.IsDisposed) return;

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
            finally // ---> ADDED
            {
                if (!dgvOrderHistory.IsDisposed)
                {
                    dgvOrderHistory.ResumeLayout();
                }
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
            if (!IsSafeUi() || e.RowIndex < 0 || e.ColumnIndex < 0 || dgvOrderHistory == null || dgvOrderHistory.IsDisposed)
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

                if (string.IsNullOrEmpty(actionChoice) || !IsSafeUi())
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
            if (!IsSafeUi()) return;

            try
            {
                string pdfPath = OrderReceiptPdfHelper.SaveReceiptPdf(
                    order,
                    UserSession.CurrentUser != null ? UserSession.CurrentUser.Username : null,
                    UserSession.CurrentUser != null ? UserSession.CurrentUser.Email : null);

                if (!IsSafeUi()) return;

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

                if (openChoice == DialogResult.Yes && IsSafeUi())
                {
                    OrderReceiptPdfHelper.OpenReceiptPdf(pdfPath);
                }
            }
            catch (Exception ex)
            {
                if (IsSafeUi())
                {
                    MessageBox.Show(
                        this,
                        "Error opening receipt: " + ex.Message,
                        "Receipt Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private async Task RequestOrderCancellationAsync(OrderDB order)
        {
            if (!IsSafeUi()) return;

            try
            {
                string currentStatus = (order.OrderStatus ?? string.Empty).Trim();
                if (!CanCancelOrder(currentStatus))
                {
                    MessageBox.Show(
                        this,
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

                if (confirm != DialogResult.Yes || !IsSafeUi())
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
                if (!IsSafeUi()) return;

                if (result.ModifiedCount == 0)
                {
                    MessageBox.Show(
                        this,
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

                if (!IsSafeUi()) return;
                await LoadOrderHistoryAsync();
            }
            catch (OperationCanceledException)
            {
                // Expected when form closes
            }
            catch (ObjectDisposedException)
            {
                // Form or controls were disposed
            }
            catch (Exception ex)
            {
                if (IsSafeUi())
                {
                    MessageBox.Show(
                        this,
                        "Error requesting cancellation: " + ex.Message,
                        "Cancel Request Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private async Task RequestOrProcessReturnAsync(OrderDB order)
        {
            if (!IsSafeUi()) return;

            try
            {
                if (!CanReturnOrder(order.OrderStatus))
                {
                    MessageBox.Show(
                        this,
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

                if (confirm != DialogResult.Yes || !IsSafeUi())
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
                if (!IsSafeUi()) return;

                if (result.ModifiedCount == 0)
                {
                    MessageBox.Show(
                        this,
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

                if (!IsSafeUi()) return;
                await LoadOrderHistoryAsync();
            }
            catch (OperationCanceledException)
            {
                // Expected when form closes
            }
            catch (ObjectDisposedException)
            {
                // Form or controls were disposed
            }
            catch (Exception ex)
            {
                if (IsSafeUi())
                {
                    MessageBox.Show(
                        this,
                        "Error requesting return: " + ex.Message,
                        "Return Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void btnReturn_Click_1(object sender, EventArgs e)
        {
            CancelPendingLoad();

            if (_navigator != null)
            {
                string role = UserSession.CurrentUser != null &&
                    !string.IsNullOrWhiteSpace(UserSession.CurrentUser.Role)
                    ? UserSession.CurrentUser.Role
                    : "Buyer";

                _navigator.ShowDashboard(role);
            }
            else if (!this.IsDisposed)
            {
                this.Close();
            }
        }

        private void btnSelectAddress_Click(object sender, EventArgs e)
        {
            if (!IsSafeUi()) return;

            using (UserAddress popup = new UserAddress())
            {
                if (popup.ShowDialog(this) == DialogResult.OK && IsSafeUi())
                {
                    // You can also access popup.SelectedRegion, popup.SelectedProvince,
                    // popup.SelectedCity, and popup.Barangay individually if needed
                    if (txtAddress != null && !txtAddress.IsDisposed)
                    {
                        txtAddress.Text = popup.FormattedAddress;
                    }
                }
            }
        }

        private async void btnSaveAddress_Click(object sender, EventArgs e)
        {
            if (!IsSafeUi()) return;

            try
            {
                string userId = UserSession.CurrentUser != null ? UserSession.CurrentUser.Id : null;
                if (string.IsNullOrWhiteSpace(userId))
                {
                    MessageBox.Show(
                        this,
                        "Please log in again to save your address.",
                        "Session Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                string addressToSave = txtAddress != null && txtAddress.Text != null ? txtAddress.Text.Trim() : string.Empty;
                if (string.IsNullOrWhiteSpace(addressToSave))
                {
                    MessageBox.Show(
                        this,
                        "Please select or enter an address before saving.",
                        "Address Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                FilterDefinition<UserDB> filter = Builders<UserDB>.Filter.Eq(u => u.Id, userId);
                UpdateDefinition<UserDB> update = Builders<UserDB>.Update.Set(u => u.Address, addressToSave);

                UpdateResult result = await _db.Users.UpdateOneAsync(filter, update);
                if (!IsSafeUi()) return;

                if (result.MatchedCount == 0)
                {
                    MessageBox.Show(
                        this,
                        "User account could not be found in the database.",
                        "Save Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (UserSession.CurrentUser != null)
                {
                    UserSession.CurrentUser.Address = addressToSave;
                }

                MessageBox.Show(
                    this,
                    "Address saved successfully!",
                    "Saved",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (OperationCanceledException)
            {
                // Expected when form closes
            }
            catch (ObjectDisposedException)
            {
                // Form or controls were disposed
            }
            catch (Exception ex)
            {
                if (IsSafeUi())
                {
                    MessageBox.Show(
                        this,
                        "Error saving address: " + ex.Message,
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void PopulateAccountInformation(UserDB user)
        {
            if (!IsSafeUi()) return;

            UserDB current = user ?? UserSession.CurrentUser;
            if (current == null)
            {
                if (lblUserName != null && !lblUserName.IsDisposed) lblUserName.Text = "N/A";
                if (lblEmail != null && !lblEmail.IsDisposed) lblEmail.Text = "N/A";
                return;
            }

            if (lblUserName != null && !lblUserName.IsDisposed)
                lblUserName.Text = string.IsNullOrWhiteSpace(current.Username) ? "N/A" : current.Username;
            if (lblEmail != null && !lblEmail.IsDisposed)
                lblEmail.Text = string.IsNullOrWhiteSpace(current.Email) ? "N/A" : current.Email;
        }



        private void SetLoadingState(bool loading)
        {
            SetControlsEnabledRecursive(this, !loading);
        }

        private void SetControlsEnabledRecursive(Control parent, bool enabled)
        {
            foreach (Control control in parent.Controls)
            {
                if (control == loadingIndicator)
                {
                    control.Enabled = true;
                    continue;
                }

                // Keep parent containers of the progress indicator enabled.
                if (control.Contains(loadingIndicator))
                {
                    control.Enabled = true;
                    SetControlsEnabledRecursive(control, enabled);
                }
                else
                {
                    control.Enabled = enabled;
                }
            }
        }

        private void VerificationCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtVerify_TextChanged(object sender, EventArgs e)
        {
            TextBox txt = sender as TextBox;

            if (txt == null) return;

            string numbersOnly = new string(
                txt.Text.Where(char.IsDigit).ToArray()
            );

            if (txt.Text != numbersOnly)
            {
                int cursorPosition = txt.SelectionStart;
                txt.Text = numbersOnly;
                txt.SelectionStart = Math.Min(cursorPosition, txt.Text.Length);
            }
        }
    }
}