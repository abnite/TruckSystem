using Microsoft.EntityFrameworkCore.Migrations;

namespace TruckSystem.Migrations
{
    public partial class updateAssighnTbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DestinationTerminal",
                table: "TmsExitTrucks",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "uploadedContainerId",
                table: "TmsContainerAssignments",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DestinationTerminal",
                table: "TmsExitTrucks");

            migrationBuilder.DropColumn(
                name: "uploadedContainerId",
                table: "TmsContainerAssignments");
        }
    }
}
