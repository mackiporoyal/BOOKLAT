#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BOOKLAT.Database;
using BOOKLAT.Models;
using Microsoft.EntityFrameworkCore;

namespace BOOKLAT.Core.Return
{
    public sealed record ReturnLoanDto(
        int TransactionId,
        string Title,
        string AccessionNumber,
        string Isbn,
        string SectionName,
        DateTime DueDate,
        string Status);

    public sealed record ReturnHistoryDto(
        string Title,
        string Status,
        DateTime Date,
        string? RejectReason);

    public sealed record ReturnLookupResult(
        bool BorrowerFound,
        string BorrowerId,
        string BorrowerName,
        IReadOnlyList<ReturnLoanDto> Loans,
        IReadOnlyList<ReturnHistoryDto> History);

    public sealed record ReturnRequestResult(int RequestedCount);

    public sealed record ReturnProcessingResult(
        int TransactionId,
        decimal FineAmount,
        int UpdatedCreditScore,
        string CopyStatus);

    public sealed class ReturnService : IReturnService
    {
        public const decimal FinePerOverdueDay = 10m;
        public const int OnTimeCreditScoreChange = 5;
        public const int LateCreditScoreChange = -10;
        private const int MinimumCreditScore = 0;
        private const int MaximumCreditScore = 100;

        private readonly Func<BooklatDbContext> _contextFactory;

        public ReturnService()
            : this(() => new BooklatDbContext())
        {
        }

        public ReturnService(Func<BooklatDbContext> contextFactory)
        {
            _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
        }

        public async Task<ReturnLookupResult> LookupBorrowerReturnsAsync(
            string borrowerId,
            CancellationToken cancellationToken = default)
        {
            string normalizedId = borrowerId?.Trim() ?? string.Empty;
            if (normalizedId.Length == 0)
            {
                throw new ArgumentException("Borrower ID is required.", nameof(borrowerId));
            }

            await using BooklatDbContext db = _contextFactory();
            var borrower = await db.Borrowers
                .AsNoTracking()
                .Where(b => b.SchoolId == normalizedId)
                .Select(b => new { b.SchoolId, b.FirstName, b.LastName })
                .FirstOrDefaultAsync(cancellationToken);

            if (borrower is null)
            {
                return new ReturnLookupResult(false, normalizedId, string.Empty,
                    Array.Empty<ReturnLoanDto>(), Array.Empty<ReturnHistoryDto>());
            }

            var transactions = await db.BorrowTransactions
                .AsNoTracking()
                .Where(t => t.BorrowerId == borrower.SchoolId)
                .OrderByDescending(t => t.ReturnRequestedAt ?? t.ReturnedAt ?? t.BorrowedAt)
                .Select(t => new
                {
                    t.Id,
                    Title = t.BookCopy != null && t.BookCopy.BookMaster != null
                        ? t.BookCopy.BookMaster.Title
                        : "Unknown title",
                    Accession = t.AccessionNumber,
                    Isbn = t.BookCopy != null ? t.BookCopy.Isbn : string.Empty,
                    Section = t.BookCopy != null && t.BookCopy.Section != null
                        ? t.BookCopy.Section.SectionName
                        : "Circulation",
                    CopyStatus = t.BookCopy != null ? t.BookCopy.Status : string.Empty,
                    t.DueDate,
                    t.Status,
                    t.ReturnRequestedAt,
                    t.ReturnedAt,
                    t.ReviewedAt,
                    t.RejectReason
                })
                .ToListAsync(cancellationToken);

            ReturnLoanDto[] activeLoans = transactions
                .Where(t => IsActiveStatus(t.Status))
                .Select(t => new ReturnLoanDto(
                    t.Id,
                    t.Title,
                    t.Accession,
                    t.Isbn,
                    t.Section,
                    t.DueDate,
                    IsCopyReturnPending(t.CopyStatus) ? BorrowTransactionStatuses.ReturnPending : t.Status))
                .ToArray();

            ReturnHistoryDto[] history = transactions
                .Where(t => IsHistoryStatus(t.Status) ||
                    (IsCopyReturnPending(t.CopyStatus) && !IsActiveStatus(t.Status)) ||
                    !string.IsNullOrWhiteSpace(t.RejectReason))
                .Select(t => new ReturnHistoryDto(
                    t.Title,
                    !string.IsNullOrWhiteSpace(t.RejectReason)
                        ? BorrowTransactionStatuses.Rejected
                        : IsCopyReturnPending(t.CopyStatus) && !IsHistoryStatus(t.Status)
                            ? BorrowTransactionStatuses.ReturnPending
                            : t.Status,
                    t.ReviewedAt ?? t.ReturnedAt ?? t.ReturnRequestedAt ?? t.DueDate,
                    t.RejectReason))
                .ToArray();

            return new ReturnLookupResult(
                true,
                borrower.SchoolId,
                $"{borrower.FirstName} {borrower.LastName}".Trim(),
                activeLoans,
                history);
        }

