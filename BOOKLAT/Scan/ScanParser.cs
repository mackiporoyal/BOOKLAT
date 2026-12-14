#nullable enable
using System;
using System.Linq;

namespace BOOKLAT.UI.Scan
{
    public sealed record ScanInputResult(
        bool IsValid,
        string ScanKind,
        string NormalizedCode,
        string Message);

    public static class ScanParser
    {
        public static ScanInputResult Parse(string? rawInput)
        {
            string cleaned = (rawInput ?? string.Empty).Trim().ToUpperInvariant();

            if (string.IsNullOrWhiteSpace(cleaned))
                return new ScanInputResult(false, "Invalid", string.Empty, "Enter or scan an ISBN or accession number first.");

            if (cleaned.StartsWith("ACC-", StringComparison.Ordinal))
                return new ScanInputResult(true, "Accession", cleaned, "Hold the next barcode to scan another book.");

            string compact = cleaned.Replace("-", string.Empty).Replace(" ", string.Empty);

            if (compact.Length == 13 && compact.All(char.IsDigit) && BOOKLAT.Models.IsbnFormatter.IsValidStandardIsbn(compact))
                return new ScanInputResult(true, "ISBN-13", BOOKLAT.Models.IsbnFormatter.FormatForDisplay(compact), "Hold the next barcode to scan another book.");

            if (compact.Length == 10 &&
                compact.Take(9).All(char.IsDigit) &&
                (char.IsDigit(compact[9]) || compact[9] == 'X') &&
                BOOKLAT.Models.IsbnFormatter.IsValidStandardIsbn(compact))
                return new ScanInputResult(true, "ISBN-10", BOOKLAT.Models.IsbnFormatter.FormatForDisplay(compact), "Hold the next barcode to scan another book.");

            return new ScanInputResult(false, "Invalid", cleaned, $"Unrecognized code format: \"{cleaned}\".");
        }
    }
}