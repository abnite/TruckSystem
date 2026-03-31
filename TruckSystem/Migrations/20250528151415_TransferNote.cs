using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TruckSystem.Migrations
{
    public partial class TransferNote : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TransferNotes",
                columns: table => new
                {
                    TransferNoteId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    InterchangeNo = table.Column<string>(nullable: false),
                    TruckEntryId = table.Column<int>(nullable: false),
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
                    AddedById = table.Column<string>(nullable: true),
                    DateAdded = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: true),
                    DeletedById = table.Column<string>(nullable: true),
                    DateDeleted = table.Column<DateTime>(nullable: true),
                    DeleteReason = table.Column<string>(nullable: true),
                    arrivalStatus = table.Column<bool>(nullable: false),
                    SealNumber = table.Column<string>(nullable: true),
                    ShippingLineReferenceNo = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransferNotes", x => x.TransferNoteId);
                    table.ForeignKey(
                        name: "FK_TransferNotes_AspNetUsers_AddedById",
                        column: x => x.AddedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TransferNotes_AspNetUsers_DeletedById",
                        column: x => x.DeletedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TransferNotes_TruckEntries_TruckEntryId",
                        column: x => x.TruckEntryId,
                        principalTable: "TruckEntries",
                        principalColumn: "TruckEntryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TransferNotes_AddedById",
                table: "TransferNotes",
                column: "AddedById");

            migrationBuilder.CreateIndex(
                name: "IX_TransferNotes_DeletedById",
                table: "TransferNotes",
                column: "DeletedById");

            migrationBuilder.CreateIndex(
                name: "IX_TransferNotes_TruckEntryId",
                table: "TransferNotes",
                column: "TruckEntryId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TransferNotes");
        }
    }
}
