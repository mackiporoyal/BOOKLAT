using BOOKLAT.Database;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BOOKLAT.Database.Migrations
{
    [DbContext(typeof(BooklatDbContext))]
    [Migration("20261214170000_RepairSeedIsbnChecksums")]
    public partial class RepairSeedIsbnChecksums : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                SET XACT_ABORT ON;

                DECLARE @IsbnCorrections TABLE
                (
                    OldIsbn nvarchar(450) NOT NULL,
                    NewIsbn nvarchar(450) NOT NULL
                );

                INSERT INTO @IsbnCorrections (OldIsbn, NewIsbn)
                VALUES
                    (N'978-0-00-000001-0', N'978-0-00-000001-9'),
                    (N'978-9-71-000042-1', N'978-9-71-000042-5'),
                    (N'9798123456789', N'979-812345678-1'),
                    (N'9798123456796', N'979-812345679-8'),
                    (N'9798123456802', N'979-812345680-4'),
                    (N'9798123456819', N'979-812345681-1');

                IF EXISTS
                (
                    SELECT 1
                    FROM @IsbnCorrections AS correction
                    INNER JOIN [BookMasters] AS oldBook ON oldBook.[Isbn] = correction.[OldIsbn]
                    INNER JOIN [BookMasters] AS correctedBook
                        ON REPLACE(REPLACE(correctedBook.[Isbn], N'-', N''), N' ', N'') =
                           REPLACE(REPLACE(correction.[NewIsbn], N'-', N''), N' ', N'')
                )
                BEGIN
                    ;THROW 51000, 'ISBN repair stopped because both the old ISBN and its corrected ISBN already exist. Resolve the duplicate ISBN records before retrying.', 1;
                END;

                INSERT INTO [BookMasters]
                (
                    [Isbn], [CategoryCode], [AddedByStaffId], [DeletedByStaffId], [IsActive], [Title],
                    [Author], [Synopsis], [Publisher], [YearPublished], [Pages], [CreatedAt],
                    [DateReceived], [CallNumber], [Edition], [Volumes]
                )
                SELECT
                    correction.[NewIsbn], oldBook.[CategoryCode], oldBook.[AddedByStaffId],
                    oldBook.[DeletedByStaffId], oldBook.[IsActive], oldBook.[Title], oldBook.[Author],
                    oldBook.[Synopsis], oldBook.[Publisher], oldBook.[YearPublished], oldBook.[Pages],
                    oldBook.[CreatedAt], oldBook.[DateReceived], oldBook.[CallNumber], oldBook.[Edition], oldBook.[Volumes]
                FROM @IsbnCorrections AS correction
                INNER JOIN [BookMasters] AS oldBook ON oldBook.[Isbn] = correction.[OldIsbn];

                UPDATE bookCopy
                SET bookCopy.[Isbn] = correction.[NewIsbn]
                FROM [BookCopies] AS bookCopy
                INNER JOIN @IsbnCorrections AS correction ON correction.[OldIsbn] = bookCopy.[Isbn];

                UPDATE borrowQueue
                SET borrowQueue.[Isbn] = correction.[NewIsbn]
                FROM [BorrowQueues] AS borrowQueue
                INNER JOIN @IsbnCorrections AS correction ON correction.[OldIsbn] = borrowQueue.[Isbn];

                UPDATE borrowRequest
                SET borrowRequest.[Isbn] = correction.[NewIsbn]
                FROM [BorrowRequests] AS borrowRequest
                INNER JOIN @IsbnCorrections AS correction ON correction.[OldIsbn] = borrowRequest.[Isbn];

                DELETE oldBook
                FROM [BookMasters] AS oldBook
                INNER JOIN @IsbnCorrections AS correction ON correction.[OldIsbn] = oldBook.[Isbn];
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                SET XACT_ABORT ON;

                DECLARE @IsbnCorrections TABLE
                (
                    OldIsbn nvarchar(450) NOT NULL,
                    NewIsbn nvarchar(450) NOT NULL
                );

                INSERT INTO @IsbnCorrections (OldIsbn, NewIsbn)
                VALUES
                    (N'978-0-00-000001-9', N'978-0-00-000001-0'),
                    (N'978-9-71-000042-5', N'978-9-71-000042-1'),
                    (N'979-812345678-1', N'9798123456789'),
                    (N'979-812345679-8', N'9798123456796'),
                    (N'979-812345680-4', N'9798123456802'),
                    (N'979-812345681-1', N'9798123456819');

                IF EXISTS
                (
                    SELECT 1
                    FROM @IsbnCorrections AS correction
                    INNER JOIN [BookMasters] AS oldBook ON oldBook.[Isbn] = correction.[OldIsbn]
                    INNER JOIN [BookMasters] AS correctedBook
                        ON REPLACE(REPLACE(correctedBook.[Isbn], N'-', N''), N' ', N'') =
                           REPLACE(REPLACE(correction.[NewIsbn], N'-', N''), N' ', N'')
                )
                BEGIN
                    ;THROW 51000, 'ISBN repair rollback stopped because both ISBN records exist.', 1;
                END;

                INSERT INTO [BookMasters]
                (
                    [Isbn], [CategoryCode], [AddedByStaffId], [DeletedByStaffId], [IsActive], [Title],
                    [Author], [Synopsis], [Publisher], [YearPublished], [Pages], [CreatedAt],
                    [DateReceived], [CallNumber], [Edition], [Volumes]
                )
                SELECT
                    correction.[NewIsbn], oldBook.[CategoryCode], oldBook.[AddedByStaffId],
                    oldBook.[DeletedByStaffId], oldBook.[IsActive], oldBook.[Title], oldBook.[Author],
                    oldBook.[Synopsis], oldBook.[Publisher], oldBook.[YearPublished], oldBook.[Pages],
                    oldBook.[CreatedAt], oldBook.[DateReceived], oldBook.[CallNumber], oldBook.[Edition], oldBook.[Volumes]
                FROM @IsbnCorrections AS correction
                INNER JOIN [BookMasters] AS oldBook ON oldBook.[Isbn] = correction.[OldIsbn];

                UPDATE bookCopy
                SET bookCopy.[Isbn] = correction.[NewIsbn]
                FROM [BookCopies] AS bookCopy
                INNER JOIN @IsbnCorrections AS correction ON correction.[OldIsbn] = bookCopy.[Isbn];

                UPDATE borrowQueue
                SET borrowQueue.[Isbn] = correction.[NewIsbn]
                FROM [BorrowQueues] AS borrowQueue
                INNER JOIN @IsbnCorrections AS correction ON correction.[OldIsbn] = borrowQueue.[Isbn];

                UPDATE borrowRequest
                SET borrowRequest.[Isbn] = correction.[NewIsbn]
                FROM [BorrowRequests] AS borrowRequest
                INNER JOIN @IsbnCorrections AS correction ON correction.[OldIsbn] = borrowRequest.[Isbn];

                DELETE oldBook
                FROM [BookMasters] AS oldBook
                INNER JOIN @IsbnCorrections AS correction ON correction.[OldIsbn] = oldBook.[Isbn];
                """);
        }
    }
}
