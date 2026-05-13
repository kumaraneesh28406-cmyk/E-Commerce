using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Project_Ecomm_App_1101.DataAccess.Migrations
{
    public partial class RemoveProductIdfromOHModel : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropColumn(
            //    name: "ProductId",
            //    table: "OrderHeaders");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProductId",
                table: "OrderHeaders",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
