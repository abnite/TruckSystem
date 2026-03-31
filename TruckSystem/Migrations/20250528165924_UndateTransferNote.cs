using Microsoft.EntityFrameworkCore.Migrations;

namespace TruckSystem.Migrations
{
    public partial class UndateTransferNote : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "InterchangeNo",
                table: "TransferNotes",
                newName: "TransferNoteNo");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TransferNoteNo",
                table: "TransferNotes",
                newName: "InterchangeNo");
        }
    }
}
