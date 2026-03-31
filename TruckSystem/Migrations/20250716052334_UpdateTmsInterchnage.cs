using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TruckSystem.Migrations
{
    public partial class UpdateTmsInterchnage : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsReceived",
                table: "TmsInterchanges",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ReceivedByUserId",
                table: "TmsInterchanges",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReceivedDate",
                table: "TmsInterchanges",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TmsInterchanges_ReceivedByUserId",
                table: "TmsInterchanges",
                column: "ReceivedByUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_TmsInterchanges_AspNetUsers_ReceivedByUserId",
                table: "TmsInterchanges",
                column: "ReceivedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TmsInterchanges_AspNetUsers_ReceivedByUserId",
                table: "TmsInterchanges");

            migrationBuilder.DropIndex(
                name: "IX_TmsInterchanges_ReceivedByUserId",
                table: "TmsInterchanges");

            migrationBuilder.DropColumn(
                name: "IsReceived",
                table: "TmsInterchanges");

            migrationBuilder.DropColumn(
                name: "ReceivedByUserId",
                table: "TmsInterchanges");

            migrationBuilder.DropColumn(
                name: "ReceivedDate",
                table: "TmsInterchanges");
        }
    }
}
