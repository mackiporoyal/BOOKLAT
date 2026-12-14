namespace BOOKLAT.Models;

public class Staff
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public ICollection<ActivityLog> ActivityLogs { get; set; } = new List<ActivityLog>();
    public ICollection<Thesis> UploadedTheses { get; set; } = new List<Thesis>();
    public ICollection<Thesis> ArchivedTheses { get; set; } = new List<Thesis>();
    public ICollection<BookMaster> AddedBooks { get; set; } = new List<BookMaster>();
    public ICollection<BookMaster> ArchivedBooks { get; set; } = new List<BookMaster>();
    public ICollection<BorrowTransaction> ProcessedTransactions { get; set; } = new List<BorrowTransaction>();
    public ICollection<ReturnHistory> ReviewedReturns { get; set; } = new List<ReturnHistory>();
    public ICollection<FinePayment> ReceivedFinePayments { get; set; } = new List<FinePayment>();
}