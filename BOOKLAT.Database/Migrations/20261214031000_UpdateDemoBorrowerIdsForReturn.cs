using BOOKLAT.Database;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BOOKLAT.Database.Migrations
{
    [DbContext(typeof(BooklatDbContext))]
    [Migration("20261214031000_UpdateDemoBorrowerIdsForReturn")]
    public partial class UpdateDemoBorrowerIdsForReturn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                SET XACT_ABORT ON;

                ALTER TABLE [BorrowTransactions] NOCHECK CONSTRAINT [FK_BorrowTransactions_Borrowers_BorrowerId];
                ALTER TABLE [BorrowQueues] NOCHECK CONSTRAINT [FK_BorrowQueues_Borrowers_BorrowerId];

                IF EXISTS (SELECT 1 FROM [Borrowers] WHERE [Id] = N'2026-00123')
                BEGIN
                    UPDATE [BorrowTransactions] SET [BorrowerId] = N'02000123456' WHERE [BorrowerId] = N'2026-00123';
                    UPDATE [BorrowQueues] SET [BorrowerId] = N'02000123456' WHERE [BorrowerId] = N'2026-00123';

                    IF NOT EXISTS (SELECT 1 FROM [Borrowers] WHERE [Id] = N'02000123456')
                        UPDATE [Borrowers] SET [Id] = N'02000123456' WHERE [Id] = N'2026-00123';
                    ELSE
                        DELETE FROM [Borrowers] WHERE [Id] = N'2026-00123';
                END;

                IF EXISTS (SELECT 1 FROM [Borrowers] WHERE [Id] = N'2026-00124')
                BEGIN
                    UPDATE [BorrowTransactions] SET [BorrowerId] = N'02000123457' WHERE [BorrowerId] = N'2026-00124';
                    UPDATE [BorrowQueues] SET [BorrowerId] = N'02000123457' WHERE [BorrowerId] = N'2026-00124';

                    IF NOT EXISTS (SELECT 1 FROM [Borrowers] WHERE [Id] = N'02000123457')
                        UPDATE [Borrowers] SET [Id] = N'02000123457' WHERE [Id] = N'2026-00124';
                    ELSE
                        DELETE FROM [Borrowers] WHERE [Id] = N'2026-00124';
                END;

                ALTER TABLE [BorrowTransactions] WITH CHECK CHECK CONSTRAINT [FK_BorrowTransactions_Borrowers_BorrowerId];
                ALTER TABLE [BorrowQueues] WITH CHECK CHECK CONSTRAINT [FK_BorrowQueues_Borrowers_BorrowerId];

                UPDATE [BorrowTransactions]
                SET [Status] = CASE
                    WHEN [BookCopies].[Status] = N'ReturnPending' THEN N'ReturnPending'
                    ELSE N'Active'
                END
                FROM [BorrowTransactions]
                INNER JOIN [BookCopies]
                    ON [BookCopies].[AccessionNumber] = [BorrowTransactions].[AccessionNumber]
                WHERE [BorrowTransactions].[Status] = N''
                  AND [BorrowTransactions].[ReturnedAt] IS NULL;

                IF EXISTS (SELECT 1 FROM [Borrowers] WHERE [Id] = N'02000123456')
                   AND EXISTS (SELECT 1 FROM [Staffs] WHERE [Username] = N'mreyes' AND [IsActive] = 1)
                   AND EXISTS (SELECT 1 FROM [BookCopies] WHERE [AccessionNumber] = N'ACC-2026-0143' AND [Status] = N'Available')
                   AND NOT EXISTS
                   (
                       SELECT 1 FROM [BorrowTransactions]
                       WHERE [BorrowerId] = N'02000123456'
                         AND [Status] IN (N'Active', N'Overdue')
                   )
                BEGIN
                    UPDATE [BookCopies]
                    SET [Status] = N'Borrowed'
                    WHERE [AccessionNumber] = N'ACC-2026-0143'
                      AND [Status] = N'Available';

                    IF @@ROWCOUNT = 1
                    BEGIN
                        INSERT INTO [BorrowTransactions]
                        (
                            [BorrowerId], [AccessionNumber], [ProcessedByStaffId], [BorrowedAt], [DueDate],
                            [ReturnedAt], [ConditionOnReturn], [PenaltyFee], [Status], [ReturnRequestedAt],
                            [ReturnNote], [ReviewedByStaffId], [ReviewedAt], [RejectReason]
                        )
                        SELECT
                            N'02000123456', [BookCopies].[AccessionNumber], [Staffs].[Id],
                            DATEADD(day, -2, GETDATE()), DATEADD(day, 3, GETDATE()),
                            NULL, NULL, 0, N'Active', NULL, NULL, NULL, NULL, NULL
                        FROM [BookCopies]
                        CROSS JOIN [Staffs]
                        WHERE [BookCopies].[AccessionNumber] = N'ACC-2026-0143'
                          AND [Staffs].[Username] = N'mreyes'
                          AND [Staffs].[IsActive] = 1;
                    END
                END;
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                ALTER TABLE [BorrowTransactions] NOCHECK CONSTRAINT [FK_BorrowTransactions_Borrowers_BorrowerId];
                ALTER TABLE [BorrowQueues] NOCHECK CONSTRAINT [FK_BorrowQueues_Borrowers_BorrowerId];

                IF EXISTS (SELECT 1 FROM [Borrowers] WHERE [Id] = N'02000123456')
                BEGIN
                    UPDATE [BorrowTransactions] SET [BorrowerId] = N'2026-00123' WHERE [BorrowerId] = N'02000123456';
                    UPDATE [BorrowQueues] SET [BorrowerId] = N'2026-00123' WHERE [BorrowerId] = N'02000123456';

                    IF NOT EXISTS (SELECT 1 FROM [Borrowers] WHERE [Id] = N'2026-00123')
                        UPDATE [Borrowers] SET [Id] = N'2026-00123' WHERE [Id] = N'02000123456';
                    ELSE
                        DELETE FROM [Borrowers] WHERE [Id] = N'02000123456';
                END;

                IF EXISTS (SELECT 1 FROM [Borrowers] WHERE [Id] = N'02000123457')
                BEGIN
                    UPDATE [BorrowTransactions] SET [BorrowerId] = N'2026-00124' WHERE [BorrowerId] = N'02000123457';
                    UPDATE [BorrowQueues] SET [BorrowerId] = N'2026-00124' WHERE [BorrowerId] = N'02000123457';

                    IF NOT EXISTS (SELECT 1 FROM [Borrowers] WHERE [Id] = N'2026-00124')
                        UPDATE [Borrowers] SET [Id] = N'2026-00124' WHERE [Id] = N'02000123457';
                    ELSE
                        DELETE FROM [Borrowers] WHERE [Id] = N'02000123457';
                END;

                ALTER TABLE [BorrowTransactions] WITH CHECK CHECK CONSTRAINT [FK_BorrowTransactions_Borrowers_BorrowerId];
                ALTER TABLE [BorrowQueues] WITH CHECK CHECK CONSTRAINT [FK_BorrowQueues_Borrowers_BorrowerId];
                """);
        }
    }
}
