#nullable enable
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BOOKLAT.Core.Borrowing;
using BOOKLAT.Database;
using BOOKLAT.Models;
using Microsoft.EntityFrameworkCore;

namespace BOOKLAT.Core.Manage
{
    public sealed record ManageRequestItem(
        string RequestId,
        string RequestType,
        string BorrowerId,
        string BorrowerName,
        string ItemOrDetail,
        DateTime? SubmittedAt,
        string Status,
        string Notes,
        int? QueueId = null,
        int? TransactionId = null,
        int? BorrowRequestId = null,
        DateTime? DueDate = null,
        decimal AmountDue = 0m,
        DateTime? BorrowedAt = null);

    public sealed class ManageRequestsService
    {
        private readonly Func<BooklatDbContext> _contextFactory;

        public ManageRequestsService()
            : this(() => new BooklatDbContext())
        {
        }

        public ManageRequestsService(Func<BooklatDbContext> contextFactory)
        {
            _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
        }

        public async Task<IReadOnlyList<ManageRequestItem>> GetRequestsAsync(CancellationToken cancellationToken = default)
        {
            await using BooklatDbContext db = _contextFactory();
            await BorrowQueueHoldManager.ReleaseExpiredAsync(db, DateTime.Now, cancellationToken: cancellationToken);

            var queueEntries = await db.BorrowQueues
                .AsNoTracking()
                .Where(queue => queue.BookMaster.IsActive && queue.BookMaster.DeletedByStaffId == null)
                .Select(queue => new
                {
                    queue.Id,
                    queue.BorrowerId,
                    BorrowerName = $"{queue.Borrower.FirstName} {queue.Borrower.LastName}".Trim(),
                    Title = queue.BookMaster.Title,
                    queue.AccessionNumber,
                    queue.QueuedAt,
                    queue.Notified,
                    queue.NotifiedAt
                })
                .ToListAsync(cancellationToken);
            List<ManageRequestItem> queueRequests = queueEntries
                .Select(queue => new ManageRequestItem(
                    $"QUEUE-{queue.Id}",
                    "Book Queue",
                    queue.BorrowerId,
                    queue.BorrowerName,
                    queue.Notified && queue.AccessionNumber != null
                        ? $"{queue.Title} · {queue.AccessionNumber}"
                        : queue.Title,
                    queue.QueuedAt,
                    queue.Notified ? "Ready for pickup" : "Pending",
                    queue.Notified
                        ? $"Reserved copy {queue.AccessionNumber} is held until {(queue.NotifiedAt ?? queue.QueuedAt).AddHours(BorrowQueue.PickupHoldHours):MMM d, h:mm tt}. Click Check out copy when the borrower arrives."
                        : "Waiting in the book's FIFO queue.",
                    QueueId: queue.Id))
                .ToList();

            var borrowRequests = await db.BorrowRequests
                .AsNoTracking()
                .Where(request => request.BookMaster.IsActive && request.BookMaster.DeletedByStaffId == null)
                .Select(request => new ManageRequestItem(
                    $"BORROW-{request.Id}",
                    "Borrow Request",
                    request.BorrowerId,
                    $"{request.Borrower.FirstName} {request.Borrower.LastName}".Trim(),
                    $"{request.BookMaster.Title} · {request.AccessionNumber}",
                    request.RequestedAt,
                    request.Status,
                    request.Status == BorrowRequestStatuses.Rejected
                        ? request.RejectReason ?? "Request rejected by librarian."
                        : request.Status == BorrowRequestStatuses.Approved
                            ? "Approved and converted to an active loan."
                            : "Available copy reserved while awaiting librarian approval.",
                    null,
                    null,
                    request.Id))
                .ToListAsync(cancellationToken);

            var accountRequests = await db.Borrowers
                .AsNoTracking()
                .Where(borrower => borrower.IsActive && (!borrower.IsVerified || !borrower.IdVerificationStatus))
                .Select(borrower => new ManageRequestItem(
                    $"ACCOUNT-{borrower.SchoolId}",
                    "New Account",
                    borrower.SchoolId,
                    $"{borrower.FirstName} {borrower.LastName}".Trim(),
                    $"{(borrower.Role == "Faculty" ? "Teacher" : borrower.Role)} account · {borrower.Email}",
                    null,
                    "Pending",
                    "New borrower account awaiting identity verification."))
                .ToListAsync(cancellationToken);

            var finePaymentRequests = await db.Fines
                .AsNoTracking()
                .Where(fine => fine.Status != "Paid" && fine.Status != "Waived" &&
                    fine.Amount > fine.Payments.Sum(payment => payment.Amount))
                .Select(fine => new ManageRequestItem(
                    $"FINE-{fine.TransactionId}",
                    "Fine Payment",
                    fine.BorrowTransaction.BorrowerId,
                    fine.BorrowTransaction.Borrower != null
                        ? $"{fine.BorrowTransaction.Borrower.FirstName} {fine.BorrowTransaction.Borrower.LastName}".Trim()
                        : "Unknown borrower",
                    fine.BorrowTransaction.BookCopy != null && fine.BorrowTransaction.BookCopy.BookMaster != null
                        ? $"{fine.BorrowTransaction.BookCopy.BookMaster.Title} · {fine.BorrowTransaction.AccessionNumber}"
                        : fine.BorrowTransaction.AccessionNumber,
                    fine.BorrowTransaction.ReturnedAt,
                    fine.Status,
                    $"Assessed: {PesoFormatter.Format(fine.Amount)} · Paid: {PesoFormatter.Format(fine.Payments.Sum(payment => payment.Amount))} · Outstanding: {PesoFormatter.Format(fine.Amount - fine.Payments.Sum(payment => payment.Amount))}",
                    null,
                    fine.TransactionId,
                    null,
                    null,
                    fine.Amount - fine.Payments.Sum(payment => payment.Amount)))
                .ToListAsync(cancellationToken);

            var returnHistory = await db.ReturnHistories
                .AsNoTracking()
                .Where(history => history.Status == BorrowTransactionStatuses.Returned ||
                    history.Status == BorrowTransactionStatuses.Rejected)
                .Select(history => new ManageRequestItem(
                    $"RETURN-HISTORY-{history.Id}",
                    "Return History",
                    history.BorrowTransaction.BorrowerId,
                    history.BorrowTransaction.Borrower != null
                        ? $"{history.BorrowTransaction.Borrower.FirstName} {history.BorrowTransaction.Borrower.LastName}".Trim()
                        : "Unknown borrower",
                    history.BorrowTransaction.BookCopy != null && history.BorrowTransaction.BookCopy.BookMaster != null
                        ? $"{history.BorrowTransaction.BookCopy.BookMaster.Title} · {history.BorrowTransaction.AccessionNumber}"
                        : history.BorrowTransaction.AccessionNumber,
                    history.OccurredAt,
                    history.Status,
                    $"{(string.IsNullOrWhiteSpace(history.Note) ? string.Empty : history.Note + " · ")}" +
                    $"{(history.Condition == null ? string.Empty : $"Condition: {history.Condition} · ")}" +
                    $"{(history.BorrowTransaction.Fine == null ? string.Empty : $"Fine assessed: {PesoFormatter.Format(history.BorrowTransaction.Fine.Amount)} · Paid: {PesoFormatter.Format(history.BorrowTransaction.Fine.Payments.Sum(payment => payment.Amount))} · Outstanding: {PesoFormatter.Format(history.BorrowTransaction.Fine.Amount > history.BorrowTransaction.Fine.Payments.Sum(payment => payment.Amount) ? history.BorrowTransaction.Fine.Amount - history.BorrowTransaction.Fine.Payments.Sum(payment => payment.Amount) : 0m)} ({history.BorrowTransaction.Fine.Status})")}",
                    null,
                    null,
                    null,
                    history.BorrowTransaction.DueDate,
                    0m,
                    history.BorrowTransaction.BorrowedAt))
                .ToListAsync(cancellationToken);

            var returnRequests = await db.BorrowTransactions
                .AsNoTracking()
                .Where(transaction =>
                    transaction.Status == BorrowTransactionStatuses.ReturnPending ||
                    (transaction.BookCopy != null &&
                     transaction.BookCopy.Status == BookCopyStatuses.ReturnPending &&
                     (transaction.Status == BorrowTransactionStatuses.Active ||
                      transaction.Status == BorrowTransactionStatuses.Overdue)))
                .Select(transaction => new ManageRequestItem(
                    $"RETURN-{transaction.Id}",
                    "Return Request",
                    transaction.BorrowerId,
                    transaction.Borrower != null
                        ? $"{transaction.Borrower.FirstName} {transaction.Borrower.LastName}".Trim()
                        : "Unknown borrower",
                    transaction.BookCopy != null && transaction.BookCopy.BookMaster != null
                        ? $"{transaction.BookCopy.BookMaster.Title} · {transaction.AccessionNumber}"
                        : transaction.AccessionNumber,
                    transaction.ReturnRequestedAt ?? transaction.BorrowedAt,
                    "Pending",
                    string.IsNullOrWhiteSpace(transaction.ReturnNote)
                        ? "Inspect the returned copy and record its condition."
                        : transaction.ReturnNote,
                    null,
                    transaction.Id,
                    null,
                    transaction.DueDate,
                    0m,
                    transaction.BorrowedAt))

                .ToListAsync(cancellationToken);

            return queueRequests
                .Concat(borrowRequests)
                .Concat(accountRequests)
                .Concat(returnRequests)
                .Concat(returnHistory)
                .Concat(finePaymentRequests)
                .OrderByDescending(request => request.SubmittedAt ?? DateTime.MinValue)
                .ThenBy(request => request.RequestId, StringComparer.Ordinal)
                .ToList();
        }

