using Microsoft.EntityFrameworkCore.Migrations;

namespace TruckSystem.Migrations
{
    public partial class updateUnit_TruckEntry : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EntryType",
                table: "Units",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LoadStatus",
                table: "TruckEntries",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EntryType",
                table: "Units");

            migrationBuilder.DropColumn(
                name: "LoadStatus",
                table: "TruckEntries");
        }
    }
}
