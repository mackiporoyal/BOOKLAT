using BOOKLAT.Models;

namespace BOOKLAT.Database
{
    public interface ILibraryStatistics
    {
        int getTotalBooksCount();
        int getCurrentlyBorrowedCount();
        int getAvailableThesisCount();
        int getTotalUsersCount();
        BookMaster[] getMostBorrowedBooks();
    }
}