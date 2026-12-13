using BOOKLAT.Models;

namespace BOOKLAT.Database
{
    public interface IEligibilityCheck
    {
        Borrower? validateBorrower(int userId);
        string getCreditStanding(int creditScore);
        BorrowTransaction[] getActiveBorrows(int userId);
    }
}