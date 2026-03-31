using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TruckSystem.Migrations
{
    public partial class updateTruckExitWithDestination : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DestinationAddedById",
                table: "TmsExitTrucks",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DestinationAddedDate",
                table: "TmsExitTrucks",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TmsExitTrucks_DestinationAddedById",
                table: "TmsExitTrucks",
                column: "DestinationAddedById");

            migrationBuilder.AddForeignKey(
                name: "FK_TmsExitTrucks_AspNetUsers_DestinationAddedById",
                table: "TmsExitTrucks",
                column: "DestinationAddedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TmsExitTrucks_AspNetUsers_DestinationAddedById",
                table: "TmsExitTrucks");

            migrationBuilder.DropIndex(
                name: "IX_TmsExitTrucks_DestinationAddedById",
                table: "TmsExitTrucks");

            migrationBuilder.DropColumn(
                name: "DestinationAddedById",
                table: "TmsExitTrucks");

            migrationBuilder.DropColumn(
                name: "DestinationAddedDate",
                table: "TmsExitTrucks");
        }
    }
}
