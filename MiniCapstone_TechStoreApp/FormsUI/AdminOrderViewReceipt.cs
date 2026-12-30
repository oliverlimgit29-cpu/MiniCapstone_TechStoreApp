using MiniCapstone_TechStoreApp.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace MiniCapstone_TechStoreApp.FormsUI
{
    public partial class AdminOrderViewReceipt : Form
    {
        private readonly OrderDB order;
        private readonly string customerUsername;
        private readonly string customerEmail;

        private RichTextBox rtbReceipt;
        private Button btnClose;
        private Button btnDownload;

        private const int MaxLineLength = 65;
        private const string FieldPadding = "                 ";

        public AdminOrderViewReceipt(
            OrderDB order,
            string customerUsername,
            string customerEmail)
        {
            InitializeComponent();

            this.order = order;
            this.customerUsername = customerUsername;
            this.customerEmail = customerEmail;

            InitializeReceiptUI();
            DisplayReceipt();
        }

        private void InitializeReceiptUI()
        {
            this.Text = "Order Receipt";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(780, 700);
            this.MinimumSize = new Size(650, 650);
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.BackColor = Color.White;
            this.MaximizeBox = true;


            Panel pnlReceipt = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(25),
                BackColor = Color.White
            };

            rtbReceipt = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                BackColor = Color.White,
                ForeColor = Color.Black,
                Font = new Font("Courier New", 10F),
                WordWrap = false,
                ScrollBars = RichTextBoxScrollBars.Both,
                DetectUrls = false
            };

            pnlReceipt.Controls.Add(rtbReceipt);

            Panel pnlBottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 65,
                Padding = new Padding(15),
                BackColor = Color.White
            };

            btnDownload = new Button
            {
                Text = "Download Receipt",
                Width = 150,
                Height = 35,
                BackColor = Color.FromArgb(35, 120, 200),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            btnDownload.FlatAppearance.BorderSize = 0;
            btnDownload.Click += btnDownload_Click;

            btnClose = new Button
            {
                Text = "Close",
                Width = 100,
                Height = 35,
                BackColor = Color.FromArgb(40, 40, 40),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += delegate
            {
                this.Close();
            };

            pnlBottom.Controls.Add(btnDownload);
            pnlBottom.Controls.Add(btnClose);

            pnlBottom.Resize += delegate
            {
                btnClose.Location = new Point(
                    pnlBottom.ClientSize.Width - 125, 15);

                btnDownload.Location = new Point(
                    pnlBottom.ClientSize.Width - 290, 15);
            };

            btnClose.Location = new Point(
                pnlBottom.ClientSize.Width - 125, 15);

            btnDownload.Location = new Point(
                pnlBottom.ClientSize.Width - 290, 15);

            this.Controls.Add(pnlReceipt);
            this.Controls.Add(pnlBottom);
        }

        private void DisplayReceipt()
        {
            if (order == null)
                return;

            rtbReceipt.Text = BuildReceiptText();
            rtbReceipt.SelectionStart = 0;
            rtbReceipt.SelectionLength = 0;
        }

        private string BuildReceiptText()
        {
            StringBuilder sb = new StringBuilder();

            DateTime orderedLocal =
                order.CreatedAt == default(DateTime)
                    ? DateTime.Now
                    : order.CreatedAt.ToLocalTime();

            string customerName =
                string.IsNullOrWhiteSpace(customerUsername)
                    ? "Customer"
                    : customerUsername;

            string email =
                string.IsNullOrWhiteSpace(customerEmail)
                    ? "N/A"
                    : customerEmail;

            string shippingAddress =
                string.IsNullOrWhiteSpace(order.ShippingAddress)
                    ? "N/A"
                    : order.ShippingAddress;

            sb.AppendLine("TECHYSHOPY - OFFICIAL ORDER RECEIPT");
            sb.AppendLine(new string('=', MaxLineLength));

            AddWrappedField(sb, "Order Number   : ", order.OrderNumber);
            AddWrappedField(sb, "Date Ordered   : ",
                orderedLocal.ToString("yyyy-MM-dd HH:mm:ss"));

            AddWrappedField(sb, "Customer Name  : ", customerName);
            AddWrappedField(sb, "Customer Email : ", email);
            AddWrappedField(sb, "Order Status   : ", order.OrderStatus ?? "Pending");
            AddWrappedField(sb, "Payment Method : ", order.PaymentMethod ?? "N/A");
            AddWrappedField(sb, "Payment Status : ", order.PaymentStatus ?? "Pending");
            AddWrappedField(sb, "Shipping Addr  : ", shippingAddress);

            sb.AppendLine(new string('-', MaxLineLength));
            sb.AppendLine("ITEMS");
            sb.AppendLine(new string('-', MaxLineLength));

            if (order.Items != null && order.Items.Count > 0)
            {
                foreach (OrderItemDB item in order.Items)
                {
                    string name = Truncate(item.ProductName ?? "Item", 30);

                    string quantity = item.Quantity.ToString(
                        CultureInfo.InvariantCulture);

                    string unitPrice = "PHP " + item.UnitPrice.ToString("N2");
                    string lineTotal = "PHP " + item.LineTotal.ToString("N2");

                    sb.AppendLine(
                        string.Format(
                            "{0,-30} x{1,-3} @ {2,12} = {3,13}",
                            name,
                            quantity,
                            unitPrice,
                            lineTotal
                        )
                    );
                }
            }
            else
            {
                sb.AppendLine("No items listed.");
            }

            sb.AppendLine(new string('-', MaxLineLength));

            sb.AppendLine(
                "Subtotal       : PHP " + order.Subtotal.ToString("N2"));

            sb.AppendLine(
                "Item Discount  : -PHP " + order.DiscountAmount.ToString("N2"));

            if (order.DiscountSnapshot != null &&
                !string.IsNullOrWhiteSpace(
                    order.DiscountSnapshot.DiscountName))
            {
                AddWrappedField(
                    sb,
                    "Applied Promo  : ",
                    order.DiscountSnapshot.DiscountName);
            }

            sb.AppendLine(
                "Shipping Fee   : PHP " + order.ShippingFee.ToString("N2"));

            sb.AppendLine(new string('=', MaxLineLength));

            sb.AppendLine(
                "TOTAL PAYMENT  : PHP " + order.TotalAmount.ToString("N2"));

            sb.AppendLine(new string('=', MaxLineLength));

            sb.AppendLine("Thank you for shopping with TechyShopy!");

            return sb.ToString();
        }

        private void AddWrappedField(
            StringBuilder sb,
            string prefix,
            string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                value = "N/A";

            int availableWidth = MaxLineLength - prefix.Length;

            List<string> lines = WrapText(value, availableWidth);

            for (int i = 0; i < lines.Count; i++)
            {
                sb.AppendLine(
                    (i == 0 ? prefix : FieldPadding) + lines[i]);
            }
        }

        private List<string> WrapText(string value, int maxWidth)
        {
            List<string> lines = new List<string>();

            if (string.IsNullOrWhiteSpace(value))
            {
                lines.Add(string.Empty);
                return lines;
            }

            string[] words = value.Split(
                new[] { ' ' },
                StringSplitOptions.RemoveEmptyEntries);

            StringBuilder current = new StringBuilder();

            foreach (string word in words)
            {
                if (current.Length == 0)
                {
                    current.Append(word);
                }
                else if (current.Length + word.Length + 1 <= maxWidth)
                {
                    current.Append(" ").Append(word);
                }
                else
                {
                    lines.Add(current.ToString());
                    current.Clear();
                    current.Append(word);
                }

                while (current.Length > maxWidth)
                {
                    lines.Add(current.ToString(0, maxWidth));
                    current.Remove(0, maxWidth);
                }
            }

            if (current.Length > 0)
                lines.Add(current.ToString());

            return lines;
        }

        private string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value) || value.Length <= maxLength)
                return value ?? string.Empty;

            return value.Substring(0, maxLength - 3) + "...";
        }


        private void btnDownload_Click(object sender, EventArgs e)
        {
            try
            {
                string orderNumber = string.IsNullOrWhiteSpace(order.OrderNumber)
                    ? "ORDER"
                    : order.OrderNumber;

                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Title = "Download Order Receipt";
                    sfd.Filter = "PDF Document (*.pdf)|*.pdf";
                    sfd.DefaultExt = "pdf";
                    sfd.AddExtension = true;
                    sfd.FileName = "Receipt_" + orderNumber + ".pdf";

                    if (sfd.ShowDialog(this) != DialogResult.OK)
                        return;

                    string savedPath =
                        MiniCapstone_TechStoreApp.Helper.OrderReceiptPdfHelper
                            .SaveReceiptPdfToFile(
                                order,
                                customerUsername,
                                customerEmail,
                                sfd.FileName);

                    MessageBox.Show(
                        "Receipt downloaded successfully!\n\nSaved to:\n" + savedPath,
                        "Download Successful",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to download receipt:\n" + ex.Message,
                    "Download Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}