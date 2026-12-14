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
            {
                await SeedAdditionalDemoDataAsync(db, GetManilaNow(), ct);
                return;
            }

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
                Isbn = "978-0-00-000001-9",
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
                Isbn = "978-9-71-000042-5",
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
            await SeedAdditionalDemoDataAsync(db, seedNow, ct);
        }

        private static async Task SeedAdditionalDemoDataAsync(
            BooklatDbContext db,
            DateTime seedNow,
            CancellationToken ct)
        {
            if (await db.ActivityLogs.AnyAsync(log => log.ActionType == "DEMO_DATA_SEEDED", ct))
                return;

            Staff? staff = await db.Staffs
                .OrderBy(candidate => candidate.Id)
                .FirstOrDefaultAsync(ct);
            if (staff is null)
                throw new InvalidOperationException("Demo records require at least one staff record in the database.");

            Category? technology = await db.Categories.FirstOrDefaultAsync(category => category.Id == "T", ct);
            if (technology is null)
            {
                technology = new Category { Id = "T", CategoryName = "Technology" };
                db.Categories.Add(technology);
                await db.SaveChangesAsync(ct);
            }

            Section? circulation = await db.Sections.FirstOrDefaultAsync(section => section.SectionName == "Circulation", ct);
            if (circulation is null)
            {
                circulation = new Section { SectionName = "Circulation" };
                db.Sections.Add(circulation);
                await db.SaveChangesAsync(ct);
            }

            bool addedDemoRows = false;
            Borrower eligibleBorrower = await GetOrAddBorrowerAsync(
                db, "02000990001", "Alex", "Demo", "alex.demo@example.test", 85, true, ct, () => addedDemoRows = true);
            Borrower unverifiedBorrower = await GetOrAddBorrowerAsync(
                db, "02000990002", "Sam", "Pending", "sam.pending@example.test", 100, false, ct, () => addedDemoRows = true);
            Borrower returnBorrower = await GetOrAddBorrowerAsync(
                db, "02000990003", "Taylor", "Return", "taylor.return@example.test", 75, true, ct, () => addedDemoRows = true);
            _ = await GetOrAddBorrowerAsync(
                db, "02000990004", "Jordan", "LowScore", "jordan.lowscore@example.test", 55, true, ct, () => addedDemoRows = true);

            BookMaster requestBook = await GetOrAddDemoBookAsync(
                db, staff.Id, technology.Id, seedNow, "9798123456781", "Demo: Data Structures Lab",
                "Sample title for librarian borrow-request approval.", ct, () => addedDemoRows = true);
            BookMaster availableBook = await GetOrAddDemoBookAsync(
                db, staff.Id, technology.Id, seedNow, "9798123456798", "Demo: Database Design Workshop",
                "Sample title with available copies for submitting a new borrow request.", ct, () => addedDemoRows = true);
            BookMaster returnBook = await GetOrAddDemoBookAsync(
                db, staff.Id, technology.Id, seedNow, "9798123456804", "Demo: Return Condition Practice",
                "Sample title with a late return request for practicing condition and fine assessment.", ct, () => addedDemoRows = true);
            BookMaster paidFineBook = await GetOrAddDemoBookAsync(
                db, staff.Id, technology.Id, seedNow, "9798123456811", "Demo: Damaged Copy Ledger",
                "Sample title with a returned damaged copy and a partially paid fine.", ct, () => addedDemoRows = true);

            await AddDemoCopyIfMissingAsync(db, "DEMO-2026-001", requestBook.Isbn, circulation.Id,
                BookCopyStatuses.BorrowRequestPending, "Reserved for seeded borrow request", ct, () => addedDemoRows = true);
            await AddDemoCopyIfMissingAsync(db, "DEMO-2026-002", requestBook.Isbn, circulation.Id,
                BookCopyStatuses.Available, "Available demo copy", ct, () => addedDemoRows = true);
            await AddDemoCopyIfMissingAsync(db, "DEMO-2026-003", availableBook.Isbn, circulation.Id,
                BookCopyStatuses.Available, "Available demo copy", ct, () => addedDemoRows = true);
            await AddDemoCopyIfMissingAsync(db, "DEMO-2026-004", availableBook.Isbn, circulation.Id,
                BookCopyStatuses.Available, "Available demo copy", ct, () => addedDemoRows = true);
            await AddDemoCopyIfMissingAsync(db, "DEMO-2026-005", returnBook.Isbn, circulation.Id,
                BookCopyStatuses.ReturnPending, "Demo return awaiting librarian inspection", ct, () => addedDemoRows = true);
            await AddDemoCopyIfMissingAsync(db, "DEMO-2026-006", paidFineBook.Isbn, circulation.Id,
                BookCopyStatuses.Damaged, "Demo returned copy recorded as damaged", ct, () => addedDemoRows = true);

            bool hasSeededQueueEntry = await db.BorrowQueues.AnyAsync(queue =>
                queue.BorrowerId == eligibleBorrower.SchoolId && queue.Isbn == returnBook.Isbn, ct);
            if (!hasSeededQueueEntry)
            {
                db.BorrowQueues.Add(new BorrowQueue
                {
                    BorrowerId = eligibleBorrower.SchoolId,
                    Isbn = returnBook.Isbn,
                    QueuedAt = seedNow.AddMinutes(-30),
                    Notified = false
                });
                await db.SaveChangesAsync(ct);
                addedDemoRows = true;
            }

            bool hasSeededBorrowRequest = await db.BorrowRequests.AnyAsync(request =>
                request.AccessionNumber == "DEMO-2026-001", ct);
            if (!hasSeededBorrowRequest)
            {
                db.BorrowRequests.Add(new BorrowRequest
                {
                    BorrowerId = eligibleBorrower.SchoolId,
                    Isbn = requestBook.Isbn,
                    AccessionNumber = "DEMO-2026-001",
                    RequestedAt = seedNow.AddHours(-2),
                    Status = BorrowRequestStatuses.Pending
                });
                await db.SaveChangesAsync(ct);
                addedDemoRows = true;
            }

            bool hasSeededReturn = await db.BorrowTransactions.AnyAsync(transaction =>
                transaction.AccessionNumber == "DEMO-2026-005", ct);
            if (!hasSeededReturn)
            {
                DateTime dueDate = seedNow.Date.AddDays(-2);
                BorrowTransaction returnTransaction = new()
                {
                    AccessionNumber = "DEMO-2026-005",
                    BorrowerId = returnBorrower.SchoolId,
                    ProcessedByStaffId = staff.Id,
                    BorrowedAt = dueDate.AddDays(-7),
                    DueDate = dueDate,
                    Status = BorrowTransactionStatuses.ReturnPending,
                    ReturnRequestedAt = seedNow.AddHours(-1),
                    ReturnNote = "Demo return request: inspect the copy and assess its condition."
                };
                db.BorrowTransactions.Add(returnTransaction);
                await db.SaveChangesAsync(ct);
                db.ReturnHistories.Add(new ReturnHistory
                {
                    TransactionId = returnTransaction.Id,
                    Status = BorrowTransactionStatuses.ReturnPending,
                    OccurredAt = returnTransaction.ReturnRequestedAt!.Value,
                    Note = returnTransaction.ReturnNote
                });
                await db.SaveChangesAsync(ct);
                addedDemoRows = true;
            }

            bool hasSeededFineExample = await db.BorrowTransactions.AnyAsync(transaction =>
                transaction.AccessionNumber == "DEMO-2026-006", ct);
            if (!hasSeededFineExample)
            {
                DateTime returnedAt = seedNow.Date.AddDays(-1);
                BorrowTransaction returnedTransaction = new()
                {
                    AccessionNumber = "DEMO-2026-006",
                    BorrowerId = returnBorrower.SchoolId,
                    ProcessedByStaffId = staff.Id,
                    BorrowedAt = seedNow.Date.AddDays(-12),
                    DueDate = seedNow.Date.AddDays(-9),
                    ReturnedAt = returnedAt,
                    ConditionOnReturn = "Damaged",
                    PenaltyFee = 75m,
                    Status = BorrowTransactionStatuses.Returned,
                    ReviewedByStaffId = staff.Id,
                    ReviewedAt = returnedAt
                };
                db.BorrowTransactions.Add(returnedTransaction);
                await db.SaveChangesAsync(ct);

                Fine fine = new()
                {
                    TransactionId = returnedTransaction.Id,
                    Amount = 75m,
                    Status = "Partial"
                };
                db.Fines.Add(fine);
                await db.SaveChangesAsync(ct);
                db.FinePayments.Add(new FinePayment
                {
                    FineId = fine.Id,
                    Amount = 25m,
                    PaidAt = returnedAt,
                    Method = "Cash",
                    Reference = "DEMO-PARTIAL-001",
                    ReceivedByStaffId = staff.Id
                });
                db.ReturnHistories.Add(new ReturnHistory
                {
                    TransactionId = returnedTransaction.Id,
                    Status = BorrowTransactionStatuses.Returned,
                    OccurredAt = returnedAt,
                    Note = "Demo record for partial fine payment.",
                    Condition = "Damaged",
                    ReviewedByStaffId = staff.Id
                });
                await db.SaveChangesAsync(ct);
                addedDemoRows = true;
            }

            if (!await db.Theses.AnyAsync(thesis => thesis.Title == "Demo: Campus Network Research", ct))
            {
                db.Theses.Add(new Thesis
                {
                    AddedByStaffId = staff.Id,
                    IsActive = true,
                    Title = "Demo: Campus Network Research",
                    Abstract = "Sample thesis record used to demonstrate the thesis catalog and search flow.",
                    FileLink = string.Empty
                });
                addedDemoRows = true;
            }

            db.ActivityLogs.Add(new ActivityLog
            {
                StaffId = staff.Id,
                ActionType = "DEMO_DATA_SEEDED",
                Details = addedDemoRows
                    ? "Added the BOOKLAT demo borrowers, catalog titles, requests, return, fine-payment, and thesis records."
                    : "Verified the BOOKLAT demo records were already present; no records needed adding.",
                Timestamp = seedNow
            });
            await db.SaveChangesAsync(ct);
        }

        private static async Task<Borrower> GetOrAddBorrowerAsync(
            BooklatDbContext db,
            string schoolId,
            string firstName,
            string lastName,
            string email,
            int creditScore,
            bool verified,
            CancellationToken ct,
            Action onAdded)
        {
            Borrower? borrower = await db.Borrowers.FirstOrDefaultAsync(candidate => candidate.SchoolId == schoolId, ct);
            if (borrower is not null) return borrower;

            borrower = new Borrower
            {
                SchoolId = schoolId,
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                Role = "Student",
                CreditScore = creditScore,
                IsActive = true,
                IsVerified = verified,
                IdVerificationStatus = verified
            };
            db.Borrowers.Add(borrower);
            await db.SaveChangesAsync(ct);
            onAdded();
            return borrower;
        }

        private static async Task<BookMaster> GetOrAddDemoBookAsync(
            BooklatDbContext db,
            int staffId,
            string categoryCode,
            DateTime seedNow,
            string isbn,
            string title,
            string synopsis,
            CancellationToken ct,
            Action onAdded)
        {
            string normalizedIsbn = IsbnFormatter.NormalizeForStorage(isbn);
            string compactIsbn = IsbnFormatter.GetCompactKey(normalizedIsbn);
            BookMaster? book = await db.BookMasters.FirstOrDefaultAsync(candidate =>
                candidate.Isbn == normalizedIsbn || candidate.Isbn.Replace("-", "").Replace(" ", "") == compactIsbn, ct);
            if (book is not null) return book;

            book = new BookMaster
            {
                Isbn = normalizedIsbn,
                CategoryCode = categoryCode,
                AddedByStaffId = staffId,
                IsActive = true,
                Title = title,
                Author = "BOOKLAT Demo Collection",
                Synopsis = synopsis,
                Publisher = "BOOKLAT Demo Library",
                YearPublished = seedNow.Year,
                Pages = 120,
                DateReceived = seedNow.Date,
                CallNumber = "QA76.DEMO",
                Edition = "1st demo edition",
                Volumes = 1,
                CreatedAt = seedNow
            };
            db.BookMasters.Add(book);
            await db.SaveChangesAsync(ct);
            onAdded();
            return book;
        }

        private static async Task AddDemoCopyIfMissingAsync(
            BooklatDbContext db,
            string accessionNumber,
            string isbn,
            int sectionId,
            string status,
            string remarks,
            CancellationToken ct,
            Action onAdded)
        {
            if (await db.BookCopies.AnyAsync(copy => copy.AccessionNumber == accessionNumber, ct)) return;

            db.BookCopies.Add(new BookCopy
            {
                AccessionNumber = accessionNumber,
                Isbn = isbn,
                SectionId = sectionId,
                Status = status,
                AcquisitionSource = "BOOKLAT Demo Seed",
                Cost = 0m,
                Remarks = remarks
            });
            await db.SaveChangesAsync(ct);
            onAdded();
        }
    }
}
