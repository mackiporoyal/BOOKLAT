#nullable enable
using System;
using System.Drawing;
using System.IO;
using System.Linq;

namespace BOOKLAT.UI.Common
{
    public static class BookCoverService
    {
        private static readonly string CacheDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "BOOKLAT",
            "Covers");

        public static string GetCachedCoverPath(string isbn)
        {
            string cleanIsbn = new string(isbn.Where(char.IsLetterOrDigit).ToArray());
            Directory.CreateDirectory(CacheDir);
            return Path.Combine(CacheDir, $"{cleanIsbn}.jpg");
        }

        public static Image? TryLoadCachedCover(string? isbnOrPath)
        {
            if (string.IsNullOrWhiteSpace(isbnOrPath)) return null;

            string path = File.Exists(isbnOrPath)
                ? isbnOrPath
                : GetCachedCoverPath(isbnOrPath);

            if (!File.Exists(path)) return null;

            try
            {
                using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
                using var temp = Image.FromStream(stream);
                if (temp.Width <= 10 || temp.Height <= 10) return null;
                return new Bitmap(temp);
            }
            catch
            {
                return null;
            }
        }
    }
}