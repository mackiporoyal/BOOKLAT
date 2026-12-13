using BOOKLAT.Database;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BOOKLAT.Database.Migrations
{
    [DbContext(typeof(BooklatDbContext))]
    [Migration("20261214032000_EnsureReturnDemoLoan")]
    public partial class EnsureReturnDemoLoan : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                SET XACT_ABORT ON;

                IF EXISTS (SELECT 1 FROM [Borrowers] WHERE [Id] = N'02000123456')
                   AND EXISTS (SELECT 1 FROM [Staffs] WHERE [Username] = N'mreyes' AND [IsActive] = 1)
                   AND NOT EXISTS
                   (
                       SELECT 1
                       FROM [BorrowTransactions] AS [transaction]
                       INNER JOIN [BookCopies] AS [copy]
                           ON [copy].[AccessionNumber] = [transaction].[AccessionNumber]
                       WHERE [transaction].[BorrowerId] = N'02000123456'
                         AND [transaction].[Status] IN (N'Active', N'Overdue')
                         AND [copy].[Status] = N'Borrowed'
                   )
                BEGIN
                    DECLARE @AccessionNumber nvarchar(450);
                    DECLARE @StaffId int;

                    SELECT TOP (1) @AccessionNumber = [copy].[AccessionNumber]
                    FROM [BookCopies] AS [copy]
                    WHERE [copy].[Status] = N'Available'
                      AND NOT EXISTS
                      (
                          SELECT 1
                          FROM [BorrowTransactions] AS [transaction]
                          WHERE [transaction].[AccessionNumber] = [copy].[AccessionNumber]
                            AND [transaction].[Status] IN (N'Active', N'Overdue', N'ReturnPending')
                      )
                    ORDER BY [copy].[AccessionNumber];

                    SELECT TOP (1) @StaffId = [Id]
                    FROM [Staffs]
                    WHERE [Username] = N'mreyes' AND [IsActive] = 1;

                    IF @AccessionNumber IS NOT NULL AND @StaffId IS NOT NULL
                    BEGIN
                        UPDATE [BookCopies]
                        SET [Status] = N'Borrowed', [Remarks] = N'Return demo loan'
                        WHERE [AccessionNumber] = @AccessionNumber
                          AND [Status] = N'Available';

                        IF @@ROWCOUNT = 1
                        BEGIN
                            INSERT INTO [BorrowTransactions]
                            (
                                [BorrowerId], [AccessionNumber], [ProcessedByStaffId], [BorrowedAt], [DueDate],
                                [ReturnedAt], [ConditionOnReturn], [PenaltyFee], [Status], [ReturnRequestedAt],
                                [ReturnNote], [ReviewedByStaffId], [ReviewedAt], [RejectReason]
                            )
                            VALUES
                            (
                                N'02000123456', @AccessionNumber, @StaffId, DATEADD(day, -2, GETDATE()),
                                DATEADD(day, 3, GETDATE()), NULL, NULL, 0, N'Active', NULL,
                                N'Return demo loan seeded for testing', NULL, NULL, NULL
                            );
                        END
                    END
                END;
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                DELETE [BorrowTransactions]
                WHERE [BorrowerId] = N'02000123456'
                  AND [ReturnNote] = N'Return demo loan seeded for testing'
                  AND [Status] = N'Active';

                UPDATE [BookCopies]
                SET [Status] = N'Available', [Remarks] = N''
                WHERE [Status] = N'Borrowed'
                  AND [Remarks] = N'Return demo loan'
                  AND NOT EXISTS
                  (
                      SELECT 1
                      FROM [BorrowTransactions]
                      WHERE [BorrowTransactions].[AccessionNumber] = [BookCopies].[AccessionNumber]
                        AND [Status] IN (N'Active', N'Overdue', N'ReturnPending')
                  );
                """);
        }
    }
}
