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
    public sealed record ManageReportBook(
        string Isbn,
        string Title,
        string Author,
        string Section,
        int AvailableCopies,
        int TotalCopies,
        int QueueCount,
        int BorrowCount,
        DateTime? DateReceived,
        string CallNumber,
        string Edition,
        int Volumes,
        int BorrowedCopies,
        int ReturnPendingCopies,
        int BorrowRequestPendingCopies,
        string BorrowRequestStatus)
    {
        public string AvailabilityStatus => AvailableCopies > 0
            ? BorrowRequestPendingCopies > 0 || ReturnPendingCopies > 0
                ? "Available · Requests pending"
                : "Available — request to borrow"
            : ReturnPendingCopies > 0
                ? "Return request pending"
                : BorrowRequestPendingCopies > 0
                    ? "Borrow request pending"
                    : BorrowedCopies > 0
                        ? "Currently borrowed"
                        : QueueCount > 0 ? "Queue active" : "Unavailable";
    }

    public sealed record ManageReportSnapshot(
        DateTime RangeStart,
        DateTime RangeEndExclusive,
        int TotalTitles,
        int TotalCopies,
        int AvailableCopies,
        int ReturnPendingCopies,
        int ActiveQueueEntries,
        string MostBorrowedTitle,
        IReadOnlyList<ManageReportBook> Books);

    public sealed class ManageReportsService
    {
        private readonly Func<BooklatDbContext> _contextFactory;

        public ManageReportsService()
            : this(() => new BooklatDbContext())
        {
        }

        public ManageReportsService(Func<BooklatDbContext> contextFactory)
        {
            _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
        }

        public async Task<ManageReportSnapshot> GetReportAsync(
            string period,
            DateTime referenceDate,
            string section,
            CancellationToken cancellationToken = default,
            DateTime? customStartDate = null,
            DateTime? customEndDate = null)
        {
            if (string.Equals(period, "Custom", StringComparison.OrdinalIgnoreCase) &&
                (!customStartDate.HasValue || !customEndDate.HasValue || customStartDate.Value.Date > customEndDate.Value.Date))
                throw new ArgumentException("A valid custom start and end date are required.");

            DateTime rangeStart = string.Equals(period, "Custom", StringComparison.OrdinalIgnoreCase)
                ? customStartDate!.Value.Date
                : period switch
            {
                "Weekly" => referenceDate.Date.AddDays(-6),
                "Monthly" => new DateTime(referenceDate.Year, referenceDate.Month, 1),
                "Yearly" => new DateTime(referenceDate.Year, 1, 1),
                _ => referenceDate.Date
            };
            DateTime rangeEnd = string.Equals(period, "Custom", StringComparison.OrdinalIgnoreCase)
                ? customEndDate!.Value.Date.AddDays(1)
                : period switch
                {
                    "Weekly" => referenceDate.Date.AddDays(1),
                    "Monthly" => rangeStart.AddMonths(1),
                    "Yearly" => rangeStart.AddYears(1),
                    _ => rangeStart.AddDays(1)
                };

            await using BooklatDbContext db = _contextFactory();
            var catalog = await db.BookMasters
                .AsNoTracking()
                .Where(book => book.IsActive && book.DeletedByStaffId == null)
                .Select(book => new
                {
                    book.Isbn,
                    book.Title,
                    book.Author,
                    book.DateReceived,
                    book.CallNumber,
                    book.Edition,
                    book.Volumes,
                    Copies = book.Copies.Select(copy => new
                    {
                        copy.Status,
                        Section = copy.Section != null ? copy.Section.SectionName : "Circulation"
                    }).ToList(),
                    QueueCount = book.BorrowQueues.Count(),
                    RequestStatuses = book.BorrowRequests.Select(request => new
                    {
                        request.Status,
                        Section = request.BookCopy.Section != null ? request.BookCopy.Section.SectionName : "Circulation"
                    }).ToList()
                })
                .OrderBy(book => book.Title)
                .ToListAsync(cancellationToken);

            var filteredCatalog = catalog
                .Select(book => new
                {
                    book.Isbn,
                    book.Title,
                    book.Author,
                    book.DateReceived,
                    book.CallNumber,
                    book.Edition,
                    book.Volumes,
                    Copies = book.Copies.Where(copy => string.Equals(section, "All Sections", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(copy.Section, section, StringComparison.OrdinalIgnoreCase)).ToList(),
                    book.QueueCount,
                    RequestStatuses = book.RequestStatuses.Where(request =>
                        string.Equals(section, "All Sections", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(request.Section, section, StringComparison.OrdinalIgnoreCase)).ToList()
                })
                .Where(book => string.Equals(section, "All Sections", StringComparison.OrdinalIgnoreCase) || book.Copies.Count > 0)
                .ToList();

            bool allSections = string.Equals(section, "All Sections", StringComparison.OrdinalIgnoreCase);
            var borrowCounts = await db.BorrowTransactions
                .AsNoTracking()
                .Where(transaction => transaction.BorrowedAt >= rangeStart && transaction.BorrowedAt < rangeEnd &&
                    transaction.BookCopy != null && transaction.BookCopy.BookMaster != null &&
                    transaction.BookCopy.BookMaster.IsActive && transaction.BookCopy.BookMaster.DeletedByStaffId == null &&
                    (allSections || (section == "Circulation" && transaction.BookCopy.Section == null) ||
                        transaction.BookCopy.Section != null && transaction.BookCopy.Section.SectionName == section))
                .GroupBy(transaction => transaction.BookCopy!.Isbn)
                .Select(group => new { Isbn = group.Key, Count = group.Count() })
                .ToListAsync(cancellationToken);
            Dictionary<string, int> countsByIsbn = borrowCounts.ToDictionary(item => item.Isbn, item => item.Count, StringComparer.OrdinalIgnoreCase);

            List<ManageReportBook> books = filteredCatalog.Select(book => new ManageReportBook(
                book.Isbn,
                book.Title,
                book.Author,
                book.Copies.FirstOrDefault()?.Section ?? "Circulation",
                book.Copies.Count(copy => copy.Status == BookCopyStatuses.Available),
                 book.Copies.Count,
                 book.QueueCount,
                 countsByIsbn.GetValueOrDefault(book.Isbn),
                 book.DateReceived,
                 book.CallNumber,
                 book.Edition,
                 book.Volumes,
                 book.Copies.Count(copy => copy.Status == BookCopyStatuses.Borrowed),
                 book.Copies.Count(copy => copy.Status == BookCopyStatuses.ReturnPending),
                 book.Copies.Count(copy => copy.Status == BookCopyStatuses.BorrowRequestPending),
                 FormatBorrowRequestStatus(book.RequestStatuses.Select(request => request.Status))))
                .ToList();

            int returnPending = filteredCatalog.Sum(book => book.Copies.Count(copy => copy.Status == BookCopyStatuses.ReturnPending));
            int queueCount = filteredCatalog.Sum(book => book.QueueCount);
            string mostBorrowed = books.OrderByDescending(book => book.BorrowCount).ThenBy(book => book.Title)
                .FirstOrDefault()?.Title ?? "—";

            return new ManageReportSnapshot(
                rangeStart,
                rangeEnd,
                books.Count,
                books.Sum(book => book.TotalCopies),
                books.Sum(book => book.AvailableCopies),
                returnPending,
                queueCount,
                mostBorrowed,
                books);
        }

        private static string FormatBorrowRequestStatus(IEnumerable<string> statuses)
        {
            var counts = statuses
                .GroupBy(status => status, StringComparer.OrdinalIgnoreCase)
                .OrderBy(group => group.Key, StringComparer.OrdinalIgnoreCase)
                .Select(group => $"{group.Key} ({group.Count()})")
                .ToList();
            return counts.Count == 0 ? "No requests" : string.Join("; ", counts);
        }
    }
}
