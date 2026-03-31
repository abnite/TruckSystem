using Microsoft.EntityFrameworkCore.Migrations;

namespace TruckSystem.Migrations
{
    public partial class updateTBLTms1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TmsDriverRegistrations_Country_CountryId",
                table: "TmsDriverRegistrations");

            migrationBuilder.DropForeignKey(
                name: "FK_TmsTruckRegisters_Country_CountryId",
                table: "TmsTruckRegisters");

            migrationBuilder.RenameColumn(
                name: "CountryId",
                table: "TmsTruckRegisters",
                newName: "CountryID");

            migrationBuilder.RenameIndex(
                name: "IX_TmsTruckRegisters_CountryId",
                table: "TmsTruckRegisters",
                newName: "IX_TmsTruckRegisters_CountryID");

            migrationBuilder.RenameColumn(
                name: "CountryId",
                table: "TmsDriverRegistrations",
                newName: "CountryID");

            migrationBuilder.RenameIndex(
                name: "IX_TmsDriverRegistrations_CountryId",
                table: "TmsDriverRegistrations",
                newName: "IX_TmsDriverRegistrations_CountryID");

            migrationBuilder.AddForeignKey(
                name: "FK_TmsDriverRegistrations_Country_CountryID",
                table: "TmsDriverRegistrations",
                column: "CountryID",
                principalTable: "Country",
                principalColumn: "CountryID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TmsTruckRegisters_Country_CountryID",
                table: "TmsTruckRegisters",
                column: "CountryID",
                principalTable: "Country",
                principalColumn: "CountryID",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TmsDriverRegistrations_Country_CountryID",
                table: "TmsDriverRegistrations");

            migrationBuilder.DropForeignKey(
                name: "FK_TmsTruckRegisters_Country_CountryID",
                table: "TmsTruckRegisters");

            migrationBuilder.RenameColumn(
                name: "CountryID",
                table: "TmsTruckRegisters",
                newName: "CountryId");

            migrationBuilder.RenameIndex(
                name: "IX_TmsTruckRegisters_CountryID",
                table: "TmsTruckRegisters",
                newName: "IX_TmsTruckRegisters_CountryId");

            migrationBuilder.RenameColumn(
                name: "CountryID",
                table: "TmsDriverRegistrations",
                newName: "CountryId");

            migrationBuilder.RenameIndex(
                name: "IX_TmsDriverRegistrations_CountryID",
                table: "TmsDriverRegistrations",
                newName: "IX_TmsDriverRegistrations_CountryId");

            migrationBuilder.AddForeignKey(
                name: "FK_TmsDriverRegistrations_Country_CountryId",
                table: "TmsDriverRegistrations",
                column: "CountryId",
                principalTable: "Country",
                principalColumn: "CountryID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TmsTruckRegisters_Country_CountryId",
                table: "TmsTruckRegisters",
                column: "CountryId",
                principalTable: "Country",
                principalColumn: "CountryID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