        public async Task<ReturnLoanDto?> LookupActiveBorrowAsync(
            string accessionNumber,
            CancellationToken cancellationToken = default)
        {
            string normalizedAccession = accessionNumber?.Trim() ?? string.Empty;
            if (normalizedAccession.Length == 0)
            {
                throw new ArgumentException("Accession number is required.", nameof(accessionNumber));
            }

            await using BooklatDbContext db = _contextFactory();
            var transaction = await db.BorrowTransactions
                .AsNoTracking()
                .Where(t => t.AccessionNumber == normalizedAccession &&
                    (t.Status == BorrowTransactionStatuses.Active ||
                     t.Status == BorrowTransactionStatuses.Overdue ||
                     t.Status == BorrowTransactionStatuses.ReturnPending))
                .OrderByDescending(t => t.BorrowedAt)
                .Select(t => new
                {
                    t.Id,
                    Title = t.BookCopy != null && t.BookCopy.BookMaster != null
                        ? t.BookCopy.BookMaster.Title
                        : "Unknown title",
                    t.AccessionNumber,
                    Isbn = t.BookCopy != null ? t.BookCopy.Isbn : string.Empty,
                    Section = t.BookCopy != null && t.BookCopy.Section != null
                        ? t.BookCopy.Section.SectionName
                        : "Circulation",
                    t.DueDate,
                    t.Status
                })
                .FirstOrDefaultAsync(cancellationToken);

            return transaction is null
                ? null
                : new ReturnLoanDto(
                    transaction.Id,
                    transaction.Title,
                    transaction.AccessionNumber,
                    transaction.Isbn,
                    transaction.Section,
                    transaction.DueDate,
                    transaction.Status);
        }

        public decimal ComputeFineAmount(DateTime dueDate, DateTime returnDate)
        {
            int overdueDays = Math.Max(0, (returnDate.Date - dueDate.Date).Days);
            return overdueDays * FinePerOverdueDay;
        }

        public async Task<int> UpdateCreditScoreAsync(
            string borrowerId,
            bool isOnTime,
            CancellationToken cancellationToken = default)
        {
            string normalizedId = borrowerId?.Trim() ?? string.Empty;
            if (normalizedId.Length == 0)
            {
                throw new ArgumentException("Borrower ID is required.", nameof(borrowerId));
            }

            await using BooklatDbContext db = _contextFactory();
            Borrower borrower = await db.Borrowers
                .FirstOrDefaultAsync(b => b.SchoolId == normalizedId, cancellationToken)
                ?? throw new InvalidOperationException($"Borrower '{normalizedId}' was not found.");

            borrower.CreditScore = AdjustCreditScore(borrower.CreditScore ?? 0, isOnTime);
            await db.SaveChangesAsync(cancellationToken);
            return borrower.CreditScore.Value;
        }

