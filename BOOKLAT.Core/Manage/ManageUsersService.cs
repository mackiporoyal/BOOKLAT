#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Threading;
using System.Threading.Tasks;
using BOOKLAT.Database;
using BOOKLAT.Models;
using Microsoft.EntityFrameworkCore;

namespace BOOKLAT.Core.Manage
{
    public sealed record ManageUserLoan(
        string Title,
        DateTime BorrowedAt,
        DateTime DueDate,
        string Status,
        decimal PendingPenalty);

    public sealed record ManageUserAccount(
        string Id,
        string AccountType,
        string FirstName,
        string LastName,
        string Email,
        string Role,
        bool IsActive,
        bool IsVerified,
        int CreditScore,
        int UnreturnedBooks,
        decimal PendingPenalty,
        IReadOnlyList<ManageUserLoan> BorrowingRows)
    {
        public string FullName => $"{FirstName} {LastName}".Trim();
        public bool CanDeactivate => AccountType == "Borrower" && UnreturnedBooks == 0 && PendingPenalty <= 0m;
    }

    public sealed record ManageBorrowerCommand(
        string Id,
        string FirstName,
        string LastName,
        string Email,
        string Role);

    public sealed record AdminStaffCommand(
        string Username,
        string FirstName,
        string LastName,
        string Email,
        string Role,
        string Password);

    public sealed record AuthenticatedStaff(
        int Id,
        string Username,
        string FirstName,
        string LastName,
        string Role);

    public sealed class ManageUsersService
    {
        private readonly Func<BooklatDbContext> _contextFactory;

        public ManageUsersService()
            : this(() => new BooklatDbContext())
        {
        }

        public ManageUsersService(Func<BooklatDbContext> contextFactory)
        {
            _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
        }