        public async Task MarkQueueReadyAsync(int queueId, CancellationToken cancellationToken = default)
        {
            if (queueId <= 0) throw new ArgumentOutOfRangeException(nameof(queueId));

            await using BooklatDbContext db = _contextFactory();
            string isbn = await db.BorrowQueues
                .Where(queue => queue.Id == queueId)
                .Select(queue => queue.Isbn)
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new InvalidOperationException("The book queue entry no longer exists.");
            await BorrowQueueHoldManager.ReleaseExpiredAsync(db, DateTime.Now, isbn, cancellationToken);
            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);

            BorrowQueue entry = await db.BorrowQueues
                .FirstOrDefaultAsync(queue => queue.Id == queueId, cancellationToken)
                ?? throw new InvalidOperationException("The queue entry expired and was removed. The next borrower may now be marked ready.");
            if (entry.Notified)
                throw new InvalidOperationException("This borrower already has a copy held for pickup. Complete checkout or wait until the 12-hour hold expires.");

            bool isFirstInQueue = !await db.BorrowQueues.AnyAsync(other =>
                other.Isbn == entry.Isbn &&
                (other.QueuedAt < entry.QueuedAt || other.QueuedAt == entry.QueuedAt && other.Id < entry.Id), cancellationToken);
            if (!isFirstInQueue)
                throw new InvalidOperationException("Only the first borrower in the FIFO queue can be marked ready.");

