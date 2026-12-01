namespace BOOKLAT.Models;

public class BorrowTransaction
{
    public int Id { get; set; }
    public string BorrowerId { get; set; } = string.Empty;
    public string AccessionNumber { get; set; } = string.Empty;
    public int ProcessedByStaffId { get; set; }
    public DateTime BorrowedAt { get; set; } = DateTime.Now;
    public DateTime DueDate { get; set; }
    public DateTime? ReturnedAt { get; set; }
    public string? ConditionOnReturn { get; set; }
    public decimal PenaltyFee { get; set; }

    public Borrower Borrower { get; set; } = null!;
    public BookCopy BookCopy { get; set; } = null!;
    public Staff ProcessedByStaff { get; set; } = null!;
    public Fine? Fine { get; set; }
}