#nullable enable
using System;

namespace BOOKLAT.Models
{
    public static class BorrowRequestStatuses
    {
        public const string Pending = "Pending";
        public const string Approved = "Approved";
        public const string Rejected = "Rejected";
        public const string Cancelled = "Cancelled";
    }

    public class BorrowRequest
    {
        public int Id { get; set; }
        public string BorrowerId { get; set; } = string.Empty;
        public string Isbn { get; set; } = string.Empty;
        public string AccessionNumber { get; set; } = string.Empty;
        public DateTime RequestedAt { get; set; }
        public string Status { get; set; } = BorrowRequestStatuses.Pending;
        public int? ReviewedByStaffId { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public string? RejectReason { get; set; }

        public Borrower Borrower { get; set; } = null!;
        public BookMaster BookMaster { get; set; } = null!;
        public BookCopy BookCopy { get; set; } = null!;
        public Staff? ReviewedByStaff { get; set; }
    }
}
