using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Project_Ecomm_App_1101.DataAccess.Migrations
{
    public partial class UpdateOHeaderModel : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.AddColumn<int>(
            //    name: "ProductId",
            //    table: "OrderHeaders",
            //    type: "int",
            //    nullable: false,
            //    defaultValue: 0);

            //migrationBuilder.CreateIndex(
            //    name: "IX_OrderHeaders_ProductId",
            //    table: "OrderHeaders",
            //    column: "ProductId");

            //migrationBuilder.AddForeignKey(
            //    name: "FK_OrderHeaders_Products_ProductId",
            //    table: "OrderHeaders",
            //    column: "ProductId",
            //    principalTable: "Products",
            //    principalColumn: "Id",
            //    onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderHeaders_Products_ProductId",
                table: "OrderHeaders");

            migrationBuilder.DropIndex(
                name: "IX_OrderHeaders_ProductId",
                table: "OrderHeaders");

            migrationBuilder.DropColumn(
                name: "ProductId",
                table: "OrderHeaders");
        }
    }
}
