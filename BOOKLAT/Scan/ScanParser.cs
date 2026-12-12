#nullable enable
using BOOKLAT;
using System;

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
                return new ScanInputResult(true, "Accession", cleaned, $"Accession detected: {cleaned} (UI ready for lookup).");

            string digitsOnly = cleaned.Replace("-", string.Empty).Replace(" ", string.Empty);

            if (digitsOnly.Length == 13 && long.TryParse(digitsOnly, out _))
                return new ScanInputResult(true, "ISBN-13", digitsOnly, $"ISBN-13 detected: {digitsOnly} (UI ready for catalog lookup).");

            if (digitsOnly.Length == 10)
                return new ScanInputResult(true, "ISBN-10", digitsOnly, $"ISBN-10 detected: {digitsOnly} (UI ready for catalog lookup).");

            return new ScanInputResult(false, "Invalid", cleaned, $"Unrecognized code format: \"{cleaned}\".");
        }
    }
}