        public async Task<AuthenticatedStaff?> AuthenticateStaffAsync(
            string username,
            string password,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
                return null;

            await using BooklatDbContext db = _contextFactory();
            var staff = await db.Staffs
                .AsNoTracking()
                .Where(candidate => candidate.Username == username.Trim() && candidate.IsActive)
                .Select(candidate => new
                {
                    candidate.Id,
                    candidate.Username,
                    candidate.FirstName,
                    candidate.LastName,
                    candidate.Role,
                    candidate.PasswordHash
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (staff == null || !StaffPasswordHasher.Verify(password, staff.PasswordHash))
                return null;

            return new AuthenticatedStaff(staff.Id, staff.Username, staff.FirstName, staff.LastName, staff.Role);
        }

        public async Task AddAdminStaffAsync(
            AdminStaffCommand command,
            string actorRole,
            CancellationToken cancellationToken = default)
        {
            if (!string.Equals(actorRole, "Librarian", StringComparison.OrdinalIgnoreCase))
                throw new UnauthorizedAccessException("Only a librarian can create admin accounts.");

            ValidateAdminStaff(command);
            await using BooklatDbContext db = _contextFactory();
            string username = command.Username.Trim();
            if (await db.Staffs.AnyAsync(candidate => candidate.Username == username, cancellationToken))
                throw new InvalidOperationException("That username is already in use.");

            db.Staffs.Add(new Staff
            {
                Username = username,
                PasswordHash = StaffPasswordHasher.Hash(command.Password),
                FirstName = command.FirstName.Trim(),
                LastName = command.LastName.Trim(),
                Email = command.Email.Trim(),
                Role = NormalizeStaffRole(command.Role),
                IsActive = true
            });
            await db.SaveChangesAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<ManageUserAccount>> GetUsersAsync(CancellationToken cancellationToken = default)
        {
            await using BooklatDbContext db = _contextFactory();

            var staffAccounts = await db.Staffs
                .AsNoTracking()
                .OrderBy(staff => staff.LastName)
                .ThenBy(staff => staff.FirstName)
                .Select(staff => new
                {
                    staff.Id,
                    staff.FirstName,
                    staff.LastName,
                    staff.Email,
                    staff.Role,
                    staff.IsActive
                })
                .ToListAsync(cancellationToken);

            var borrowerAccounts = await db.Borrowers
                .AsNoTracking()
                .OrderBy(borrower => borrower.LastName)
                .ThenBy(borrower => borrower.FirstName)
                .Select(borrower => new
                {
                    borrower.SchoolId,
                    borrower.FirstName,
                    borrower.LastName,
                    borrower.Email,
                    Role = borrower.Role == "Faculty" ? "Teacher" : borrower.Role,
                    borrower.IsActive,
                    IsVerified = borrower.IsVerified && borrower.IdVerificationStatus,
                    CreditScore = borrower.CreditScore ?? 0
                })
                .ToListAsync(cancellationToken);

            string[] borrowerIds = borrowerAccounts.Select(borrower => borrower.SchoolId).ToArray();
            var transactions = await db.BorrowTransactions
                .AsNoTracking()
                .Where(transaction => borrowerIds.Contains(transaction.BorrowerId))
                .Select(transaction => new
                {
                    transaction.BorrowerId,
                    Title = transaction.BookCopy != null && transaction.BookCopy.BookMaster != null
                        ? transaction.BookCopy.BookMaster.Title
                        : "Unknown title",
                    transaction.BorrowedAt,
                    transaction.DueDate,
                    transaction.Status,
                    PendingPenalty = transaction.Fine != null && transaction.Fine.Status != "Waived" &&
                        transaction.Fine.Amount > transaction.Fine.Payments.Sum(payment => payment.Amount)
                        ? transaction.Fine.Amount - transaction.Fine.Payments.Sum(payment => payment.Amount)
                        : 0m
                })
                .ToListAsync(cancellationToken);

            var loansByBorrower = transactions
                .GroupBy(transaction => transaction.BorrowerId)
                .ToDictionary(
                    group => group.Key,
                    group => (IReadOnlyList<ManageUserLoan>)group
                        .OrderByDescending(transaction => transaction.BorrowedAt)
                        .Select(transaction => new ManageUserLoan(
                            transaction.Title,
                            transaction.BorrowedAt,
                            transaction.DueDate,
                            transaction.Status,
                            transaction.PendingPenalty))
                        .ToList());

            var accounts = staffAccounts.Select(staff => new ManageUserAccount(
                staff.Id.ToString(),
                "Admin",
                staff.FirstName,
                staff.LastName,
                staff.Email,
                staff.Role,
                staff.IsActive,
                true,
                0,
                0,
                0m,
                Array.Empty<ManageUserLoan>())).ToList();

            accounts.AddRange(borrowerAccounts.Select(borrower =>
            {
                IReadOnlyList<ManageUserLoan> loans = loansByBorrower.TryGetValue(borrower.SchoolId, out IReadOnlyList<ManageUserLoan>? borrowerLoans)
                    ? borrowerLoans
                    : Array.Empty<ManageUserLoan>();
                int unreturned = loans.Count(loan => IsUnreturnedStatus(loan.Status));
                decimal pendingPenalty = loans.Sum(loan => loan.PendingPenalty);

                return new ManageUserAccount(
                    borrower.SchoolId,
                    "Borrower",
                    borrower.FirstName,
                    borrower.LastName,
                    borrower.Email,
                    borrower.Role,
                    borrower.IsActive,
                    borrower.IsVerified,
                    borrower.CreditScore,
                    unreturned,
                    pendingPenalty,
                    loans);
            }));

            return accounts
                .OrderBy(account => account.AccountType == "Admin" ? 0 : 1)
                .ThenBy(account => account.LastName)
                .ThenBy(account => account.FirstName)
                .ToList();
        }

        public async Task AddBorrowerAsync(ManageBorrowerCommand command, CancellationToken cancellationToken = default)
        {
            ValidateBorrower(command);
            await using BooklatDbContext db = _contextFactory();

            if (await db.Borrowers.AnyAsync(borrower => borrower.SchoolId == command.Id.Trim(), cancellationToken))
                throw new InvalidOperationException("A borrower with this school ID already exists.");

            db.Borrowers.Add(new Borrower
            {
                SchoolId = command.Id.Trim(),
                FirstName = command.FirstName.Trim(),
                LastName = command.LastName.Trim(),
                Email = command.Email.Trim(),
                Role = NormalizeBorrowerRole(command.Role),
                CreditScore = 100,
                IsActive = true,
                IsVerified = false,
                IdVerificationStatus = false
            });

            await db.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateBorrowerAsync(
            string borrowerId,
            string firstName,
            string lastName,
            string email,
            CancellationToken cancellationToken = default)
        {
            ValidateProfile(firstName, lastName, email);
            await using BooklatDbContext db = _contextFactory();
            Borrower borrower = await db.Borrowers
                .FirstOrDefaultAsync(candidate => candidate.SchoolId == borrowerId, cancellationToken)
                ?? throw new InvalidOperationException("Borrower not found.");

            borrower.FirstName = firstName.Trim();
            borrower.LastName = lastName.Trim();
            borrower.Email = email.Trim();
            await db.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateStaffAsync(
            int staffId,
            string firstName,
            string lastName,
            string email,
            CancellationToken cancellationToken = default)
        {
            ValidateProfile(firstName, lastName, email);
            await using BooklatDbContext db = _contextFactory();
            Staff staff = await db.Staffs
                .FirstOrDefaultAsync(candidate => candidate.Id == staffId, cancellationToken)
                ?? throw new InvalidOperationException("Admin account not found.");

            staff.FirstName = firstName.Trim();
            staff.LastName = lastName.Trim();
            staff.Email = email.Trim();
            await db.SaveChangesAsync(cancellationToken);
        }

        public async Task VerifyBorrowerAsync(string borrowerId, CancellationToken cancellationToken = default)
        {
            await using BooklatDbContext db = _contextFactory();
            Borrower borrower = await db.Borrowers
                .FirstOrDefaultAsync(candidate => candidate.SchoolId == borrowerId, cancellationToken)
                ?? throw new InvalidOperationException("Borrower not found.");
            if (!borrower.IsActive)
                throw new InvalidOperationException("An inactive borrower cannot be verified.");

            borrower.IsVerified = true;
            borrower.IdVerificationStatus = true;
            await db.SaveChangesAsync(cancellationToken);
        }

        public async Task DeactivateBorrowerAsync(string borrowerId, CancellationToken cancellationToken = default)
        {
            await using BooklatDbContext db = _contextFactory();
            Borrower borrower = await db.Borrowers
                .FirstOrDefaultAsync(candidate => candidate.SchoolId == borrowerId, cancellationToken)
                ?? throw new InvalidOperationException("Borrower not found.");

            bool hasUnreturnedLoans = await db.BorrowTransactions.AnyAsync(transaction =>
                transaction.BorrowerId == borrowerId &&
                (transaction.Status == BorrowTransactionStatuses.Active ||
                 transaction.Status == BorrowTransactionStatuses.Overdue ||
                 transaction.Status == BorrowTransactionStatuses.ReturnPending), cancellationToken);
            if (hasUnreturnedLoans)
                throw new InvalidOperationException("This borrower has one or more unreturned books. Resolve those loans before deactivation.");

            bool hasPendingPenalty = await db.Fines.AnyAsync(fine =>
                fine.BorrowTransaction.BorrowerId == borrowerId &&
                fine.Status != "Waived" &&
                fine.Amount > fine.Payments.Sum(payment => payment.Amount), cancellationToken);
            if (hasPendingPenalty)
                throw new InvalidOperationException("This borrower has an unpaid fine. Resolve it before deactivation.");

            borrower.IsActive = false;
            List<BorrowQueue> queuedEntries = await db.BorrowQueues
                .Where(entry => entry.BorrowerId == borrowerId)
                .ToListAsync(cancellationToken);
            string[] heldAccessionNumbers = queuedEntries
                .Where(entry => !string.IsNullOrWhiteSpace(entry.AccessionNumber))
                .Select(entry => entry.AccessionNumber!)
                .Distinct(StringComparer.Ordinal)
                .ToArray();
            if (heldAccessionNumbers.Length > 0)
            {
                await db.BookCopies
                    .Where(copy => heldAccessionNumbers.Contains(copy.AccessionNumber) && copy.Status == BookCopyStatuses.QueueReady)
                    .ExecuteUpdateAsync(update => update.SetProperty(copy => copy.Status, BookCopyStatuses.Available), cancellationToken);
            }
            db.BorrowQueues.RemoveRange(queuedEntries);
            await db.SaveChangesAsync(cancellationToken);
        }

        private static void ValidateAdminStaff(AdminStaffCommand command)
        {
            ArgumentNullException.ThrowIfNull(command);
            string username = command.Username?.Trim() ?? string.Empty;
            if (username.Length is < 3 or > 32 || username.Any(character =>
                    !char.IsLetterOrDigit(character) && character != '.' && character != '_' && character != '-'))
                throw new ArgumentException("Username must be 3-32 characters and contain only letters, numbers, dots, underscores, or hyphens.", nameof(command));
            ValidateProfile(command.FirstName, command.LastName, command.Email);
            _ = NormalizeStaffRole(command.Role);
            if (string.IsNullOrWhiteSpace(command.Password) || command.Password.Length < 10)
                throw new ArgumentException("Temporary password must contain at least 10 characters.", nameof(command));
        }

        private static string NormalizeStaffRole(string role)
        {
            string normalized = role?.Trim() ?? string.Empty;
            if (string.Equals(normalized, "Librarian", StringComparison.OrdinalIgnoreCase))
                return "Librarian";
            if (string.Equals(normalized, "Student Assistant", StringComparison.OrdinalIgnoreCase))
                return "Student Assistant";
            throw new ArgumentException("Admin role must be Librarian or Student Assistant.", nameof(role));
        }

        private static bool IsUnreturnedStatus(string status) =>
            status == BorrowTransactionStatuses.Active ||
            status == BorrowTransactionStatuses.Overdue ||
            status == BorrowTransactionStatuses.ReturnPending;

        private static void ValidateBorrower(ManageBorrowerCommand command)
        {
            ArgumentNullException.ThrowIfNull(command);
            string id = command.Id?.Trim() ?? string.Empty;
            if (id.Length != 11 || id.Any(character => !char.IsDigit(character)))
                throw new ArgumentException("Borrower ID must be exactly 11 digits.", nameof(command));
            ValidateProfile(command.FirstName, command.LastName, command.Email);
            _ = NormalizeBorrowerRole(command.Role);
        }

        private static void ValidateProfile(string firstName, string lastName, string email)
        {
            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentException("First and last name are required.");
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email is required.");
            try
            {
                _ = new MailAddress(email.Trim());
            }
            catch (FormatException)
            {
                throw new ArgumentException("Enter a valid email address.", nameof(email));
            }
        }

        private static string NormalizeBorrowerRole(string role)
        {
            string normalized = role?.Trim() ?? string.Empty;
            if (!string.Equals(normalized, "Student", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(normalized, "Teacher", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Borrower role must be Student or Teacher.", nameof(role));
            return string.Equals(normalized, "Teacher", StringComparison.OrdinalIgnoreCase) ? "Teacher" : "Student";
        }
    }
}
