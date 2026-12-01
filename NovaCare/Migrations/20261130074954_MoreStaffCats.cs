using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NovaCare.Migrations
{
    /// <inheritdoc />
    public partial class MoreStaffCats : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsViewAllCashiers",
                table: "AspNetUsers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsViewAllLabTechs",
                table: "AspNetUsers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsViewAllPharmacists",
                table: "AspNetUsers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.InsertData(
                table: "StaffTitleGroups",
                columns: new[] { "Id", "GroupName", "RegisteredDate" },
                values: new object[,]
                {
                    { 6, "LabTechs", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 7, "Pharmacists", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 8, "Cashiers", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.UpdateData(
                table: "StaffTitles",
                keyColumn: "Id",
                keyValue: 7,
                column: "TitleGroupId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "StaffTitles",
                keyColumn: "Id",
                keyValue: 9,
                column: "TitleGroupId",
                value: 8);

            migrationBuilder.InsertData(
                table: "StaffTitles",
                columns: new[] { "Id", "RegisteredDate", "StaffTitleName", "StaffTypeId", "TitleGroupId" },
                values: new object[,]
                {
                    { 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Pharmacist", 2, 7 },
                    { 11, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "LabTech", 2, 6 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "StaffTitleGroups",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "StaffTitles",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "StaffTitles",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "StaffTitleGroups",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "StaffTitleGroups",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DropColumn(
                name: "IsViewAllCashiers",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "IsViewAllLabTechs",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "IsViewAllPharmacists",
                table: "AspNetUsers");

            migrationBuilder.UpdateData(
                table: "StaffTitles",
                keyColumn: "Id",
                keyValue: 7,
                column: "TitleGroupId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "StaffTitles",
                keyColumn: "Id",
                keyValue: 9,
                column: "TitleGroupId",
                value: 4);
        }
    }
}
