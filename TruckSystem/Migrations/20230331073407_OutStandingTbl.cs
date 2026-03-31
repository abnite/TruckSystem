using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TruckSystem.Migrations
{
    public partial class OutStandingTbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "outstandingDays",
                columns: table => new
                {
                    OutstandingDaysId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    TruckEntryId = table.Column<int>(nullable: false),
                    DaysSpent = table.Column<int>(nullable: false),
                    Outstanding = table.Column<int>(nullable: false),
                    DaysPaid = table.Column<int>(nullable: false),
                    InvoiceNo = table.Column<string>(nullable: true),
                    DateCreated = table.Column<DateTime>(nullable: false),
                    CreatedById = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_outstandingDays", x => x.OutstandingDaysId);
                    table.ForeignKey(
                        name: "FK_outstandingDays_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_outstandingDays_TruckEntries_TruckEntryId",
                        column: x => x.TruckEntryId,
                        principalTable: "TruckEntries",
                        principalColumn: "TruckEntryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_outstandingDays_CreatedById",
                table: "outstandingDays",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_outstandingDays_TruckEntryId",
                table: "outstandingDays",
                column: "TruckEntryId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "outstandingDays");
        }
    }
}
