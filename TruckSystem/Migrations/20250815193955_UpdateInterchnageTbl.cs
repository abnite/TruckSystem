using Microsoft.EntityFrameworkCore.Migrations;

namespace TruckSystem.Migrations
{
    public partial class UpdateInterchnageTbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ShippingLine",
                table: "TmsInterchanges",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VesselName",
                table: "TmsInterchanges",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShippingLineId",
                table: "TmsContainerAssignments",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ShippingLine",
                table: "TmsInterchanges");

            migrationBuilder.DropColumn(
                name: "VesselName",
                table: "TmsInterchanges");

            migrationBuilder.DropColumn(
                name: "ShippingLineId",
                table: "TmsContainerAssignments");
        }
    }
}
