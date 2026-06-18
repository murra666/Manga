using System;
using System.IO;

namespace Manga.ApplicationData
{
    public static class ImageHelper
    {
        private const string PlaceholderFileName = "placeholder.png";
        private const string PlaceholderPngBase64 = "iVBORw0KGgoAAAANSUhEUgAAAEAAAABACAQAAAAAYLlVAAAAVElEQVR42u3PMQ0AAAgDINc/9K3hCBIwWmhmO+8UAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAADwEwGkAAFGX4JjAAAAAElFTkSuQmCC";

        public static string GetProductImagePath(string imageName)
        {
            var safeName = string.IsNullOrWhiteSpace(imageName) ? PlaceholderFileName : imageName;
            var baseImage = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", safeName);
            if (File.Exists(baseImage)) return baseImage;

            var projectImage = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Images", safeName));
            if (File.Exists(projectImage)) return projectImage;

            return EnsureRuntimePlaceholder();
        }

        private static string EnsureRuntimePlaceholder()
        {
            var imageDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
            Directory.CreateDirectory(imageDirectory);

            var placeholderPath = Path.Combine(imageDirectory, PlaceholderFileName);
            if (!File.Exists(placeholderPath))
            {
                File.WriteAllBytes(placeholderPath, Convert.FromBase64String(PlaceholderPngBase64));
            }

            return placeholderPath;
        }
    }
}
