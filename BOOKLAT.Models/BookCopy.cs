#nullable enable
using System.Collections.Generic;

namespace BOOKLAT.Models
{
    public static class BookCopyStatuses
    {
        public const string Available = "Available";
        public const string QueueReady = "QueueReady";
        public const string BorrowRequestPending = "BorrowRequestPending";
        public const string Borrowed = "Borrowed";
        public const string ReturnPending = "ReturnPending";
        public const string Damaged = "Damaged";
        public const string Lost = "Lost";
        public const string Archived = "Archived";
    }

    public class BookCopy
    {
        public string AccessionNumber { get; set; } = string.Empty;
        public string Isbn { get; set; } = string.Empty;
        public int SectionId { get; set; }
        public string Status { get; set; } = BookCopyStatuses.Available;
        public string AcquisitionSource { get; set; } = string.Empty;
        public decimal Cost { get; set; }
        public string Remarks { get; set; } = string.Empty;

        public BookMaster? BookMaster { get; set; }
        public Section? Section { get; set; }
        public ICollection<BorrowTransaction> BorrowTransactions { get; set; } = new List<BorrowTransaction>();
        public ICollection<BorrowRequest> BorrowRequests { get; set; } = new List<BorrowRequest>();
    }
}