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
        int? TransactionId = null);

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

            var queueRequests = await db.BorrowQueues
                .AsNoTracking()
                .Where(queue => queue.BookMaster.IsActive && queue.BookMaster.DeletedByStaffId == null)
                .Select(queue => new ManageRequestItem(
                    $"QUEUE-{queue.Id}",
                    "Book Queue",
                    queue.BorrowerId,
                    $"{queue.Borrower.FirstName} {queue.Borrower.LastName}".Trim(),
                    queue.BookMaster.Title,
                    queue.QueuedAt,
                    queue.Notified ? "Ready for pickup" : "Pending",
                    queue.Notified ? "Borrower has been marked ready for pickup." : "Waiting in the book's FIFO queue.",
                    QueueId: queue.Id))
                .ToListAsync(cancellationToken);

            var accountRequests = await db.Borrowers
                .AsNoTracking()
                .Where(borrower => borrower.IsActive && (!borrower.IsVerified || !borrower.IdVerificationStatus))
                .Select(borrower => new ManageRequestItem(
                    $"ACCOUNT-{borrower.Id}",
                    "New Account",
                    borrower.Id,
                    $"{borrower.FirstName} {borrower.LastName}".Trim(),
                    $"{(borrower.Role == "Faculty" ? "Teacher" : borrower.Role)} account · {borrower.Email}",
                    null,
                    "Pending",
                    "New borrower account awaiting identity verification."))
                .ToListAsync(cancellationToken);

            var returnRequests = await db.BorrowTransactions
                .AsNoTracking()
                .Where(transaction => transaction.Status == BorrowTransactionStatuses.ReturnPending)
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
                        :                    transaction.ReturnNote,
                    null,
                    transaction.Id))
                .ToListAsync(cancellationToken);

            return queueRequests
                .Concat(accountRequests)
                .Concat(returnRequests)
                .OrderByDescending(request => request.SubmittedAt ?? DateTime.MinValue)
                .ThenBy(request => request.RequestId, StringComparer.Ordinal)
                .ToList();
        }

        public async Task MarkQueueReadyAsync(int queueId, CancellationToken cancellationToken = default)
        {
            if (queueId <= 0) throw new ArgumentOutOfRangeException(nameof(queueId));

            await using BooklatDbContext db = _contextFactory();
            BorrowQueue entry = await db.BorrowQueues
                .Include(queue => queue.BookMaster)
                .FirstOrDefaultAsync(queue => queue.Id == queueId, cancellationToken)
                ?? throw new InvalidOperationException("The book queue entry no longer exists.");

            if (entry.Notified)
                throw new InvalidOperationException("This queue entry is already marked ready for pickup.");

            bool isFirstInQueue = !await db.BorrowQueues.AnyAsync(other =>
                other.Isbn == entry.Isbn &&
                (other.QueuedAt < entry.QueuedAt || other.QueuedAt == entry.QueuedAt && other.Id < entry.Id), cancellationToken);
            if (!isFirstInQueue)
                throw new InvalidOperationException("Only the first borrower in the FIFO queue can be marked ready.");

            bool hasAvailableCopy = await db.BookCopies.AnyAsync(copy =>
                copy.Isbn == entry.Isbn && copy.Status == BookCopyStatuses.Available, cancellationToken);
            if (!hasAvailableCopy)
                throw new InvalidOperationException("There is no available copy to assign to the first borrower in this queue.");

            entry.Notified = true;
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
