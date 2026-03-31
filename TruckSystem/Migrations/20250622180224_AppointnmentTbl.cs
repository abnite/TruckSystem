using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TruckSystem.Migrations
{
    public partial class AppointnmentTbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AppointmentSlots",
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
                    SlotDate = table.Column<DateTime>(nullable: false),
                    StartTime = table.Column<TimeSpan>(nullable: false),
                    EndTime = table.Column<TimeSpan>(nullable: false),
                    MaxTrucks = table.Column<int>(nullable: false),
                    TerminalLocation = table.Column<string>(nullable: false),
                    IsActive = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppointmentSlots", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppointmentSlots_AspNetUsers_AddedById",
                        column: x => x.AddedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AppointmentSlots_AspNetUsers_DeletedById",
                        column: x => x.DeletedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SlotConfigurations",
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
                    DayStartTime = table.Column<TimeSpan>(nullable: false),
                    DayEndTime = table.Column<TimeSpan>(nullable: false),
                    SlotDurationMinutes = table.Column<int>(nullable: false),
                    MaxTrucksPerSlot = table.Column<int>(nullable: false),
                    DaysInAdvance = table.Column<int>(nullable: false),
                    AutoGenerateEnabled = table.Column<bool>(nullable: false),
                    TerminalLocations = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SlotConfigurations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SlotConfigurations_AspNetUsers_AddedById",
                        column: x => x.AddedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SlotConfigurations_AspNetUsers_DeletedById",
                        column: x => x.DeletedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TruckAppointments",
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
                    ConbisInvoiceId = table.Column<string>(maxLength: 20, nullable: false),
                    AppointmentSlotId = table.Column<Guid>(nullable: false),
                    TruckLicense = table.Column<string>(maxLength: 20, nullable: false),
                    DriverName = table.Column<string>(maxLength: 100, nullable: false),
                    AgencyName = table.Column<string>(maxLength: 1000, nullable: false),
                    AgencyEmail = table.Column<string>(maxLength: 1000, nullable: false),
                    DriverContact = table.Column<string>(nullable: false),
                    Status = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    ReferenceNumber = table.Column<string>(nullable: true),
                    CheckInTime = table.Column<DateTime>(nullable: true),
                    CompletionTime = table.Column<DateTime>(nullable: true),
                    CancellationReason = table.Column<string>(maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TruckAppointments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TruckAppointments_AspNetUsers_AddedById",
                        column: x => x.AddedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TruckAppointments_AppointmentSlots_AppointmentSlotId",
                        column: x => x.AppointmentSlotId,
                        principalTable: "AppointmentSlots",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TruckAppointments_AspNetUsers_DeletedById",
                        column: x => x.DeletedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AppointmentContainers",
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
                    AppointmentId = table.Column<Guid>(nullable: false),
                    TruckAppointmentId = table.Column<Guid>(nullable: true),
                    ContainerNo = table.Column<string>(maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppointmentContainers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppointmentContainers_AspNetUsers_AddedById",
                        column: x => x.AddedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AppointmentContainers_AspNetUsers_DeletedById",
                        column: x => x.DeletedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AppointmentContainers_TruckAppointments_TruckAppointmentId",
                        column: x => x.TruckAppointmentId,
                        principalTable: "TruckAppointments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppointmentContainers_AddedById",
                table: "AppointmentContainers",
                column: "AddedById");

            migrationBuilder.CreateIndex(
                name: "IX_AppointmentContainers_DeletedById",
                table: "AppointmentContainers",
                column: "DeletedById");

            migrationBuilder.CreateIndex(
                name: "IX_AppointmentContainers_TruckAppointmentId",
                table: "AppointmentContainers",
                column: "TruckAppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_AppointmentSlots_AddedById",
                table: "AppointmentSlots",
                column: "AddedById");

            migrationBuilder.CreateIndex(
                name: "IX_AppointmentSlots_DeletedById",
                table: "AppointmentSlots",
                column: "DeletedById");

            migrationBuilder.CreateIndex(
                name: "IX_SlotConfigurations_AddedById",
                table: "SlotConfigurations",
                column: "AddedById");

            migrationBuilder.CreateIndex(
                name: "IX_SlotConfigurations_DeletedById",
                table: "SlotConfigurations",
                column: "DeletedById");

            migrationBuilder.CreateIndex(
                name: "IX_TruckAppointments_AddedById",
                table: "TruckAppointments",
                column: "AddedById");

            migrationBuilder.CreateIndex(
                name: "IX_TruckAppointments_AppointmentSlotId",
                table: "TruckAppointments",
                column: "AppointmentSlotId");

            migrationBuilder.CreateIndex(
                name: "IX_TruckAppointments_DeletedById",
                table: "TruckAppointments",
                column: "DeletedById");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppointmentContainers");

            migrationBuilder.DropTable(
                name: "SlotConfigurations");

            migrationBuilder.DropTable(
                name: "TruckAppointments");

            migrationBuilder.DropTable(
                name: "AppointmentSlots");
        }
    }
}
