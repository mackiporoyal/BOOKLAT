using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BOOKLAT.Database;
using BOOKLAT.Models;
using Microsoft.EntityFrameworkCore;

namespace BOOKLAT.DataRetrieval
{
    public sealed record MostBorrowedBook(string Isbn, string Title, int BorrowCount);
    public sealed record CopyStatusCount(string Status, int Count);

    public sealed record EligibilityResult(
        string BorrowerId,
        Borrower? Borrower,
        bool IsEligible,
        string CreditStanding,
        int ActiveBorrowCount,
        int OverdueCount,
        int UnpaidFineCount,
        string[] Reasons);
    // Interface
    public interface ILibraryStatistics
    {
        Task<int> GetTotalBooksCountAsync(CancellationToken ct = default);
        Task<int> GetCurrentlyBorrowedCountAsync(CancellationToken ct = default);
        Task<int> GetAvailableThesisCountAsync(CancellationToken ct = default);
        Task<int> GetTotalUsersCountAsync(CancellationToken ct = default);
        Task<MostBorrowedBook[]> GetMostBorrowedBooksAsync(int top = 5, CancellationToken ct = default);
        Task<CopyStatusCount[]> GetCopyStatusBreakdownAsync(CancellationToken ct = default);
    }

    public interface IEligibilityCheck
    {
        // Borrower.Id is a string (e.g. "2026-00123"), so the key is a string, not an int. 
        Task<Borrower?> ValidateBorrowerAsync(string userId, CancellationToken ct = default);
        string GetCreditStanding(int? creditScore);
        Task<BorrowTransaction[]> GetActiveBorrowsAsync(string userId, CancellationToken ct = default);
        Task<EligibilityResult> CheckEligibilityAsync(string userId, CancellationToken ct = default);
    }
    // Statistics
    public class LibraryStatisticsService : ILibraryStatistics
    {
        private static readonly string[] OutOnLoanStatuses =
        {
            BorrowTransactionStatuses.Active,
            BorrowTransactionStatuses.Overdue,
            BorrowTransactionStatuses.ReturnPending
        };

        private readonly BooklatDbContext _db;

        public LibraryStatisticsService(BooklatDbContext db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
        }

        // FIX: previously counted every row, including Lost and Archived copies.
        public Task<int> GetTotalBooksCountAsync(CancellationToken ct = default) =>
            _db.BookCopies.AsNoTracking()
                .CountAsync(c => c.Status != BookCopyStatuses.Archived
                              && c.Status != BookCopyStatuses.Lost, ct);

        public Task<int> GetCurrentlyBorrowedCountAsync(CancellationToken ct = default) =>
            _db.BorrowTransactions.AsNoTracking()
                .CountAsync(t => OutOnLoanStatuses.Contains(t.Status), ct);

        public Task<int> GetAvailableThesisCountAsync(CancellationToken ct = default) =>
            _db.Theses.AsNoTracking()
                .CountAsync(t => t.IsActive && t.DeletedByStaffId == null, ct);

        public Task<int> GetTotalUsersCountAsync(CancellationToken ct = default) =>
            _db.Borrowers.AsNoTracking().CountAsync(b => b.IsActive, ct);

        // FIX: excludes Rejected requests and archived titles, returns the count, breaks ties by title.
        public Task<MostBorrowedBook[]> GetMostBorrowedBooksAsync(int top = 5, CancellationToken ct = default) =>
            _db.BorrowTransactions.AsNoTracking()
                .Where(t => t.Status != BorrowTransactionStatuses.Rejected
                         && t.BookCopy!.BookMaster!.IsActive)
                .GroupBy(t => new { t.BookCopy!.BookMaster!.Isbn, t.BookCopy.BookMaster.Title })
                .OrderByDescending(g => g.Count())
                .ThenBy(g => g.Key.Title)
                .Take(top)
                .Select(g => new MostBorrowedBook(g.Key.Isbn, g.Key.Title, g.Count()))
                .ToArrayAsync(ct);

