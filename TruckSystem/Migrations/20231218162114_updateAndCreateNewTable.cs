using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TruckSystem.Migrations
{
    public partial class updateAndCreateNewTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DeliveryOrderId",
                table: "ContainerAssignments",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Interchanges",
                columns: table => new
                {
                    InterchangeId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    TruckEntryId = table.Column<int>(nullable: false),
                    FinalDate = table.Column<DateTime>(nullable: false),
                    BLNo = table.Column<string>(nullable: false),
                    DONo = table.Column<string>(nullable: false),
                    DriverNo = table.Column<string>(nullable: false),
                    Destination = table.Column<string>(nullable: false),
                    GoodDescription = table.Column<string>(nullable: false),
                    TruckBackNo = table.Column<string>(nullable: false),
                    Agency = table.Column<string>(nullable: false),
                    AgentName = table.Column<string>(nullable: false),
                    AgentPhoneNo = table.Column<string>(nullable: false),
                    AgentId = table.Column<string>(nullable: false),
                    AddedById = table.Column<string>(nullable: true),
                    DateAdded = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: true),
                    DeletedById = table.Column<string>(nullable: true),
                    DateDeleted = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Interchanges", x => x.InterchangeId);
                    table.ForeignKey(
                        name: "FK_Interchanges_AspNetUsers_AddedById",
                        column: x => x.AddedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Interchanges_AspNetUsers_DeletedById",
                        column: x => x.DeletedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Interchanges_TruckEntries_TruckEntryId",
                        column: x => x.TruckEntryId,
                        principalTable: "TruckEntries",
                        principalColumn: "TruckEntryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Interchanges_AddedById",
                table: "Interchanges",
                column: "AddedById");

            migrationBuilder.CreateIndex(
                name: "IX_Interchanges_DeletedById",
                table: "Interchanges",
                column: "DeletedById");

            migrationBuilder.CreateIndex(
                name: "IX_Interchanges_TruckEntryId",
                table: "Interchanges",
                column: "TruckEntryId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Interchanges");

            migrationBuilder.DropColumn(
                name: "DeliveryOrderId",
                table: "ContainerAssignments");
        }
    }
}
