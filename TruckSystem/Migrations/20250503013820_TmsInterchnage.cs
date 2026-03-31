using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TruckSystem.Migrations
{
    public partial class TmsInterchnage : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TmsContainerConditions",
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
                    TmsContainerAssignmentId = table.Column<Guid>(nullable: false),
                    conditionTypeID = table.Column<int>(nullable: false),
                    damagePart = table.Column<string>(nullable: false),
                    DamageDescription = table.Column<string>(nullable: true),
                    Severity = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TmsContainerConditions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TmsContainerConditions_AspNetUsers_AddedById",
                        column: x => x.AddedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TmsContainerConditions_AspNetUsers_DeletedById",
                        column: x => x.DeletedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TmsContainerConditions_TmsContainerAssignments_TmsContainerAssignmentId",
                        column: x => x.TmsContainerAssignmentId,
                        principalTable: "TmsContainerAssignments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TmsContainerConditions_conditionalTypes_conditionTypeID",
                        column: x => x.conditionTypeID,
                        principalTable: "conditionalTypes",
                        principalColumn: "conditionTypeID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TmsInterchanges",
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
                    InterchangeNo = table.Column<string>(nullable: false),
                    TmsTruckEntryId = table.Column<Guid>(nullable: false),
                    FinalDate = table.Column<DateTime>(nullable: false),
                    BLNo = table.Column<string>(nullable: true),
                    DONo = table.Column<string>(nullable: true),
                    DriverNo = table.Column<string>(nullable: false),
                    Destination = table.Column<string>(nullable: false),
                    GoodDescription = table.Column<string>(nullable: true),
                    TruckBackNo = table.Column<string>(nullable: false),
                    Agency = table.Column<string>(nullable: true),
                    AgentName = table.Column<string>(nullable: false),
                    AgentPhoneNo = table.Column<string>(nullable: false),
                    AgentId = table.Column<string>(nullable: false),
                    SealNumber = table.Column<string>(nullable: true),
                    ShippingLineReferenceNo = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TmsInterchanges", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TmsInterchanges_AspNetUsers_AddedById",
                        column: x => x.AddedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TmsInterchanges_AspNetUsers_DeletedById",
                        column: x => x.DeletedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TmsInterchanges_TmsTruckEntries_TmsTruckEntryId",
                        column: x => x.TmsTruckEntryId,
                        principalTable: "TmsTruckEntries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TmsContainerConditions_AddedById",
                table: "TmsContainerConditions",
                column: "AddedById");

            migrationBuilder.CreateIndex(
                name: "IX_TmsContainerConditions_DeletedById",
                table: "TmsContainerConditions",
                column: "DeletedById");

            migrationBuilder.CreateIndex(
                name: "IX_TmsContainerConditions_TmsContainerAssignmentId",
                table: "TmsContainerConditions",
                column: "TmsContainerAssignmentId");

            migrationBuilder.CreateIndex(
                name: "IX_TmsContainerConditions_conditionTypeID",
                table: "TmsContainerConditions",
                column: "conditionTypeID");

            migrationBuilder.CreateIndex(
                name: "IX_TmsInterchanges_AddedById",
                table: "TmsInterchanges",
                column: "AddedById");

            migrationBuilder.CreateIndex(
                name: "IX_TmsInterchanges_DeletedById",
                table: "TmsInterchanges",
                column: "DeletedById");

            migrationBuilder.CreateIndex(
                name: "IX_TmsInterchanges_TmsTruckEntryId",
                table: "TmsInterchanges",
                column: "TmsTruckEntryId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TmsContainerConditions");

            migrationBuilder.DropTable(
                name: "TmsInterchanges");
        }
    }
}