        public Task<CopyStatusCount[]> GetCopyStatusBreakdownAsync(CancellationToken ct = default) =>
            _db.BookCopies.AsNoTracking()
                .GroupBy(c => c.Status)
                .OrderBy(g => g.Key)
                .Select(g => new CopyStatusCount(g.Key, g.Count()))
                .ToArrayAsync(ct);
    }
    // Eligibility
    public class EligibilityService : IEligibilityCheck
    {
        public const string GoodStanding = "Good Standing";
        public const string WarningStanding = "Warning / Limited";
        public const string RestrictedStanding = "Restricted";
        public const string UnratedStanding = "Unrated";

        private static readonly string[] OutOnLoanStatuses =
        {
            BorrowTransactionStatuses.Active,
            BorrowTransactionStatuses.Overdue,
            BorrowTransactionStatuses.ReturnPending
        };

        private static readonly string[] UnpaidFineStatuses = { "Unpaid", "Pending" };

        private readonly BooklatDbContext _db;

        public EligibilityService(BooklatDbContext db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
        }

        // FIX: was an int userId that got ToString()'d, but Borrower.Id is a string.
        public async Task<Borrower?> ValidateBorrowerAsync(string userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(userId)) return null;
            string id = userId.Trim();
            return await _db.Borrowers.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id, ct);
        }

        // FIX: CreditScore is nullable in the model.
        public string GetCreditStanding(int? creditScore)
        {
            if (creditScore is null) return UnratedStanding;
            if (creditScore >= 80) return GoodStanding;
            if (creditScore >= 50) return WarningStanding;
            return RestrictedStanding;
        }

        // FIX: loads the copy + title and orders by due date.
        public async Task<BorrowTransaction[]> GetActiveBorrowsAsync(string userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(userId)) return Array.Empty<BorrowTransaction>();
            string id = userId.Trim();

            return await _db.BorrowTransactions.AsNoTracking()
                .Include(t => t.BookCopy)
                    .ThenInclude(c => c!.BookMaster)
                .Where(t => t.BorrowerId == id && OutOnLoanStatuses.Contains(t.Status))
                .OrderBy(t => t.DueDate)
                .ToArrayAsync(ct);
        }

        public async Task<EligibilityResult> CheckEligibilityAsync(string userId, CancellationToken ct = default)
        {
            string id = (userId ?? string.Empty).Trim();
            Borrower? borrower = await ValidateBorrowerAsync(id, ct);

            if (borrower is null)
            {
                return new EligibilityResult(id, null, false, "N/A", 0, 0, 0,
                    new[] { "Borrower not found." });
            }

            BorrowTransaction[] active = await GetActiveBorrowsAsync(id, ct);
            DateTime now = DateTime.Now;

            // Active-but-past-due counts as overdue; ReturnPending means it is already handed back.
            int overdue = active.Count(t =>
                t.Status == BorrowTransactionStatuses.Overdue ||
                (t.Status == BorrowTransactionStatuses.Active && t.DueDate < now));

            int unpaidFines = await _db.Fines.AsNoTracking()
                .CountAsync(f => f.BorrowTransaction.BorrowerId == id
                              && UnpaidFineStatuses.Contains(f.Status), ct);

            string standing = GetCreditStanding(borrower.CreditScore);

            (bool Failed, string Message)[] checks =
            {
                (!borrower.IsActive, "Account is inactive."),
                (!borrower.IsVerified || !borrower.IdVerificationStatus, "Account or ID is not verified."),
                (standing == RestrictedStanding, $"Credit standing is Restricted (score {borrower.CreditScore})."),
                (overdue > 0, $"{overdue} overdue borrow(s)."),
                (unpaidFines > 0, $"{unpaidFines} unpaid fine(s).")
            };

            string[] reasons = checks.Where(c => c.Failed).Select(c => c.Message).ToArray();

            return new EligibilityResult(id, borrower, reasons.Length == 0, standing,
                active.Length, overdue, unpaidFines, reasons);
        }
    }

    // ------------------------------------------------------------------
    // Console printing (for testing now; same data the UI will bind to later)
    // Usage (after seeding): await new ConsoleReport(db).PrintAllAsync();
    // ------------------------------------------------------------------

    public class ConsoleReport
    {
        private readonly BooklatDbContext _db;
        private readonly ILibraryStatistics _stats;
        private readonly IEligibilityCheck _eligibility;

        public ConsoleReport(BooklatDbContext db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
            _stats = new LibraryStatisticsService(db);
            _eligibility = new EligibilityService(db);
        }

        public async Task PrintAllAsync(CancellationToken ct = default)
        {
            await PrintStatisticsAsync(ct);
            Console.WriteLine();
            await PrintEligibilityAsync(ct);
        }

        public async Task PrintStatisticsAsync(CancellationToken ct = default)
        {
            int totalBooks = await _stats.GetTotalBooksCountAsync(ct);
            int borrowed = await _stats.GetCurrentlyBorrowedCountAsync(ct);
            int theses = await _stats.GetAvailableThesisCountAsync(ct);
            int users = await _stats.GetTotalUsersCountAsync(ct);
            MostBorrowedBook[] mostBorrowed = await _stats.GetMostBorrowedBooksAsync(5, ct);
            CopyStatusCount[] breakdown = await _stats.GetCopyStatusBreakdownAsync(ct);

            Console.WriteLine("=== LIBRARY STATISTICS ===");
            Console.WriteLine($"Total Books (copies, excl. Lost/Archived): {totalBooks}");
            Console.WriteLine($"Currently Borrowed: {borrowed}");
            Console.WriteLine($"Available Thesis: {theses}");
            Console.WriteLine($"Total Users (active): {users}");

            Console.WriteLine("Copies by status:");
            if (breakdown.Length == 0) Console.WriteLine("  (no copies)");
            foreach (CopyStatusCount row in breakdown)
                Console.WriteLine($"  {row.Status,-14} {row.Count}");

            Console.WriteLine($"Most Borrowed Books ({mostBorrowed.Length}):");
            if (mostBorrowed.Length == 0) Console.WriteLine("  (no borrow history)");
            for (int i = 0; i < mostBorrowed.Length; i++)
            {
                MostBorrowedBook b = mostBorrowed[i];
                Console.WriteLine($"  [{i + 1}] {b.Title} (ISBN: {b.Isbn}) - borrowed {b.BorrowCount}x");
            }
        }

        public async Task PrintEligibilityAsync(CancellationToken ct = default)
        {
            Borrower[] borrowers = await _db.Borrowers.AsNoTracking()
                .OrderBy(b => b.Id)
                .ToArrayAsync(ct);

            Console.WriteLine("=== ELIGIBILITY CHECK ===");
            Console.WriteLine($"Borrowers found: {borrowers.Length}");

            foreach (Borrower borrower in borrowers)
            {
                EligibilityResult result = await _eligibility.CheckEligibilityAsync(borrower.Id, ct);
                BorrowTransaction[] active = await _eligibility.GetActiveBorrowsAsync(borrower.Id, ct);

                Console.WriteLine();
                Console.WriteLine($"{borrower.Id} - {borrower.FirstName} {borrower.LastName} ({borrower.Role})");
                Console.WriteLine($"  Active: {borrower.IsActive} | Verified: {borrower.IsVerified} | ID Verified: {borrower.IdVerificationStatus}");
                Console.WriteLine($"  Credit: {borrower.CreditScore?.ToString() ?? "N/A"} -> {result.CreditStanding}");
                Console.WriteLine($"  Eligible to borrow: {(result.IsEligible ? "YES" : "NO")}");

                foreach (string reason in result.Reasons)
                    Console.WriteLine($"    - {reason}");

                Console.WriteLine($"  Active borrows: {active.Length} (overdue: {result.OverdueCount}, unpaid fines: {result.UnpaidFineCount})");
                if (active.Length == 0)
                    Console.WriteLine("    (no active borrows)");

                for (int i = 0; i < active.Length; i++)
                {
                    BorrowTransaction t = active[i];
                    string title = t.BookCopy?.BookMaster?.Title ?? "(unknown title)";
                    Console.WriteLine($"    [{i + 1}] {title} [{t.AccessionNumber}] | {t.Status} | Due: {t.DueDate:yyyy-MM-dd}");
                }
            }
        }
    }
}