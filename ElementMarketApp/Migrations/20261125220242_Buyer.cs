using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ElementMarketApp.Migrations
{
    /// <inheritdoc />
    public partial class Buyer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TotalPrice",
                table: "Purchases");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "Purchases",
                newName: "SellerId");

            migrationBuilder.AddColumn<string>(
                name: "BuyerId",
                table: "Purchases",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "PricePerUnit",
                table: "Purchases",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateIndex(
                name: "IX_Purchases_BuyerId",
                table: "Purchases",
                column: "BuyerId");

            migrationBuilder.CreateIndex(
                name: "IX_Purchases_ElementId",
                table: "Purchases",
                column: "ElementId");

            migrationBuilder.CreateIndex(
                name: "IX_Purchases_SellerId",
                table: "Purchases",
                column: "SellerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Purchases_AspNetUsers_BuyerId",
                table: "Purchases",
                column: "BuyerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Purchases_AspNetUsers_SellerId",
                table: "Purchases",
                column: "SellerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Purchases_Elements_ElementId",
                table: "Purchases",
                column: "ElementId",
                principalTable: "Elements",
                principalColumn: "AtomicNum",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Purchases_AspNetUsers_BuyerId",
                table: "Purchases");

            migrationBuilder.DropForeignKey(
                name: "FK_Purchases_AspNetUsers_SellerId",
                table: "Purchases");

            migrationBuilder.DropForeignKey(
                name: "FK_Purchases_Elements_ElementId",
                table: "Purchases");

            migrationBuilder.DropIndex(
                name: "IX_Purchases_BuyerId",
                table: "Purchases");

            migrationBuilder.DropIndex(
                name: "IX_Purchases_ElementId",
                table: "Purchases");

            migrationBuilder.DropIndex(
                name: "IX_Purchases_SellerId",
                table: "Purchases");

            migrationBuilder.DropColumn(
                name: "BuyerId",
                table: "Purchases");

            migrationBuilder.DropColumn(
                name: "PricePerUnit",
                table: "Purchases");

            migrationBuilder.RenameColumn(
                name: "SellerId",
                table: "Purchases",
                newName: "UserId");

            migrationBuilder.AddColumn<int>(
                name: "TotalPrice",
                table: "Purchases",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }
    }
}
