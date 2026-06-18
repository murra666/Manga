using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;

namespace Manga.ApplicationData
{
    public static class ImageHelper
    {
        private const string PlaceholderFileName = "placeholder.png";

        public static string GetProductImagePath(string imageName)
        {
            var safeName = string.IsNullOrWhiteSpace(imageName) ? PlaceholderFileName : imageName;
            var baseImage = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", safeName);
            if (File.Exists(baseImage)) return baseImage;

            var projectImage = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Images", safeName));
            if (File.Exists(projectImage)) return projectImage;

            return CreateRuntimeProductImage(safeName);
        }

        private static string CreateRuntimeProductImage(string imageName)
        {
            var imageDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
            Directory.CreateDirectory(imageDirectory);

            var fileName = Path.GetFileNameWithoutExtension(imageName);
            if (string.IsNullOrWhiteSpace(fileName)) fileName = Path.GetFileNameWithoutExtension(PlaceholderFileName);

            var pngName = fileName + ".png";
            var imagePath = Path.Combine(imageDirectory, pngName);
            if (File.Exists(imagePath)) return imagePath;

            var colors = new[]
            {
                Color.FromArgb(72, 61, 139),
                Color.FromArgb(178, 34, 34),
                Color.FromArgb(25, 25, 112),
                Color.FromArgb(46, 139, 87),
                Color.FromArgb(199, 21, 133)
            };
            var color = colors[Math.Abs(fileName.Sum(ch => ch)) % colors.Length];

            using (var bitmap = new Bitmap(320, 440))
            using (var graphics = Graphics.FromImage(bitmap))
            using (var titleFont = new Font("Arial", 26, FontStyle.Bold))
            using (var textFont = new Font("Arial", 16, FontStyle.Regular))
            using (var whiteBrush = new SolidBrush(Color.White))
            using (var accentBrush = new SolidBrush(Color.FromArgb(230, Color.Black)))
            {
                graphics.Clear(color);
                graphics.FillRectangle(accentBrush, 22, 26, 276, 388);
                graphics.DrawString("MANGA", titleFont, whiteBrush, new RectangleF(34, 60, 252, 80));
                graphics.DrawString(fileName.ToUpperInvariant(), textFont, whiteBrush, new RectangleF(34, 160, 252, 170));
                graphics.DrawString("Anime & Manga", textFont, whiteBrush, new RectangleF(34, 345, 252, 40));
                bitmap.Save(imagePath, ImageFormat.Png);
            }

            return imagePath;
        }
    }
}
