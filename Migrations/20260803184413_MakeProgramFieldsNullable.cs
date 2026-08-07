using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Picklr.Migrations
{
    /// <inheritdoc />
    public partial class MakeProgramFieldsNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // SQLite cannot ALTER COLUMN to change nullability, so we must
            // rebuild the Programs table with nullable Capacity, ProgramDate,
            // and ClubID columns, copy the data, then swap the tables.

            // 1. Create the new table with nullable columns
            migrationBuilder.Sql(@"
CREATE TABLE ""Programs_new"" (
    ""ProgramID"" INTEGER NOT NULL CONSTRAINT ""PK_Programs"" PRIMARY KEY AUTOINCREMENT,
    ""Name"" TEXT NOT NULL,
    ""Description"" TEXT NOT NULL,
    ""Capacity"" INTEGER NULL,
    ""ProgramDate"" TEXT NULL,
    ""Fee"" TEXT NOT NULL,
    ""AvailableDays"" TEXT NOT NULL,
    ""ClubID"" INTEGER NULL,
    CONSTRAINT ""FK_Programs_Clubs_ClubID"" FOREIGN KEY (""ClubID"") REFERENCES ""Clubs"" (""ClubID"") ON DELETE RESTRICT
);");

            // 2. Copy existing data into the new table
            migrationBuilder.Sql(@"
INSERT INTO ""Programs_new"" (""ProgramID"", ""Name"", ""Description"", ""Capacity"", ""ProgramDate"", ""Fee"", ""AvailableDays"", ""ClubID"")
SELECT ""ProgramID"", ""Name"", ""Description"", ""Capacity"", ""ProgramDate"", ""Fee"", ""AvailableDays"", ""ClubID""
FROM ""Programs"";
");

            // 3. Drop the old table
            migrationBuilder.Sql(@"DROP TABLE ""Programs"";");

            // 4. Rename the new table to Programs
            migrationBuilder.Sql(@"ALTER TABLE ""Programs_new"" RENAME TO ""Programs"";");

            // 5. Recreate the index on ClubID
            migrationBuilder.Sql(@"
CREATE INDEX ""IX_Programs_ClubID"" ON ""Programs"" (""ClubID"");
");

            // Update seed data ProgramDate values to keep them in the future
            migrationBuilder.UpdateData(
                table: "Programs",
                keyColumn: "ProgramID",
                keyValue: 1,
                column: "ProgramDate",
                value: new DateTime(2026, 8, 11, 0, 0, 0, 0, DateTimeKind.Local));

            migrationBuilder.UpdateData(
                table: "Programs",
                keyColumn: "ProgramID",
                keyValue: 2,
                column: "ProgramDate",
                value: new DateTime(2026, 8, 18, 0, 0, 0, 0, DateTimeKind.Local));

            migrationBuilder.UpdateData(
                table: "Programs",
                keyColumn: "ProgramID",
                keyValue: 3,
                column: "ProgramDate",
                value: new DateTime(2026, 8, 25, 0, 0, 0, 0, DateTimeKind.Local));

            migrationBuilder.UpdateData(
                table: "Programs",
                keyColumn: "ProgramID",
                keyValue: 4,
                column: "ProgramDate",
                value: new DateTime(2026, 8, 9, 0, 0, 0, 0, DateTimeKind.Local));

            migrationBuilder.UpdateData(
                table: "Programs",
                keyColumn: "ProgramID",
                keyValue: 5,
                column: "ProgramDate",
                value: new DateTime(2026, 8, 14, 0, 0, 0, 0, DateTimeKind.Local));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Rebuild the table back to NOT NULL columns
            migrationBuilder.Sql(@"
CREATE TABLE ""Programs_old"" (
    ""ProgramID"" INTEGER NOT NULL CONSTRAINT ""PK_Programs"" PRIMARY KEY AUTOINCREMENT,
    ""Name"" TEXT NOT NULL,
    ""Description"" TEXT NOT NULL,
    ""Capacity"" INTEGER NOT NULL DEFAULT 0,
    ""ProgramDate"" TEXT NOT NULL DEFAULT '0001-01-01 00:00:00',
    ""Fee"" TEXT NOT NULL,
    ""AvailableDays"" TEXT NOT NULL,
    ""ClubID"" INTEGER NOT NULL DEFAULT 0,
    CONSTRAINT ""FK_Programs_Clubs_ClubID"" FOREIGN KEY (""ClubID"") REFERENCES ""Clubs"" (""ClubID"") ON DELETE RESTRICT
);");

            migrationBuilder.Sql(@"
INSERT INTO ""Programs_old"" (""ProgramID"", ""Name"", ""Description"", ""Capacity"", ""ProgramDate"", ""Fee"", ""AvailableDays"", ""ClubID"")
SELECT ""ProgramID"", ""Name"", ""Description"", COALESCE(""Capacity"", 0), COALESCE(""ProgramDate"", '0001-01-01 00:00:00'), ""Fee"", ""AvailableDays"", COALESCE(""ClubID"", 0)
FROM ""Programs"";
");

            migrationBuilder.Sql(@"DROP TABLE ""Programs"";");
            migrationBuilder.Sql(@"ALTER TABLE ""Programs_old"" RENAME TO ""Programs"";");
            migrationBuilder.Sql(@"CREATE INDEX ""IX_Programs_ClubID"" ON ""Programs"" (""ClubID"");");

            migrationBuilder.UpdateData(
                table: "Programs",
                keyColumn: "ProgramID",
                keyValue: 1,
                column: "ProgramDate",
                value: new DateTime(2026, 8, 10, 0, 0, 0, 0, DateTimeKind.Local));

            migrationBuilder.UpdateData(
                table: "Programs",
                keyColumn: "ProgramID",
                keyValue: 2,
                column: "ProgramDate",
                value: new DateTime(2026, 8, 17, 0, 0, 0, 0, DateTimeKind.Local));

            migrationBuilder.UpdateData(
                table: "Programs",
                keyColumn: "ProgramID",
                keyValue: 3,
                column: "ProgramDate",
                value: new DateTime(2026, 8, 24, 0, 0, 0, 0, DateTimeKind.Local));

            migrationBuilder.UpdateData(
                table: "Programs",
                keyColumn: "ProgramID",
                keyValue: 4,
                column: "ProgramDate",
                value: new DateTime(2026, 8, 8, 0, 0, 0, 0, DateTimeKind.Local));

            migrationBuilder.UpdateData(
                table: "Programs",
                keyColumn: "ProgramID",
                keyValue: 5,
                column: "ProgramDate",
                value: new DateTime(2026, 8, 13, 0, 0, 0, 0, DateTimeKind.Local));
        }
    }
}