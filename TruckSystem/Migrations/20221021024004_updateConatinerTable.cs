using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TruckSystem.Migrations
{
    public partial class updateConatinerTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContainerDetails_Units_UnitID",
                table: "ContainerDetails");

            migrationBuilder.DropColumn(
                name: "DateUnstuffing",
                table: "ContainerDetails");

            migrationBuilder.DropColumn(
                name: "DeliveringTruckNo",
                table: "ContainerDetails");

            migrationBuilder.DropColumn(
                name: "VesselName",
                table: "ContainerDetails");

            migrationBuilder.DropColumn(
                name: "status",
                table: "ContainerDetails");

            migrationBuilder.AlterColumn<int>(
                name: "UnitID",
                table: "ContainerDetails",
                nullable: true,
                oldClrType: typeof(int));

            migrationBuilder.AddColumn<int>(
                name: "ConID",
                table: "ContainerDetails",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_ContainerDetails_Units_UnitID",
                table: "ContainerDetails",
                column: "UnitID",
                principalTable: "Units",
                principalColumn: "UnitID",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContainerDetails_Units_UnitID",
                table: "ContainerDetails");

            migrationBuilder.DropColumn(
                name: "ConID",
                table: "ContainerDetails");

            migrationBuilder.AlterColumn<int>(
                name: "UnitID",
                table: "ContainerDetails",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateUnstuffing",
                table: "ContainerDetails",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeliveringTruckNo",
                table: "ContainerDetails",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "VesselName",
                table: "ContainerDetails",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "status",
                table: "ContainerDetails",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddForeignKey(
                name: "FK_ContainerDetails_Units_UnitID",
                table: "ContainerDetails",
                column: "UnitID",
                principalTable: "Units",
                principalColumn: "UnitID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
