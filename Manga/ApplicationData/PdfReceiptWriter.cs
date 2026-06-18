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
            var receiptItems = items.ToList();
            var targetFolder = Path.IsPathRooted(folder) ? folder : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, folder);
            Directory.CreateDirectory(targetFolder);

            var fileName = $"check_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
            var path = Path.Combine(targetFolder, fileName);
            var lines = new List<string>
            {
                "Anime and Manga Catalog receipt",
                $"User: {ToPdfText(user?.Name)} ({ToPdfText(user?.Login)})",
                $"Date: {DateTime.Now:dd.MM.yyyy HH:mm}",
                "QR-code: order-payment-code-stub",
                ""
            };

            decimal total = 0;
            foreach (var item in receiptItems)
            {
                var sum = item.Product.Price * item.Quantity;
                total += sum;
                lines.Add($"{ToPdfText(item.Product.Name)} x {item.Quantity} = {sum.ToString("0.00", CultureInfo.InvariantCulture)} RUB");
            }
            lines.Add("");
            lines.Add($"Total: {total.ToString("0.00", CultureInfo.InvariantCulture)} RUB");

            WriteSimplePdf(path, lines);
            return path;
        }

        private static void WriteSimplePdf(string path, IList<string> lines)
        {
            var objects = new List<byte[]>();
            objects.Add(Ascii("<< /Type /Catalog /Pages 2 0 R >>\n"));
            objects.Add(Ascii("<< /Type /Pages /Kids [3 0 R] /Count 1 >>\n"));
            objects.Add(Ascii("<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /Font << /F1 4 0 R >> >> /Contents 5 0 R >>\n"));
            objects.Add(Ascii("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>\n"));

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
            var contentBytes = Ascii(content.ToString());
            var streamHeader = Ascii($"<< /Length {contentBytes.Length} >>\nstream\n");
            var streamFooter = Ascii("endstream\n");
            objects.Add(Concat(streamHeader, contentBytes, streamFooter));

            using (var stream = new FileStream(path, FileMode.Create, FileAccess.Write))
            {
                Write(stream, "%PDF-1.4\n");
                var offsets = new List<long> { 0 };
                for (var i = 0; i < objects.Count; i++)
                {
                    offsets.Add(stream.Position);
                    Write(stream, $"{i + 1} 0 obj\n");
                    stream.Write(objects[i], 0, objects[i].Length);
                    Write(stream, "endobj\n");
                }

                var xref = stream.Position;
                Write(stream, "xref\n");
                Write(stream, $"0 {objects.Count + 1}\n");
                Write(stream, "0000000000 65535 f \n");
                foreach (var offset in offsets.Skip(1)) Write(stream, offset.ToString("0000000000", CultureInfo.InvariantCulture) + " 00000 n \n");
                Write(stream, "trailer\n");
                Write(stream, $"<< /Size {objects.Count + 1} /Root 1 0 R >>\n");
                Write(stream, "startxref\n");
                Write(stream, xref.ToString(CultureInfo.InvariantCulture) + "\n");
                Write(stream, "%%EOF\n");
            }
        }

        private static string ToPdfText(string text) => string.IsNullOrWhiteSpace(text) ? string.Empty : new string(text.Select(ch => ch < 128 ? ch : '?').ToArray());
        private static string Escape(string text) => (text ?? string.Empty).Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)");
        private static byte[] Ascii(string text) => Encoding.ASCII.GetBytes(text);
        private static void Write(Stream stream, string text)
        {
            var bytes = Ascii(text);
            stream.Write(bytes, 0, bytes.Length);
        }
        private static byte[] Concat(params byte[][] arrays)
        {
            var result = new byte[arrays.Sum(x => x.Length)];
            var offset = 0;
            foreach (var array in arrays)
            {
                Buffer.BlockCopy(array, 0, result, offset, array.Length);
                offset += array.Length;
            }
            return result;
        }
    }
}
