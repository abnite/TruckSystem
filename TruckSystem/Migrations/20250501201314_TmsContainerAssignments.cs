using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TruckSystem.Migrations
{
    public partial class TmsContainerAssignments : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TmsContainerAssignments",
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
                    ContainerID = table.Column<int>(nullable: false),
                    SessionContainerID = table.Column<int>(nullable: false),
                    DeliveryOrderId = table.Column<int>(nullable: false),
                    containerNo = table.Column<string>(nullable: true),
                    ContainerSize = table.Column<int>(nullable: false),
                    GateinDate = table.Column<DateTime>(nullable: false),
                    TmsTruckEntryId = table.Column<Guid>(nullable: false),
                    ContainerLoadingSatus = table.Column<string>(nullable: false),
                    Trasnsferstatus = table.Column<string>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TmsContainerAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TmsContainerAssignments_AspNetUsers_AddedById",
                        column: x => x.AddedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TmsContainerAssignments_AspNetUsers_DeletedById",
                        column: x => x.DeletedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TmsContainerAssignments_TmsTruckEntries_TmsTruckEntryId",
                        column: x => x.TmsTruckEntryId,
                        principalTable: "TmsTruckEntries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TmsContainerAssignments_AddedById",
                table: "TmsContainerAssignments",
                column: "AddedById");

            migrationBuilder.CreateIndex(
                name: "IX_TmsContainerAssignments_DeletedById",
                table: "TmsContainerAssignments",
                column: "DeletedById");

            migrationBuilder.CreateIndex(
                name: "IX_TmsContainerAssignments_TmsTruckEntryId",
                table: "TmsContainerAssignments",
                column: "TmsTruckEntryId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TmsContainerAssignments");
        }
    }
}
