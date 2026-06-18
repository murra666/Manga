using Manga.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace Manga.ApplicationData
{
    public static class PdfReceiptWriter
    {
        public static string CreateReceipt(string folder, User user, IEnumerable<CartItem> items)
        {
            Directory.CreateDirectory(folder);
            var fileName = $"check_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
            var path = Path.Combine(folder, fileName);
            var lines = new List<string>
            {
                "Anime and Manga Catalog receipt",
                $"User: {user?.Name} ({user?.Login})",
                $"Date: {DateTime.Now:dd.MM.yyyy HH:mm}",
                "QR-code: order-payment-code-stub",
                ""
            };

            decimal total = 0;
            foreach (var item in items)
            {
                var sum = item.Product.Price * item.Quantity;
                total += sum;
                lines.Add($"{item.Product.Name} x {item.Quantity} = {sum.ToString("0.00", CultureInfo.InvariantCulture)} RUB");
            }
            lines.Add("");
            lines.Add($"Total: {total.ToString("0.00", CultureInfo.InvariantCulture)} RUB");

            WriteSimplePdf(path, lines);
            return path;
        }

        private static void WriteSimplePdf(string path, IList<string> lines)
        {
            var objects = new List<string>();
            objects.Add("<< /Type /Catalog /Pages 2 0 R >>");
            objects.Add("<< /Type /Pages /Kids [3 0 R] /Count 1 >>");
            objects.Add("<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /Font << /F1 4 0 R >> >> /Contents 5 0 R >>");
            objects.Add("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>");

            var content = new StringBuilder();
            content.AppendLine("BT");
            content.AppendLine("/F1 12 Tf");
            content.AppendLine("50 790 Td");
            foreach (var line in lines)
            {
                content.Append("(").Append(Escape(line)).AppendLine(") Tj");
                content.AppendLine("0 -18 Td");
            }
            content.AppendLine("ET");
            var contentText = content.ToString();
            objects.Add($"<< /Length {Encoding.ASCII.GetByteCount(contentText)} >>\nstream\n{contentText}endstream");

            using (var stream = new FileStream(path, FileMode.Create, FileAccess.Write))
            using (var writer = new StreamWriter(stream, Encoding.ASCII))
            {
                writer.WriteLine("%PDF-1.4");
                var offsets = new List<long> { 0 };
                for (var i = 0; i < objects.Count; i++)
                {
                    writer.Flush();
                    offsets.Add(stream.Position);
                    writer.WriteLine($"{i + 1} 0 obj");
                    writer.WriteLine(objects[i]);
                    writer.WriteLine("endobj");
                }
                writer.Flush();
                var xref = stream.Position;
                writer.WriteLine("xref");
                writer.WriteLine($"0 {objects.Count + 1}");
                writer.WriteLine("0000000000 65535 f ");
                foreach (var offset in offsets.Skip(1)) writer.WriteLine(offset.ToString("0000000000", CultureInfo.InvariantCulture) + " 00000 n ");
                writer.WriteLine("trailer");
                writer.WriteLine($"<< /Size {objects.Count + 1} /Root 1 0 R >>");
                writer.WriteLine("startxref");
                writer.WriteLine(xref.ToString(CultureInfo.InvariantCulture));
                writer.WriteLine("%%EOF");
            }
        }

        private static string Escape(string text) => (text ?? string.Empty).Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)");
    }
}
