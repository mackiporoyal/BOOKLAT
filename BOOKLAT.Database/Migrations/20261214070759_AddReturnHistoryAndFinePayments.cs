using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BOOKLAT.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddReturnHistoryAndFinePayments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FinePayments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FineId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    PaidAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Method = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Reference = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ReceivedByStaffId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FinePayments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FinePayments_Fines_FineId",
                        column: x => x.FineId,
                        principalTable: "Fines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FinePayments_Staffs_ReceivedByStaffId",
                        column: x => x.ReceivedByStaffId,
                        principalTable: "Staffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReturnHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransactionId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: false),
                    OccurredAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Condition = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: true),
                    ReviewedByStaffId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReturnHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReturnHistories_BorrowTransactions_TransactionId",
                        column: x => x.TransactionId,
                        principalTable: "BorrowTransactions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReturnHistories_Staffs_ReviewedByStaffId",
                        column: x => x.ReviewedByStaffId,
                        principalTable: "Staffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FinePayments_FineId",
                table: "FinePayments",
                column: "FineId");

            migrationBuilder.CreateIndex(
                name: "IX_FinePayments_ReceivedByStaffId",
                table: "FinePayments",
                column: "ReceivedByStaffId");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnHistories_ReviewedByStaffId",
                table: "ReturnHistories",
                column: "ReviewedByStaffId");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnHistories_TransactionId_OccurredAt",
                table: "ReturnHistories",
                columns: new[] { "TransactionId", "OccurredAt" });

            migrationBuilder.Sql(@"
                INSERT INTO ReturnHistories (TransactionId, Status, OccurredAt, Note, Condition, ReviewedByStaffId)
                SELECT
                    loan.Id,
                    CASE
                        WHEN NULLIF(LTRIM(RTRIM(loan.RejectReason)), '') IS NOT NULL THEN 'Rejected'
                        WHEN loan.Status = 'Returned' THEN 'Returned'
                        ELSE 'ReturnPending'
                    END,
                    COALESCE(loan.ReviewedAt, loan.ReturnedAt, loan.ReturnRequestedAt, loan.BorrowedAt),
                    CASE
                        WHEN NULLIF(LTRIM(RTRIM(loan.RejectReason)), '') IS NOT NULL THEN loan.RejectReason
                        ELSE loan.ReturnNote
                    END,
                    loan.ConditionOnReturn,
                    loan.ReviewedByStaffId
                FROM BorrowTransactions AS loan
                LEFT JOIN BookCopies AS copy ON copy.AccessionNumber = loan.AccessionNumber
                WHERE loan.Status IN ('Returned', 'ReturnPending')
                   OR NULLIF(LTRIM(RTRIM(loan.RejectReason)), '') IS NOT NULL
                   OR copy.Status = 'ReturnPending';");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FinePayments");

            migrationBuilder.DropTable(
                name: "ReturnHistories");
        }
    }
}
