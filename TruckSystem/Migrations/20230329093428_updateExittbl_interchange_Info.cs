using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TruckSystem.Migrations
{
    public partial class updateExittbl_interchange_Info : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IntechangeAddedById",
                table: "ExitTrucks",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "InterchangeAddedDate",
                table: "ExitTrucks",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateIndex(
                name: "IX_ExitTrucks_IntechangeAddedById",
                table: "ExitTrucks",
                column: "IntechangeAddedById");

            migrationBuilder.AddForeignKey(
                name: "FK_ExitTrucks_AspNetUsers_IntechangeAddedById",
                table: "ExitTrucks",
                column: "IntechangeAddedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ExitTrucks_AspNetUsers_IntechangeAddedById",
                table: "ExitTrucks");

            migrationBuilder.DropIndex(
                name: "IX_ExitTrucks_IntechangeAddedById",
                table: "ExitTrucks");

            migrationBuilder.DropColumn(
                name: "IntechangeAddedById",
                table: "ExitTrucks");

            migrationBuilder.DropColumn(
                name: "InterchangeAddedDate",
                table: "ExitTrucks");
        }
    }
}
