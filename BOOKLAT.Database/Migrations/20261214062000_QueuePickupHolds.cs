using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BOOKLAT.Database.Migrations
{
    /// <inheritdoc />
    public partial class QueuePickupHolds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AccessionNumber",
                table: "BorrowQueues",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NotifiedAt",
                table: "BorrowQueues",
                type: "datetime2",
                nullable: true);

            migrationBuilder.Sql(
                "UPDATE [queue] SET [AccessionNumber] = [copy].[AccessionNumber], [NotifiedAt] = GETDATE() " +
                "FROM [BorrowQueues] AS [queue] " +
                "CROSS APPLY (SELECT TOP (1) [candidate].[AccessionNumber] " +
                "FROM [BookCopies] AS [candidate] " +
                "WHERE [candidate].[Isbn] = [queue].[Isbn] AND [candidate].[Status] = N'Available' " +
                "ORDER BY [candidate].[AccessionNumber]) AS [copy] " +
                "WHERE [queue].[Notified] = 1;");

            migrationBuilder.Sql(
                "UPDATE [copy] SET [Status] = N'QueueReady' " +
                "FROM [BookCopies] AS [copy] " +
                "INNER JOIN [BorrowQueues] AS [queue] ON [queue].[AccessionNumber] = [copy].[AccessionNumber] " +
                "WHERE [queue].[Notified] = 1;");

            migrationBuilder.Sql(
                "UPDATE [BorrowQueues] SET [NotifiedAt] = GETDATE() " +
                "WHERE [Notified] = 1 AND [NotifiedAt] IS NULL;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE [BookCopies] SET [Status] = N'Available' WHERE [Status] = N'QueueReady';");
            migrationBuilder.DropColumn(
                name: "AccessionNumber",
                table: "BorrowQueues");

            migrationBuilder.DropColumn(
                name: "NotifiedAt",
                table: "BorrowQueues");
        }
    }
}
