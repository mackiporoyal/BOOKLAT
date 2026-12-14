namespace BOOKLAT.Models;

public class BookMaster
{
    public string Isbn { get; set; } = string.Empty;
    public string CategoryCode { get; set; } = string.Empty;
    public int AddedByStaffId { get; set; }
    public int? DeletedByStaffId { get; set; }
    public bool IsActive { get; set; } = true;
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Synopsis { get; set; } = string.Empty;
    public string Publisher { get; set; } = string.Empty;
    public int YearPublished { get; set; }
    public int Pages { get; set; }
    public DateTime? DateReceived { get; set; }
    public string CallNumber { get; set; } = string.Empty;
    public string Edition { get; set; } = string.Empty;
    public int Volumes { get; set; }

    public Category Category { get; set; } = null!;
    public Staff AddedByStaff { get; set; } = null!;
    public Staff? DeletedByStaff { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<BookCopy> Copies { get; set; } = new List<BookCopy>();
    public ICollection<BorrowQueue> BorrowQueues { get; set; } = new List<BorrowQueue>();
    public ICollection<BorrowRequest> BorrowRequests { get; set; } = new List<BorrowRequest>();
}