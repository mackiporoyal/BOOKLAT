namespace BOOKLAT.Models;

public class BorrowQueue
{
    public int Id { get; set; }
    public string BorrowerId { get; set; } = string.Empty;
    public string Isbn { get; set; } = string.Empty;
    public DateTime QueuedAt { get; set; } = DateTime.Now;
    public bool Notified { get; set; }

    public Borrower Borrower { get; set; } = null!;
    public BookMaster BookMaster { get; set; } = null!;
}