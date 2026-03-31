using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TruckSystem.Migrations
{
    public partial class createWaitingAreaTBL : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "WaitingAreas",
                columns: table => new
                {
                    WaitingID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    TruckEntryId = table.Column<int>(nullable: false),
                    EntryDate = table.Column<DateTime>(nullable: false),
                    ExitDate = table.Column<DateTime>(nullable: false),
                    DaysSpent = table.Column<int>(nullable: false),
                    PayableDays = table.Column<int>(nullable: false),
                    DaysPaid = table.Column<int>(nullable: false),
                    InvoiceNo = table.Column<string>(nullable: true),
                    DateCreated = table.Column<DateTime>(nullable: false),
                    CreatedById = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WaitingAreas", x => x.WaitingID);
                    table.ForeignKey(
                        name: "FK_WaitingAreas_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WaitingAreas_TruckEntries_TruckEntryId",
                        column: x => x.TruckEntryId,
                        principalTable: "TruckEntries",
                        principalColumn: "TruckEntryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_WaitingAreas_CreatedById",
                table: "WaitingAreas",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_WaitingAreas_TruckEntryId",
                table: "WaitingAreas",
                column: "TruckEntryId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WaitingAreas");
        }
    }
}
