using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TruckSystem.Migrations
{
    public partial class UpdateAddConatinerTbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "VesselArrivalDate",
                table: "TmsContainerAssignments",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "VoyageRotation",
                table: "TmsContainerAssignments",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "vesselName",
                table: "TmsContainerAssignments",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "voyageNumber",
                table: "TmsContainerAssignments",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "VesselArrivalDate",
                table: "TmsContainerAssignments");

            migrationBuilder.DropColumn(
                name: "VoyageRotation",
                table: "TmsContainerAssignments");

            migrationBuilder.DropColumn(
                name: "vesselName",
                table: "TmsContainerAssignments");

            migrationBuilder.DropColumn(
                name: "voyageNumber",
                table: "TmsContainerAssignments");
        }
    }
}
