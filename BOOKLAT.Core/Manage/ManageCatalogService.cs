#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BOOKLAT.Database;
using BOOKLAT.Models;
using Microsoft.EntityFrameworkCore;

namespace BOOKLAT.Core.Manage
{
    public sealed record ManageCatalogItem(
        string Id,
        bool IsThesis,
        string Title,
        string AuthorOrResearchers,
        string Identifier,
        string CategoryCode,
        string SectionName,
        string AcquisitionSource,
        string AccessionNumber,
        int AvailableCopies,
        int TotalCopies,
        int QueueCount,
        string Publisher,
        int YearPublished,
        int Pages,
        decimal Cost,
        string Synopsis,
        string Remarks,
        string? FileLink,
        string Status,
        bool IsActive,
        string AccessionNumbers = "",
        DateTime? DateReceived = null,
        string CallNumber = "",
        string Edition = "",
        int Volumes = 0,
        int ReturnPendingCopies = 0,
        int BorrowedCopies = 0,
        int BorrowRequestPendingCopies = 0);

    public sealed record ManageBookCommand(
        string Title,
        string Author,
        string Isbn,
        string CategoryCode,
        string SectionName,
        string AcquisitionSource,
        string AccessionNumber,
        int AvailableCopies,
        int TotalCopies,
        string Publisher,
        int YearPublished,
        int Pages,
        decimal Cost,
        string Synopsis,
        string Remarks,
        string Status,
        DateTime? DateReceived = null,
        string CallNumber = "",
        string Edition = "",
        int Volumes = 0);

    public sealed record ManageThesisCommand(
        string Title,
        string AbstractText,
        string? FileLink,
        bool IsActive = true);

    public sealed class ManageCatalogService
    {
        private readonly Func<BooklatDbContext> _contextFactory;

        public ManageCatalogService()
            : this(() => new BooklatDbContext())
        {
        }

        public ManageCatalogService(Func<BooklatDbContext> contextFactory)
        {
            _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
        }

        public async Task<IReadOnlyList<ManageCatalogItem>> GetCatalogAsync(CancellationToken cancellationToken = default)
        {
            await using BooklatDbContext db = _contextFactory();
            var books = await db.BookMasters
                .AsNoTracking()
                .Where(book => book.IsActive && book.DeletedByStaffId == null)
                .OrderBy(book => book.Title)
                .Select(book => new
                {
                    book.Isbn,
                    book.Title,
                    book.Author,
                    book.CategoryCode,
                    book.Publisher,
                    book.YearPublished,
                    book.Pages,
                    book.Synopsis,
                    book.DateReceived,
                    book.CallNumber,
                    book.Edition,
                    book.Volumes,
                    Copies = book.Copies.Select(copy => new
                    {
                        copy.AccessionNumber,
                        copy.Status,
                        copy.AcquisitionSource,
                        copy.Cost,
                        copy.Remarks,
                        SectionName = copy.Section != null ? copy.Section.SectionName : "Circulation"
                    }).ToList(),
                    QueueCount = book.BorrowQueues.Count()
                })
                .ToListAsync(cancellationToken);

            var result = new List<ManageCatalogItem>(books.Count);
            foreach (var book in books)
            {
                var availableCopies = book.Copies.Count(copy =>
                    string.Equals(copy.Status, BookCopyStatuses.Available, StringComparison.OrdinalIgnoreCase));
                var returnPendingCopies = book.Copies.Count(copy =>
                    string.Equals(copy.Status, BookCopyStatuses.ReturnPending, StringComparison.OrdinalIgnoreCase));
                var borrowedCopies = book.Copies.Count(copy =>
                    string.Equals(copy.Status, BookCopyStatuses.Borrowed, StringComparison.OrdinalIgnoreCase));
                var borrowRequestPendingCopies = book.Copies.Count(copy =>
                    string.Equals(copy.Status, BookCopyStatuses.BorrowRequestPending, StringComparison.OrdinalIgnoreCase));
                var firstCopy = book.Copies.FirstOrDefault();
                result.Add(new ManageCatalogItem(
                    book.Isbn,
                    false,
                    book.Title,
                    book.Author,
                    book.Isbn,
                    book.CategoryCode,
                    firstCopy?.SectionName ?? "Circulation",
                    firstCopy?.AcquisitionSource ?? "Purchase",
                    firstCopy?.AccessionNumber ?? string.Empty,
                    availableCopies,
                    book.Copies.Count,
                    book.QueueCount,
                    book.Publisher,
                    book.YearPublished,
                    book.Pages,
                    firstCopy?.Cost ?? 0m,
                    book.Synopsis,
                    firstCopy?.Remarks ?? string.Empty,
                    null,
                    availableCopies > 0 ? "Available" : "Unavailable",
                    true,
                    string.Join(", ", book.Copies
                        .OrderBy(copy => copy.AccessionNumber)
                        .Select(copy => copy.AccessionNumber)),
                    book.DateReceived,
                    book.CallNumber,
                    book.Edition,
                    book.Volumes,
                    returnPendingCopies,
                    borrowedCopies,
                    borrowRequestPendingCopies));
            }

            var theses = await db.Theses
                .AsNoTracking()
                .Where(thesis => thesis.IsActive && thesis.DeletedByStaffId == null)
                .OrderBy(thesis => thesis.Title)
                .Select(thesis => new
                {
                    thesis.Id,
                    thesis.Title,
                    thesis.Abstract,
                    thesis.FileLink
                })
                .ToListAsync(cancellationToken);

            result.AddRange(theses.Select(thesis => new ManageCatalogItem(
                thesis.Id.ToString(),
                true,
                thesis.Title,
                string.Empty,
                $"THS-{thesis.Id:D4}",
                "THESIS",
                "Thesis Archive",
                string.Empty,
                string.Empty,
                0,
                0,
                0,
                string.Empty,
                0,
                0,
                0m,
                thesis.Abstract,
                string.Empty,
                thesis.FileLink,
                "Archive only",
                true)));

            return result;
        }

