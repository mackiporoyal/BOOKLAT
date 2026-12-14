#nullable enable
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BOOKLAT.Database;
using BOOKLAT.Models;
using Microsoft.EntityFrameworkCore;

namespace BOOKLAT.Core.Borrowing
{
    public static class BorrowerBorrowingRules
    {
        public const int MinimumCreditScore = 60;

        public static async Task EnsureEligibleAsync(
            BooklatDbContext db,
            Borrower borrower,
            CancellationToken cancellationToken = default)
        {
            if (!borrower.IsActive || !borrower.IsVerified || !borrower.IdVerificationStatus)
                throw new InvalidOperationException("The borrower account must be active and identity-verified before borrowing.");

            int score = borrower.CreditScore ?? 0;
            if (score < MinimumCreditScore)
                throw new InvalidOperationException($"The borrower's credit score is {score}; at least {MinimumCreditScore} is required.");

            DateTime today = DateTime.Today;
            bool hasOverdueLoan = await db.BorrowTransactions.AnyAsync(transaction =>
                transaction.BorrowerId == borrower.SchoolId &&
                (transaction.Status == BorrowTransactionStatuses.Overdue ||
                 transaction.Status == BorrowTransactionStatuses.Active && transaction.DueDate < today),
                cancellationToken);
            if (hasOverdueLoan)
                throw new InvalidOperationException("The borrower has an overdue loan and cannot borrow another book until it is resolved.");
        }
    }
}