            BookCopy? copy = await db.BookCopies
                .Where(candidate => candidate.Isbn == entry.Isbn && candidate.Status == BookCopyStatuses.Available)
                .OrderBy(candidate => candidate.AccessionNumber)
                .FirstOrDefaultAsync(cancellationToken);
            if (copy == null)
                throw new InvalidOperationException("There is no available copy to assign to the first borrower in this queue.");

            copy.Status = BookCopyStatuses.QueueReady;
            entry.AccessionNumber = copy.AccessionNumber;
            entry.NotifiedAt = DateTime.Now;
            entry.Notified = true;
            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }

        public async Task CheckoutQueueEntryAsync(
            int queueId,
            int staffId,
            CancellationToken cancellationToken = default)
        {
            if (queueId <= 0) throw new ArgumentOutOfRangeException(nameof(queueId));
            if (staffId <= 0) throw new ArgumentOutOfRangeException(nameof(staffId));

            await using BooklatDbContext db = _contextFactory();
            string isbn = await db.BorrowQueues
                .Where(queue => queue.Id == queueId)
                .Select(queue => queue.Isbn)
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new InvalidOperationException("The book queue entry no longer exists.");
            DateTime now = DateTime.Now;
            await BorrowQueueHoldManager.ReleaseExpiredAsync(db, now, isbn, cancellationToken);
            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);

            BorrowQueue entry = await db.BorrowQueues
                .Include(queue => queue.Borrower)
                .FirstOrDefaultAsync(queue => queue.Id == queueId, cancellationToken)
                ?? throw new InvalidOperationException("The 12-hour pickup hold expired. The reserved copy was released to the next borrower.");
            if (!entry.Notified || entry.NotifiedAt == null || string.IsNullOrWhiteSpace(entry.AccessionNumber))
                throw new InvalidOperationException("This queue entry does not have a reserved copy ready for checkout.");
            await BorrowerBorrowingRules.EnsureEligibleAsync(db, entry.Borrower, cancellationToken);

            BookCopy copy = await db.BookCopies
                .Include(candidate => candidate.Section)
                .FirstOrDefaultAsync(candidate => candidate.AccessionNumber == entry.AccessionNumber, cancellationToken)
                ?? throw new InvalidOperationException("The copy reserved for this borrower no longer exists.");
            if (copy.Status != BookCopyStatuses.QueueReady)
                throw new InvalidOperationException("The reserved copy is no longer available for checkout.");

