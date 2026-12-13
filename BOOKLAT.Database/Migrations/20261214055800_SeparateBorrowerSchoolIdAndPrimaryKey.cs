using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BOOKLAT.Database.Migrations
{
    /// <inheritdoc />
    public partial class SeparateBorrowerSchoolIdAndPrimaryKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BorrowQueues_Borrowers_BorrowerId",
                table: "BorrowQueues");

            migrationBuilder.DropForeignKey(
                name: "FK_BorrowRequests_Borrowers_BorrowerId",
                table: "BorrowRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_BorrowTransactions_Borrowers_BorrowerId",
                table: "BorrowTransactions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Borrowers",
                table: "Borrowers");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Borrowers",
                newName: "SchoolId");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "Borrowers",
                type: "int",
                nullable: false)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Borrowers",
                table: "Borrowers",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Borrowers_SchoolId",
                table: "Borrowers",
                column: "SchoolId");

            migrationBuilder.AddForeignKey(
                name: "FK_BorrowQueues_Borrowers_BorrowerId",
                table: "BorrowQueues",
                column: "BorrowerId",
                principalTable: "Borrowers",
                principalColumn: "SchoolId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BorrowRequests_Borrowers_BorrowerId",
                table: "BorrowRequests",
                column: "BorrowerId",
                principalTable: "Borrowers",
                principalColumn: "SchoolId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BorrowTransactions_Borrowers_BorrowerId",
                table: "BorrowTransactions",
                column: "BorrowerId",
                principalTable: "Borrowers",
                principalColumn: "SchoolId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BorrowQueues_Borrowers_BorrowerId",
                table: "BorrowQueues");

            migrationBuilder.DropForeignKey(
                name: "FK_BorrowRequests_Borrowers_BorrowerId",
                table: "BorrowRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_BorrowTransactions_Borrowers_BorrowerId",
                table: "BorrowTransactions");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Borrowers_SchoolId",
                table: "Borrowers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Borrowers",
                table: "Borrowers");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "Borrowers");

            migrationBuilder.RenameColumn(
                name: "SchoolId",
                table: "Borrowers",
                newName: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Borrowers",
                table: "Borrowers",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BorrowQueues_Borrowers_BorrowerId",
                table: "BorrowQueues",
                column: "BorrowerId",
                principalTable: "Borrowers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BorrowRequests_Borrowers_BorrowerId",
                table: "BorrowRequests",
                column: "BorrowerId",
                principalTable: "Borrowers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BorrowTransactions_Borrowers_BorrowerId",
                table: "BorrowTransactions",
                column: "BorrowerId",
                principalTable: "Borrowers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
