#nullable enable
using BOOKLAT;
using System.Collections.Generic;

namespace BOOKLAT.UI.Common
{
    public sealed record ThesisDisplayItem(
        string Id,
        string ArchiveCode,
        string Title,
        string Researchers,
        int Year,
        string SectionName,
        string AbstractText,
        string? FileLink,
        string Status = "Available",
        bool IsActive = true);

    public sealed record CatalogItemRecord
    {
        public string Id { get; init; } = string.Empty;
        public string Identifier { get; init; } = string.Empty;
        public string ItemType { get; init; } = "Book";
        public string Title { get; init; } = string.Empty;
        public string Author { get; init; } = string.Empty;
        public string AuthorOrResearchers { get; init; } = string.Empty;
        public string CallNumber { get; init; } = string.Empty;
        public string Isbn { get; init; } = string.Empty;
        public string AccessionNumber { get; init; } = string.Empty;
        public string CategoryCode { get; init; } = string.Empty;
        public string Section { get; init; } = "Circulation";
        public string SectionOrDept { get; init; } = "Circulation";
        public string AcquisitionSource { get; init; } = "Purchase";
        public decimal Cost { get; init; }
        public string Publisher { get; init; } = string.Empty;
        public string Edition { get; init; } = string.Empty;
        public string Volume { get; init; } = string.Empty;
        public int Pages { get; init; }
        public int Year { get; init; }
        public int TotalCopies { get; init; } = 1;
        public int AvailableCopies { get; init; } = 1;
        public int CopiesCount { get; init; } = 1;
        public int QueueCount { get; init; }
        public string CopiesOrYear { get; init; } = string.Empty;
        public string Status { get; init; } = "Available";
        public string Remarks { get; init; } = string.Empty;
        public string Synopsis { get; init; } = string.Empty;
        public string SynopsisOrAbstract { get; init; } = string.Empty;
        public string FileLink { get; init; } = string.Empty;
        public bool IsActive { get; init; } = true;
    }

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

        // Placeholder active queue count per ISBN (set > 0 to mark book as Unavailable)
        private static readonly Dictionary<string, int> QueueCountsByIsbn = new()
        {
            ["978-0-00-000001-0"] = 0,
            ["978-0-13-235088-4"] = 3, // Active queue -> Unavailable even if a copy exists
            ["978-1-25-967651-2"] = 0, // 0/4 available -> Unavailable
            ["978-9-71-000042-1"] = 0,
            ["979-8-21-848244-2"] = 0
        };

        public static int GetQueueCount(string? isbn)
        {
            if (string.IsNullOrWhiteSpace(isbn))
                return 0;

            return QueueCountsByIsbn.TryGetValue(isbn.Trim(), out int count) ? count : 0;
        }

        public static string GetCopiesRatioText(BookDisplayItem book) =>
            $"{book.AvailableCopies}/{book.TotalCopies}";

