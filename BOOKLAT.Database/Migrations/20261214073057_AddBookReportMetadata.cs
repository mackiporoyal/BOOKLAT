using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BOOKLAT.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddBookReportMetadata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CallNumber",
                table: "BookMasters",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "DateReceived",
                table: "BookMasters",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Edition",
                table: "BookMasters",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Volumes",
                table: "BookMasters",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CallNumber",
                table: "BookMasters");

            migrationBuilder.DropColumn(
                name: "DateReceived",
                table: "BookMasters");

            migrationBuilder.DropColumn(
                name: "Edition",
                table: "BookMasters");

            migrationBuilder.DropColumn(
                name: "Volumes",
                table: "BookMasters");
        }
    }
}
