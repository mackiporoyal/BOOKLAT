using System;
using BOOKLAT.Database;
using BOOKLAT.Models;
using Microsoft.EntityFrameworkCore;

namespace BOOKLAT.Cores;

public interface IBookDetails
{
    void showBookDetails(int bookMasterId);
    void showLocationInMap(string callNumber);
    bool requestBorrow(int userId, int bookCopyId);
}

public interface ISearch
{
    BookMaster[] searchBooks(string keyword);
    Thesis[] searchTheses(string keyword);
}

public interface IView
{
    void gridView();
    void mapView();
}

public interface IQueue
{
    bool enqueueBorrower(int userId, int bookMasterId);
    int getQueuePosition(int userId, int bookMasterId);
}

public interface IThesisDetails
{
    void showThesisAbstract(int thesisId);
    void generateQrCode(string fileLink);
}

public sealed class CatalogBrowseService : IBookDetails, ISearch, IView, IQueue, IThesisDetails
{
    private readonly BooklatDbContext _context;
    private string _currentViewMode = "Grid";

    public CatalogBrowseService(BooklatDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public BookMaster[] searchBooks(string keyword)
    {
        BookMaster[] all = _context.BookMasters.AsNoTracking().ToArray();
        if (string.IsNullOrWhiteSpace(keyword)) return all;

        string term = keyword.Trim();
        BookMaster[] matches = Array.Empty<BookMaster>();

        for (int i = 0; i < all.Length; i++)
        {
            BookMaster b = all[i];
            bool hit =
                ContainsIgnoreCase(b.Title, term) ||
                ContainsIgnoreCase(b.Author, term) ||
                ContainsIgnoreCase(b.Isbn, term) ||
                ContainsIgnoreCase(b.CategoryCode, term);

            if (hit)
            {
                Array.Resize(ref matches, matches.Length + 1);
                matches[^1] = b;
            }
        }

        return matches;
    }

    public Thesis[] searchTheses(string keyword)
    {
        Thesis[] all = _context.Theses.AsNoTracking().ToArray();
        if (string.IsNullOrWhiteSpace(keyword)) return all;

        string term = keyword.Trim();
        Thesis[] matches = Array.Empty<Thesis>();

        for (int i = 0; i < all.Length; i++)
        {
            Thesis t = all[i];
            if (!t.IsActive || t.DeletedByStaffId != null) continue;

            if (ContainsIgnoreCase(t.Title, term) || ContainsIgnoreCase(t.Abstract, term))
            {
                Array.Resize(ref matches, matches.Length + 1);
                matches[^1] = t;
            }
        }

        return matches;
    }

    public void gridView() => _currentViewMode = "Grid";

    public void mapView() => _currentViewMode = "Map";

    public void showBookDetails(int bookMasterId)
    {
        BookMaster[] masters = _context.BookMasters.AsNoTracking().ToArray();
        string target = bookMasterId.ToString();
        for (int i = 0; i < masters.Length; i++)
        {
            if (string.Equals(masters[i].Isbn, target, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"[{masters[i].Isbn}] {masters[i].Title} by {masters[i].Author} ({masters[i].YearPublished})");
                return;
            }
        }
    }

    public void showLocationInMap(string callNumber)
    {
        _currentViewMode = "Map";
        Console.WriteLine($"Locating call number '{callNumber}' in {_currentViewMode} view.");
    }

    public bool requestBorrow(int userId, int bookCopyId)
    {
        BookCopy[] copies = _context.BookCopies.ToArray();
        string targetCopy = bookCopyId.ToString();

        for (int i = 0; i < copies.Length; i++)
        {
            if (string.Equals(copies[i].AccessionNumber, targetCopy, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(copies[i].Status, "Available", StringComparison.OrdinalIgnoreCase))
            {
                var tx = new BorrowTransaction
                {
                    AccessionNumber = copies[i].AccessionNumber,
                    BorrowerId = userId.ToString(),
                    ProcessedByStaffId = 1,
                    BorrowedAt = DateTime.Now,
                    DueDate = DateTime.Now.AddDays(7),
                    PenaltyFee = 0m,
                    Status = "Active"
                };

                _context.BorrowTransactions.Add(tx);
                copies[i].Status = "Borrowed";
                return _context.SaveChanges() > 0;
            }
        }

        return false;
    }

    public bool enqueueBorrower(int userId, int bookMasterId)
    {
        string borrowerId = userId.ToString();
        string isbn = bookMasterId.ToString();

        BorrowQueue[] existing = _context.BorrowQueues.AsNoTracking().ToArray();
        for (int i = 0; i < existing.Length; i++)
        {
            if (string.Equals(existing[i].BorrowerId, borrowerId, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(existing[i].Isbn, isbn, StringComparison.OrdinalIgnoreCase) &&
                !existing[i].Notified)
            {
                return false;
            }
        }

        var entry = new BorrowQueue
        {
            BorrowerId = borrowerId,
            Isbn = isbn,
            QueuedAt = DateTime.Now,
            Notified = false
        };

        _context.BorrowQueues.Add(entry);
        return _context.SaveChanges() > 0;
    }

    public int getQueuePosition(int userId, int bookMasterId)
    {
        BorrowQueue[] all = _context.BorrowQueues.AsNoTracking().ToArray();
        BorrowQueue[] matchingIsbn = Array.Empty<BorrowQueue>();
        string isbn = bookMasterId.ToString();
        string borrowerId = userId.ToString();

        for (int i = 0; i < all.Length; i++)
        {
            if (string.Equals(all[i].Isbn, isbn, StringComparison.OrdinalIgnoreCase) && !all[i].Notified)
            {
                Array.Resize(ref matchingIsbn, matchingIsbn.Length + 1);
                matchingIsbn[^1] = all[i];
            }
        }

        for (int i = 1; i < matchingIsbn.Length; i++)
        {
            BorrowQueue key = matchingIsbn[i];
            int j = i - 1;
            while (j >= 0 && matchingIsbn[j].QueuedAt > key.QueuedAt)
            {
                matchingIsbn[j + 1] = matchingIsbn[j];
                j--;
            }
            matchingIsbn[j + 1] = key;
        }

        for (int i = 0; i < matchingIsbn.Length; i++)
        {
            if (string.Equals(matchingIsbn[i].BorrowerId, borrowerId, StringComparison.OrdinalIgnoreCase))
            {
                return i + 1;
            }
        }

        return -1;
    }

    public void showThesisAbstract(int thesisId)
    {
        Thesis[] theses = _context.Theses.AsNoTracking().ToArray();
        for (int i = 0; i < theses.Length; i++)
        {
            if (theses[i].Id == thesisId)
            {
                Console.WriteLine($"Thesis #{theses[i].Id} - {theses[i].Title}: {theses[i].Abstract}");
                return;
            }
        }
    }

    public void generateQrCode(string fileLink)
    {
        Console.WriteLine($"QR target prepared for: {fileLink}");
    }

    private static bool ContainsIgnoreCase(string? source, string value) =>
        !string.IsNullOrEmpty(source) && source.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;

    public async Task PrintBrowseOutputAsync(string keyword = "")
    {
        Console.WriteLine("=== CATALOG BROWSE SERVICE ===");
        _ = await _context.BookMasters.AsNoTracking().ToArrayAsync();
        _ = await _context.Theses.AsNoTracking().ToArrayAsync();

        BookMaster[] books = searchBooks(keyword);
        Thesis[] theses = searchTheses(keyword);

        Console.WriteLine($"Matching Books ({books.Length}):");
        for (int i = 0; i < books.Length; i++)
        {
            Console.WriteLine($"  [{i + 1}] {books[i].Title} - {books[i].Author} ({books[i].Isbn})");
        }

        Console.WriteLine($"Matching Theses ({theses.Length}):");
        for (int i = 0; i < theses.Length; i++)
        {
            Console.WriteLine($"  [{i + 1}] #{theses[i].Id} {theses[i].Title}");
        }
    }
}