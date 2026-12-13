using System;
using BOOKLAT.Database;
using BOOKLAT.Models;
using Microsoft.EntityFrameworkCore;

namespace BOOKLAT.Cores;

public interface IManageCatalog
{
    bool addBook(BookMaster master, BookCopy copy);
    bool addThesis(Thesis thesis);
    bool updateBookCopyStatus(int copyId, string status);
}

public interface IManageClassification
{
    bool addSection(Section section);
    bool addCategory(Category category);
    bool assignClassification(int masterId, int sectionId, int categoryId);
}

public interface IManageFine
{
    Fine[] getUnpaidFines(int userId);
    bool settleFine(int fineId, decimal amount);
    bool waiveFine(int fineId);
}

public interface IReportService
{
    Thesis[] filterTheses(string keyword, int year);
    BookCopy[] getCopyInventoryCounts();
    BorrowTransaction[] getCirculationLogs(DateTime startDate, DateTime endDate);
    Fine[] getFineSummary();
}

public interface IManageAuthorization
{
    Staff? authenticate(string username, string password);
    bool canManageCatalog(string role);
    bool canManageUsers(string role);
    bool canApproveRequests(string role);
}

public interface IManageUser
{
    bool addUser(Borrower user);
    bool sendAndVerifyOtp(string email, string otpCode);
    Borrower? searchUser(string idOrName);
    bool updateUserInfo(int userId, string fullName, string role);
    BorrowTransaction[] getBorrowingRecords(int userId);
    bool checkClearance(int userId);
    bool deactivateUser(int userId);
}