            Staff staff = await db.Staffs.FirstOrDefaultAsync(candidate => candidate.Id == staffId && candidate.IsActive, cancellationToken)
                ?? throw new InvalidOperationException("The reviewing staff account is no longer active.");
            int loanDays = copy.Section?.SectionName.Contains("Filipiniana", StringComparison.OrdinalIgnoreCase) == true ? 3 : 5;
            db.BorrowTransactions.Add(new BorrowTransaction
            {
                AccessionNumber = copy.AccessionNumber,
                BorrowerId = entry.BorrowerId,
                ProcessedByStaffId = staff.Id,
                BorrowedAt = now,
                DueDate = now.AddDays(loanDays),
                Status = BorrowTransactionStatuses.Active
            });
            copy.Status = BookCopyStatuses.Borrowed;
            db.BorrowQueues.Remove(entry);
            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }

        public async Task ApproveBorrowRequestAsync(
            int borrowRequestId,
            int staffId,
            CancellationToken cancellationToken = default)
        {
            if (borrowRequestId <= 0) throw new ArgumentOutOfRangeException(nameof(borrowRequestId));
            if (staffId <= 0) throw new ArgumentOutOfRangeException(nameof(staffId));

            await using BooklatDbContext db = _contextFactory();
            BorrowRequest request = await db.BorrowRequests
                .Include(entry => entry.Borrower)
                .Include(entry => entry.BookCopy)
                    .ThenInclude(copy => copy.Section)
                .FirstOrDefaultAsync(entry => entry.Id == borrowRequestId, cancellationToken)
                ?? throw new InvalidOperationException("The borrow request no longer exists.");
            if (request.Status != BorrowRequestStatuses.Pending)
                throw new InvalidOperationException("This borrow request has already been processed.");
            if (request.BookCopy.Status != BookCopyStatuses.BorrowRequestPending)
                throw new InvalidOperationException("The reserved copy is no longer available for this request.");
            await BorrowerBorrowingRules.EnsureEligibleAsync(db, request.Borrower, cancellationToken);

            Staff staff = await db.Staffs.FirstOrDefaultAsync(candidate => candidate.Id == staffId && candidate.IsActive, cancellationToken)
                ?? throw new InvalidOperationException("The reviewing staff account is no longer active.");
            DateTime now = DateTime.Now;
            int loanDays = request.BookCopy.Section?.SectionName.Contains("Filipiniana", StringComparison.OrdinalIgnoreCase) == true ? 3 : 5;
            db.BorrowTransactions.Add(new BorrowTransaction
            {
                AccessionNumber = request.AccessionNumber,
                BorrowerId = request.BorrowerId,
                ProcessedByStaffId = staff.Id,
                BorrowedAt = now,
                DueDate = now.AddDays(loanDays),
                Status = BorrowTransactionStatuses.Active
            });
            request.BookCopy.Status = BookCopyStatuses.Borrowed;
            request.Status = BorrowRequestStatuses.Approved;
            request.ReviewedByStaffId = staff.Id;
            request.ReviewedAt = now;
            request.RejectReason = null;
            await db.SaveChangesAsync(cancellationToken);
        }

        public async Task RejectBorrowRequestAsync(
            int borrowRequestId,
            int staffId,
            CancellationToken cancellationToken = default)
        {
            if (borrowRequestId <= 0) throw new ArgumentOutOfRangeException(nameof(borrowRequestId));
            if (staffId <= 0) throw new ArgumentOutOfRangeException(nameof(staffId));

            await using BooklatDbContext db = _contextFactory();
            BorrowRequest request = await db.BorrowRequests
                .Include(entry => entry.BookCopy)
                .FirstOrDefaultAsync(entry => entry.Id == borrowRequestId, cancellationToken)
                ?? throw new InvalidOperationException("The borrow request no longer exists.");
            if (request.Status != BorrowRequestStatuses.Pending)
                throw new InvalidOperationException("This borrow request has already been processed.");
            Staff staff = await db.Staffs.FirstOrDefaultAsync(candidate => candidate.Id == staffId && candidate.IsActive, cancellationToken)
                ?? throw new InvalidOperationException("The reviewing staff account is no longer active.");

            request.Status = BorrowRequestStatuses.Rejected;
            request.ReviewedByStaffId = staff.Id;
            request.ReviewedAt = DateTime.Now;
            request.RejectReason = "Request rejected by librarian.";
            if (request.BookCopy.Status == BookCopyStatuses.BorrowRequestPending)
                request.BookCopy.Status = BookCopyStatuses.Available;
            await db.SaveChangesAsync(cancellationToken);
        }

        public async Task RemoveQueueEntryAsync(int queueId, CancellationToken cancellationToken = default)
        {
            if (queueId <= 0) throw new ArgumentOutOfRangeException(nameof(queueId));

            await using BooklatDbContext db = _contextFactory();
            BorrowQueue entry = await db.BorrowQueues
                .FirstOrDefaultAsync(queue => queue.Id == queueId, cancellationToken)
                ?? throw new InvalidOperationException("The book queue entry no longer exists.");
            if (entry.Notified)
                throw new InvalidOperationException("A queue entry already marked ready cannot be removed here.");

            db.BorrowQueues.Remove(entry);
            await db.SaveChangesAsync(cancellationToken);
        }
    }
}
