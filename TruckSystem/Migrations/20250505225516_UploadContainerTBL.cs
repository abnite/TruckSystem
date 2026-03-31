using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TruckSystem.Migrations
{
    public partial class UploadContainerTBL : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TmsContainerUploads",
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
                    ShippingAgent = table.Column<string>(maxLength: 100, nullable: false),
                    CRN = table.Column<string>(maxLength: 50, nullable: false),
                    MasterBOL = table.Column<string>(maxLength: 50, nullable: true),
                    ContainerNumber = table.Column<string>(maxLength: 50, nullable: false),
                    ContainerSize = table.Column<string>(maxLength: 10, nullable: true),
                    SealNumber = table.Column<string>(maxLength: 50, nullable: true),
                    PlaceOfDeliveryCode = table.Column<string>(maxLength: 20, nullable: true),
                    PlaceOfDeliveryName = table.Column<string>(maxLength: 100, nullable: true),
                    UploadDate = table.Column<DateTime>(nullable: false),
                    Status = table.Column<string>(maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TmsContainerUploads", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TmsContainerUploads_AspNetUsers_AddedById",
                        column: x => x.AddedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TmsContainerUploads_AspNetUsers_DeletedById",
                        column: x => x.DeletedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TmsContainerUploads_AddedById",
                table: "TmsContainerUploads",
                column: "AddedById");

            migrationBuilder.CreateIndex(
                name: "IX_TmsContainerUploads_DeletedById",
                table: "TmsContainerUploads",
                column: "DeletedById");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TmsContainerUploads");
        }
    }
}