public sealed class LibraryManageService :
    IManageCatalog,
    IManageClassification,
    IManageFine,
    IReportService,
    IManageAuthorization,
    IManageUser
{
    private readonly BooklatDbContext _context;

    public LibraryManageService(BooklatDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public bool addBook(BookMaster master, BookCopy copy)
    {
        if (master == null || copy == null) return false;
        copy.Isbn = master.Isbn;
        _context.BookMasters.Add(master);
        _context.BookCopies.Add(copy);
        return _context.SaveChanges() > 0;
    }

    public bool addThesis(Thesis thesis)
    {
        if (thesis == null) return false;
        _context.Theses.Add(thesis);
        return _context.SaveChanges() > 0;
    }

    public bool updateBookCopyStatus(int copyId, string status)
    {
        BookCopy[] copies = _context.BookCopies.ToArray();
        string target = copyId.ToString();

        for (int i = 0; i < copies.Length; i++)
        {
            if (string.Equals(copies[i].AccessionNumber, target, StringComparison.OrdinalIgnoreCase))
            {
                copies[i].Status = status;
                return _context.SaveChanges() > 0;
            }
        }

        return false;
    }

    public bool addSection(Section section)
    {
        if (section == null) return false;
        _context.Sections.Add(section);
        return _context.SaveChanges() > 0;
    }

    public bool addCategory(Category category)
    {
        if (category == null) return false;
        _context.Categories.Add(category);
        return _context.SaveChanges() > 0;
    }

    public bool assignClassification(int masterId, int sectionId, int categoryId)
    {
        BookMaster[] masters = _context.BookMasters.ToArray();
        BookCopy[] copies = _context.BookCopies.ToArray();
        Category[] categories = _context.Categories.ToArray();

        string isbnTarget = masterId.ToString();
        string catCode = categoryId.ToString();

        for (int i = 0; i < categories.Length; i++)
        {
            if (categories[i].Id == categoryId.ToString())
            {
                catCode = categories[i].Id;
                break;
            }
        }

        bool updated = false;
        for (int i = 0; i < masters.Length; i++)
        {
            if (string.Equals(masters[i].Isbn, isbnTarget, StringComparison.OrdinalIgnoreCase))
            {
                masters[i].CategoryCode = catCode;
                updated = true;
                break;
            }
        }

        for (int i = 0; i < copies.Length; i++)
        {
            if (string.Equals(copies[i].Isbn, isbnTarget, StringComparison.OrdinalIgnoreCase))
            {
                copies[i].SectionId = sectionId;
                updated = true;
            }
        }

        return updated && _context.SaveChanges() > 0;
    }

    public Fine[] getUnpaidFines(int userId)
    {
        Fine[] fines = _context.Fines.AsNoTracking().ToArray();
        BorrowTransaction[] txs = _context.BorrowTransactions.AsNoTracking().ToArray();
        string borrowerId = userId.ToString();
        Fine[] unpaid = Array.Empty<Fine>();

        for (int i = 0; i < fines.Length; i++)
        {
            if (!string.Equals(fines[i].Status, "Unpaid", StringComparison.OrdinalIgnoreCase))
                continue;

            for (int j = 0; j < txs.Length; j++)
            {
                if (txs[j].Id == fines[i].TransactionId &&
                    string.Equals(txs[j].BorrowerId, borrowerId, StringComparison.OrdinalIgnoreCase))
                {
                    Array.Resize(ref unpaid, unpaid.Length + 1);
                    unpaid[^1] = fines[i];
                    break;
                }
            }
        }

        return unpaid;
    }

    public bool settleFine(int fineId, decimal amount)
    {
        Fine[] fines = _context.Fines.ToArray();
        for (int i = 0; i < fines.Length; i++)
        {
            if (fines[i].Id == fineId && amount >= fines[i].Amount)
            {
                fines[i].Status = "Paid";
                return _context.SaveChanges() > 0;
            }
        }
        return false;
    }

    public bool waiveFine(int fineId)
    {
        Fine[] fines = _context.Fines.ToArray();
        for (int i = 0; i < fines.Length; i++)
        {
            if (fines[i].Id == fineId)
            {
                fines[i].Status = "Waived";
                return _context.SaveChanges() > 0;
            }
        }
        return false;
    }

    public Thesis[] filterTheses(string keyword, int year)
    {
        Thesis[] all = _context.Theses.AsNoTracking().ToArray();
        Thesis[] result = Array.Empty<Thesis>();

        for (int i = 0; i < all.Length; i++)
        {
            bool kwMatch = string.IsNullOrWhiteSpace(keyword) ||
                           (!string.IsNullOrEmpty(all[i].Title) && all[i].Title.IndexOf(keyword.Trim(), StringComparison.OrdinalIgnoreCase) >= 0) ||
                           (!string.IsNullOrEmpty(all[i].Abstract) && all[i].Abstract.IndexOf(keyword.Trim(), StringComparison.OrdinalIgnoreCase) >= 0);

            bool yearMatch = year <= 0 || all[i].Id == year;

            if (kwMatch && yearMatch && all[i].IsActive && all[i].DeletedByStaffId == null)
            {
                Array.Resize(ref result, result.Length + 1);
                result[^1] = all[i];
            }
        }

        return result;
    }

    public BookCopy[] getCopyInventoryCounts() =>
        _context.BookCopies.AsNoTracking().ToArray();

    public BorrowTransaction[] getCirculationLogs(DateTime startDate, DateTime endDate)
    {
        BorrowTransaction[] all = _context.BorrowTransactions.AsNoTracking().ToArray();
        BorrowTransaction[] logs = Array.Empty<BorrowTransaction>();

        for (int i = 0; i < all.Length; i++)
        {
            if (all[i].BorrowedAt >= startDate && all[i].BorrowedAt <= endDate)
            {
                Array.Resize(ref logs, logs.Length + 1);
                logs[^1] = all[i];
            }
        }

        return logs;
    }

    public Fine[] getFineSummary() =>
        _context.Fines.AsNoTracking().ToArray();

    public Staff? authenticate(string username, string password)
    {
        Staff[] staffList = _context.Staffs.AsNoTracking().ToArray();
        for (int i = 0; i < staffList.Length; i++)
        {
            if (staffList[i].IsActive &&
                string.Equals(staffList[i].Username, username, StringComparison.OrdinalIgnoreCase) &&
                staffList[i].PasswordHash == password)
            {
                return staffList[i];
            }
        }
        return null;
    }

    public bool canManageCatalog(string role) =>
        string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(role, "Librarian", StringComparison.OrdinalIgnoreCase);

    public bool canManageUsers(string role) =>
        string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase);

    public bool canApproveRequests(string role) =>
        string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(role, "Librarian", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(role, "Staff", StringComparison.OrdinalIgnoreCase);

    public bool addUser(Borrower user)
    {
        if (user == null) return false;
        _context.Borrowers.Add(user);
        return _context.SaveChanges() > 0;
    }

    public bool sendAndVerifyOtp(string email, string otpCode) =>
        !string.IsNullOrWhiteSpace(email) && !string.IsNullOrWhiteSpace(otpCode) && otpCode.Length == 6;

    public Borrower? searchUser(string idOrName)
    {
        if (string.IsNullOrWhiteSpace(idOrName)) return null;
        string term = idOrName.Trim();
        Borrower[] borrowers = _context.Borrowers.AsNoTracking().ToArray();

        for (int i = 0; i < borrowers.Length; i++)
        {
            string fullName = $"{borrowers[i].FirstName} {borrowers[i].LastName}".Trim();
            if (string.Equals(borrowers[i].Id, term, StringComparison.OrdinalIgnoreCase) ||
                fullName.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return borrowers[i];
            }
        }

        return null;
    }

    public bool updateUserInfo(int userId, string fullName, string role)
    {
        Borrower[] borrowers = _context.Borrowers.ToArray();
        string targetId = userId.ToString();

        for (int i = 0; i < borrowers.Length; i++)
        {
            if (string.Equals(borrowers[i].Id, targetId, StringComparison.OrdinalIgnoreCase))
            {
                string[] parts = (fullName ?? string.Empty).Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                borrowers[i].FirstName = parts.Length > 0 ? parts[0] : borrowers[i].FirstName;
                borrowers[i].LastName = parts.Length > 1 ? parts[1] : borrowers[i].LastName;
                borrowers[i].Role = role;
                return _context.SaveChanges() > 0;
            }
        }

        return false;
    }

    public BorrowTransaction[] getBorrowingRecords(int userId)
    {
        BorrowTransaction[] all = _context.BorrowTransactions.AsNoTracking().ToArray();
        BorrowTransaction[] records = Array.Empty<BorrowTransaction>();
        string targetId = userId.ToString();

        for (int i = 0; i < all.Length; i++)
        {
            if (string.Equals(all[i].BorrowerId, targetId, StringComparison.OrdinalIgnoreCase))
            {
                Array.Resize(ref records, records.Length + 1);
                records[^1] = all[i];
            }
        }

        return records;
    }

    public bool checkClearance(int userId)
    {
        BorrowTransaction[] active = getBorrowingRecords(userId);
        for (int i = 0; i < active.Length; i++)
        {
            string st = active[i].Status ?? string.Empty;
            if (st == "Active" || st == "Overdue" || st == "ReturnPending")
            {
                return false;
            }
        }

        return getUnpaidFines(userId).Length == 0;
    }

    public bool deactivateUser(int userId)
    {
        Borrower[] borrowers = _context.Borrowers.ToArray();
        string targetId = userId.ToString();

        for (int i = 0; i < borrowers.Length; i++)
        {
            if (string.Equals(borrowers[i].Id, targetId, StringComparison.OrdinalIgnoreCase))
            {
                borrowers[i].IsActive = false;
                return _context.SaveChanges() > 0;
            }
        }

        return false;
    }

    public async Task PrintManageOutputAsync()
    {
        Console.WriteLine("=== LIBRARY MANAGE SERVICE ===");
        BookCopy[] copies = await _context.BookCopies.AsNoTracking().ToArrayAsync();
        Fine[] fines = await _context.Fines.AsNoTracking().ToArrayAsync();
        Thesis[] theses = filterTheses(string.Empty, 0);

        Console.WriteLine($"Inventory Copies: {copies.Length}");
        Console.WriteLine($"Total Fine Records: {fines.Length}");
        Console.WriteLine($"Active Theses: {theses.Length}");
        Console.WriteLine($"Permissions -> Catalog(Admin): {canManageCatalog("Admin")}, Users(Admin): {canManageUsers("Admin")}, Approve(Staff): {canApproveRequests("Staff")}");
    }
}