#nullable enable
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BOOKLAT.Database;
using BOOKLAT.Models;
using Microsoft.EntityFrameworkCore;

namespace BOOKLAT.Core.Borrowing
{
    public sealed record ScannedBookDto(
        string Isbn,
        string Title,
        string Author,
        string Synopsis,
        string SectionName,
        int TotalCopies,
        int AvailableCopies,
        int ReturnPendingCopies,
        string ShelfOrRemarks,
        int QueueCount,
        int BorrowedCopies = 0,
        int BorrowRequestPendingCopies = 0);

    public sealed record QueueJoinResult(
        int QueuePosition,
        bool IsAlreadyQueued);

    public sealed record BorrowQueueStatus(
        bool IsQueued,
        bool IsNotified,
        int QueuePosition,
        DateTime? NotifiedAt = null,
        string? AccessionNumber = null);

    public sealed record BorrowQueueEntryDto(
        int Position,
        string BorrowerFirstName,
        string BorrowerLastName,
        DateTime QueuedAt,
        bool IsNotified,
        DateTime? NotifiedAt = null,
        string? AccessionNumber = null);

    public sealed class BorrowingService
    {
        private readonly Func<BooklatDbContext> _contextFactory;

        public BorrowingService()
            : this(() => new BooklatDbContext())
        {
        }

        public BorrowingService(Func<BooklatDbContext> contextFactory)
        {
            _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
        }

