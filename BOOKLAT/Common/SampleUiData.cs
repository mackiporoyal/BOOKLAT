#nullable enable
using BOOKLAT;
using System.Collections.Generic;

namespace BOOKLAT.UI.Common
{
    public static class SampleUiData
    {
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