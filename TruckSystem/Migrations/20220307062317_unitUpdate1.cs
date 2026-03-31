using Microsoft.EntityFrameworkCore.Migrations;

namespace TruckSystem.Migrations
{
    public partial class unitUpdate1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UnitFreeDays",
                table: "Units",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UnitFreeDays",
                table: "Units");
        }
    }
}
