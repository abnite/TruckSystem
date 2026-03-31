using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TruckSystem.Migrations
{
    public partial class addNewTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TruckVisitDetails",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Unit = table.Column<string>(nullable: true),
                    Category = table.Column<string>(nullable: true),
                    FreightKind = table.Column<string>(nullable: true),
                    GroupCode = table.Column<string>(nullable: true),
                    VesselRotation = table.Column<string>(nullable: true),
                    VesselName = table.Column<string>(nullable: true),
                    VoyageNbr = table.Column<string>(nullable: true),
                    CallNbr = table.Column<string>(nullable: true),
                    DeliveryOrderNbr = table.Column<string>(nullable: true),
                    TruckVisitNumber = table.Column<string>(nullable: true),
                    ScanTime = table.Column<DateTime>(nullable: true),
                    TerminalGateIn = table.Column<DateTime>(nullable: true),
                    TerminalGateOut = table.Column<DateTime>(nullable: true),
                    PortGateIn = table.Column<DateTime>(nullable: true),
                    PortGateOut = table.Column<DateTime>(nullable: true),
                    TruckLicense = table.Column<string>(nullable: true),
                    DriverName = table.Column<string>(nullable: true),
                    DriverLiense = table.Column<string>(nullable: true),
                    FileName = table.Column<string>(nullable: true),
                    DateImported = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TruckVisitDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VesselActivityReports",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    IBCarrierName = table.Column<string>(nullable: true),
                    IBVoyage = table.Column<string>(nullable: true),
                    OBCarrierName = table.Column<string>(nullable: true),
                    OBVoyage = table.Column<string>(nullable: true),
                    Unit = table.Column<string>(nullable: true),
                    Line = table.Column<string>(nullable: true),
                    Category = table.Column<string>(nullable: true),
                    ISOCode = table.Column<string>(nullable: true),
                    FreightKind = table.Column<string>(nullable: true),
                    IsOOG = table.Column<bool>(nullable: false),
                    IsHazardous = table.Column<bool>(nullable: false),
                    IMONumber = table.Column<string>(nullable: true),
                    IsReefer = table.Column<bool>(nullable: false),
                    TempInC = table.Column<string>(nullable: true),
                    GrossWeight = table.Column<string>(nullable: true),
                    POL = table.Column<string>(nullable: true),
                    POD = table.Column<string>(nullable: true),
                    DischargeTime = table.Column<DateTime>(nullable: true),
                    LoadedTime = table.Column<DateTime>(nullable: true),
                    FileName = table.Column<string>(nullable: true),
                    DateImported = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VesselActivityReports", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TruckVisitDetails");

            migrationBuilder.DropTable(
                name: "VesselActivityReports");
        }
    }
}
