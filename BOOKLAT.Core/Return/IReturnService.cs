#nullable enable
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace BOOKLAT.Core.Return
{
    public interface IReturnService
    {
        Task<ReturnLookupResult> LookupBorrowerReturnsAsync(
            string borrowerId,
            CancellationToken cancellationToken = default);

        Task<ReturnLoanDto?> LookupActiveBorrowAsync(
            string accessionNumber,
            CancellationToken cancellationToken = default);

        decimal ComputeFineAmount(DateTime dueDate, DateTime returnDate);

        Task<int> UpdateCreditScoreAsync(
            string borrowerId,
            bool isOnTime,
            CancellationToken cancellationToken = default);

        Task<ReturnRequestResult> SubmitReturnRequestAsync(
            string borrowerId,
            IEnumerable<string> accessionNumbers,
            string? note,
            CancellationToken cancellationToken = default);

        Task<ReturnProcessingResult> ProcessReturnAsync(
            int transactionId,
            string copyCondition,
            int reviewedByStaffId,
            DateTime? returnDate = null,
            CancellationToken cancellationToken = default,
            decimal? assessedFineAmount = null,
            decimal initialPaymentAmount = 0m,
            string? paymentMethod = null,
            string? paymentReference = null);

        Task RejectReturnRequestAsync(
            int transactionId,
            int reviewedByStaffId,
            string reason,
            CancellationToken cancellationToken = default);

        Task<FinePaymentResult> RecordFinePaymentAsync(
            int transactionId,
            int receivedByStaffId,
            string method,
            string? reference = null,
            CancellationToken cancellationToken = default,
            decimal? paymentAmount = null);
    }
}