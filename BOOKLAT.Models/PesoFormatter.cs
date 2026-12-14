#nullable enable
using System.Globalization;

namespace BOOKLAT.Models
{
    public static class PesoFormatter
    {
        public static string Format(decimal amount) =>
            $"₱{amount.ToString("N2", CultureInfo.InvariantCulture)}";
    }
}
