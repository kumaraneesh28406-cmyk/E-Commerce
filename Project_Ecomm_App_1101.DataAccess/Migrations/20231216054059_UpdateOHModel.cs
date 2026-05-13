using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Project_Ecomm_App_1101.DataAccess.Migrations
{
    public partial class UpdateOHModel : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderHeaders_ShoppingCarts_ShoppingCartId",
                table: "OrderHeaders");

            migrationBuilder.DropIndex(
                name: "IX_OrderHeaders_ShoppingCartId",
                table: "OrderHeaders");

            migrationBuilder.DropColumn(
                name: "ShoppingCartId",
                table: "OrderHeaders");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ShoppingCartId",
                table: "OrderHeaders",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderHeaders_ShoppingCartId",
                table: "OrderHeaders",
                column: "ShoppingCartId");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderHeaders_ShoppingCarts_ShoppingCartId",
                table: "OrderHeaders",
                column: "ShoppingCartId",
                principalTable: "ShoppingCarts",
                principalColumn: "Id");
        }
    }
}
