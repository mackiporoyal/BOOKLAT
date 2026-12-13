namespace BOOKLAT.Models;

public class Borrower
{
    public int Id { get; set; }
    public string SchoolId { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int? CreditScore { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsVerified { get; set; }
    public bool IdVerificationStatus { get; set; }

    public ICollection<BorrowQueue> BorrowQueues { get; set; } = new List<BorrowQueue>();
    public ICollection<BorrowRequest> BorrowRequests { get; set; } = new List<BorrowRequest>();
    public ICollection<BorrowTransaction> BorrowTransactions { get; set; } = new List<BorrowTransaction>();
}