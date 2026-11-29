using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NovaCare.Migrations
{
    /// <inheritdoc />
    public partial class SyncHM261129 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PaymentId",
                table: "BillItems",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PaymentStatusId",
                table: "BillItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_BillItems_PaymentId",
                table: "BillItems",
                column: "PaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_BillItems_PaymentStatusId",
                table: "BillItems",
                column: "PaymentStatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_BillItems_PaymentStatus_PaymentStatusId",
                table: "BillItems",
                column: "PaymentStatusId",
                principalTable: "PaymentStatus",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BillItems_Payments_PaymentId",
                table: "BillItems",
                column: "PaymentId",
                principalTable: "Payments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BillItems_PaymentStatus_PaymentStatusId",
                table: "BillItems");

            migrationBuilder.DropForeignKey(
                name: "FK_BillItems_Payments_PaymentId",
                table: "BillItems");

            migrationBuilder.DropIndex(
                name: "IX_BillItems_PaymentId",
                table: "BillItems");

            migrationBuilder.DropIndex(
                name: "IX_BillItems_PaymentStatusId",
                table: "BillItems");

            migrationBuilder.DropColumn(
                name: "PaymentId",
                table: "BillItems");

            migrationBuilder.DropColumn(
                name: "PaymentStatusId",
                table: "BillItems");
        }
    }
}