        public static string GetEffectiveAvailability(BookDisplayItem book)
        {
            int queueCount = GetQueueCount(book.Isbn);
            if (book.AvailableCopies <= 0 || queueCount > 0)
                return "Unavailable";

            return "Available";
        }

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
                TotalCopies: 4,
                AvailableCopies: 2,
                ReturnPendingCopies: 1,
                ShelfOrRemarks: "Shelf A-01 (2/4 available)"),

            new(
                Isbn: "978-0-13-235088-4",
                Title: "Clean Code",
                Author: "Robert C. Martin",
                SectionName: "Circulation",
                TotalCopies: 4,
                AvailableCopies: 1,
                ReturnPendingCopies: 0,
                ShelfOrRemarks: "Shelf B-04 (Queue active: 3 waiting)"),

            new(
                Isbn: "978-1-25-967651-2",
                Title: "Discrete Mathematics",
                Author: "Kenneth H. Rosen",
                SectionName: "Reserved",
                TotalCopies: 4,
                AvailableCopies: 0,
                ReturnPendingCopies: 1,
                ShelfOrRemarks: "0/4 available (Overdue return submitted at desk)"),

            new(
                Isbn: "978-9-71-000042-1",
                Title: "Kasaysayan ng Pilipinas",
                Author: "Filipiniana Editorial",
                SectionName: "Filipiniana",
                TotalCopies: 3,
                AvailableCopies: 2,
                ReturnPendingCopies: 0,
                ShelfOrRemarks: "Filipiniana shelf F-02 (2/3 available)"),

            new(
                Isbn: "979-8-21-848244-2",
                Title: "Sample ISBN Edition",
                Author: "STI Library Catalog",
                SectionName: "Circulation",
                TotalCopies: 2,
                AvailableCopies: 2,
                ReturnPendingCopies: 0,
                ShelfOrRemarks: "Scanner test copy (2/2 available)")
        ];

        public static IReadOnlyList<ThesisDisplayItem> GetCatalogTheses() =>
        [
            new(
                Id: "TH-001",
                ArchiveCode: "THS-2026-001",
                Title: "Smart Campus Attendance Using QR & Face Verification",
                Researchers: "M. Santos, R. Cruz, J. Mendoza",
                Year: 2026,
                SectionName: "Filipiniana",
                AbstractText: "Automated campus attendance system combining QR scanning and facial verification with real-time reporting.",
                FileLink: "thesis_2026_001.pdf",
                Status: "Available",
                IsActive: true),

            new(
                Id: "TH-002",
                ArchiveCode: "THS-2025-018",
                Title: "Inventory Forecasting for Academic Bookstores Using Time-Series Models",
                Researchers: "A. Villanueva, K. Reyes",
                Year: 2025,
                SectionName: "Reference",
                AbstractText: "Evaluates seasonal demand forecasting models to reduce stockouts and overstock across semester cycles.",
                FileLink: "thesis_2025_018.pdf",
                Status: "Available",
                IsActive: true),

            new(
                Id: "TH-003",
                ArchiveCode: "THS-2024-009",
                Title: "Digital Archiving Workflow for Senior High School Research Papers",
                Researchers: "D. Navarro, L. Bautista",
                Year: 2024,
                SectionName: "Filipiniana",
                AbstractText: "Proposes metadata standards, indexing rules, and search workflows for institutional thesis archives.",
                FileLink: "thesis_2024_009.pdf",
                Status: "Available",
                IsActive: true)
        ];

        public static IReadOnlyList<CatalogItemRecord> GetCatalogItems() =>
        [
            new CatalogItemRecord
            {
                Id = "978-0-00-000001-0",
                Identifier = "978-0-00-000001-0",
                ItemType = "Book",
                Title = "Physics for Scientists",
                Author = "Author Name",
                AuthorOrResearchers = "Author Name",
                CallNumber = "QC 21.2",
                Isbn = "978-0-00-000001-0",
                AccessionNumber = "ACC-001",
                CategoryCode = "QC",
                Section = "Circulation",
                SectionOrDept = "Circulation",
                AcquisitionSource = "Purchase",
                Year = 2024,
                TotalCopies = 4,
                AvailableCopies = 2,
                CopiesCount = 4,
                QueueCount = 0,
                CopiesOrYear = "2/4",
                Status = "Available",
                Remarks = "Shelf A-01",
                Synopsis = SynopsesByIsbn["978-0-00-000001-0"],
                SynopsisOrAbstract = SynopsesByIsbn["978-0-00-000001-0"],
                IsActive = true
            },
            new CatalogItemRecord
            {
                Id = "978-0-13-235088-4",
                Identifier = "978-0-13-235088-4",
                ItemType = "Book",
                Title = "Clean Code",
                Author = "Robert C. Martin",
                AuthorOrResearchers = "Robert C. Martin",
                CallNumber = "QA 76.73",
                Isbn = "978-0-13-235088-4",
                AccessionNumber = "ACC-002",
                CategoryCode = "QA",
                Section = "Circulation",
                SectionOrDept = "Circulation",
                AcquisitionSource = "Purchase",
                Year = 2008,
                TotalCopies = 4,
                AvailableCopies = 1,
                CopiesCount = 4,
                QueueCount = 3,
                CopiesOrYear = "1/4",
                Status = "Unavailable",
                Remarks = "Shelf B-04",
                Synopsis = SynopsesByIsbn["978-0-13-235088-4"],
                SynopsisOrAbstract = SynopsesByIsbn["978-0-13-235088-4"],
                IsActive = true
            },
            new CatalogItemRecord
            {
                Id = "978-1-25-967651-2",
                Identifier = "978-1-25-967651-2",
                ItemType = "Book",
                Title = "Discrete Mathematics",
                Author = "Kenneth H. Rosen",
                AuthorOrResearchers = "Kenneth H. Rosen",
                CallNumber = "QA 39.3",
                Isbn = "978-1-25-967651-2",
                AccessionNumber = "ACC-003",
                CategoryCode = "QA",
                Section = "Reserved",
                SectionOrDept = "Reserved",
                AcquisitionSource = "Purchase",
                Year = 2019,
                TotalCopies = 4,
                AvailableCopies = 0,
                CopiesCount = 4,
                QueueCount = 0,
                CopiesOrYear = "0/4",
                Status = "Unavailable",
                Remarks = "Reserved shelf",
                Synopsis = SynopsesByIsbn["978-1-25-967651-2"],
                SynopsisOrAbstract = SynopsesByIsbn["978-1-25-967651-2"],
                IsActive = true
            },
            new CatalogItemRecord
            {
                Id = "978-9-71-000042-1",
                Identifier = "978-9-71-000042-1",
                ItemType = "Book",
                Title = "Kasaysayan ng Pilipinas",
                Author = "Filipiniana Editorial",
                AuthorOrResearchers = "Filipiniana Editorial",
                CallNumber = "Fi DS 668",
                Isbn = "978-9-71-000042-1",
                AccessionNumber = "ACC-004",
                CategoryCode = "DS",
                Section = "Filipiniana",
                SectionOrDept = "Filipiniana",
                AcquisitionSource = "Donation",
                Year = 2022,
                TotalCopies = 3,
                AvailableCopies = 2,
                CopiesCount = 3,
                QueueCount = 0,
                CopiesOrYear = "2/3",
                Status = "Available",
                Remarks = "Filipiniana F-02",
                Synopsis = SynopsesByIsbn["978-9-71-000042-1"],
                SynopsisOrAbstract = SynopsesByIsbn["978-9-71-000042-1"],
                IsActive = true
            },
            new CatalogItemRecord
            {
                Id = "979-8-21-848244-2",
                Identifier = "979-8-21-848244-2",
                ItemType = "Book",
                Title = "Sample ISBN Edition",
                Author = "STI Library Catalog",
                AuthorOrResearchers = "STI Library Catalog",
                CallNumber = "QA 76.76",
                Isbn = "979-8-21-848244-2",
                AccessionNumber = "ACC-005",
                CategoryCode = "QA",
                Section = "Circulation",
                SectionOrDept = "Circulation",
                AcquisitionSource = "Purchase",
                Year = 2026,
                TotalCopies = 2,
                AvailableCopies = 2,
                CopiesCount = 2,
                QueueCount = 0,
                CopiesOrYear = "2/2",
                Status = "Available",
                Remarks = "Scanner test copy",
                Synopsis = SynopsesByIsbn["979-8-21-848244-2"],
                SynopsisOrAbstract = SynopsesByIsbn["979-8-21-848244-2"],
                IsActive = true
            },
            new CatalogItemRecord
            {
                Id = "TH-001",
                Identifier = "THS-2026-001",
                ItemType = "Thesis",
                Title = "Smart Campus Attendance Using QR & Face Verification",
                Author = "M. Santos, R. Cruz, J. Mendoza",
                AuthorOrResearchers = "M. Santos, R. Cruz, J. Mendoza",
                CallNumber = "THS-2026-001",
                Section = "Filipiniana",
                SectionOrDept = "BSCS",
                Year = 2026,
                TotalCopies = 1,
                AvailableCopies = 1,
                CopiesCount = 1,
                QueueCount = 0,
                CopiesOrYear = "2026",
                Status = "Available",
                Synopsis = "Automated campus attendance system combining QR scanning and facial verification with real-time reporting.",
                SynopsisOrAbstract = "Automated campus attendance system combining QR scanning and facial verification with real-time reporting.",
                FileLink = "thesis_2026_001.pdf",
                IsActive = true
            }
        ];
    }
}