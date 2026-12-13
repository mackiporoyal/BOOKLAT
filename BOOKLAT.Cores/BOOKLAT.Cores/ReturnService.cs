using System;
using BOOKLAT.Database;
using BOOKLAT.Models;
using Microsoft.EntityFrameworkCore;

namespace BOOKLAT.Cores;

public interface IReturnService
{
    BorrowTransaction? getActiveTransaction(string accessionNumber);
    decimal computeFineAmount(DateTime dueDate, DateTime returnDate);
    int updateCreditScore(int userId, bool isOnTime);
    bool processReturn(int transactionId, string copyCondition);
}

public sealed class ReturnService : IReturnService
{
    private const decimal DailyFineRate = 10.00m;
    private readonly BooklatDbContext _context;

    public ReturnService(BooklatDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public BorrowTransaction? getActiveTransaction(string accessionNumber)
    {
        BorrowTransaction[] transactions = _context.BorrowTransactions.AsNoTracking().ToArray();

        for (int i = 0; i < transactions.Length; i++)
        {
            string status = transactions[i].Status ?? string.Empty;
            bool matchAcc = string.Equals(transactions[i].AccessionNumber, accessionNumber, StringComparison.OrdinalIgnoreCase);
            bool isOpen = status == "Active" || status == "Overdue" || status == "ReturnPending";

            if (matchAcc && isOpen)
            {
                return transactions[i];
            }
        }

        return null;
    }

    public decimal computeFineAmount(DateTime dueDate, DateTime returnDate)
    {
        if (returnDate.Date <= dueDate.Date) return 0m;
        int overdueDays = (returnDate.Date - dueDate.Date).Days;
        return overdueDays * DailyFineRate;
    }

    public int updateCreditScore(int userId, bool isOnTime)
    {
        Borrower[] borrowers = _context.Borrowers.ToArray();
        string targetId = userId.ToString();

        for (int i = 0; i < borrowers.Length; i++)
        {
            if (string.Equals(borrowers[i].Id, targetId, StringComparison.OrdinalIgnoreCase))
            {
                int current = borrowers[i].CreditScore ?? 100;
                int updated = isOnTime ? Math.Min(100, current + 2) : Math.Max(0, current - 10);
                borrowers[i].CreditScore = updated;
                _context.SaveChanges();
                return updated;
            }
        }

        return 0;
    }

    public bool processReturn(int transactionId, string copyCondition)
    {
        BorrowTransaction[] transactions = _context.BorrowTransactions.ToArray();
        for (int i = 0; i < transactions.Length; i++)
        {
            if (transactions[i].Id == transactionId)
            {
                DateTime now = DateTime.Now;
                decimal fine = computeFineAmount(transactions[i].DueDate, now);

                transactions[i].ReturnedAt = now;
                transactions[i].ConditionOnReturn = copyCondition;
                transactions[i].PenaltyFee = fine;
                transactions[i].Status = "Returned";

                BookCopy[] copies = _context.BookCopies.ToArray();
                for (int j = 0; j < copies.Length; j++)
                {
                    if (string.Equals(copies[j].AccessionNumber, transactions[i].AccessionNumber, StringComparison.OrdinalIgnoreCase))
                    {
                        copies[j].Status = string.Equals(copyCondition, "Damaged", StringComparison.OrdinalIgnoreCase)
                            ? "Damaged"
                            : "Available";
                        break;
                    }
                }

                if (fine > 0m)
                {
                    _context.Fines.Add(new Fine
                    {
                        TransactionId = transactions[i].Id,
                        Amount = fine,
                        Status = "Unpaid"
                    });
                }

                return _context.SaveChanges() > 0;
            }
        }

        return false;
    }

    public async Task PrintReturnOutputAsync(string sampleAccession, DateTime dueDate, DateTime returnDate)
    {
        Console.WriteLine("=== RETURN SERVICE ===");
        _ = await _context.BorrowTransactions.AsNoTracking().ToArrayAsync();

        BorrowTransaction? activeTx = getActiveTransaction(sampleAccession);
        decimal fine = computeFineAmount(dueDate, returnDate);

        Console.WriteLine($"Active Tx for '{sampleAccession}': {(activeTx != null ? $"#{activeTx.Id} ({activeTx.Status})" : "None")}");
        Console.WriteLine($"Computed Fine ({dueDate:yyyy-MM-dd} -> {returnDate:yyyy-MM-dd}): {fine:C}");
    }
}