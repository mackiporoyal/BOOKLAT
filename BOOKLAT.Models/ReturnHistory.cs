#nullable enable
using System;

namespace BOOKLAT.Models
{
    public class ReturnHistory
    {
        public int Id { get; set; }
        public int TransactionId { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime OccurredAt { get; set; }
        public string? Note { get; set; }
        public string? Condition { get; set; }
        public int? ReviewedByStaffId { get; set; }

        public BorrowTransaction BorrowTransaction { get; set; } = null!;
        public Staff? ReviewedByStaff { get; set; }
    }
}
