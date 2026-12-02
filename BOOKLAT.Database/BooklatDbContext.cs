using System.IO;
using System.Security.Cryptography;
using System.Text;
using BOOKLAT.Models;
using Microsoft.EntityFrameworkCore;
using Section = BOOKLAT.Models.Section;

namespace BOOKLAT.Database;

public class BooklatDbContext : DbContext
{
    public BooklatDbContext()
    {
    }

    public BooklatDbContext(DbContextOptions<BooklatDbContext> options)
        : base(options)
    {
    }

    public DbSet<Staff> Staffs => Set<Staff>();
    public DbSet<ActivityLog> ActivityLogs => Set<ActivityLog>();
    public DbSet<Borrower> Borrowers => Set<Borrower>();
    public DbSet<Thesis> Theses => Set<Thesis>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<BookMaster> BookMasters => Set<BookMaster>();
    public DbSet<Section> Sections => Set<Section>();
    public DbSet<BookCopy> BookCopies => Set<BookCopy>();
    public DbSet<BorrowQueue> BorrowQueues => Set<BorrowQueue>();
    public DbSet<BorrowTransaction> BorrowTransactions => Set<BorrowTransaction>();
    public DbSet<Fine> Fines => Set<Fine>();

    private static string BuildConnectionString()
    {
        var dbPath = Path.Combine(AppContext.BaseDirectory, "BooklatDb.mdf");
        return $"Server=(localdb)\\MSSQLLocalDB;AttachDbFilename={dbPath};Database=BooklatLocalDb;Trusted_Connection=True;TrustServerCertificate=True";
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder
                .UseSqlServer(BuildConnectionString())
                .UseSeeding((context, _) =>
                {
                    SeedSections(context);
                    SeedCategories(context);
                    SeedDefaultStaff(context);
                });
        }
    }

    private static void SeedSections(DbContext context)
    {
        var db = (BooklatDbContext)context;

        string[] defaultSections = ["Reference", "Circulation", "Filipiniana", "Reserved"];

        foreach (var sectionName in defaultSections)
        {
            if (!db.Sections.Any(s => s.SectionName == sectionName))
            {
                db.Sections.Add(new Section
                {
                    SectionName = sectionName
                });
            }
        }

        db.SaveChanges();
    }

    private static void SeedCategories(DbContext context)
    {
        var db = (BooklatDbContext)context;

        (string Id, string CategoryName)[] locCategories =
        [
            ("A", "General Works"),
            ("B", "Philosophy, Psychology, Religion"),
            ("C", "Auxiliary Sciences of History"),
            ("D", "World History"),
            ("E", "History of the Americas"),
            ("F", "Local History of the Americas"),
            ("G", "Geography, Anthropology, Recreation"),
            ("H", "Social Sciences"),
            ("J", "Political Science"),
            ("K", "Law"),
            ("L", "Education"),
            ("M", "Music"),
            ("N", "Fine Arts"),
            ("P", "Language and Literature"),
            ("Q", "Science"),
            ("R", "Medicine"),
            ("S", "Agriculture"),
            ("T", "Technology"),
            ("U", "Military Science"),
            ("V", "Naval Science"),
            ("Z", "Bibliography, Library Science, Information Resources")
        ];

        foreach (var (id, categoryName) in locCategories)
        {
            if (!db.Categories.Any(c => c.Id == id))
            {
                db.Categories.Add(new Category
                {
                    Id = id,
                    CategoryName = categoryName
                });
            }
        }

        db.SaveChanges();
    }

    private static void SeedDefaultStaff(DbContext context)
    {
        var db = (BooklatDbContext)context;

        const string defaultUsername = "admin";

        if (!db.Staffs.Any(st => st.Username == defaultUsername))
        {
            db.Staffs.Add(new Staff
            {
                Username = defaultUsername,
                PasswordHash = ComputeSha256Hash("Admin@123"),
                FirstName = "System",
                LastName = "Administrator",
                Email = "admin@booklat.local",
                Role = "Librarian",
                IsActive = true
            });

            db.SaveChanges();
        }
    }

    private static string ComputeSha256Hash(string rawData)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(rawData));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Staff>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Username).IsUnique();
        });

        modelBuilder.Entity<ActivityLog>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Staff)
                  .WithMany(s => s.ActivityLogs)
                  .HasForeignKey(e => e.StaffId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Borrower>(entity =>
        {
            entity.HasKey(e => e.Id);
        });

        modelBuilder.Entity<Thesis>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.AddedByStaff)
                  .WithMany(s => s.UploadedTheses)
                  .HasForeignKey(e => e.AddedByStaffId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.DeletedByStaff)
                  .WithMany(s => s.ArchivedTheses)
                  .HasForeignKey(e => e.DeletedByStaffId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id);
        });

        modelBuilder.Entity<BookMaster>(entity =>
        {
            entity.HasKey(e => e.Isbn);

            entity.HasOne(e => e.Category)
                  .WithMany(c => c.Books)
                  .HasForeignKey(e => e.CategoryCode)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.AddedByStaff)
                  .WithMany(s => s.AddedBooks)
                  .HasForeignKey(e => e.AddedByStaffId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.DeletedByStaff)
                  .WithMany(s => s.ArchivedBooks)
                  .HasForeignKey(e => e.DeletedByStaffId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Section>(entity =>
        {
            entity.HasKey(e => e.Id);
        });

        modelBuilder.Entity<BookCopy>(entity =>
        {
            entity.HasKey(e => e.AccessionNumber);
            entity.Property(e => e.Cost).HasColumnType("decimal(10,2)");

            entity.HasOne(e => e.BookMaster)
                  .WithMany(b => b.Copies)
                  .HasForeignKey(e => e.Isbn)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Section)
                  .WithMany(s => s.Copies)
                  .HasForeignKey(e => e.SectionId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<BorrowQueue>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(e => e.Borrower)
                  .WithMany(b => b.BorrowQueues)
                  .HasForeignKey(e => e.BorrowerId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.BookMaster)
                  .WithMany(b => b.BorrowQueues)
                  .HasForeignKey(e => e.Isbn)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<BorrowTransaction>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.PenaltyFee).HasColumnType("decimal(10,2)");

            entity.HasOne(e => e.Borrower)
                  .WithMany(b => b.BorrowTransactions)
                  .HasForeignKey(e => e.BorrowerId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.BookCopy)
                  .WithMany(c => c.BorrowTransactions)
                  .HasForeignKey(e => e.AccessionNumber)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.ProcessedByStaff)
                  .WithMany(s => s.ProcessedTransactions)
                  .HasForeignKey(e => e.ProcessedByStaffId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Fine>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Amount).HasColumnType("decimal(10,2)");

            entity.HasOne(e => e.BorrowTransaction)
                  .WithOne(t => t.Fine)
                  .HasForeignKey<Fine>(e => e.TransactionId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}