        public async Task<ReturnRequestResult> SubmitReturnRequestAsync(
            string borrowerId,
            IEnumerable<string> accessionNumbers,
            string? note,
            CancellationToken cancellationToken = default)
        {
            string normalizedId = borrowerId?.Trim() ?? string.Empty;
            if (normalizedId.Length == 0)
            {
                throw new ArgumentException("Borrower ID is required.", nameof(borrowerId));
            }
            ArgumentNullException.ThrowIfNull(accessionNumbers);

            string[] requestedAccessions = accessionNumbers
                .Select(accession => accession?.Trim() ?? string.Empty)
                .Where(accession => accession.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();
            if (requestedAccessions.Length == 0)
            {
                throw new ArgumentException("At least one accession number is required.", nameof(accessionNumbers));
            }
            if ((note?.Length ?? 0) > 500)
            {
                throw new ArgumentException("Return note cannot exceed 500 characters.", nameof(note));
            }

            await using BooklatDbContext db = _contextFactory();
            List<BorrowTransaction> transactions = await db.BorrowTransactions
                .Include(t => t.BookCopy)
                .Where(t => t.BorrowerId == normalizedId && requestedAccessions.Contains(t.AccessionNumber) &&
                    (t.Status == BorrowTransactionStatuses.Active || t.Status == BorrowTransactionStatuses.Overdue))
                .ToListAsync(cancellationToken);

            if (transactions.Count != requestedAccessions.Length)
            {
                throw new InvalidOperationException(
                    "One or more selected books are no longer eligible for a return request. Refresh the borrower's loans and try again.");
            }

            DateTime requestedAt = DateTime.Now;
            foreach (BorrowTransaction transaction in transactions)
            {
                transaction.Status = BorrowTransactionStatuses.ReturnPending;
                transaction.ReturnRequestedAt = requestedAt;
                transaction.ReturnNote = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
                transaction.RejectReason = null;
                if (transaction.BookCopy is not null)
                {
                    transaction.BookCopy.Status = BookCopyStatuses.ReturnPending;
                }
            }

            await db.SaveChangesAsync(cancellationToken);
            return new ReturnRequestResult(transactions.Count);
        }

        public async Task<ReturnProcessingResult> ProcessReturnAsync(
            int transactionId,
            string copyCondition,
            int reviewedByStaffId,
            DateTime? returnDate = null,
            CancellationToken cancellationToken = default)
        {
            if (transactionId <= 0) throw new ArgumentOutOfRangeException(nameof(transactionId));
            string normalizedCondition = NormalizeCondition(copyCondition);
            DateTime processedAt = returnDate ?? DateTime.Now;

            await using BooklatDbContext db = _contextFactory();
            await using var dbTransaction = await db.Database.BeginTransactionAsync(cancellationToken);

            BorrowTransaction transaction = await db.BorrowTransactions
                .Include(t => t.BookCopy)
                .FirstOrDefaultAsync(t => t.Id == transactionId, cancellationToken)
                ?? throw new InvalidOperationException($"Borrow transaction {transactionId} was not found.");

            if (!string.Equals(transaction.Status, BorrowTransactionStatuses.ReturnPending, StringComparison.OrdinalIgnoreCase) &&
                !IsCopyReturnPending(transaction.BookCopy?.Status ?? string.Empty))
            {
                throw new InvalidOperationException(
                    $"Borrow transaction {transactionId} has no pending return request to process.");
            }

            Staff staff = await db.Staffs
                .FirstOrDefaultAsync(s => s.Id == reviewedByStaffId && s.IsActive, cancellationToken)
                ?? throw new InvalidOperationException($"Active staff member {reviewedByStaffId} was not found.");

            decimal fineAmount = ComputeFineAmount(transaction.DueDate, processedAt);
            transaction.ReturnedAt = processedAt;
            transaction.ConditionOnReturn = normalizedCondition;
            transaction.PenaltyFee = fineAmount;
            transaction.Status = BorrowTransactionStatuses.Returned;
            transaction.ReviewedByStaffId = staff.Id;
            transaction.ReviewedAt = processedAt;
            transaction.RejectReason = null;

            if (transaction.BookCopy is null)
            {
                throw new InvalidOperationException($"Copy '{transaction.AccessionNumber}' was not found.");
            }
            transaction.BookCopy.Status = normalizedCondition switch
            {
                "Damaged" => BookCopyStatuses.Damaged,
                "Lost" => BookCopyStatuses.Lost,
                _ => BookCopyStatuses.Available
            };

            if (fineAmount > 0)
            {
                Fine? fine = await db.Fines
                    .FirstOrDefaultAsync(f => f.TransactionId == transaction.Id, cancellationToken);
                if (fine is null)
                {
                    db.Fines.Add(new Fine
                    {
                        TransactionId = transaction.Id,
                        Amount = fineAmount,
                        Status = "Unpaid"
                    });
                }
                else
                {
                    fine.Amount = fineAmount;
                    fine.Status = "Unpaid";
                }
            }

            Borrower borrower = await db.Borrowers
                .FirstOrDefaultAsync(b => b.SchoolId == transaction.BorrowerId, cancellationToken)
                ?? throw new InvalidOperationException($"Borrower '{transaction.BorrowerId}' was not found.");
            bool isOnTime = processedAt.Date <= transaction.DueDate.Date;
            borrower.CreditScore = AdjustCreditScore(borrower.CreditScore ?? 0, isOnTime);

            db.ActivityLogs.Add(new ActivityLog
            {
                StaffId = staff.Id,
                ActionType = "ReturnProcessed",
                Details = $"Returned {transaction.AccessionNumber}; condition: {normalizedCondition}; fine: {fineAmount:0.00}.",
                Timestamp = processedAt
            });

            await db.SaveChangesAsync(cancellationToken);
            await dbTransaction.CommitAsync(cancellationToken);

            return new ReturnProcessingResult(
                transaction.Id,
                fineAmount,
                borrower.CreditScore.Value,
                transaction.BookCopy.Status);
        }

        public async Task RejectReturnRequestAsync(
            int transactionId,
            int reviewedByStaffId,
            string reason,
            CancellationToken cancellationToken = default)
        {
            if (transactionId <= 0) throw new ArgumentOutOfRangeException(nameof(transactionId));
            string normalizedReason = reason?.Trim() ?? string.Empty;
            if (normalizedReason.Length is < 3 or > 250)
                throw new ArgumentException("Return rejection reason must be 3-250 characters.", nameof(reason));

            await using BooklatDbContext db = _contextFactory();
            await using var dbTransaction = await db.Database.BeginTransactionAsync(cancellationToken);

            BorrowTransaction transaction = await db.BorrowTransactions
                .Include(candidate => candidate.BookCopy)
                .FirstOrDefaultAsync(candidate => candidate.Id == transactionId, cancellationToken)
                ?? throw new InvalidOperationException($"Borrow transaction {transactionId} was not found.");
            if (!string.Equals(transaction.Status, BorrowTransactionStatuses.ReturnPending, StringComparison.OrdinalIgnoreCase) &&
                !IsCopyReturnPending(transaction.BookCopy?.Status ?? string.Empty))
                throw new InvalidOperationException("This return request is no longer pending.");

            Staff staff = await db.Staffs
                .FirstOrDefaultAsync(candidate => candidate.Id == reviewedByStaffId && candidate.IsActive, cancellationToken)
                ?? throw new InvalidOperationException($"Active staff member {reviewedByStaffId} was not found.");
            if (transaction.BookCopy is null)
                throw new InvalidOperationException($"Copy '{transaction.AccessionNumber}' was not found.");

            DateTime reviewedAt = DateTime.Now;
            transaction.Status = transaction.DueDate.Date < reviewedAt.Date
                ? BorrowTransactionStatuses.Overdue
                : BorrowTransactionStatuses.Active;
            transaction.BookCopy.Status = BookCopyStatuses.Borrowed;
            transaction.ReviewedByStaffId = staff.Id;
            transaction.ReviewedAt = reviewedAt;
            transaction.RejectReason = normalizedReason;
            db.ActivityLogs.Add(new ActivityLog
            {
                StaffId = staff.Id,
                ActionType = "ReturnRejected",
                Details = $"Rejected return request for {transaction.AccessionNumber}: {normalizedReason}",
                Timestamp = reviewedAt
            });

            await db.SaveChangesAsync(cancellationToken);
            await dbTransaction.CommitAsync(cancellationToken);
        }

        private static bool IsActiveStatus(string status) =>
            string.Equals(status, BorrowTransactionStatuses.Active, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(status, BorrowTransactionStatuses.Overdue, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(status, BorrowTransactionStatuses.ReturnPending, StringComparison.OrdinalIgnoreCase);

        private static bool IsHistoryStatus(string status) =>
            string.Equals(status, BorrowTransactionStatuses.ReturnPending, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(status, BorrowTransactionStatuses.Returned, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(status, BorrowTransactionStatuses.Rejected, StringComparison.OrdinalIgnoreCase);

        private static bool IsCopyReturnPending(string status) =>
            string.Equals(status, BookCopyStatuses.ReturnPending, StringComparison.OrdinalIgnoreCase);

        private static int AdjustCreditScore(int currentScore, bool isOnTime)
        {
            int adjustment = isOnTime ? OnTimeCreditScoreChange : LateCreditScoreChange;
            return Math.Clamp(currentScore + adjustment, MinimumCreditScore, MaximumCreditScore);
        }

        private static string NormalizeCondition(string copyCondition)
        {
            string condition = copyCondition?.Trim() ?? string.Empty;
            if (condition.Equals("Good", StringComparison.OrdinalIgnoreCase) ||
                condition.Equals("Normal", StringComparison.OrdinalIgnoreCase)) return "Good";
            if (condition.Equals("Damaged", StringComparison.OrdinalIgnoreCase)) return "Damaged";
            if (condition.Equals("Lost", StringComparison.OrdinalIgnoreCase)) return "Lost";

            throw new ArgumentException("Copy condition must be Good, Damaged, or Lost.", nameof(copyCondition));
        }
    }
}
