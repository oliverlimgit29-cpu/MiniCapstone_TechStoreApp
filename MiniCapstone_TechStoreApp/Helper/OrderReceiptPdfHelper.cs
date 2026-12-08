using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MiniCapstone_TechStoreApp.Models;

namespace MiniCapstone_TechStoreApp.Helper
{
    public static class OrderReceiptPdfHelper
    {
        private const int MaxLineLength = 65;
        private const string FieldPrefixPadding = "                 "; // 17 spaces to align with values after ": "

        public static string SaveReceiptPdf(
            OrderDB order,
            string customerUsername,
            string customerEmail,
            string outputDirectory = null)
        {
            if (order == null)
            {
                throw new ArgumentNullException(nameof(order));
            }

            string folderPath = string.IsNullOrWhiteSpace(outputDirectory)
                ? Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "TechStoreReceipts")
                : outputDirectory;

            Directory.CreateDirectory(folderPath);

            string safeOrderNumber = SanitizeFileName(
                string.IsNullOrWhiteSpace(order.OrderNumber) ? order.Id ?? "ORDER" : order.OrderNumber);
            string filePath = Path.Combine(folderPath, $"Receipt_{safeOrderNumber}.pdf");

            byte[] pdfBytes = BuildReceiptPdfBytes(order, customerUsername, customerEmail);
            File.WriteAllBytes(filePath, pdfBytes);

            return filePath;
        }

