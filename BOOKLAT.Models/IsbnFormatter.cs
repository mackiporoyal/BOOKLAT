#nullable enable
using System;
using System.Linq;

namespace BOOKLAT.Models
{
    public static class IsbnFormatter
    {
        public static string FormatForDisplay(string? value)
        {
            string trimmed = value?.Trim() ?? string.Empty;
            string compact = GetCompactKey(trimmed);

            if (compact.Length == 13 && compact.All(char.IsDigit))
                return $"{compact[..3]}-{compact[3..12]}-{compact[12]}";

            if (compact.Length == 10 && compact[..9].All(char.IsDigit) &&
                (char.IsDigit(compact[9]) || compact[9] == 'X'))
                return $"{compact[..9]}-{compact[9]}";

            return trimmed;
        }

        public static string NormalizeForStorage(string? value) => FormatForDisplay(value);

        public static string GetCompactKey(string? value) => new string(
            (value ?? string.Empty)
                .Where(character => character != '-' && !char.IsWhiteSpace(character))
                .ToArray()).ToUpperInvariant();
    }
}
