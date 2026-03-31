using Microsoft.EntityFrameworkCore.Migrations;

namespace TruckSystem.Migrations
{
    public partial class updateTransferTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transfers_TruckEntries_TruckEntryId",
                table: "Transfers");

            migrationBuilder.DropIndex(
                name: "IX_Transfers_TruckEntryId",
                table: "Transfers");

            migrationBuilder.DropColumn(
                name: "FromTruck",
                table: "Transfers");

            migrationBuilder.RenameColumn(
                name: "TruckEntryId",
                table: "Transfers",
                newName: "ToTruckEntryId");

            migrationBuilder.RenameColumn(
                name: "ToTruck",
                table: "Transfers",
                newName: "FromTruckEntryId");

            migrationBuilder.AddColumn<string>(
                name: "Reason",
                table: "Transfers",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Trasnsferstatus",
                table: "ContainerAssignments",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Reason",
                table: "Transfers");

            migrationBuilder.DropColumn(
                name: "Trasnsferstatus",
                table: "ContainerAssignments");

            migrationBuilder.RenameColumn(
                name: "ToTruckEntryId",
                table: "Transfers",
                newName: "TruckEntryId");

            migrationBuilder.RenameColumn(
                name: "FromTruckEntryId",
                table: "Transfers",
                newName: "ToTruck");

            migrationBuilder.AddColumn<int>(
                name: "FromTruck",
                table: "Transfers",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Transfers_TruckEntryId",
                table: "Transfers",
                column: "TruckEntryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Transfers_TruckEntries_TruckEntryId",
                table: "Transfers",
                column: "TruckEntryId",
                principalTable: "TruckEntries",
                principalColumn: "TruckEntryId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
