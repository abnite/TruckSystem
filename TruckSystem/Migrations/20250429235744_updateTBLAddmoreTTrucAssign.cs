using Microsoft.EntityFrameworkCore.Migrations;

namespace TruckSystem.Migrations
{
    public partial class updateTBLAddmoreTTrucAssign : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AssignmentNotes",
                table: "TmsTruckDailyAssignments",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsReassigned",
                table: "TmsTruckDailyAssignments",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "TmsTruckDailyAssignments",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AssignmentNotes",
                table: "TmsTruckDailyAssignments");

            migrationBuilder.DropColumn(
                name: "IsReassigned",
                table: "TmsTruckDailyAssignments");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "TmsTruckDailyAssignments");
        }
    }
}
