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

        public static bool IsValidStandardIsbn(string? value)
        {
            string compact = GetCompactKey(value);
            if (compact.Length == 13 && compact.All(char.IsDigit) &&
                (compact.StartsWith("978", StringComparison.Ordinal) || compact.StartsWith("979", StringComparison.Ordinal)))
            {
                int weightedSum = compact
                    .Take(12)
                    .Select((digit, index) => (digit - '0') * (index % 2 == 0 ? 1 : 3))
                    .Sum();
                int expectedCheckDigit = (10 - weightedSum % 10) % 10;
                return compact[12] - '0' == expectedCheckDigit;
            }

            if (compact.Length == 10 && compact[..9].All(char.IsDigit) &&
                (char.IsDigit(compact[9]) || compact[9] == 'X'))
            {
                int weightedSum = compact
                    .Select((character, index) => (character == 'X' ? 10 : character - '0') * (10 - index))
                    .Sum();
                return weightedSum % 11 == 0;
            }

            return false;
        }

        public static string GetCompactKey(string? value) => new string(
            (value ?? string.Empty)
                .Where(character => character != '-' && !char.IsWhiteSpace(character))
                .ToArray()).ToUpperInvariant();
    }
}
