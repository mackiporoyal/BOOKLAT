#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BOOKLAT.Database;
using BOOKLAT.Models;
using Microsoft.EntityFrameworkCore;

namespace BOOKLAT.Core.Dashboard
{
    public sealed record MostBorrowedTitleDto(
        string Isbn,
        string Title,
        string Subtitle,
        int LoanCount);

    public sealed record RecentBookDto(
        string Isbn,
        string Title,
        string SectionName);

    public sealed record DashboardSnapshot(
        int TotalBooks,
        int CurrentlyBorrowed,
        int AvailableTheses,
        int TotalUsers,
        IReadOnlyList<MostBorrowedTitleDto> MostBorrowedTitles,
        IReadOnlyList<RecentBookDto> RecentBooks);

    public sealed class DashboardStatisticsService
    {
        private readonly Func<BooklatDbContext> _contextFactory;

        public DashboardStatisticsService()
            : this(() => new BooklatDbContext())
        {
        }

        public DashboardStatisticsService(Func<BooklatDbContext> contextFactory)
        {
            _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
        }

        public async Task<DashboardSnapshot> GetDashboardSnapshotAsync(CancellationToken ct = default)
        {
            await using BooklatDbContext db = _contextFactory();

            int totalBooks = await db.BookCopies.AsNoTracking().CountAsync(ct);

            int currentlyBorrowed = await db.BorrowTransactions
                .AsNoTracking()
                .CountAsync(t =>
                    t.Status == BorrowTransactionStatuses.Active ||
                    t.Status == BorrowTransactionStatuses.Overdue ||
                    t.Status == BorrowTransactionStatuses.ReturnPending, ct);

            int availableTheses = await db.Theses
                .AsNoTracking()
                .CountAsync(t => t.IsActive && t.DeletedByStaffId == null, ct);

            int totalUsers = await db.Borrowers
                .AsNoTracking()
                .CountAsync(b => b.IsActive, ct);

            // Use a Dictionary to tally how many times each ISBN has been borrowed (fast key lookup).
            var loansByIsbn = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            var transactionCounts = await db.BorrowTransactions
                .AsNoTracking()
                .Where(t => t.BookCopy != null && !string.IsNullOrWhiteSpace(t.BookCopy.Isbn))
                .GroupBy(t => t.BookCopy!.Isbn)
                .Select(g => new { Isbn = g.Key, Count = g.Count() })
                .ToListAsync(ct);

            foreach (var row in transactionCounts)
            {
                loansByIsbn[row.Isbn] = loansByIsbn.GetValueOrDefault(row.Isbn) + row.Count;
            }

            var books = await db.BookMasters
                .AsNoTracking()
                .Where(b => b.IsActive && b.DeletedByStaffId == null)
                .Select(b => new
                {
                    b.Isbn,
                    b.Title,
                    b.Author,
                    b.CreatedAt,
                    SectionName = b.Copies
                        .Select(c => c.Section != null ? c.Section.SectionName : null)
                        .FirstOrDefault() ?? "Circulation"
                })
                .ToListAsync(ct);

            // Bounded Min-Heap (PriorityQueue) for Top-K (K = 5) in O(N log K)
            const int topK = 5;
            var topHeap = new PriorityQueue<MostBorrowedTitleDto, int>();

            foreach (var book in books)
            {
                int count = loansByIsbn.GetValueOrDefault(book.Isbn);
                var dto = new MostBorrowedTitleDto(
                    book.Isbn,
                    book.Title,
                    $"{book.Author} • {book.SectionName}",
                    count);

                topHeap.Enqueue(dto, count);
                if (topHeap.Count > topK)
                {
                    topHeap.Dequeue();
                }
            }

            var mostBorrowed = new List<MostBorrowedTitleDto>(topHeap.Count);
            while (topHeap.Count > 0)
            {
                mostBorrowed.Add(topHeap.Dequeue());
            }
            mostBorrowed.Reverse();

            var recentBooks = books
                .OrderByDescending(b => b.CreatedAt)
                .Take(3)
                .Select(b => new RecentBookDto(b.Isbn, b.Title, b.SectionName))
                .ToList();

            return new DashboardSnapshot(
                totalBooks,
                currentlyBorrowed,
                availableTheses,
                totalUsers,
                mostBorrowed,
                recentBooks);
        }
    }
}