using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using BOOKLAT.Database;
using BOOKLAT.Models;
using Microsoft.EntityFrameworkCore;

namespace BOOKLAT.Core.Borrowing
{
    internal static class BorrowQueueHoldManager
    {
        public static async Task ReleaseExpiredAsync(
            BooklatDbContext db,
            DateTime now,
            string? isbn = null,
            CancellationToken cancellationToken = default)
        {
            DateTime expirationCutoff = now.AddHours(-BorrowQueue.PickupHoldHours);
            List<BorrowQueue> expiredEntries = await db.BorrowQueues
                .Where(entry => entry.Notified &&
                    (isbn == null || entry.Isbn == isbn) &&
                    (entry.NotifiedAt.HasValue
                        ? entry.NotifiedAt.Value <= expirationCutoff
                        : entry.QueuedAt <= expirationCutoff))
                .ToListAsync(cancellationToken);

            foreach (BorrowQueue entry in expiredEntries)
            {
                if (!string.IsNullOrWhiteSpace(entry.AccessionNumber))
                {
                    BookCopy? copy = await db.BookCopies
                        .FirstOrDefaultAsync(candidate => candidate.AccessionNumber == entry.AccessionNumber, cancellationToken);
                    if (copy?.Status == BookCopyStatuses.QueueReady)
                        copy.Status = BookCopyStatuses.Available;
                }

                db.BorrowQueues.Remove(entry);
            }

            if (expiredEntries.Count > 0)
                await db.SaveChangesAsync(cancellationToken);
        }
    }
}
