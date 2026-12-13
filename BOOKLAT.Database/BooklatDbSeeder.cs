#nullable enable
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BOOKLAT.Models;
using Microsoft.EntityFrameworkCore;

namespace BOOKLAT.Database
{
    public static class BooklatDbSeeder
    {
        private static readonly TimeZoneInfo ManilaTimeZone = ResolveManilaTimeZone();

        private static DateTime GetManilaNow() =>
            TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, ManilaTimeZone);

        private static TimeZoneInfo ResolveManilaTimeZone()
        {
            foreach (var id in new[] { "Asia/Manila", "Singapore Standard Time" })
            {
                try
                {
                    return TimeZoneInfo.FindSystemTimeZoneById(id);
                }
                catch (TimeZoneNotFoundException)
                {
                }
            }

            return TimeZoneInfo.Utc;
        }

        public static async Task SeedAsync(BooklatDbContext db, CancellationToken ct = default)
        {
            if (db == null) throw new ArgumentNullException(nameof(db));

            await db.Database.MigrateAsync(ct);

            if (await db.BookMasters.AnyAsync(ct))
                return;

            DateTime seedNow = GetManilaNow();

            // 1. Library Sections
            var circulation = new Section { SectionName = "Circulation" };
            var filipiniana = new Section { SectionName = "Filipiniana" };
            var reserved = new Section { SectionName = "Reserved" };
            var reference = new Section { SectionName = "Reference" };
            db.Sections.AddRange(circulation, filipiniana, reserved, reference);

            // 2. Categories (LCC-aligned)
            var scienceCat = new Category { Id = "Q", CategoryName = "Science" };
            var techCat = new Category { Id = "T", CategoryName = "Technology" };
            var historyCat = new Category { Id = "D", CategoryName = "Philippine History" };
            db.Categories.AddRange(scienceCat, techCat, historyCat);

            // 3. Staff
            var librarian = new Staff
            {
                Username = "mreyes",
                FirstName = "Maria",
                LastName = "Reyes",
                Email = "mreyes@sti.edu.ph",
                PasswordHash = "SEED_HASH_CHANGE_IN_PROD",
                Role = "Librarian",
                IsActive = true
            };
            db.Staffs.Add(librarian);
            await db.SaveChangesAsync(ct);

            // 4. Borrowers
            var studentOne = new Borrower
            {
                SchoolId = "02000123456",
                FirstName = "Juan",
                LastName = "Dela Cruz",
                Email = "juan.delacruz@sti.edu.ph",
                Role = "Student",
                CreditScore = 92,
                IsVerified = true,
                IdVerificationStatus = true,
                IsActive = true
            };

            var studentTwo = new Borrower
            {
                SchoolId = "02000123457",
                FirstName = "Ana",
                LastName = "Cruz",
                Email = "ana.cruz@sti.edu.ph",
                Role = "Student",
                CreditScore = 85,
                IsVerified = true,
                IdVerificationStatus = true,
                IsActive = true
            };
            db.Borrowers.AddRange(studentOne, studentTwo);

            // 5. Books (ISBN-13 and ISBN-10 test books)
            var physics = new BookMaster
            {
                Isbn = "978-0-00-000001-0",
                Title = "Physics for Scientists",
                Author = "Author Name",
                Publisher = "Publisher Name",
                YearPublished = 2024,
                Pages = 320,
                CategoryCode = scienceCat.Id,
                Synopsis = "A clear introduction to mechanics, waves and thermodynamics, with worked examples and practice problems for first-year science students.",
                AddedByStaffId = librarian.Id,
                IsActive = true
            };

            var cleanCode = new BookMaster
            {
                Isbn = "978-0-13-235088-4",
                Title = "Clean Code",
                Author = "Robert C. Martin",
                Publisher = "Prentice Hall",
                YearPublished = 2008,
                Pages = 464,
                CategoryCode = techCat.Id,
                Synopsis = "A handbook of agile software craftsmanship covering meaningful names, functions, unit testing, refactoring, and clean system architecture.",
                AddedByStaffId = librarian.Id,
                IsActive = true
            };

            var discreteMath = new BookMaster
            {
                Isbn = "978-1-25-967651-2",
                Title = "Discrete Mathematics",
                Author = "Kenneth H. Rosen",
                Publisher = "McGraw-Hill",
                YearPublished = 2019,
                Pages = 1072,
                CategoryCode = scienceCat.Id,
                Synopsis = "Foundational coverage of logic, set theory, proofs, combinatorics, graph theory, and discrete probability for computer science students.",
                AddedByStaffId = librarian.Id,
                IsActive = true
            };

            var kasaysayan = new BookMaster
            {
                Isbn = "978-9-71-000042-1",
                Title = "Kasaysayan ng Pilipinas",
                Author = "Filipiniana Editorial",
                Publisher = "Manila Academic Press",
                YearPublished = 2022,
                Pages = 288,
                CategoryCode = historyCat.Id,
                Synopsis = "Comprehensive survey of Philippine history, civic development, and archival primary sources curated for the Filipiniana reading room.",
                AddedByStaffId = librarian.Id,
                IsActive = true
            };

            var sampleIsbn13 = new BookMaster
            {
                Isbn = "979-8-21-848244-2",
                Title = "Sample ISBN Edition",
                Author = "STI Library Catalog",
                Publisher = "BOOKLAT Press",
                YearPublished = 2025,
                Pages = 240,
                CategoryCode = techCat.Id,
                Synopsis = "Sample book entry matching the 979-8-218-48244-2 ISBN barcode for webcam verification.",
                AddedByStaffId = librarian.Id,
                IsActive = true
            };

            db.BookMasters.AddRange(physics, cleanCode, discreteMath, kasaysayan, sampleIsbn13);
            await db.SaveChangesAsync(ct);

            // 6. Book Copies:
            // Physics has 2 Available + 1 ReturnPending => "2 of 3 copies available" excluding ReturnPending
            // Discrete Math has 0 Available + 1 ReturnPending => "Return pending"
            var copyPhysics1 = new BookCopy
            {
                AccessionNumber = "ACC-2026-0140",
                Isbn = physics.Isbn,
                SectionId = circulation.Id,
                Status = "Available",
                AcquisitionSource = "Purchase",
                Cost = 850.00m,
                Remarks = "Shelf A-01"
            };

            var copyPhysics2 = new BookCopy
            {
                AccessionNumber = "ACC-2026-0141",
                Isbn = physics.Isbn,
                SectionId = circulation.Id,
                Status = "Available",
                AcquisitionSource = "Purchase",
                Cost = 850.00m,
                Remarks = "Shelf A-01"
            };

            var copyPhysicsPending = new BookCopy
            {
                AccessionNumber = "ACC-2026-0142",
                Isbn = physics.Isbn,
                SectionId = circulation.Id,
                Status = "ReturnPending",
                AcquisitionSource = "Purchase",
                Cost = 850.00m,
                Remarks = "Pending librarian return check"
            };

            var copyCleanCode1 = new BookCopy
            {
                AccessionNumber = "ACC-2026-0143",
                Isbn = cleanCode.Isbn,
                SectionId = circulation.Id,
                Status = BookCopyStatuses.Borrowed,
                AcquisitionSource = "Donation",
                Cost = 0.00m,
                Remarks = "Return demo loan"
            };

            var copyDiscretePending = new BookCopy
            {
                AccessionNumber = "ACC-2026-0144",
                Isbn = discreteMath.Isbn,
                SectionId = reserved.Id,
                Status = "ReturnPending",
                AcquisitionSource = "Purchase",
                Cost = 1250.00m,
                Remarks = "Overdue return submitted at desk"
            };

            var copyKasaysayan1 = new BookCopy
            {
                AccessionNumber = "ACC-2026-0145",
                Isbn = kasaysayan.Isbn,
                SectionId = filipiniana.Id,
                Status = "Available",
                AcquisitionSource = "Purchase",
                Cost = 640.00m,
                Remarks = "Filipiniana shelf F-02"
            };

            var copySample1 = new BookCopy
            {
                AccessionNumber = "ACC-2026-0146",
                Isbn = sampleIsbn13.Isbn,
                SectionId = circulation.Id,
                Status = "Available",
                AcquisitionSource = "Purchase",
                Cost = 500.00m,
                Remarks = "Scanner test copy"
            };

            db.BookCopies.AddRange(
                copyPhysics1, copyPhysics2, copyPhysicsPending,
                copyCleanCode1, copyDiscretePending, copyKasaysayan1, copySample1);
            await db.SaveChangesAsync(ct);

            // 7. Borrow Transactions (including ReturnPending & overdue examples)
            var txActiveCleanCode = new BorrowTransaction
            {
                AccessionNumber = copyCleanCode1.AccessionNumber,
                BorrowerId = studentOne.SchoolId,
                ProcessedByStaffId = librarian.Id,
                BorrowedAt = seedNow.AddDays(-2),
                DueDate = seedNow.AddDays(3),
                Status = BorrowTransactionStatuses.Active
            };

            var txPendingPhysics = new BorrowTransaction
            {
                AccessionNumber = copyPhysicsPending.AccessionNumber,
                BorrowerId = studentOne.SchoolId,
                ProcessedByStaffId = librarian.Id,
                BorrowedAt = seedNow.AddDays(-7),
                DueDate = seedNow.AddDays(-2),
                ReturnedAt = null,
                ConditionOnReturn = null,
                PenaltyFee = 20.00m,
                Status = BorrowTransactionStatuses.ReturnPending
            };

            var txPendingDiscrete = new BorrowTransaction
            {
                AccessionNumber = copyDiscretePending.AccessionNumber,
                BorrowerId = studentTwo.SchoolId,
                ProcessedByStaffId = librarian.Id,
                BorrowedAt = seedNow.AddDays(-10),
                DueDate = seedNow.AddDays(-3),
                ReturnedAt = null,
                ConditionOnReturn = null,
                PenaltyFee = 30.00m,
                Status = BorrowTransactionStatuses.ReturnPending
            };

            db.BorrowTransactions.AddRange(txActiveCleanCode, txPendingPhysics, txPendingDiscrete);
            await db.SaveChangesAsync(ct);

            // 8. Fine record for overdue pending return
            db.Fines.Add(new Fine
            {
                TransactionId = txPendingPhysics.Id,
                Amount = 20.00m,
                Status = "Unpaid"
            });

            // 9. Borrow Queue entry for zero-available title
            db.BorrowQueues.Add(new BorrowQueue
            {
                BorrowerId = studentOne.SchoolId,
                Isbn = discreteMath.Isbn,
                QueuedAt = seedNow.AddHours(-3),
                Notified = false
            });

            // 10. Activity Log entry
            db.ActivityLogs.Add(new ActivityLog
            {
                StaffId = librarian.Id,
                ActionType = "SEED_INITIALIZED",
                Details = "Seeded initial catalog, copies (including ReturnPending), pending return transactions, and test borrowers.",
                Timestamp = seedNow
            });

            await db.SaveChangesAsync(ct);
        }
    }
}