using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TruckSystem.Migrations
{
    public partial class updateTBLTms : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TmsContainerDetails",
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
                    ContainerNo = table.Column<string>(nullable: false),
                    size = table.Column<int>(nullable: false),
                    ExpectedDateArrival = table.Column<DateTime>(nullable: false),
                    SealNo = table.Column<string>(nullable: false),
                    GoodsDescription = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TmsContainerDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TmsContainerDetails_AspNetUsers_AddedById",
                        column: x => x.AddedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TmsContainerDetails_AspNetUsers_DeletedById",
                        column: x => x.DeletedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TmsDriverRegistrations",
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
                    FirstName = table.Column<string>(nullable: false),
                    LastName = table.Column<string>(nullable: false),
                    LicenseNo = table.Column<string>(nullable: false),
                    LicenseExpireDate = table.Column<DateTime>(nullable: false),
                    CountryId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TmsDriverRegistrations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TmsDriverRegistrations_AspNetUsers_AddedById",
                        column: x => x.AddedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TmsDriverRegistrations_Country_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Country",
                        principalColumn: "CountryID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TmsDriverRegistrations_AspNetUsers_DeletedById",
                        column: x => x.DeletedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TmsTruckRegisters",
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
                    TruckNo = table.Column<string>(nullable: false),
                    CountryId = table.Column<int>(nullable: false),
                    AxleType = table.Column<int>(nullable: false),
                    IsAvailable = table.Column<bool>(nullable: false),
                    colour = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TmsTruckRegisters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TmsTruckRegisters_AspNetUsers_AddedById",
                        column: x => x.AddedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TmsTruckRegisters_Country_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Country",
                        principalColumn: "CountryID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TmsTruckRegisters_AspNetUsers_DeletedById",
                        column: x => x.DeletedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TmsTruckDailyAssignments",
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
                    TmsTruckRegisterId = table.Column<Guid>(nullable: false),
                    UnitId = table.Column<int>(nullable: false),
                    AssignmentDate = table.Column<DateTime>(nullable: false),
                    ExpiryDate = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TmsTruckDailyAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TmsTruckDailyAssignments_AspNetUsers_AddedById",
                        column: x => x.AddedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TmsTruckDailyAssignments_AspNetUsers_DeletedById",
                        column: x => x.DeletedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TmsTruckDailyAssignments_TmsTruckRegisters_TmsTruckRegisterId",
                        column: x => x.TmsTruckRegisterId,
                        principalTable: "TmsTruckRegisters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TmsTruckDailyAssignments_Units_UnitId",
                        column: x => x.UnitId,
                        principalTable: "Units",
                        principalColumn: "UnitID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TmsTruckEntries",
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
                    TmsTruckRegisterId = table.Column<Guid>(nullable: false),
                    TmsDriverRegistrationId = table.Column<Guid>(nullable: true),
                    UnitId = table.Column<int>(nullable: true),
                    DateArrival = table.Column<DateTime>(nullable: false),
                    status = table.Column<bool>(nullable: false),
                    InterchangeNo = table.Column<string>(nullable: true),
                    Arrive = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TmsTruckEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TmsTruckEntries_AspNetUsers_AddedById",
                        column: x => x.AddedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TmsTruckEntries_AspNetUsers_DeletedById",
                        column: x => x.DeletedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TmsTruckEntries_TmsDriverRegistrations_TmsDriverRegistrationId",
                        column: x => x.TmsDriverRegistrationId,
                        principalTable: "TmsDriverRegistrations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TmsTruckEntries_TmsTruckRegisters_TmsTruckRegisterId",
                        column: x => x.TmsTruckRegisterId,
                        principalTable: "TmsTruckRegisters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TmsTruckEntries_Units_UnitId",
                        column: x => x.UnitId,
                        principalTable: "Units",
                        principalColumn: "UnitID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TmsActivities",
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
                    TmsTruckEntryId = table.Column<Guid>(nullable: false),
                    ActivityType = table.Column<string>(nullable: false),
                    ContainerNumber = table.Column<string>(nullable: true),
                    UnitId = table.Column<int>(nullable: false),
                    ActivityDateTime = table.Column<DateTime>(nullable: false),
                    Notes = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TmsActivities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TmsActivities_AspNetUsers_AddedById",
                        column: x => x.AddedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TmsActivities_AspNetUsers_DeletedById",
                        column: x => x.DeletedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TmsActivities_TmsTruckEntries_TmsTruckEntryId",
                        column: x => x.TmsTruckEntryId,
                        principalTable: "TmsTruckEntries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TmsActivities_Units_UnitId",
                        column: x => x.UnitId,
                        principalTable: "Units",
                        principalColumn: "UnitID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TmsContainerLoadings",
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
                    TmsContainerDetailsId = table.Column<Guid>(nullable: false),
                    GateinDate = table.Column<DateTime>(nullable: true),
                    TmsTruckEntryId = table.Column<Guid>(nullable: false),
                    ContainerLoadingSatus = table.Column<string>(nullable: false),
                    DateLoaded = table.Column<DateTime>(nullable: false),
                    Trasnsferstatus = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TmsContainerLoadings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TmsContainerLoadings_AspNetUsers_AddedById",
                        column: x => x.AddedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TmsContainerLoadings_AspNetUsers_DeletedById",
                        column: x => x.DeletedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TmsContainerLoadings_TmsContainerDetails_TmsContainerDetailsId",
                        column: x => x.TmsContainerDetailsId,
                        principalTable: "TmsContainerDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TmsContainerLoadings_TmsTruckEntries_TmsTruckEntryId",
                        column: x => x.TmsTruckEntryId,
                        principalTable: "TmsTruckEntries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TmsExitTrucks",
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
                    TmsTruckEntryId = table.Column<Guid>(nullable: false),
                    DateExit = table.Column<DateTime>(nullable: false),
                    InterchangeNo = table.Column<string>(nullable: true),
                    ExitStatus = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TmsExitTrucks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TmsExitTrucks_AspNetUsers_AddedById",
                        column: x => x.AddedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TmsExitTrucks_AspNetUsers_DeletedById",
                        column: x => x.DeletedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TmsExitTrucks_TmsTruckEntries_TmsTruckEntryId",
                        column: x => x.TmsTruckEntryId,
                        principalTable: "TmsTruckEntries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TmsActivities_AddedById",
                table: "TmsActivities",
                column: "AddedById");

            migrationBuilder.CreateIndex(
                name: "IX_TmsActivities_DeletedById",
                table: "TmsActivities",
                column: "DeletedById");

            migrationBuilder.CreateIndex(
                name: "IX_TmsActivities_TmsTruckEntryId",
                table: "TmsActivities",
                column: "TmsTruckEntryId");

            migrationBuilder.CreateIndex(
                name: "IX_TmsActivities_UnitId",
                table: "TmsActivities",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_TmsContainerDetails_AddedById",
                table: "TmsContainerDetails",
                column: "AddedById");

            migrationBuilder.CreateIndex(
                name: "IX_TmsContainerDetails_DeletedById",
                table: "TmsContainerDetails",
                column: "DeletedById");

            migrationBuilder.CreateIndex(
                name: "IX_TmsContainerLoadings_AddedById",
                table: "TmsContainerLoadings",
                column: "AddedById");

            migrationBuilder.CreateIndex(
                name: "IX_TmsContainerLoadings_DeletedById",
                table: "TmsContainerLoadings",
                column: "DeletedById");

            migrationBuilder.CreateIndex(
                name: "IX_TmsContainerLoadings_TmsContainerDetailsId",
                table: "TmsContainerLoadings",
                column: "TmsContainerDetailsId");

            migrationBuilder.CreateIndex(
                name: "IX_TmsContainerLoadings_TmsTruckEntryId",
                table: "TmsContainerLoadings",
                column: "TmsTruckEntryId");

            migrationBuilder.CreateIndex(
                name: "IX_TmsDriverRegistrations_AddedById",
                table: "TmsDriverRegistrations",
                column: "AddedById");

            migrationBuilder.CreateIndex(
                name: "IX_TmsDriverRegistrations_CountryId",
                table: "TmsDriverRegistrations",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_TmsDriverRegistrations_DeletedById",
                table: "TmsDriverRegistrations",
                column: "DeletedById");

            migrationBuilder.CreateIndex(
                name: "IX_TmsExitTrucks_AddedById",
                table: "TmsExitTrucks",
                column: "AddedById");

            migrationBuilder.CreateIndex(
                name: "IX_TmsExitTrucks_DeletedById",
                table: "TmsExitTrucks",
                column: "DeletedById");

            migrationBuilder.CreateIndex(
                name: "IX_TmsExitTrucks_TmsTruckEntryId",
                table: "TmsExitTrucks",
                column: "TmsTruckEntryId");

            migrationBuilder.CreateIndex(
                name: "IX_TmsTruckDailyAssignments_AddedById",
                table: "TmsTruckDailyAssignments",
                column: "AddedById");

            migrationBuilder.CreateIndex(
                name: "IX_TmsTruckDailyAssignments_DeletedById",
                table: "TmsTruckDailyAssignments",
                column: "DeletedById");

            migrationBuilder.CreateIndex(
                name: "IX_TmsTruckDailyAssignments_TmsTruckRegisterId",
                table: "TmsTruckDailyAssignments",
                column: "TmsTruckRegisterId");

            migrationBuilder.CreateIndex(
                name: "IX_TmsTruckDailyAssignments_UnitId",
                table: "TmsTruckDailyAssignments",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_TmsTruckEntries_AddedById",
                table: "TmsTruckEntries",
                column: "AddedById");

            migrationBuilder.CreateIndex(
                name: "IX_TmsTruckEntries_DeletedById",
                table: "TmsTruckEntries",
                column: "DeletedById");

            migrationBuilder.CreateIndex(
                name: "IX_TmsTruckEntries_TmsDriverRegistrationId",
                table: "TmsTruckEntries",
                column: "TmsDriverRegistrationId");

            migrationBuilder.CreateIndex(
                name: "IX_TmsTruckEntries_TmsTruckRegisterId",
                table: "TmsTruckEntries",
                column: "TmsTruckRegisterId");

            migrationBuilder.CreateIndex(
                name: "IX_TmsTruckEntries_UnitId",
                table: "TmsTruckEntries",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_TmsTruckRegisters_AddedById",
                table: "TmsTruckRegisters",
                column: "AddedById");

            migrationBuilder.CreateIndex(
                name: "IX_TmsTruckRegisters_CountryId",
                table: "TmsTruckRegisters",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_TmsTruckRegisters_DeletedById",
                table: "TmsTruckRegisters",
                column: "DeletedById");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TmsActivities");

            migrationBuilder.DropTable(
                name: "TmsContainerLoadings");

            migrationBuilder.DropTable(
                name: "TmsExitTrucks");

            migrationBuilder.DropTable(
                name: "TmsTruckDailyAssignments");

            migrationBuilder.DropTable(
                name: "TmsContainerDetails");

            migrationBuilder.DropTable(
                name: "TmsTruckEntries");

            migrationBuilder.DropTable(
                name: "TmsDriverRegistrations");

            migrationBuilder.DropTable(
                name: "TmsTruckRegisters");
        }
    }
}
