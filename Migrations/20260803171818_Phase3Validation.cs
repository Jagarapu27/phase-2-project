using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Picklr.Migrations
{
    /// <inheritdoc />
    public partial class Phase3Validation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Password",
                table: "Users",
                type: "TEXT",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Phone",
                table: "Users",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Capacity",
                table: "Programs",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "ProgramDate",
                table: "Programs",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Programs",
                keyColumn: "ProgramID",
                keyValue: 1,
                columns: new[] { "Capacity", "ProgramDate" },
                values: new object[] { 20, new DateTime(2026, 8, 10, 0, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "Programs",
                keyColumn: "ProgramID",
                keyValue: 2,
                columns: new[] { "Capacity", "ProgramDate" },
                values: new object[] { 15, new DateTime(2026, 8, 17, 0, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "Programs",
                keyColumn: "ProgramID",
                keyValue: 3,
                columns: new[] { "Capacity", "ProgramDate" },
                values: new object[] { 30, new DateTime(2026, 8, 24, 0, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "Programs",
                keyColumn: "ProgramID",
                keyValue: 4,
                columns: new[] { "Capacity", "ProgramDate" },
                values: new object[] { 50, new DateTime(2026, 8, 8, 0, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "Programs",
                keyColumn: "ProgramID",
                keyValue: 5,
                columns: new[] { "Capacity", "ProgramDate" },
                values: new object[] { 25, new DateTime(2026, 8, 13, 0, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserID",
                keyValue: 1,
                columns: new[] { "Password", "Phone" },
                values: new object[] { "PicklrAdmin1!", "" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserID",
                keyValue: 2,
                columns: new[] { "Password", "Phone" },
                values: new object[] { "PicklrClient1!", "" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Password",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Phone",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Capacity",
                table: "Programs");

            migrationBuilder.DropColumn(
                name: "ProgramDate",
                table: "Programs");
        }
    }
}
