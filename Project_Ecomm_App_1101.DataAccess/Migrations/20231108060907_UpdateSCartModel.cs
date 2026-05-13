using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Project_Ecomm_App_1101.DataAccess.Migrations
{
    public partial class UpdateSCartModel : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsSelectedForRemoval",
                table: "ShoppingCarts",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsSelectedForRemoval",
                table: "ShoppingCarts");
        }
    }
}
