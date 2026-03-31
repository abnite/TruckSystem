using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TruckSystem.Migrations
{
    public partial class TmsReceivedContainerConditions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ISOCode",
                table: "TruckVisitDetails",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DriverNo",
                table: "TmsInterchanges",
                nullable: true,
                oldClrType: typeof(string));

            migrationBuilder.CreateTable(
                name: "TmsReceivedContainerConditions",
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
                    InterchangeNo = table.Column<string>(nullable: true),
                    conditionTypeID = table.Column<int>(nullable: false),
                    damagePart = table.Column<string>(nullable: false),
                    DamageDescription = table.Column<string>(nullable: true),
                    Severity = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TmsReceivedContainerConditions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TmsReceivedContainerConditions_AspNetUsers_AddedById",
                        column: x => x.AddedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TmsReceivedContainerConditions_AspNetUsers_DeletedById",
                        column: x => x.DeletedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TmsReceivedContainerConditions_TmsContainerAssignments_TmsContainerAssignmentId",
                        column: x => x.TmsContainerAssignmentId,
                        principalTable: "TmsContainerAssignments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TmsReceivedContainerConditions_conditionalTypes_conditionTypeID",
                        column: x => x.conditionTypeID,
                        principalTable: "conditionalTypes",
                        principalColumn: "conditionTypeID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TmsReceivedContainerConditions_AddedById",
                table: "TmsReceivedContainerConditions",
                column: "AddedById");

            migrationBuilder.CreateIndex(
                name: "IX_TmsReceivedContainerConditions_DeletedById",
                table: "TmsReceivedContainerConditions",
                column: "DeletedById");

            migrationBuilder.CreateIndex(
                name: "IX_TmsReceivedContainerConditions_TmsContainerAssignmentId",
                table: "TmsReceivedContainerConditions",
                column: "TmsContainerAssignmentId");

            migrationBuilder.CreateIndex(
                name: "IX_TmsReceivedContainerConditions_conditionTypeID",
                table: "TmsReceivedContainerConditions",
                column: "conditionTypeID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TmsReceivedContainerConditions");

            migrationBuilder.DropColumn(
                name: "ISOCode",
                table: "TruckVisitDetails");

            migrationBuilder.AlterColumn<string>(
                name: "DriverNo",
                table: "TmsInterchanges",
                nullable: false,
                oldClrType: typeof(string),
                oldNullable: true);
        }
    }
}
