using System;
using BOOKLAT.Models;
using Microsoft.Data.SqlClient;

namespace BOOKLAT.Database
{
    public class DashboardService : ILibraryStatistics
    {
        private readonly string _connectionString;

        public DashboardService()
            : this(@"Server=(localdb)\MSSQLLocalDB;Database=BOOKLAT_DB;Trusted_Connection=True;TrustServerCertificate=True;")
        {
        }

        public DashboardService(string connectionString)
        {
            _connectionString = connectionString;
            PrintDashboardOutput();
        }

        public int getTotalBooksCount()
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("SELECT COUNT(*) FROM BookCopies", conn);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public int getCurrentlyBorrowedCount()
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand(
                "SELECT COUNT(*) FROM BorrowTransactions WHERE Status IN ('Active', 'Overdue', 'ReturnPending')",
                conn);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public int getAvailableThesisCount()
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand(
                "SELECT COUNT(*) FROM Theses WHERE IsActive = 1 AND DeletedByStaffId IS NULL",
                conn);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public int getTotalUsersCount()
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("SELECT COUNT(*) FROM Borrowers WHERE IsActive = 1", conn);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public BookMaster[] getMostBorrowedBooks()
        {
            BookMaster[] results = Array.Empty<BookMaster>();
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand(@"
                SELECT TOP 5 bm.Isbn, bm.Title
                FROM BorrowTransactions bt
                INNER JOIN BookCopies bc ON bt.AccessionNumber = bc.AccessionNumber
                INNER JOIN BookMasters bm ON bc.Isbn = bm.Isbn
                GROUP BY bm.Isbn, bm.Title
                ORDER BY COUNT(*) DESC", conn);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                Array.Resize(ref results, results.Length + 1);
                results[results.Length - 1] = new BookMaster
                {
                    Isbn = reader["Isbn"]?.ToString() ?? string.Empty,
                    Title = reader["Title"]?.ToString() ?? string.Empty
                };
            }

            return results;
        }

        //public Borrower? validateBorrower(int userId)
        //{
        //    using var conn = new SqlConnection(_connectionString);
        //    conn.Open();
        //    using var cmd = new SqlCommand("SELECT TOP 1 * FROM Borrowers WHERE Id = @Id", conn);
        //    cmd.Parameters.AddWithValue("@Id", userId.ToString());

        //    using var reader = cmd.ExecuteReader();
        //    if (!reader.Read()) return null;

        //    return new Borrower
        //    {
        //        Id = reader["Id"]?.ToString() ?? string.Empty,
        //        IsActive = reader["IsActive"] != DBNull.Value && Convert.ToBoolean(reader["IsActive"])
        //    };
        //}

        //public string getCreditStanding(int creditScore)
        //{
        //    if (creditScore >= 80) return "Good Standing";
        //    if (creditScore >= 50) return "Warning / Limited";
        //    return "Restricted";
        //}

        //public BorrowTransaction[] getActiveBorrows(int userId)
        //{
        //    BorrowTransaction[] results = Array.Empty<BorrowTransaction>();
        //    using var conn = new SqlConnection(_connectionString);
        //    conn.Open();
        //    using var cmd = new SqlCommand(@"
        //        SELECT * FROM BorrowTransactions
        //        WHERE BorrowerId = @BorrowerId
        //          AND Status IN ('Active', 'Overdue', 'ReturnPending')
        //        ORDER BY DueDate ASC", conn);
        //    cmd.Parameters.AddWithValue("@BorrowerId", userId.ToString());

        //    using var reader = cmd.ExecuteReader();
        //    while (reader.Read())
        //    {
        //        Array.Resize(ref results, results.Length + 1);
        //        results[results.Length - 1] = new BorrowTransaction
        //        {
        //            BorrowerId = reader["BorrowerId"]?.ToString() ?? string.Empty,
        //            Status = reader["Status"]?.ToString() ?? string.Empty,
        //            DueDate = reader["DueDate"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader["DueDate"])
        //        };
        //    }

        //    return results;
        //}

        public void PrintDashboardOutput()
        {
            int totalBooks = getTotalBooksCount();
            int currentlyBorrowed = getCurrentlyBorrowedCount();
            int availableThesis = getAvailableThesisCount();
            int totalUsers = getTotalUsersCount();
            BookMaster[] mostBorrowed = getMostBorrowedBooks();

            Console.WriteLine("=== EXPECTED DASHBOARD OUTPUT ===");
            Console.WriteLine($"Total Books: {totalBooks}");
            Console.WriteLine($"Currently Borrowed: {currentlyBorrowed}");
            Console.WriteLine($"Available Thesis: {availableThesis}");
            Console.WriteLine($"Total Users: {totalUsers}");
            Console.WriteLine($"Most Borrowed Books Count: {mostBorrowed.Length}");

            for (int i = 0; i < mostBorrowed.Length; i++)
            {
                Console.WriteLine($"  [{i + 1}] {mostBorrowed[i].Title} (ISBN: {mostBorrowed[i].Isbn})");
            }

            //test for lgbt
            //int testUserId = 1;
            //int testCreditScore = 95;

            //Borrower? borrower = validateBorrower(testUserId);
            //string standing = getCreditStanding(testCreditScore);
            //BorrowTransaction[] activeBorrows = getActiveBorrows(testUserId);

            //Console.WriteLine("=== ELIGIBILITY CHECK OUTPUT ===");
            //Console.WriteLine($"Borrower ({testUserId}) Exists: {borrower != null}, Active: {borrower?.IsActive.ToString() ?? "N/A"}");
            //Console.WriteLine($"Credit Standing ({testCreditScore}): {standing}");
            //Console.WriteLine($"Active Borrows Count: {activeBorrows.Length}");

            //if (activeBorrows.Length == 0)
            //{
            //    Console.WriteLine("  (No active borrows found for this borrower)");
            //}
            //else
            //{
            //    for (int i = 0; i < activeBorrows.Length; i++)
            //    {
            //        Console.WriteLine($"  [{i + 1}] Status: {activeBorrows[i].Status} | Due: {activeBorrows[i].DueDate:yyyy-MM-dd}");
            //    }
            //}
        }
    }
}