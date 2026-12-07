using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BOOKLAT.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddReturnPendingAndReviewFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RejectReason",
                table: "BorrowTransactions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReturnNote",
                table: "BorrowTransactions",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReturnRequestedAt",
                table: "BorrowTransactions",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReviewedAt",
                table: "BorrowTransactions",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReviewedByStaffId",
                table: "BorrowTransactions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "BorrowTransactions",
                type: "nvarchar(24)",
                maxLength: 24,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "BookCopies",
                type: "nvarchar(24)",
                maxLength: 24,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_BorrowTransactions_ReviewedByStaffId",
                table: "BorrowTransactions",
                column: "ReviewedByStaffId");

            migrationBuilder.CreateIndex(
                name: "IX_BorrowTransactions_Status",
                table: "BorrowTransactions",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_BookCopies_Status",
                table: "BookCopies",
                column: "Status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_BorrowTransactions_ReviewedByStaffId",
                table: "BorrowTransactions");

            migrationBuilder.DropIndex(
                name: "IX_BorrowTransactions_Status",
                table: "BorrowTransactions");

            migrationBuilder.DropIndex(
                name: "IX_BookCopies_Status",
                table: "BookCopies");

            migrationBuilder.DropColumn(
                name: "RejectReason",
                table: "BorrowTransactions");

            migrationBuilder.DropColumn(
                name: "ReturnNote",
                table: "BorrowTransactions");

            migrationBuilder.DropColumn(
                name: "ReturnRequestedAt",
                table: "BorrowTransactions");

            migrationBuilder.DropColumn(
                name: "ReviewedAt",
                table: "BorrowTransactions");

            migrationBuilder.DropColumn(
                name: "ReviewedByStaffId",
                table: "BorrowTransactions");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "BorrowTransactions");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "BookCopies",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(24)",
                oldMaxLength: 24);
        }
    }
}
