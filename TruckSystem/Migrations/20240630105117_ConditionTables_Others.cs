using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TruckSystem.Migrations
{
    public partial class ConditionTables_Others : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SealNumber",
                table: "Interchanges",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "conditionalTypes",
                columns: table => new
                {
                    conditionTypeID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    conditionType = table.Column<string>(nullable: false),
                    AddedById = table.Column<string>(nullable: true),
                    DateAdded = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: true),
                    DeletedById = table.Column<string>(nullable: true),
                    DateDeleted = table.Column<DateTime>(nullable: true),
                    DeleteReason = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_conditionalTypes", x => x.conditionTypeID);
                    table.ForeignKey(
                        name: "FK_conditionalTypes_AspNetUsers_AddedById",
                        column: x => x.AddedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_conditionalTypes_AspNetUsers_DeletedById",
                        column: x => x.DeletedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ContainerConditions",
                columns: table => new
                {
                    ContainerConditionId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    AssignmentID = table.Column<int>(nullable: false),
                    conditionTypeID = table.Column<int>(nullable: false),
                    damagePart = table.Column<string>(nullable: false),
                    DamageDescription = table.Column<string>(nullable: true),
                    Severity = table.Column<string>(nullable: true),
                    AddedById = table.Column<string>(nullable: false),
                    DateAdded = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: true),
                    DeletedById = table.Column<string>(nullable: true),
                    DateDeleted = table.Column<DateTime>(nullable: true),
                    DeleteReason = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContainerConditions", x => x.ContainerConditionId);
                    table.ForeignKey(
                        name: "FK_ContainerConditions_AspNetUsers_AddedById",
                        column: x => x.AddedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ContainerConditions_ContainerAssignments_AssignmentID",
                        column: x => x.AssignmentID,
                        principalTable: "ContainerAssignments",
                        principalColumn: "AssignmentID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ContainerConditions_AspNetUsers_DeletedById",
                        column: x => x.DeletedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ContainerConditions_conditionalTypes_conditionTypeID",
                        column: x => x.conditionTypeID,
                        principalTable: "conditionalTypes",
                        principalColumn: "conditionTypeID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_conditionalTypes_AddedById",
                table: "conditionalTypes",
                column: "AddedById");

            migrationBuilder.CreateIndex(
                name: "IX_conditionalTypes_DeletedById",
                table: "conditionalTypes",
                column: "DeletedById");

            migrationBuilder.CreateIndex(
                name: "IX_ContainerConditions_AddedById",
                table: "ContainerConditions",
                column: "AddedById");

            migrationBuilder.CreateIndex(
                name: "IX_ContainerConditions_AssignmentID",
                table: "ContainerConditions",
                column: "AssignmentID");

            migrationBuilder.CreateIndex(
                name: "IX_ContainerConditions_DeletedById",
                table: "ContainerConditions",
                column: "DeletedById");

            migrationBuilder.CreateIndex(
                name: "IX_ContainerConditions_conditionTypeID",
                table: "ContainerConditions",
                column: "conditionTypeID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ContainerConditions");

            migrationBuilder.DropTable(
                name: "conditionalTypes");

            migrationBuilder.DropColumn(
                name: "SealNumber",
                table: "Interchanges");
        }
    }
}