        public static void OpenReceiptPdf(string pdfFilePath)
        {
            if (string.IsNullOrWhiteSpace(pdfFilePath) || !File.Exists(pdfFilePath))
            {
                return;
            }

            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = pdfFilePath,
                UseShellExecute = true
            };
            Process.Start(psi);
        }

        public static void OfferSaveAndOpenReceipt(
            IWin32Window owner,
            OrderDB order,
            string customerUsername,
            string customerEmail)
        {
            if (order == null)
            {
                return;
            }

            string defaultSavedPath = SaveReceiptPdf(order, customerUsername, customerEmail);

            DialogResult customSaveChoice = MessageBox.Show(
                owner,
                $"Order {order.OrderNumber} has been placed!\n\n" +
                $"A PDF receipt was saved to:\n{defaultSavedPath}\n\n" +
                "Would you like to save a copy to a different location?",
                "Order Receipt Saved",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information);

            if (customSaveChoice == DialogResult.Yes)
            {
                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "PDF Document (*.pdf)|*.pdf";
                    sfd.Title = "Save Order Receipt PDF";
                    sfd.FileName = Path.GetFileName(defaultSavedPath);
                    sfd.InitialDirectory = Path.GetDirectoryName(defaultSavedPath);

                    if (sfd.ShowDialog(owner) == DialogResult.OK)
                    {
                        byte[] bytes = BuildReceiptPdfBytes(order, customerUsername, customerEmail);
                        File.WriteAllBytes(sfd.FileName, bytes);
                        defaultSavedPath = sfd.FileName;
                    }
                }
            }

            DialogResult openChoice = MessageBox.Show(
                owner,
                "Would you like to open the PDF receipt now?",
                "Open Receipt",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (openChoice == DialogResult.Yes)
            {
                OpenReceiptPdf(defaultSavedPath);
            }
        }

        private static byte[] BuildReceiptPdfBytes(
            OrderDB order,
            string customerUsername,
            string customerEmail)
        {
            List<string> lines = new List<string>();
            CultureInfo inv = CultureInfo.InvariantCulture;

            DateTime orderedLocal = order.CreatedAt == default(DateTime)
                ? DateTime.Now
                : order.CreatedAt.ToLocalTime();

            string safeCustomerName = SafePdfText(
                string.IsNullOrWhiteSpace(customerUsername) ? "Customer" : customerUsername);
            string safeCustomerEmail = SafePdfText(customerEmail);
            string safeShippingAddress = SafePdfText(
                string.IsNullOrWhiteSpace(order.ShippingAddress) ? "N/A" : order.ShippingAddress);

            lines.Add("TECHYSHOPY - OFFICIAL ORDER RECEIPT");
            lines.Add(new string('=', MaxLineLength));
            AddWrappedFieldLines(lines, "Order Number   : ", SafePdfText(order.OrderNumber));
            AddWrappedFieldLines(lines, "Date Ordered   : ", SafePdfText(orderedLocal.ToString("yyyy-MM-dd HH:mm:ss")));
            AddWrappedFieldLines(lines, "Customer Name  : ", safeCustomerName);
            if (!string.IsNullOrWhiteSpace(safeCustomerEmail))
            {
                AddWrappedFieldLines(lines, "Customer Email : ", safeCustomerEmail);
            }
            AddWrappedFieldLines(lines, "Order Status   : ", SafePdfText(order.OrderStatus ?? "Pending"));
            AddWrappedFieldLines(lines, "Payment Method : ", SafePdfText(order.PaymentMethod ?? "N/A"));
            AddWrappedFieldLines(lines, "Payment Status : ", SafePdfText(order.PaymentStatus ?? "Pending"));
            AddWrappedFieldLines(lines, "Shipping Addr  : ", safeShippingAddress);
            lines.Add(new string('-', MaxLineLength));
            lines.Add("ITEMS");
            lines.Add(new string('-', MaxLineLength));

            if (order.Items != null && order.Items.Count > 0)
            {
                foreach (OrderItemDB item in order.Items)
                {
                    string name = Truncate(SafePdfText(item.ProductName ?? "Item"), 30);
                    string qty = item.Quantity.ToString(inv);
                    string unit = $"PHP {item.UnitPrice:N2}";
                    string lineTot = $"PHP {item.LineTotal:N2}";
                    lines.Add($"{name,-30} x{qty,-3} @ {unit,12} = {lineTot,13}");
                }
            }
            else
            {
                lines.Add("No items listed.");
            }

            lines.Add(new string('-', MaxLineLength));
            lines.Add($"Subtotal       : PHP {order.Subtotal:N2}");
            lines.Add($"Item Discount  : -PHP {order.DiscountAmount:N2}");
            if (order.DiscountSnapshot != null && !string.IsNullOrWhiteSpace(order.DiscountSnapshot.DiscountName))
            {
                AddWrappedFieldLines(lines, "Applied Promo  : ", SafePdfText(order.DiscountSnapshot.DiscountName));
            }
            lines.Add($"Shipping Fee   : PHP {order.ShippingFee:N2}");
            lines.Add(new string('=', MaxLineLength));
            lines.Add($"TOTAL PAYMENT  : PHP {order.TotalAmount:N2}");
            lines.Add(new string('=', MaxLineLength));
            lines.Add("Thank you for shopping with TechyShopy!");

            return CreateSinglePagePdf(lines);
        }

        private static void AddWrappedFieldLines(List<string> targetLines, string firstLinePrefix, string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                targetLines.Add(firstLinePrefix);
                return;
            }

            int availableWidth = Math.Max(10, MaxLineLength - firstLinePrefix.Length);
            List<string> wrappedChunks = WrapText(value, availableWidth);

            for (int i = 0; i < wrappedChunks.Count; i++)
            {
                string prefix = i == 0 ? firstLinePrefix : FieldPrefixPadding;
                targetLines.Add(prefix + wrappedChunks[i]);
            }
        }

        private static List<string> WrapText(string text, int maxWidth)
        {
            List<string> result = new List<string>();
            if (string.IsNullOrEmpty(text) || maxWidth <= 0)
            {
                result.Add(string.Empty);
                return result;
            }

            string[] words = text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0)
            {
                result.Add(string.Empty);
                return result;
            }

            StringBuilder currentLine = new StringBuilder();

            foreach (string rawWord in words)
            {
                string word = rawWord;

                // Hard-wrap single words/tokens longer than maxWidth so they never overflow
                while (word.Length > maxWidth)
                {
                    int remainingSpace = maxWidth - currentLine.Length;
                    if (currentLine.Length > 0 && remainingSpace > 1)
                    {
                        currentLine.Append(' ');
                        remainingSpace--;
                    }
                    else if (currentLine.Length > 0)
                    {
                        result.Add(currentLine.ToString());
                        currentLine.Clear();
                        remainingSpace = maxWidth;
                    }

                    int takeLen = Math.Min(word.Length, remainingSpace);
                    currentLine.Append(word.Substring(0, takeLen));
                    word = word.Substring(takeLen);

                    if (currentLine.Length >= maxWidth)
                    {
                        result.Add(currentLine.ToString());
                        currentLine.Clear();
                    }
                }

                if (word.Length == 0)
                {
                    continue;
                }

                if (currentLine.Length == 0)
                {
                    currentLine.Append(word);
                }
                else if (currentLine.Length + 1 + word.Length <= maxWidth)
                {
                    currentLine.Append(' ').Append(word);
                }
                else
                {
                    result.Add(currentLine.ToString());
                    currentLine.Clear();
                    currentLine.Append(word);
                }
            }

            if (currentLine.Length > 0)
            {
                result.Add(currentLine.ToString());
            }

            return result;
        }

        private static byte[] CreateSinglePagePdf(List<string> lines)
        {
            StringBuilder contentStream = new StringBuilder();
            contentStream.AppendLine("BT");
            contentStream.AppendLine("/F1 10 Tf");
            contentStream.AppendLine("45 750 Td");
            contentStream.AppendLine("14 TL");

            foreach (string line in lines)
            {
                contentStream.AppendLine($"({EscapePdfString(line)}) Tj");
                contentStream.AppendLine("T*");
            }

            contentStream.AppendLine("ET");

            string streamContent = contentStream.ToString();
            byte[] streamBytes = Encoding.ASCII.GetBytes(streamContent);

            List<string> objects = new List<string>();

            // 1: Catalog
            objects.Add("1 0 obj\n<< /Type /Catalog /Pages 2 0 R >>\nendobj\n");

            // 2: Pages
            objects.Add("2 0 obj\n<< /Type /Pages /Kids [3 0 R] /Count 1 >>\nendobj\n");

            // 3: Page (Letter: 612 x 792 pt)
            objects.Add(
                "3 0 obj\n" +
                "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] " +
                "/Resources << /Font << /F1 4 0 R >> >> " +
                "/Contents 5 0 R >>\n" +
                "endobj\n");

            // 4: Font
            objects.Add("4 0 obj\n<< /Type /Font /Subtype /Type1 /BaseFont /Courier >>\nendobj\n");

            // 5: Content stream
            objects.Add(
                $"5 0 obj\n<< /Length {streamBytes.Length} >>\nstream\n" +
                $"{streamContent}" +
                "endstream\nendobj\n");

            StringBuilder pdf = new StringBuilder();
            pdf.Append("%PDF-1.4\n");

            List<int> offsets = new List<int> { 0 };
            foreach (string obj in objects)
            {
                offsets.Add(Encoding.ASCII.GetByteCount(pdf.ToString()));
                pdf.Append(obj);
            }

            int xrefStart = Encoding.ASCII.GetByteCount(pdf.ToString());
            pdf.Append($"xref\n0 {objects.Count + 1}\n");
            pdf.Append("0000000000 65535 f \n");
            for (int i = 1; i < offsets.Count; i++)
            {
                pdf.Append($"{offsets[i]:D10} 00000 n \n");
            }

            pdf.Append(
                $"trailer\n<< /Size {objects.Count + 1} /Root 1 0 R >>\n" +
                $"startxref\n{xrefStart}\n%%EOF");

            return Encoding.ASCII.GetBytes(pdf.ToString());
        }

        private static string EscapePdfString(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return string.Empty;
            }

            return input
                .Replace("\\", "\\\\")
                .Replace("(", "\\(")
                .Replace(")", "\\)");
        }

        private static string SafePdfText(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return string.Empty;
            }

            StringBuilder sb = new StringBuilder(input.Length);
            foreach (char ch in input)
            {
                if (ch >= 32 && ch <= 126)
                {
                    sb.Append(ch);
                }
                else
                {
                    sb.Append(' ');
                }
            }
            return sb.ToString().Trim();
        }

        private static string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value) || value.Length <= maxLength)
            {
                return value ?? string.Empty;
            }

            return value.Substring(0, maxLength - 3) + "...";
        }

        private static string SanitizeFileName(string name)
        {
            char[] invalid = Path.GetInvalidFileNameChars();
            return new string(name.Where(c => !invalid.Contains(c)).ToArray());
        }


        public static string SaveReceiptPdfToFile(OrderDB order, string customerUsername, string customerEmail, string filePath)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order));

            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path is required.");

            string directory = Path.GetDirectoryName(filePath);

            if (!string.IsNullOrWhiteSpace(directory))
                Directory.CreateDirectory(directory);

            byte[] pdfBytes = BuildReceiptPdfBytes(
                order,
                customerUsername,
                customerEmail);

            File.WriteAllBytes(filePath, pdfBytes);

            return filePath;
        }
    }
}