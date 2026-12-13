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
    public sealed record ManageActivityLogItem(
        DateTime Timestamp,
        string Stream,
        string Actor,
        string Action,
        string Details);

    public sealed class ManageActivityLogService
    {
        private readonly Func<BooklatDbContext> _contextFactory;

        public ManageActivityLogService()
            : this(() => new BooklatDbContext())
        {
        }

        public ManageActivityLogService(Func<BooklatDbContext> contextFactory)
        {
            _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
        }

        public async Task<IReadOnlyList<ManageActivityLogItem>> GetRecentAsync(int limit = 1000, CancellationToken cancellationToken = default)
        {
            if (limit is < 1 or > 10000) throw new ArgumentOutOfRangeException(nameof(limit));
            await using BooklatDbContext db = _contextFactory();
            var rows = await db.ActivityLogs
                .AsNoTracking()
                .OrderByDescending(entry => entry.Timestamp)
                .ThenByDescending(entry => entry.Id)
                .Take(limit)
                .Select(entry => new
                {
                    entry.Timestamp,
                    entry.ActionType,
                    entry.Details,
                    Actor = $"{entry.Staff.FirstName} {entry.Staff.LastName}".Trim(),
                    entry.Staff.Role
                })
                .ToListAsync(cancellationToken);

            return rows.Select(entry =>
            {
                int separator = entry.ActionType.IndexOf(':');
                string action = separator > 0 ? entry.ActionType[(separator + 1)..] : entry.ActionType;
                string stream = separator > 0 ? entry.ActionType[..separator] : InferLegacyStream(action, entry.Details);
                string actor = string.IsNullOrWhiteSpace(entry.Actor) ? entry.Role : entry.Actor;
                return new ManageActivityLogItem(entry.Timestamp, stream, actor, action, entry.Details);
            }).ToList();
        }

        public async Task RecordAsync(int staffId, string stream, string action, string details, CancellationToken cancellationToken = default)
        {
            if (staffId <= 0) throw new ArgumentOutOfRangeException(nameof(staffId));
            if (string.IsNullOrWhiteSpace(action)) throw new ArgumentException("Activity action is required.", nameof(action));
            if (string.IsNullOrWhiteSpace(details)) throw new ArgumentException("Activity details are required.", nameof(details));

            await using BooklatDbContext db = _contextFactory();
            bool activeStaff = await db.Staffs.AnyAsync(staff => staff.Id == staffId && staff.IsActive, cancellationToken);
            if (!activeStaff) throw new InvalidOperationException("The active staff account for this activity could not be found.");

            db.ActivityLogs.Add(new ActivityLog
            {
                StaffId = staffId,
                ActionType = $"{NormalizeStream(stream)}:{action.Trim()}",
                Details = details.Trim(),
                Timestamp = DateTime.Now
            });
            await db.SaveChangesAsync(cancellationToken);
        }

        private static string NormalizeStream(string stream) =>
            string.Equals(stream, "Borrower", StringComparison.OrdinalIgnoreCase) ? "Borrower" : "StaffLibrary";

        private static string InferLegacyStream(string action, string details) =>
            action.Contains("borrow", StringComparison.OrdinalIgnoreCase) ||
            action.Contains("return", StringComparison.OrdinalIgnoreCase) ||
            action.Contains("queue", StringComparison.OrdinalIgnoreCase) ||
            details.Contains("borrow", StringComparison.OrdinalIgnoreCase) ||
            details.Contains("return", StringComparison.OrdinalIgnoreCase) ||
            details.Contains("queue", StringComparison.OrdinalIgnoreCase)
                ? "Borrower"
                : "StaffLibrary";
    }
}
