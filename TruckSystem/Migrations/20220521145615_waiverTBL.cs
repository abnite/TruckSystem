using Microsoft.EntityFrameworkCore.Migrations;

namespace TruckSystem.Migrations
{
    public partial class waiverTBL : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "WaitingID",
                table: "Waivers",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Waivers_WaitingID",
                table: "Waivers",
                column: "WaitingID");

            migrationBuilder.AddForeignKey(
                name: "FK_Waivers_WaitingAreas_WaitingID",
                table: "Waivers",
                column: "WaitingID",
                principalTable: "WaitingAreas",
                principalColumn: "WaitingID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Waivers_WaitingAreas_WaitingID",
                table: "Waivers");

            migrationBuilder.DropIndex(
                name: "IX_Waivers_WaitingID",
                table: "Waivers");

            migrationBuilder.DropColumn(
                name: "WaitingID",
                table: "Waivers");
        }
    }
}
