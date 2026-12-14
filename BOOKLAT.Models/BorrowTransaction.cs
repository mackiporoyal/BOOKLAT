#nullable enable
using System;
using System.Collections.Generic;

namespace BOOKLAT.Models
{
    public static class BorrowTransactionStatuses
    {
        public const string Active = "Active";
        public const string Overdue = "Overdue";
        public const string ReturnPending = "ReturnPending";
        public const string Returned = "Returned";
        public const string Rejected = "Rejected";
    }

    public class BorrowTransaction
    {
        public int Id { get; set; }
        public string AccessionNumber { get; set; } = string.Empty;
        public string BorrowerId { get; set; } = string.Empty;
        public int ProcessedByStaffId { get; set; }
        public DateTime BorrowedAt { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnedAt { get; set; }
        public string? ConditionOnReturn { get; set; }
        public decimal PenaltyFee { get; set; }

        // Return request & librarian desk review fields
        public string Status { get; set; } = BorrowTransactionStatuses.Active;
        public DateTime? ReturnRequestedAt { get; set; }
        public string? ReturnNote { get; set; }
        public int? ReviewedByStaffId { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public string? RejectReason { get; set; }

        public BookCopy? BookCopy { get; set; }
        public Borrower? Borrower { get; set; }
        public Staff? ProcessedByStaff { get; set; }
        public Fine? Fine { get; set; }
        public ICollection<ReturnHistory> ReturnHistory { get; set; } = new List<ReturnHistory>();
    }
}