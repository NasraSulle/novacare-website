using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NovaCare.Migrations
{
    /// <inheritdoc />
    public partial class Sync20261130 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "StaffTitles",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.UpdateData(
                table: "StaffTitles",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "StaffTitleName", "TitleGroupId" },
                values: new object[] { "LabTech", 6 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "StaffTitles",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "StaffTitleName", "TitleGroupId" },
                values: new object[] { "Pharmacist", 7 });

            migrationBuilder.InsertData(
                table: "StaffTitles",
                columns: new[] { "Id", "RegisteredDate", "StaffTitleName", "StaffTypeId", "TitleGroupId" },
                values: new object[] { 11, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "LabTech", 2, 6 });
        }
    }
}
