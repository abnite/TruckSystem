using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TruckSystem.Migrations
{
    public partial class TerminalTransitConfig : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TerminalTransitConfigs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    DateAdded = table.Column<DateTime>(nullable: false),
                    AddedById = table.Column<string>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    DateDeleted = table.Column<DateTime>(nullable: true),
                    DeletedById = table.Column<string>(nullable: true),
                    Token = table.Column<string>(nullable: true),
                    DeleteReason = table.Column<string>(nullable: true),
                    OriginTerminalId = table.Column<int>(nullable: false),
                    DestinationTerminalId = table.Column<int>(nullable: false),
                    ExpectedHours = table.Column<int>(nullable: false),
                    BufferMinutes = table.Column<int>(nullable: false),
                    IsActive = table.Column<bool>(nullable: false),
                    LastUpdated = table.Column<DateTime>(nullable: false),
                    UpdatedBy = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TerminalTransitConfigs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TerminalTransitConfigs_AspNetUsers_AddedById",
                        column: x => x.AddedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TerminalTransitConfigs_AspNetUsers_DeletedById",
                        column: x => x.DeletedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TerminalTransitConfigs_Units_DestinationTerminalId",
                        column: x => x.DestinationTerminalId,
                        principalTable: "Units",
                        principalColumn: "UnitID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TerminalTransitConfigs_Units_OriginTerminalId",
                        column: x => x.OriginTerminalId,
                        principalTable: "Units",
                        principalColumn: "UnitID",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TerminalTransitConfigs_AddedById",
                table: "TerminalTransitConfigs",
                column: "AddedById");

            migrationBuilder.CreateIndex(
                name: "IX_TerminalTransitConfigs_DeletedById",
                table: "TerminalTransitConfigs",
                column: "DeletedById");

            migrationBuilder.CreateIndex(
                name: "IX_TerminalTransitConfigs_DestinationTerminalId",
                table: "TerminalTransitConfigs",
                column: "DestinationTerminalId");

            migrationBuilder.CreateIndex(
                name: "IX_TerminalTransitConfigs_OriginTerminalId",
                table: "TerminalTransitConfigs",
                column: "OriginTerminalId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TerminalTransitConfigs");
        }
    }
}
