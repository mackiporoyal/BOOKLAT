#nullable enable
using System;

namespace BOOKLAT.Models
{
    public class FinePayment
    {
        public int Id { get; set; }
        public int FineId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaidAt { get; set; }
        public string Method { get; set; } = string.Empty;
        public string? Reference { get; set; }
        public int ReceivedByStaffId { get; set; }

        public Fine Fine { get; set; } = null!;
        public Staff ReceivedByStaff { get; set; } = null!;
    }
}