        public async Task<ScannedBookDto?> LookupBookByScanCodeAsync(
            string scanCode,
            CancellationToken cancellationToken = default)
        {
            string normalizedCode = scanCode?.Trim().ToUpperInvariant() ?? string.Empty;
            if (normalizedCode.Length == 0)
            {
                throw new ArgumentException("ISBN or accession number is required.", nameof(scanCode));
            }

            await using BooklatDbContext db = _contextFactory();
            await BorrowQueueHoldManager.ReleaseExpiredAsync(db, DateTime.Now, cancellationToken: cancellationToken);
            string isbn = normalizedCode;
            if (normalizedCode.StartsWith("ACC-", StringComparison.Ordinal))
            {
                isbn = await db.BookCopies
                    .AsNoTracking()
                    .Where(copy => copy.AccessionNumber == normalizedCode)
                    .Select(copy => copy.Isbn)
                    .FirstOrDefaultAsync(cancellationToken) ?? string.Empty;
            }
            else
            {
                string compactCode = KeepIsbnCharacters(normalizedCode);
                isbn = await db.BookMasters
                    .AsNoTracking()
                    .Where(book => book.IsActive && book.DeletedByStaffId == null &&
                        (book.Isbn == normalizedCode ||
                         book.Isbn.Replace("-", "").Replace(" ", "") == compactCode))
                    .Select(book => book.Isbn)
                    .FirstOrDefaultAsync(cancellationToken) ?? string.Empty;
            }

            if (isbn.Length == 0) return null;

            var bookData = await db.BookMasters
                .AsNoTracking()
                .Where(book => book.Isbn == isbn && book.IsActive && book.DeletedByStaffId == null)
                .Select(book => new
                {
                    book.Isbn,
                    book.Title,
                    book.Author,
                    book.Synopsis,
                    QueueCount = book.BorrowQueues.Count(),
                    Copies = book.Copies.Select(copy => new
                    {
                        copy.Status,
                        copy.Remarks,
                        SectionName = copy.Section != null ? copy.Section.SectionName : "Circulation"
                    }).ToList()
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (bookData is null) return null;

            int available = bookData.Copies.Count(copy =>
                string.Equals(copy.Status, BookCopyStatuses.Available, StringComparison.OrdinalIgnoreCase));
            int returnPending = bookData.Copies.Count(copy =>
                string.Equals(copy.Status, BookCopyStatuses.ReturnPending, StringComparison.OrdinalIgnoreCase));
            int borrowed = bookData.Copies.Count(copy =>
                string.Equals(copy.Status, BookCopyStatuses.Borrowed, StringComparison.OrdinalIgnoreCase));
            int borrowRequestPending = bookData.Copies.Count(copy =>
                string.Equals(copy.Status, BookCopyStatuses.BorrowRequestPending, StringComparison.OrdinalIgnoreCase));
            string section = bookData.Copies.Select(copy => copy.SectionName).FirstOrDefault() ?? "Circulation";
            string remarks = bookData.Copies.Select(copy => copy.Remarks)
                .FirstOrDefault(value => !string.IsNullOrWhiteSpace(value)) ?? string.Empty;

            return new ScannedBookDto(
                bookData.Isbn,
                bookData.Title,
                bookData.Author,
                bookData.Synopsis,
                section,
                bookData.Copies.Count,
                available,
                returnPending,
                remarks,
                bookData.QueueCount,
                borrowed,
                borrowRequestPending);
        }

        public async Task<IReadOnlyList<BorrowQueueEntryDto>> GetQueueEntriesAsync(
            string isbn,
            CancellationToken cancellationToken = default)
        {
            string normalizedIsbn = isbn?.Trim() ?? string.Empty;
            if (normalizedIsbn.Length == 0) throw new ArgumentException("ISBN is required.", nameof(isbn));

            await using BooklatDbContext db = _contextFactory();
            await BorrowQueueHoldManager.ReleaseExpiredAsync(db, DateTime.Now, normalizedIsbn, cancellationToken);
            var requests = await db.BorrowQueues
                .AsNoTracking()
                .Where(request => request.Isbn == normalizedIsbn &&
                    request.BookMaster.IsActive && request.BookMaster.DeletedByStaffId == null)
                .OrderBy(request => request.QueuedAt)
                .ThenBy(request => request.Id)
                .Select(request => new
                {
                    request.Id,
                    request.Borrower.FirstName,
                    request.Borrower.LastName,
                    request.QueuedAt,
                    request.Notified,
                    request.NotifiedAt,
                    request.AccessionNumber
                })
                .ToListAsync(cancellationToken);

            return requests
                .Select((request, index) => new BorrowQueueEntryDto(
                    index + 1,
                    request.FirstName,
                    request.LastName,
                    request.QueuedAt,
                    request.Notified,
                    request.NotifiedAt,
                    request.AccessionNumber))
                .ToList();
        }

        public async Task<BorrowQueueStatus> GetQueueStatusAsync(
            string borrowerId,
            string isbn,
            CancellationToken cancellationToken = default)
        {
            string normalizedBorrowerId = NormalizeBorrowerId(borrowerId);
            string normalizedIsbn = isbn?.Trim() ?? string.Empty;
            if (normalizedIsbn.Length == 0) throw new ArgumentException("ISBN is required.", nameof(isbn));

            await using BooklatDbContext db = _contextFactory();
            await BorrowQueueHoldManager.ReleaseExpiredAsync(db, DateTime.Now, normalizedIsbn, cancellationToken);
            var requests = await db.BorrowQueues
                .AsNoTracking()
                .Where(request => request.Isbn == normalizedIsbn)
                .OrderBy(request => request.QueuedAt)
                .ThenBy(request => request.Id)
                .Select(request => new { request.Id, request.BorrowerId, request.Notified, request.NotifiedAt, request.AccessionNumber })
                .ToListAsync(cancellationToken);

            var ownRequest = requests.FirstOrDefault(request => request.BorrowerId == normalizedBorrowerId);
            if (ownRequest is null) return new BorrowQueueStatus(false, false, 0);

            int position = requests.FindIndex(request => request.Id == ownRequest.Id) + 1;
            return new BorrowQueueStatus(true, ownRequest.Notified, position, ownRequest.NotifiedAt, ownRequest.AccessionNumber);
        }

        public async Task<QueueJoinResult> AddToQueueAsync(
            string borrowerId,
            string isbn,
            CancellationToken cancellationToken = default)
        {
            string normalizedBorrowerId = NormalizeBorrowerId(borrowerId);
            string normalizedIsbn = isbn?.Trim() ?? string.Empty;
            if (normalizedIsbn.Length == 0) throw new ArgumentException("ISBN is required.", nameof(isbn));

            await using BooklatDbContext db = _contextFactory();
            await BorrowQueueHoldManager.ReleaseExpiredAsync(db, DateTime.Now, normalizedIsbn, cancellationToken);
            Borrower borrower = await db.Borrowers
                .FirstOrDefaultAsync(candidate => candidate.SchoolId == normalizedBorrowerId, cancellationToken)
                ?? throw new InvalidOperationException("No borrower was found with that school ID.");

            await BorrowerBorrowingRules.EnsureEligibleAsync(db, borrower, cancellationToken);

            bool bookExists = await db.BookMasters.AnyAsync(book =>
                book.Isbn == normalizedIsbn && book.IsActive && book.DeletedByStaffId == null, cancellationToken);
            if (!bookExists) throw new InvalidOperationException("The selected book is no longer in the catalog.");

            bool alreadyBorrowing = await db.BorrowTransactions.AnyAsync(transaction =>
                transaction.BorrowerId == borrower.SchoolId && transaction.BookCopy != null && transaction.BookCopy.Isbn == normalizedIsbn &&
                (transaction.Status == BorrowTransactionStatuses.Active ||
                 transaction.Status == BorrowTransactionStatuses.Overdue ||
                 transaction.Status == BorrowTransactionStatuses.ReturnPending), cancellationToken);
            if (alreadyBorrowing)
            {
                throw new InvalidOperationException("This borrower already has an active loan for this title.");
            }

            BorrowQueue? existingRequest = await db.BorrowQueues
                .FirstOrDefaultAsync(request => request.BorrowerId == borrower.SchoolId && request.Isbn == normalizedIsbn, cancellationToken);
            if (existingRequest is not null)
            {
                int currentPosition = await db.BorrowQueues
                    .CountAsync(request => request.Isbn == normalizedIsbn &&
                        (request.QueuedAt < existingRequest.QueuedAt ||
                         request.QueuedAt == existingRequest.QueuedAt && request.Id <= existingRequest.Id), cancellationToken);
                return new QueueJoinResult(currentPosition, true);
            }

            BorrowQueue queueEntry = new()
            {
                BorrowerId = borrower.SchoolId,
                Isbn = normalizedIsbn,
                QueuedAt = DateTime.Now,
                Notified = false
            };
            db.BorrowQueues.Add(queueEntry);
            await db.SaveChangesAsync(cancellationToken);

            int position = await db.BorrowQueues
                .CountAsync(request => request.Isbn == normalizedIsbn &&
                    (request.QueuedAt < queueEntry.QueuedAt ||
                     request.QueuedAt == queueEntry.QueuedAt && request.Id <= queueEntry.Id), cancellationToken);
            return new QueueJoinResult(position, false);
        }

        public async Task<bool> HasPendingBorrowRequestAsync(
            string borrowerId,
            string isbn,
            CancellationToken cancellationToken = default)
        {
            string normalizedBorrowerId = NormalizeBorrowerId(borrowerId);
            string normalizedIsbn = isbn?.Trim() ?? string.Empty;
            if (normalizedIsbn.Length == 0) throw new ArgumentException("ISBN is required.", nameof(isbn));

            await using BooklatDbContext db = _contextFactory();
            return await db.BorrowRequests.AnyAsync(request =>
                request.BorrowerId == normalizedBorrowerId && request.Isbn == normalizedIsbn &&
                request.Status == BorrowRequestStatuses.Pending, cancellationToken);
        }

        public async Task SubmitBorrowRequestAsync(
            string borrowerId,
            string isbn,
            CancellationToken cancellationToken = default)
        {
            string normalizedBorrowerId = NormalizeBorrowerId(borrowerId);
            string normalizedIsbn = isbn?.Trim() ?? string.Empty;
            if (normalizedIsbn.Length == 0) throw new ArgumentException("ISBN is required.", nameof(isbn));

            await using BooklatDbContext db = _contextFactory();
            await BorrowQueueHoldManager.ReleaseExpiredAsync(db, DateTime.Now, normalizedIsbn, cancellationToken);
            Borrower borrower = await db.Borrowers
                .FirstOrDefaultAsync(candidate => candidate.SchoolId == normalizedBorrowerId, cancellationToken)
                ?? throw new InvalidOperationException("No borrower was found with that school ID.");
            await BorrowerBorrowingRules.EnsureEligibleAsync(db, borrower, cancellationToken);

            bool bookExists = await db.BookMasters.AnyAsync(book =>
                book.Isbn == normalizedIsbn && book.IsActive && book.DeletedByStaffId == null, cancellationToken);
            if (!bookExists) throw new InvalidOperationException("The selected book is no longer in the catalog.");

            bool alreadyBorrowing = await db.BorrowTransactions.AnyAsync(transaction =>
                transaction.BorrowerId == borrower.SchoolId && transaction.BookCopy != null && transaction.BookCopy.Isbn == normalizedIsbn &&
                (transaction.Status == BorrowTransactionStatuses.Active ||
                 transaction.Status == BorrowTransactionStatuses.Overdue ||
                 transaction.Status == BorrowTransactionStatuses.ReturnPending), cancellationToken);
            if (alreadyBorrowing)
                throw new InvalidOperationException("This borrower already has an active loan for this title.");

            bool alreadyRequested = await db.BorrowRequests.AnyAsync(request =>
                request.BorrowerId == borrower.SchoolId && request.Isbn == normalizedIsbn &&
                request.Status == BorrowRequestStatuses.Pending, cancellationToken);
            if (alreadyRequested)
                throw new InvalidOperationException("This borrower already has a pending borrow request for this title.");

            bool queueExists = await db.BorrowQueues.AnyAsync(request => request.Isbn == normalizedIsbn, cancellationToken);
            if (queueExists)
                throw new InvalidOperationException("This title already has a FIFO queue. Join the queue to preserve its order.");

            await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
            BookCopy? copy = await db.BookCopies
                .Include(candidate => candidate.Section)
                .Where(candidate => candidate.Isbn == normalizedIsbn && candidate.Status == BookCopyStatuses.Available)
                .OrderBy(candidate => candidate.AccessionNumber)
                .FirstOrDefaultAsync(cancellationToken);
            if (copy == null)
                throw new InvalidOperationException("No copy is currently available. Join the FIFO queue instead.");

            int claimed = await db.BookCopies
                .Where(candidate => candidate.AccessionNumber == copy.AccessionNumber && candidate.Status == BookCopyStatuses.Available)
                .ExecuteUpdateAsync(update => update.SetProperty(candidate => candidate.Status, BookCopyStatuses.BorrowRequestPending), cancellationToken);
            if (claimed != 1)
                throw new InvalidOperationException("That copy was just requested by someone else. Refresh the book details and try again.");

            copy.Status = BookCopyStatuses.BorrowRequestPending;
            db.BorrowRequests.Add(new BorrowRequest
            {
                BorrowerId = borrower.SchoolId,
                Isbn = normalizedIsbn,
                AccessionNumber = copy.AccessionNumber,
                RequestedAt = DateTime.Now,
                Status = BorrowRequestStatuses.Pending
            });
            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }

        public async Task CancelBorrowRequestAsync(
            string borrowerId,
            string isbn,
            CancellationToken cancellationToken = default)
        {
            string normalizedBorrowerId = NormalizeBorrowerId(borrowerId);
            string normalizedIsbn = isbn?.Trim() ?? string.Empty;
            if (normalizedIsbn.Length == 0) throw new ArgumentException("ISBN is required.", nameof(isbn));

            await using BooklatDbContext db = _contextFactory();
            BorrowRequest request = await db.BorrowRequests
                .Include(entry => entry.BookCopy)
                .FirstOrDefaultAsync(entry => entry.BorrowerId == normalizedBorrowerId && entry.Isbn == normalizedIsbn &&
                    entry.Status == BorrowRequestStatuses.Pending, cancellationToken)
                ?? throw new InvalidOperationException("The pending borrow request no longer exists.");

            request.Status = BorrowRequestStatuses.Cancelled;
            if (request.BookCopy.Status == BookCopyStatuses.BorrowRequestPending)
                request.BookCopy.Status = BookCopyStatuses.Available;
            await db.SaveChangesAsync(cancellationToken);
        }

        public async Task ClearQueueAsync(
            string borrowerId,
            string isbn,
            CancellationToken cancellationToken = default)
        {
            string normalizedBorrowerId = NormalizeBorrowerId(borrowerId);
            string normalizedIsbn = isbn?.Trim() ?? string.Empty;
            if (normalizedIsbn.Length == 0) throw new ArgumentException("ISBN is required.", nameof(isbn));

            await using BooklatDbContext db = _contextFactory();
            BorrowQueue? request = await db.BorrowQueues
                .FirstOrDefaultAsync(entry => entry.BorrowerId == normalizedBorrowerId && entry.Isbn == normalizedIsbn, cancellationToken);
            if (request is null) return;
            if (request.Notified)
            {
                throw new InvalidOperationException("This request has already been processed for pickup and cannot be cancelled here.");
            }

            db.BorrowQueues.Remove(request);
            await db.SaveChangesAsync(cancellationToken);
        }

        private static string NormalizeBorrowerId(string borrowerId)
        {
            string normalizedId = borrowerId?.Trim() ?? string.Empty;
            if (normalizedId.Length != 11 || normalizedId.Any(character => !char.IsDigit(character)))
            {
                throw new ArgumentException("Borrower ID must be exactly 11 digits.", nameof(borrowerId));
            }
            return normalizedId;
        }

        private static string KeepIsbnCharacters(string value) =>
            new(value.Where(character => char.IsDigit(character) || character == 'X').ToArray());
    }
}
