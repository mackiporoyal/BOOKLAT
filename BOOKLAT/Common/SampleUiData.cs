#nullable enable
using BOOKLAT;
using System.Collections.Generic;

namespace BOOKLAT.UI.Common
{
    public static class SampleUiData
    {
        private static readonly Dictionary<string, string> SynopsesByIsbn = new()
        {
            ["978-0-00-000001-0"] =
                "Covers mechanics, oscillations, waves, thermodynamics, and electromagnetism with calculus-based problem sets for foundational science and engineering coursework.",
            ["978-0-13-235088-4"] =
                "Practical guide to writing readable, maintainable, and testable code, covering naming, functions, error handling, formatting, and refactoring practices.",
            ["978-1-25-967651-2"] =
                "Introduces logic, proofs, sets, functions, combinatorics, graph theory, and discrete structures core to computer science and algorithm analysis.",
            ["978-9-71-000042-1"] =
                "Chronicles key periods, institutions, and primary themes in Philippine history from pre-colonial communities through modern nation-building.",
            ["979-8-21-848244-2"] =
                "Sample catalog record configured for testing barcode and ISBN lookup, availability states, and pickup queue workflows in BOOKLAT."
        };

        public static string GetSynopsis(BookDisplayItem? book)
        {
            if (book is null)
            {
                return "No synopsis available for this title.";
            }

            if (!string.IsNullOrWhiteSpace(book.Isbn) &&
                SynopsesByIsbn.TryGetValue(book.Isbn.Trim(), out string? synopsis))
            {
                return synopsis;
            }

            string section = string.IsNullOrWhiteSpace(book.SectionName)
                ? "Circulation"
                : book.SectionName.Trim();

            return $"Cataloged under {section} for STI College Balagtas library reference and borrowing.";
        }

        public static IReadOnlyList<BookDisplayItem> GetCatalogBooks() =>
        [
            new(
                Isbn: "978-0-00-000001-0",
                Title: "Physics for Scientists",
                Author: "Author Name",
                SectionName: "Circulation",
                TotalCopies: 3,
                AvailableCopies: 2,
                ReturnPendingCopies: 1,
                ShelfOrRemarks: "Shelf A-01"),

            new(
                Isbn: "978-0-13-235088-4",
                Title: "Clean Code",
                Author: "Robert C. Martin",
                SectionName: "Circulation",
                TotalCopies: 1,
                AvailableCopies: 1,
                ReturnPendingCopies: 0,
                ShelfOrRemarks: "Shelf B-04"),

            new(
                Isbn: "978-1-25-967651-2",
                Title: "Discrete Mathematics",
                Author: "Kenneth H. Rosen",
                SectionName: "Reserved",
                TotalCopies: 1,
                AvailableCopies: 0,
                ReturnPendingCopies: 1,
                ShelfOrRemarks: "Overdue return submitted at desk"),

            new(
                Isbn: "978-9-71-000042-1",
                Title: "Kasaysayan ng Pilipinas",
                Author: "Filipiniana Editorial",
                SectionName: "Filipiniana",
                TotalCopies: 1,
                AvailableCopies: 1,
                ReturnPendingCopies: 0,
                ShelfOrRemarks: "Filipiniana shelf F-02"),

            new(
                Isbn: "979-8-21-848244-2",
                Title: "Sample ISBN Edition",
                Author: "STI Library Catalog",
                SectionName: "Circulation",
                TotalCopies: 1,
                AvailableCopies: 1,
                ReturnPendingCopies: 0,
                ShelfOrRemarks: "Scanner test copy")
        ];
    }
}