using System.Collections.Generic;

namespace BOOKLAT.Models;

public class Fine
{
    public int Id { get; set; }
    public int TransactionId { get; set; }
    public decimal Amount { get; set; }
    public string Status { get; set; } = "Unpaid";

    public BorrowTransaction BorrowTransaction { get; set; } = null!;
    public ICollection<FinePayment> Payments { get; set; } = new List<FinePayment>();
}