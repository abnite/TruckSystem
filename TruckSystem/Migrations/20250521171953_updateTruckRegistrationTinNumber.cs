using Microsoft.EntityFrameworkCore.Migrations;

namespace TruckSystem.Migrations
{
    public partial class updateTruckRegistrationTinNumber : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CompanyName",
                table: "TmsTruckRegisters",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TinNumber",
                table: "TmsTruckRegisters",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CompanyName",
                table: "TmsTruckRegisters");

            migrationBuilder.DropColumn(
                name: "TinNumber",
                table: "TmsTruckRegisters");
        }
    }
}
