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

            lines.Add("TECHSTORE - OFFICIAL ORDER RECEIPT");
            lines.Add("=================================================================");
            lines.Add($"Order Number   : {SafePdfText(order.OrderNumber)}");
            lines.Add($"Date Ordered   : {SafePdfText(orderedLocal.ToString("yyyy-MM-dd HH:mm:ss"))}");
            lines.Add($"Customer Name  : {SafePdfText(string.IsNullOrWhiteSpace(customerUsername) ? "Customer" : customerUsername)}");
            if (!string.IsNullOrWhiteSpace(customerEmail))
            {
                lines.Add($"Customer Email : {SafePdfText(customerEmail)}");
            }
            lines.Add($"Order Status   : {SafePdfText(order.OrderStatus ?? "Pending")}");
            lines.Add($"Payment Method : {SafePdfText(order.PaymentMethod ?? "N/A")}");
            lines.Add($"Payment Status : {SafePdfText(order.PaymentStatus ?? "Pending")}");
            lines.Add($"Shipping Addr  : {SafePdfText(order.ShippingAddress ?? "N/A")}");
            lines.Add("-----------------------------------------------------------------");
            lines.Add("ITEMS");
            lines.Add("-----------------------------------------------------------------");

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

            lines.Add("-----------------------------------------------------------------");
            lines.Add($"Subtotal       : PHP {order.Subtotal:N2}");
            lines.Add($"Item Discount  : -PHP {order.DiscountAmount:N2}");
            if (order.DiscountSnapshot != null && !string.IsNullOrWhiteSpace(order.DiscountSnapshot.DiscountName))
            {
                lines.Add($"Applied Promo  : {SafePdfText(order.DiscountSnapshot.DiscountName)}");
            }
            lines.Add($"Shipping Fee   : PHP {order.ShippingFee:N2}");
            lines.Add("=================================================================");
            lines.Add($"TOTAL PAYMENT  : PHP {order.TotalAmount:N2}");
            lines.Add("=================================================================");
            lines.Add("Thank you for shopping with TechStore!");

            return CreateSinglePagePdf(lines);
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
    }
}