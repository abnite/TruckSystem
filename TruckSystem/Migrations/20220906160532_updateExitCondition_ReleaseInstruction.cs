using Microsoft.EntityFrameworkCore.Migrations;

namespace TruckSystem.Migrations
{
    public partial class updateExitCondition_ReleaseInstruction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ContainerCondition",
                table: "ExitTrucks",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReleaseInstruction",
                table: "ExitTrucks",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ContainerCondition",
                table: "ExitTrucks");

            migrationBuilder.DropColumn(
                name: "ReleaseInstruction",
                table: "ExitTrucks");
        }
    }
}
