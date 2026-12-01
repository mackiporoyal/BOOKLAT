namespace BOOKLAT.Models;

public class BookCopy
{
    public string AccessionNumber { get; set; } = string.Empty;
    public string Isbn { get; set; } = string.Empty;
    public int SectionId { get; set; }
    public string AcquisitionSource { get; set; } = string.Empty;
    public decimal Cost { get; set; }
    public string Remarks { get; set; } = string.Empty;
    public string Status { get; set; } = "Available";

    public BookMaster BookMaster { get; set; } = null!;
    public Section Section { get; set; } = null!;
    public ICollection<BorrowTransaction> BorrowTransactions { get; set; } = new List<BorrowTransaction>();
}