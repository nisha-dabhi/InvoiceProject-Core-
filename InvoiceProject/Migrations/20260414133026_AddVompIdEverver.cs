using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InvoiceProject.Migrations
{
    /// <inheritdoc />
    public partial class AddVompIdEverver : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CompId",
                table: "Products",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompId",
                table: "BillInfos",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_CompId",
                table: "Products",
                column: "CompId");

            migrationBuilder.CreateIndex(
                name: "IX_BillInfos_CompId",
                table: "BillInfos",
                column: "CompId");

            migrationBuilder.AddForeignKey(
                name: "FK_BillInfos_Companies_CompId",
                table: "BillInfos",
                column: "CompId",
                principalTable: "Companies",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Companies_CompId",
                table: "Products",
                column: "CompId",
                principalTable: "Companies",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BillInfos_Companies_CompId",
                table: "BillInfos");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_Companies_CompId",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_CompId",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_BillInfos_CompId",
                table: "BillInfos");

            migrationBuilder.DropColumn(
                name: "CompId",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "CompId",
                table: "BillInfos");
        }
    }
}
