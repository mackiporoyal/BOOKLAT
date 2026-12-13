using System;
using BOOKLAT.Database;
using BOOKLAT.Models;
using Microsoft.EntityFrameworkCore;

namespace BOOKLAT.Cores;

public interface ILibraryStatistics
{
    int getTotalBooksCount();
    int getCurrentlyBorrowedCount();
    int getAvailableThesisCount();
    int getTotalUsersCount();
    BookMaster[] getMostBorrowedBooks();
}

public interface IEligibilityCheck
{
    Borrower? validateBorrower(int userId);
    string getCreditStanding(int creditScore);
    BorrowTransaction[] getActiveBorrows(int userId);
}

public sealed class Dashboard : ILibraryStatistics, IEligibilityCheck
{
    private readonly BooklatDbContext _context;

    public Dashboard(BooklatDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public int getTotalBooksCount()
    {
        BookCopy[] copies = _context.BookCopies.AsNoTracking().ToArray();
        return copies.Length;
    }

    public int getCurrentlyBorrowedCount()
    {
        BorrowTransaction[] transactions = _context.BorrowTransactions.AsNoTracking().ToArray();
        int count = 0;

        for (int i = 0; i < transactions.Length; i++)
        {
            string status = transactions[i].Status ?? string.Empty;
            if (status == "Active" || status == "Overdue" || status == "ReturnPending")
            {
                count++;
            }
        }

        return count;
    }

    public int getAvailableThesisCount()
    {
        Thesis[] theses = _context.Theses.AsNoTracking().ToArray();
        int count = 0;

        for (int i = 0; i < theses.Length; i++)
        {
            if (theses[i].IsActive && theses[i].DeletedByStaffId == null)
            {
                count++;
            }
        }

        return count;
    }

    public int getTotalUsersCount()
    {
        Borrower[] borrowers = _context.Borrowers.AsNoTracking().ToArray();
        int count = 0;

        for (int i = 0; i < borrowers.Length; i++)
        {
            if (borrowers[i].IsActive)
            {
                count++;
            }
        }

        return count;
    }

    public BookMaster[] getMostBorrowedBooks()
    {
        BorrowTransaction[] transactions = _context.BorrowTransactions.AsNoTracking().ToArray();
        BookCopy[] copies = _context.BookCopies.AsNoTracking().ToArray();
        BookMaster[] masters = _context.BookMasters.AsNoTracking().ToArray();

        string[] uniqueIsbns = Array.Empty<string>();
        int[] borrowCounts = Array.Empty<int>();

        for (int i = 0; i < transactions.Length; i++)
        {
            string? isbn = FindIsbnByAccession(copies, transactions[i].AccessionNumber);
            if (string.IsNullOrWhiteSpace(isbn)) continue;

            int idx = IndexOfString(uniqueIsbns, isbn);
            if (idx >= 0)
            {
                borrowCounts[idx]++;
            }
            else
            {
                Array.Resize(ref uniqueIsbns, uniqueIsbns.Length + 1);
                Array.Resize(ref borrowCounts, borrowCounts.Length + 1);
                uniqueIsbns[^1] = isbn;
                borrowCounts[^1] = 1;
            }
        }

        for (int i = 0; i < borrowCounts.Length - 1; i++)
        {
            int maxIdx = i;
            for (int j = i + 1; j < borrowCounts.Length; j++)
            {
                if (borrowCounts[j] > borrowCounts[maxIdx])
                {
                    maxIdx = j;
                }
            }

            if (maxIdx != i)
            {
                (borrowCounts[i], borrowCounts[maxIdx]) = (borrowCounts[maxIdx], borrowCounts[i]);
                (uniqueIsbns[i], uniqueIsbns[maxIdx]) = (uniqueIsbns[maxIdx], uniqueIsbns[i]);
            }
        }

        int limit = Math.Min(5, uniqueIsbns.Length);
        BookMaster[] topBooks = new BookMaster[limit];
        int found = 0;

        for (int i = 0; i < limit; i++)
        {
            BookMaster? book = FindBookMasterByIsbn(masters, uniqueIsbns[i]);
            if (book != null)
            {
                topBooks[found++] = book;
            }
        }

        if (found != limit)
        {
            Array.Resize(ref topBooks, found);
        }

        return topBooks;
    }

    public Borrower? validateBorrower(int userId)
    {
        Borrower[] borrowers = _context.Borrowers.AsNoTracking().ToArray();
        string targetId = userId.ToString();

        for (int i = 0; i < borrowers.Length; i++)
        {
            if (string.Equals(borrowers[i].Id, targetId, StringComparison.OrdinalIgnoreCase))
            {
                return borrowers[i];
            }
        }

        return null;
    }

    public string getCreditStanding(int creditScore)
    {
        if (creditScore >= 80) return "Good Standing";
        if (creditScore >= 50) return "Warning / Limited";
        return "Restricted";
    }

    public BorrowTransaction[] getActiveBorrows(int userId)
    {
        BorrowTransaction[] all = _context.BorrowTransactions.AsNoTracking().ToArray();
        BorrowTransaction[] active = Array.Empty<BorrowTransaction>();
        string targetBorrowerId = userId.ToString();

        for (int i = 0; i < all.Length; i++)
        {
            string status = all[i].Status ?? string.Empty;
            bool isTarget = string.Equals(all[i].BorrowerId, targetBorrowerId, StringComparison.OrdinalIgnoreCase);
            bool isActiveStatus = status == "Active" || status == "Overdue" || status == "ReturnPending";

            if (isTarget && isActiveStatus)
            {
                Array.Resize(ref active, active.Length + 1);
                active[^1] = all[i];
            }
        }

        for (int i = 1; i < active.Length; i++)
        {
            BorrowTransaction key = active[i];
            int j = i - 1;
            while (j >= 0 && active[j].DueDate > key.DueDate)
            {
                active[j + 1] = active[j];
                j--;
            }
            active[j + 1] = key;
        }

        return active;
    }

    private static string? FindIsbnByAccession(BookCopy[] copies, string? accessionNumber)
    {
        if (string.IsNullOrWhiteSpace(accessionNumber)) return null;
        for (int i = 0; i < copies.Length; i++)
        {
            if (string.Equals(copies[i].AccessionNumber, accessionNumber, StringComparison.OrdinalIgnoreCase))
            {
                return copies[i].Isbn;
            }
        }
        return null;
    }

    private static BookMaster? FindBookMasterByIsbn(BookMaster[] masters, string isbn)
    {
        for (int i = 0; i < masters.Length; i++)
        {
            if (string.Equals(masters[i].Isbn, isbn, StringComparison.OrdinalIgnoreCase))
            {
                return masters[i];
            }
        }
        return null;
    }

    private static int IndexOfString(string[] arr, string value)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            if (string.Equals(arr[i], value, StringComparison.OrdinalIgnoreCase))
            {
                return i;
            }
        }
        return -1;
    }

    public async Task PrintDashboardOutputAsync()
    {
        Console.WriteLine("=== DASHBOARD SERVICE ===");
        BookCopy[] copies = await _context.BookCopies.AsNoTracking().ToArrayAsync();
        BorrowTransaction[] transactions = await _context.BorrowTransactions.AsNoTracking().ToArrayAsync();
        Thesis[] theses = await _context.Theses.AsNoTracking().ToArrayAsync();
        Borrower[] borrowers = await _context.Borrowers.AsNoTracking().ToArrayAsync();

        int borrowedCount = 0;
        for (int i = 0; i < transactions.Length; i++)
        {
            string status = transactions[i].Status ?? string.Empty;
            if (status == "Active" || status == "Overdue" || status == "ReturnPending")
            {
                borrowedCount++;
            }
        }

        int availableTheses = 0;
        for (int i = 0; i < theses.Length; i++)
        {
            if (theses[i].IsActive && theses[i].DeletedByStaffId == null)
            {
                availableTheses++;
            }
        }

        int activeUsers = 0;
        for (int i = 0; i < borrowers.Length; i++)
        {
            if (borrowers[i].IsActive)
            {
                activeUsers++;
            }
        }

        Console.WriteLine($"Total Books: {copies.Length}");
        Console.WriteLine($"Currently Borrowed: {borrowedCount}");
        Console.WriteLine($"Available Theses: {availableTheses}");
        Console.WriteLine($"Active Users: {activeUsers}");

        BookMaster[] topBooks = getMostBorrowedBooks();
        Console.WriteLine($"Most Borrowed Books ({topBooks.Length}):");
        for (int i = 0; i < topBooks.Length; i++)
        {
            Console.WriteLine($"  [{i + 1}] {topBooks[i].Title} ({topBooks[i].Isbn})");
        }
    }
}