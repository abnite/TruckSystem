using Microsoft.EntityFrameworkCore.Migrations;

namespace TruckSystem.Migrations
{
    public partial class updateTBL2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TmsTruckEntries_Units_UnitId",
                table: "TmsTruckEntries");

            migrationBuilder.DropColumn(
                name: "Arrive",
                table: "TmsTruckEntries");

            migrationBuilder.RenameColumn(
                name: "status",
                table: "TmsTruckEntries",
                newName: "Status");

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "TmsTruckEntries",
                nullable: false,
                oldClrType: typeof(bool));

            migrationBuilder.AlterColumn<int>(
                name: "UnitId",
                table: "TmsTruckEntries",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "InterchangeNo",
                table: "TmsTruckEntries",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Arrival",
                table: "TmsTruckEntries",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "Notes",
                table: "TmsActivities",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ContainerNumber",
                table: "TmsActivities",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ActivityType",
                table: "TmsActivities",
                nullable: false,
                oldClrType: typeof(string));

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "TmsActivities",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_TmsTruckEntries_Units_UnitId",
                table: "TmsTruckEntries",
                column: "UnitId",
                principalTable: "Units",
                principalColumn: "UnitID",
                onDelete: ReferentialAction.NoAction);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TmsTruckEntries_Units_UnitId",
                table: "TmsTruckEntries");

            migrationBuilder.DropColumn(
                name: "Arrival",
                table: "TmsTruckEntries");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "TmsActivities");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "TmsTruckEntries",
                newName: "status");

            migrationBuilder.AlterColumn<int>(
                name: "UnitId",
                table: "TmsTruckEntries",
                nullable: true,
                oldClrType: typeof(int));

            migrationBuilder.AlterColumn<bool>(
                name: "status",
                table: "TmsTruckEntries",
                nullable: false,
                oldClrType: typeof(int));

            migrationBuilder.AlterColumn<string>(
                name: "InterchangeNo",
                table: "TmsTruckEntries",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Arrive",
                table: "TmsTruckEntries",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Notes",
                table: "TmsActivities",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ContainerNumber",
                table: "TmsActivities",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ActivityType",
                table: "TmsActivities",
                nullable: false,
                oldClrType: typeof(int));

            migrationBuilder.AddForeignKey(
                name: "FK_TmsTruckEntries_Units_UnitId",
                table: "TmsTruckEntries",
                column: "UnitId",
                principalTable: "Units",
                principalColumn: "UnitID",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
