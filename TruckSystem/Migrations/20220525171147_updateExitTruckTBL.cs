using Microsoft.EntityFrameworkCore.Migrations;

namespace TruckSystem.Migrations
{
    public partial class updateExitTruckTBL : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "WayBillNo",
                table: "ExitTrucks",
                nullable: true,
                oldClrType: typeof(string));

            migrationBuilder.AddColumn<string>(
                name: "InterchangeNo",
                table: "ExitTrucks",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InterchangeNo",
                table: "ExitTrucks");

            migrationBuilder.AlterColumn<string>(
                name: "WayBillNo",
                table: "ExitTrucks",
                nullable: false,
                oldClrType: typeof(string),
                oldNullable: true);
        }
    }
}