        public async Task AddBookAsync(ManageBookCommand command, int staffId, CancellationToken cancellationToken = default)
        {
            ValidateBook(command);
            await using BooklatDbContext db = _contextFactory();
            await RequireActiveStaffAsync(db, staffId, cancellationToken);

            string isbn = IsbnFormatter.NormalizeForStorage(command.Isbn);
            string compactIsbn = IsbnFormatter.GetCompactKey(isbn);
            if (await db.BookMasters.AnyAsync(book =>
                    book.Isbn == isbn || book.Isbn.Replace("-", "").Replace(" ", "") == compactIsbn,
                    cancellationToken))
                throw new InvalidOperationException("A book with this ISBN already exists.");

            string categoryCode = await ResolveCategoryCodeAsync(db, command.CategoryCode, cancellationToken);
            Section section = await GetOrCreateSectionAsync(db, command.SectionName, cancellationToken);
            string baseAccession = command.AccessionNumber.Trim();
            var accessionNumbers = Enumerable.Range(0, command.TotalCopies)
                .Select(index => index == 0 ? baseAccession : $"{baseAccession}-{index + 1:D3}")
                .ToArray();
            if (await db.BookCopies.AnyAsync(copy => accessionNumbers.Contains(copy.AccessionNumber), cancellationToken))
                throw new InvalidOperationException("One or more generated accession numbers already exist. Change the accession number and try again.");

            string status = command.Status.Trim();
            bool archived = string.Equals(status, "Archived", StringComparison.OrdinalIgnoreCase);
            BookMaster master = new()
            {
                Isbn = isbn,
                CategoryCode = categoryCode,
                AddedByStaffId = staffId,
                IsActive = !archived,
                Title = command.Title.Trim(),
                Author = command.Author.Trim(),
                Synopsis = command.Synopsis.Trim(),
                Publisher = command.Publisher.Trim(),
                YearPublished = command.YearPublished,
                Pages = command.Pages,
                DateReceived = command.DateReceived?.Date,
                CallNumber = command.CallNumber.Trim(),
                Edition = command.Edition.Trim(),
                Volumes = command.Volumes
            };
            db.BookMasters.Add(master);

            for (int index = 0; index < command.TotalCopies; index++)
            {
                string copyStatus = archived
                    ? BookCopyStatuses.Archived
                    : string.Equals(status, "Available", StringComparison.OrdinalIgnoreCase)
                        ? index < command.AvailableCopies ? BookCopyStatuses.Available : "Unavailable"
                        : status;
                db.BookCopies.Add(new BookCopy
                {
                    AccessionNumber = accessionNumbers[index],
                    Isbn = isbn,
                    SectionId = section.Id,
                    Status = copyStatus,
                    AcquisitionSource = command.AcquisitionSource.Trim(),
                    Cost = command.Cost,
                    Remarks = command.Remarks.Trim()
                });
            }

            await db.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateBookAsync(string isbn, ManageBookCommand command, int staffId, CancellationToken cancellationToken = default)
        {
            ValidateBook(command);
            await using BooklatDbContext db = _contextFactory();
            await RequireActiveStaffAsync(db, staffId, cancellationToken);
            string compactIsbn = IsbnFormatter.GetCompactKey(isbn);
            BookMaster book = await db.BookMasters.FirstOrDefaultAsync(
                candidate => (candidate.Isbn == isbn || candidate.Isbn.Replace("-", "").Replace(" ", "") == compactIsbn) &&
                    candidate.IsActive && candidate.DeletedByStaffId == null,
                cancellationToken)
                ?? throw new InvalidOperationException("Book not found in the active catalog.");

            book.CategoryCode = await ResolveCategoryCodeAsync(db, command.CategoryCode, cancellationToken);
            book.Title = command.Title.Trim();
            book.Author = command.Author.Trim();
            book.Synopsis = command.Synopsis.Trim();
            book.Publisher = command.Publisher.Trim();
            book.YearPublished = command.YearPublished;
            book.Pages = command.Pages;
            book.DateReceived = command.DateReceived?.Date;
            book.CallNumber = command.CallNumber.Trim();
            book.Edition = command.Edition.Trim();
            book.Volumes = command.Volumes;
            await db.SaveChangesAsync(cancellationToken);
        }

        public async Task AddThesisAsync(ManageThesisCommand command, int staffId, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(command.Title))
                throw new ArgumentException("Thesis title is required.", nameof(command));

            await using BooklatDbContext db = _contextFactory();
            await RequireActiveStaffAsync(db, staffId, cancellationToken);
            db.Theses.Add(new Thesis
            {
                Title = command.Title.Trim(),
                Abstract = command.AbstractText?.Trim() ?? string.Empty,
                FileLink = command.FileLink?.Trim() ?? string.Empty,
                AddedByStaffId = staffId,
                IsActive = command.IsActive
            });
            await db.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateThesisAsync(int thesisId, ManageThesisCommand command, int staffId, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(command.Title))
                throw new ArgumentException("Thesis title is required.", nameof(command));

            await using BooklatDbContext db = _contextFactory();
            await RequireActiveStaffAsync(db, staffId, cancellationToken);
            Thesis thesis = await db.Theses.FirstOrDefaultAsync(item => item.Id == thesisId, cancellationToken)
                ?? throw new InvalidOperationException("Thesis not found in the archive.");
            thesis.Title = command.Title.Trim();
            thesis.Abstract = command.AbstractText?.Trim() ?? string.Empty;
            thesis.FileLink = command.FileLink?.Trim() ?? string.Empty;
            thesis.IsActive = command.IsActive;
            thesis.DeletedByStaffId = command.IsActive ? null : staffId;
            await db.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteBookAsync(string title, string isbn, int staffId, CancellationToken cancellationToken = default)
        {
            await using BooklatDbContext db = _contextFactory();
            await RequireActiveStaffAsync(db, staffId, cancellationToken);

            string normalizedIsbn = isbn?.Trim() ?? string.Empty;
            string compactIsbn = IsbnFormatter.GetCompactKey(normalizedIsbn);
            string normalizedTitle = title?.Trim() ?? string.Empty;
            BookMaster? book;
            if (!string.IsNullOrEmpty(normalizedIsbn))
            {
                book = await db.BookMasters.FirstOrDefaultAsync(
                    candidate => (candidate.Isbn == normalizedIsbn || candidate.Isbn.Replace("-", "").Replace(" ", "") == compactIsbn) && candidate.IsActive,
                    cancellationToken);
            }
            else if (!string.IsNullOrEmpty(normalizedTitle))
            {
                book = await db.BookMasters.FirstOrDefaultAsync(
                    candidate => candidate.Title == normalizedTitle && candidate.IsActive,
                    cancellationToken);
                if (book is null)
                {
                    List<BookMaster> titleMatches = await db.BookMasters
                        .Where(candidate => candidate.Title.Contains(normalizedTitle) && candidate.IsActive)
                        .Take(2)
                        .ToListAsync(cancellationToken);
                    if (titleMatches.Count > 1)
                        throw new InvalidOperationException("More than one book matches that title. Enter its ISBN to identify the exact record.");
                    book = titleMatches.SingleOrDefault();
                }
            }
            else
            {
                throw new ArgumentException("Enter a title or ISBN to locate the book.");
            }
            if (book is null) throw new InvalidOperationException("Book not found in the active catalog.");

            book.IsActive = false;
            book.DeletedByStaffId = staffId;
            List<BookCopy> availableCopies = await db.BookCopies
                .Where(copy => copy.Isbn == book.Isbn && copy.Status == BookCopyStatuses.Available)
                .ToListAsync(cancellationToken);
            foreach (BookCopy copy in availableCopies) copy.Status = BookCopyStatuses.Archived;
            await db.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteThesisAsync(string title, string code, int staffId, CancellationToken cancellationToken = default)
        {
            await using BooklatDbContext db = _contextFactory();
            await RequireActiveStaffAsync(db, staffId, cancellationToken);

            Thesis? thesis = null;
            string normalizedCode = code?.Trim() ?? string.Empty;
            if (normalizedCode.StartsWith("THS-", StringComparison.OrdinalIgnoreCase) &&
                int.TryParse(normalizedCode.AsSpan(4), out int thesisId))
            {
                thesis = await db.Theses.FirstOrDefaultAsync(candidate => candidate.Id == thesisId && candidate.IsActive, cancellationToken);
            }

            string normalizedTitle = title?.Trim() ?? string.Empty;
            if (thesis is null && normalizedTitle.Length > 0)
            {
                thesis = await db.Theses.FirstOrDefaultAsync(
                    candidate => candidate.Title == normalizedTitle && candidate.IsActive,
                    cancellationToken);
                if (thesis is null)
                {
                    List<Thesis> titleMatches = await db.Theses
                        .Where(candidate => candidate.Title.Contains(normalizedTitle) && candidate.IsActive)
                        .Take(2)
                        .ToListAsync(cancellationToken);
                    if (titleMatches.Count > 1)
                        throw new InvalidOperationException("More than one thesis matches that title. Enter its archive code to identify the exact record.");
                    thesis = titleMatches.SingleOrDefault();
                }
            }
            if (thesis is null) throw new InvalidOperationException("Thesis not found in the active archive.");

            thesis.IsActive = false;
            thesis.DeletedByStaffId = staffId;
            await db.SaveChangesAsync(cancellationToken);
        }

        private static async Task RequireActiveStaffAsync(BooklatDbContext db, int staffId, CancellationToken cancellationToken)
        {
            if (!await db.Staffs.AnyAsync(staff => staff.Id == staffId && staff.IsActive, cancellationToken))
                throw new InvalidOperationException("The signed-in staff account is not present or active in the database. No catalog changes were saved.");
        }

        private static async Task<string> ResolveCategoryCodeAsync(BooklatDbContext db, string input, CancellationToken cancellationToken)
        {
            string normalized = new string((input ?? string.Empty).Trim().ToUpperInvariant().TakeWhile(char.IsLetter).ToArray());
            if (normalized.Length == 0) normalized = "GEN";

            List<Category> categories = await db.Categories.ToListAsync(cancellationToken);
            Category? existing = categories
                .Where(category => normalized.StartsWith(category.Id, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(category => category.Id.Length)
                .FirstOrDefault();
            if (existing is not null) return existing.Id;

            string newId = normalized.Length > 2 ? normalized[..2] : normalized;
            Category? same = categories.FirstOrDefault(category => string.Equals(category.Id, newId, StringComparison.OrdinalIgnoreCase));
            if (same is not null) return same.Id;
            db.Categories.Add(new Category { Id = newId, CategoryName = newId });
            return newId;
        }

        private static async Task<Section> GetOrCreateSectionAsync(BooklatDbContext db, string sectionName, CancellationToken cancellationToken)
        {
            string normalized = string.IsNullOrWhiteSpace(sectionName) ? "Circulation" : sectionName.Trim();
            Section? section = await db.Sections.FirstOrDefaultAsync(candidate => candidate.SectionName == normalized, cancellationToken);
            if (section is not null) return section;
            section = new Section { SectionName = normalized };
            db.Sections.Add(section);
            return section;
        }

        private static void ValidateBook(ManageBookCommand command)
        {
            if (string.IsNullOrWhiteSpace(command.Title) || string.IsNullOrWhiteSpace(command.Author) ||
                string.IsNullOrWhiteSpace(command.Isbn) || string.IsNullOrWhiteSpace(command.AccessionNumber))
                throw new ArgumentException("Title, author, ISBN, and accession number are required.", nameof(command));
            if (!IsbnFormatter.IsValidStandardIsbn(command.Isbn))
                throw new ArgumentException("Enter a valid ISBN-10 or ISBN-13, including its correct check digit. ISBN-10 may end with X.", nameof(command));
            if (command.TotalCopies < 1 || command.AvailableCopies < 0 || command.AvailableCopies > command.TotalCopies)
                throw new ArgumentOutOfRangeException(nameof(command), "Copy counts must be valid and available copies cannot exceed total copies.");
            if (command.Pages < 1 || command.YearPublished < 1 || command.Cost < 0)
                throw new ArgumentOutOfRangeException(nameof(command), "Publication year, page count, and cost must be valid.");
        }
    }
}
