#nullable enable
using System;
using BOOKLAT.Models;
using Microsoft.EntityFrameworkCore;

namespace BOOKLAT.Database
{
    public class BooklatDbContext : DbContext
    {
        public const string DefaultLocalDbConnectionString =
            "Server=(localdb)\\MSSQLLocalDB;Database=BOOKLAT_DB;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True";

        public BooklatDbContext()
        {
        }

        public BooklatDbContext(DbContextOptions<BooklatDbContext> options)
            : base(options)
        {
        }

        public DbSet<ActivityLog> ActivityLogs => Set<ActivityLog>();
        public DbSet<BookCopy> BookCopies => Set<BookCopy>();
        public DbSet<BookMaster> BookMasters => Set<BookMaster>();
        public DbSet<BorrowQueue> BorrowQueues => Set<BorrowQueue>();
        public DbSet<BorrowRequest> BorrowRequests => Set<BorrowRequest>();
        public DbSet<BorrowTransaction> BorrowTransactions => Set<BorrowTransaction>();
        public DbSet<Borrower> Borrowers => Set<Borrower>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Fine> Fines => Set<Fine>();
        public DbSet<FinePayment> FinePayments => Set<FinePayment>();
        public DbSet<ReturnHistory> ReturnHistories => Set<ReturnHistory>();
        public DbSet<Section> Sections => Set<Section>();
        public DbSet<Staff> Staffs => Set<Staff>();
        public DbSet<Thesis> Theses => Set<Thesis>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(DefaultLocalDbConnectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ActivityLog>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.StaffId);
                entity.HasOne(e => e.Staff)
                    .WithMany(s => s.ActivityLogs)
                    .HasForeignKey(e => e.StaffId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<BookCopy>(entity =>
            {
                entity.HasKey(e => e.AccessionNumber);
                entity.Property(e => e.Cost).HasColumnType("decimal(10,2)");
                entity.Property(e => e.Status)
                    .IsRequired()
                    .HasMaxLength(24);
                entity.HasIndex(e => e.Isbn);
                entity.HasIndex(e => e.SectionId);
                entity.HasIndex(e => e.Status);

                entity.HasOne(e => e.BookMaster)
                    .WithMany(b => b.Copies)
                    .HasForeignKey(e => e.Isbn)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Section)
                    .WithMany(s => s.Copies)
                    .HasForeignKey(e => e.SectionId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<BookMaster>(entity =>
            {
                entity.HasKey(e => e.Isbn);
                entity.Property(e => e.CallNumber).HasMaxLength(64);
                entity.Property(e => e.Edition).HasMaxLength(64);
                entity.HasIndex(e => e.AddedByStaffId);
                entity.HasIndex(e => e.CategoryCode);
                entity.HasIndex(e => e.DeletedByStaffId);

                entity.HasOne(e => e.AddedByStaff)
                    .WithMany(s => s.AddedBooks)
                    .HasForeignKey(e => e.AddedByStaffId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Category)
                    .WithMany(c => c.Books)
                    .HasForeignKey(e => e.CategoryCode)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.DeletedByStaff)
                    .WithMany(s => s.ArchivedBooks)
                    .HasForeignKey(e => e.DeletedByStaffId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<BorrowQueue>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.BorrowerId);
                entity.HasIndex(e => e.Isbn);

                entity.HasOne(e => e.Borrower)
                    .WithMany(b => b.BorrowQueues)
                    .HasForeignKey(e => e.BorrowerId)
                    .HasPrincipalKey(b => b.SchoolId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.BookMaster)
                    .WithMany(b => b.BorrowQueues)
                    .HasForeignKey(e => e.Isbn)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<BorrowRequest>(entity =>
            {
                entity.HasKey(request => request.Id);
                entity.Property(request => request.Status).IsRequired().HasMaxLength(24);
                entity.Property(request => request.RejectReason).HasMaxLength(250);
                entity.HasIndex(request => request.BorrowerId);
                entity.HasIndex(request => request.Isbn);
                entity.HasIndex(request => request.AccessionNumber);
                entity.HasIndex(request => request.Status);

                entity.HasOne(request => request.Borrower)
                    .WithMany(borrower => borrower.BorrowRequests)
                    .HasForeignKey(request => request.BorrowerId)
                    .HasPrincipalKey(borrower => borrower.SchoolId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(request => request.BookMaster)
                    .WithMany(book => book.BorrowRequests)
                    .HasForeignKey(request => request.Isbn)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(request => request.BookCopy)
                    .WithMany(copy => copy.BorrowRequests)
                    .HasForeignKey(request => request.AccessionNumber)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(request => request.ReviewedByStaff)
                    .WithMany()
                    .HasForeignKey(request => request.ReviewedByStaffId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<BorrowTransaction>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.PenaltyFee).HasColumnType("decimal(10,2)");
                entity.Property(e => e.Status)
                    .IsRequired()
                    .HasMaxLength(24);
                entity.Property(e => e.ReturnNote).HasMaxLength(500);
                entity.Property(e => e.RejectReason).HasMaxLength(250);

                entity.HasIndex(e => e.AccessionNumber);
                entity.HasIndex(e => e.BorrowerId);
                entity.HasIndex(e => e.ProcessedByStaffId);
                entity.HasIndex(e => e.ReviewedByStaffId);
                entity.HasIndex(e => e.Status);

                entity.HasOne(e => e.BookCopy)
                    .WithMany(c => c.BorrowTransactions)
                    .HasForeignKey(e => e.AccessionNumber)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Borrower)
                    .WithMany(b => b.BorrowTransactions)
                    .HasForeignKey(e => e.BorrowerId)
                    .HasPrincipalKey(b => b.SchoolId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.ProcessedByStaff)
                    .WithMany(s => s.ProcessedTransactions)
                    .HasForeignKey(e => e.ProcessedByStaffId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Borrower>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasAlternateKey(e => e.SchoolId);
            });

            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasKey(e => e.Id);
            });

            modelBuilder.Entity<Fine>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Amount).HasColumnType("decimal(10,2)");
                entity.HasIndex(e => e.TransactionId).IsUnique();

                entity.HasOne(e => e.BorrowTransaction)
                    .WithOne(t => t.Fine)
                    .HasForeignKey<Fine>(f => f.TransactionId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<FinePayment>(entity =>
            {
                entity.HasKey(payment => payment.Id);
                entity.Property(payment => payment.Amount).HasColumnType("decimal(10,2)");
                entity.Property(payment => payment.Method).IsRequired().HasMaxLength(30);
                entity.Property(payment => payment.Reference).HasMaxLength(100);
                entity.HasIndex(payment => payment.FineId);
                entity.HasIndex(payment => payment.ReceivedByStaffId);

                entity.HasOne(payment => payment.Fine)
                    .WithMany(fine => fine.Payments)
                    .HasForeignKey(payment => payment.FineId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(payment => payment.ReceivedByStaff)
                    .WithMany(staff => staff.ReceivedFinePayments)
                    .HasForeignKey(payment => payment.ReceivedByStaffId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<ReturnHistory>(entity =>
            {
                entity.HasKey(history => history.Id);
                entity.Property(history => history.Status).IsRequired().HasMaxLength(24);
                entity.Property(history => history.Note).HasMaxLength(500);
                entity.Property(history => history.Condition).HasMaxLength(24);
                entity.HasIndex(history => new { history.TransactionId, history.OccurredAt });
                entity.HasIndex(history => history.ReviewedByStaffId);

                entity.HasOne(history => history.BorrowTransaction)
                    .WithMany(transaction => transaction.ReturnHistory)
                    .HasForeignKey(history => history.TransactionId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(history => history.ReviewedByStaff)
                    .WithMany(staff => staff.ReviewedReturns)
                    .HasForeignKey(history => history.ReviewedByStaffId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Section>(entity =>
            {
                entity.HasKey(e => e.Id);
            });

            modelBuilder.Entity<Staff>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Username).IsUnique();
            });

            modelBuilder.Entity<Thesis>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.AddedByStaffId);
                entity.HasIndex(e => e.DeletedByStaffId);

                entity.HasOne(e => e.AddedByStaff)
                    .WithMany(s => s.UploadedTheses)
                    .HasForeignKey(e => e.AddedByStaffId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.DeletedByStaff)
                    .WithMany(s => s.ArchivedTheses)
                    .HasForeignKey(e => e.DeletedByStaffId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}