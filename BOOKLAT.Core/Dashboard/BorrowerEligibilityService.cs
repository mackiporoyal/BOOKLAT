#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BOOKLAT.Core.Borrowing;
using BOOKLAT.Database;
using BOOKLAT.Models;
using Microsoft.EntityFrameworkCore;

namespace BOOKLAT.Core.Dashboard
{
    public sealed record BorrowedBookItemDto(
        string AccessionNumber,
        string Isbn,
        string Title,
        string Status,
        DateTime BorrowedAt,
        DateTime DueDate);

    public sealed record BorrowerEligibilityDto(
        bool IsRegistered,
        string BorrowerId,
        string FullName,
        string Role,
        string Email,
        bool IsActive,
        bool IsVerified,
        int CreditScore,
        string CreditStanding,
        bool CanBorrow,
        IReadOnlyList<BorrowedBookItemDto> CurrentlyBorrowedBooks);

    public sealed class BorrowerEligibilityService
    {
        private readonly Func<BooklatDbContext> _contextFactory;

        private static readonly HashSet<string> ActiveStatuses = new(StringComparer.OrdinalIgnoreCase)
        {
            BorrowTransactionStatuses.Active,
            BorrowTransactionStatuses.Overdue,
            BorrowTransactionStatuses.ReturnPending
        };

        public BorrowerEligibilityService()
            : this(() => new BooklatDbContext())
        {
        }

        public BorrowerEligibilityService(Func<BooklatDbContext> contextFactory)
        {
            _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
        }

        public static string GetCreditStanding(int creditScore)
        {
            if (creditScore >= 80) return "Good Standing";
            if (creditScore >= BorrowerBorrowingRules.MinimumCreditScore) return "Warning";
            return "Suspended";
        }

        public async Task<BorrowerEligibilityDto> CheckEligibilityAsync(
            string borrowerId,
            CancellationToken ct = default)
        {
            string trimmedId = borrowerId?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(trimmedId))
            {
                return NotFoundResult(string.Empty);
            }

            await using BooklatDbContext db = _contextFactory();

            var borrower = await db.Borrowers
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.SchoolId == trimmedId, ct);

            if (borrower is null)
            {
                return NotFoundResult(trimmedId);
            }

            int score = borrower.CreditScore ?? 0;
            string standing = GetCreditStanding(score);

            var transactions = await db.BorrowTransactions
                .AsNoTracking()
                .Where(t => t.BorrowerId == borrower.SchoolId)
                .Select(t => new
                {
                    t.AccessionNumber,
                    Isbn = t.BookCopy != null ? t.BookCopy.Isbn : string.Empty,
                    Title = t.BookCopy != null && t.BookCopy.BookMaster != null
                        ? t.BookCopy.BookMaster.Title
                        : "Unknown Title",
                    t.Status,
                    t.BorrowedAt,
                    t.DueDate
                })
                .OrderBy(t => t.DueDate)
                .ToListAsync(ct);

            var borrowedBooks = new List<BorrowedBookItemDto>();
            bool hasOverdue = false;
            DateTime today = DateTime.Today;

            foreach (var tx in transactions)
            {
                if (!ActiveStatuses.Contains(tx.Status))
                    continue;

                bool isOverdue = string.Equals(tx.Status, BorrowTransactionStatuses.Overdue, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(tx.Status, BorrowTransactionStatuses.Active, StringComparison.OrdinalIgnoreCase) && tx.DueDate.Date < today;
                if (isOverdue)
                    hasOverdue = true;

                borrowedBooks.Add(new BorrowedBookItemDto(
                    tx.AccessionNumber,
                    tx.Isbn,
                    tx.Title,
                    isOverdue ? BorrowTransactionStatuses.Overdue : tx.Status,
                    tx.BorrowedAt,
                    tx.DueDate));
            }

            bool canBorrow = borrower.IsActive
                             && borrower.IsVerified
                             && borrower.IdVerificationStatus
                             && score >= BorrowerBorrowingRules.MinimumCreditScore
                             && !hasOverdue;

            return new BorrowerEligibilityDto(
                IsRegistered: true,
                BorrowerId: borrower.SchoolId,
                FullName: $"{borrower.FirstName} {borrower.LastName}".Trim(),
                Role: borrower.Role,
                Email: borrower.Email,
                IsActive: borrower.IsActive,
                IsVerified: borrower.IsVerified && borrower.IdVerificationStatus,
                CreditScore: score,
                CreditStanding: standing,
                CanBorrow: canBorrow,
                CurrentlyBorrowedBooks: borrowedBooks);
        }

        private static BorrowerEligibilityDto NotFoundResult(string borrowerId) =>
            new(
                IsRegistered: false,
                BorrowerId: borrowerId,
                FullName: string.Empty,
                Role: string.Empty,
                Email: string.Empty,
                IsActive: false,
                IsVerified: false,
                CreditScore: 0,
                CreditStanding: "Unregistered",
                CanBorrow: false,
                CurrentlyBorrowedBooks: Array.Empty<BorrowedBookItemDto>());
    }
}