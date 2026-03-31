using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TruckSystem.Migrations
{
    public partial class initial : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(nullable: false),
                    Name = table.Column<string>(maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AuditTrails",
                columns: table => new
                {
                    TrailId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    TrailActivity = table.Column<string>(nullable: true),
                    ChangedBy = table.Column<string>(nullable: true),
                    KeyValues = table.Column<string>(nullable: true),
                    OldValues = table.Column<string>(nullable: true),
                    NewValues = table.Column<string>(nullable: true),
                    ChangedDate = table.Column<DateTime>(nullable: false),
                    TableName = table.Column<string>(nullable: true),
                    Ipaddress = table.Column<string>(nullable: true),
                    MacAddreess = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditTrails", x => x.TrailId);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    RoleId = table.Column<string>(nullable: false),
                    ClaimType = table.Column<string>(nullable: true),
                    ClaimValue = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(nullable: false),
                    RoleId = table.Column<string>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    UserId = table.Column<string>(nullable: false),
                    ClaimType = table.Column<string>(nullable: true),
                    ClaimValue = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(nullable: false),
                    ProviderKey = table.Column<string>(nullable: false),
                    ProviderDisplayName = table.Column<string>(nullable: true),
                    UserId = table.Column<string>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(nullable: false),
                    LoginProvider = table.Column<string>(nullable: false),
                    Name = table.Column<string>(nullable: false),
                    Value = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                });

            migrationBuilder.CreateTable(
                name: "Assignments",
                columns: table => new
                {
                    AssignmentID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    ContainerID = table.Column<int>(nullable: false),
                    TruckId = table.Column<int>(nullable: false),
                    TruckEntryId = table.Column<int>(nullable: false),
                    ContainerLoadingSatus = table.Column<string>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    DeletedById = table.Column<string>(nullable: true),
                    DateDeleted = table.Column<DateTime>(nullable: true),
                    DateCreated = table.Column<DateTime>(nullable: false),
                    DateLoaded = table.Column<DateTime>(nullable: false),
                    CreatedById = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Assignments", x => x.AssignmentID);
                });

            migrationBuilder.CreateTable(
                name: "ContainerAssignments",
                columns: table => new
                {
                    AssignmentID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    ContainerID = table.Column<int>(nullable: false),
                    TruckEntryId = table.Column<int>(nullable: false),
                    ContainerLoadingSatus = table.Column<string>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    DeletedById = table.Column<string>(nullable: true),
                    DateDeleted = table.Column<DateTime>(nullable: true),
                    DateCreated = table.Column<DateTime>(nullable: false),
                    DateLoaded = table.Column<DateTime>(nullable: false),
                    CreatedById = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContainerAssignments", x => x.AssignmentID);
                });

            migrationBuilder.CreateTable(
                name: "ContainerDetails",
                columns: table => new
                {
                    ContainerID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    ContainerNo = table.Column<string>(nullable: false),
                    size = table.Column<int>(nullable: false),
                    VesselName = table.Column<string>(nullable: false),
                    DeliveringTruckNo = table.Column<string>(nullable: false),
                    status = table.Column<bool>(nullable: false),
                    DateArrival = table.Column<DateTime>(nullable: false),
                    DateUnstuffing = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    DeletedById = table.Column<string>(nullable: true),
                    DateDeleted = table.Column<DateTime>(nullable: true),
                    DateCreated = table.Column<DateTime>(nullable: false),
                    DeleteReason = table.Column<string>(nullable: true),
                    CreatedById = table.Column<string>(nullable: true),
                    UnitID = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContainerDetails", x => x.ContainerID);
                });

            migrationBuilder.CreateTable(
                name: "Country",
                columns: table => new
                {
                    CountryID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CountryName = table.Column<string>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    DeletedById = table.Column<string>(nullable: true),
                    DateDeleted = table.Column<DateTime>(nullable: true),
                    DateCreated = table.Column<DateTime>(nullable: false),
                    CreatedById = table.Column<string>(nullable: true),
                    DeleteReason = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Country", x => x.CountryID);
                });

            migrationBuilder.CreateTable(
                name: "Drivers",
                columns: table => new
                {
                    DriverID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    FirstName = table.Column<string>(nullable: false),
                    LastName = table.Column<string>(nullable: false),
                    LicenseNo = table.Column<string>(nullable: false),
                    LicenseExpireDate = table.Column<DateTime>(nullable: false),
                    CountryID = table.Column<int>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    DeletedById = table.Column<string>(nullable: true),
                    DateDeleted = table.Column<DateTime>(nullable: true),
                    DateCreated = table.Column<DateTime>(nullable: false),
                    CreatedById = table.Column<string>(nullable: true),
                    DeleteReason = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Drivers", x => x.DriverID);
                    table.ForeignKey(
                        name: "FK_Drivers_Country_CountryID",
                        column: x => x.CountryID,
                        principalTable: "Country",
                        principalColumn: "CountryID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ExitTrucks",
                columns: table => new
                {
                    ExitTruckID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    TruckEntryId = table.Column<int>(nullable: false),
                    DateExit = table.Column<DateTime>(nullable: false),
                    WayBillNo = table.Column<string>(nullable: false),
                    status = table.Column<bool>(nullable: false),
                    DateCreated = table.Column<DateTime>(nullable: false),
                    CreatedById = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExitTrucks", x => x.ExitTruckID);
                });

            migrationBuilder.CreateTable(
                name: "ExtraDays",
                columns: table => new
                {
                    ExtraDayID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    TruckId = table.Column<int>(nullable: false),
                    WaiverID = table.Column<int>(nullable: false),
                    PaidDays = table.Column<int>(nullable: false),
                    paymentDate = table.Column<DateTime>(nullable: false),
                    Token = table.Column<string>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    DeletedById = table.Column<string>(nullable: true),
                    DateDeleted = table.Column<DateTime>(nullable: true),
                    CreatedById = table.Column<string>(nullable: true),
                    DateCreated = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExtraDays", x => x.ExtraDayID);
                });

            migrationBuilder.CreateTable(
                name: "ExtraDaysCharges",
                columns: table => new
                {
                    ChargeID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Amount = table.Column<int>(nullable: false),
                    status = table.Column<bool>(nullable: false),
                    DateCreated = table.Column<DateTime>(nullable: false),
                    CreatedById = table.Column<string>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    DeletedById = table.Column<string>(nullable: true),
                    DateDeleted = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExtraDaysCharges", x => x.ChargeID);
                });

            migrationBuilder.CreateTable(
                name: "PaymentDetails",
                columns: table => new
                {
                    PaymentID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    PaymentAmount = table.Column<double>(nullable: false),
                    TruckEntryId = table.Column<int>(nullable: false),
                    Paiddays = table.Column<int>(nullable: false),
                    ChargeID = table.Column<int>(nullable: false),
                    status = table.Column<bool>(nullable: false),
                    DateCreated = table.Column<DateTime>(nullable: false),
                    CreatedById = table.Column<string>(nullable: true),
                    DeleteReason = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentDetails", x => x.PaymentID);
                    table.ForeignKey(
                        name: "FK_PaymentDetails_ExtraDaysCharges_ChargeID",
                        column: x => x.ChargeID,
                        principalTable: "ExtraDaysCharges",
                        principalColumn: "ChargeID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TruckEntries",
                columns: table => new
                {
                    TruckEntryId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    TruckID = table.Column<int>(nullable: false),
                    DriverID = table.Column<int>(nullable: false),
                    UnitID = table.Column<int>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    DeletedById = table.Column<string>(nullable: true),
                    DateDeleted = table.Column<DateTime>(nullable: true),
                    DateArrival = table.Column<DateTime>(nullable: false),
                    status = table.Column<bool>(nullable: false),
                    DateCreated = table.Column<DateTime>(nullable: false),
                    CreatedById = table.Column<string>(nullable: true),
                    DeleteReason = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TruckEntries", x => x.TruckEntryId);
                    table.ForeignKey(
                        name: "FK_TruckEntries_Drivers_DriverID",
                        column: x => x.DriverID,
                        principalTable: "Drivers",
                        principalColumn: "DriverID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TruckRegisters",
                columns: table => new
                {
                    TruckID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    TruckNo = table.Column<string>(nullable: false),
                    CountryID = table.Column<int>(nullable: false),
                    AxleType = table.Column<int>(nullable: false),
                    colour = table.Column<string>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    DeletedById = table.Column<string>(nullable: true),
                    DateDeleted = table.Column<DateTime>(nullable: true),
                    DateCreated = table.Column<DateTime>(nullable: false),
                    CreatedById = table.Column<string>(nullable: true),
                    DeleteReason = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TruckRegisters", x => x.TruckID);
                    table.ForeignKey(
                        name: "FK_TruckRegisters_Country_CountryID",
                        column: x => x.CountryID,
                        principalTable: "Country",
                        principalColumn: "CountryID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Trucks",
                columns: table => new
                {
                    TruckId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    TruckNo = table.Column<string>(nullable: false),
                    DriverName = table.Column<string>(nullable: true),
                    AxleType = table.Column<string>(nullable: false),
                    UnitID = table.Column<int>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    DeletedById = table.Column<string>(nullable: true),
                    DateDeleted = table.Column<DateTime>(nullable: true),
                    DateArrival = table.Column<DateTime>(nullable: false),
                    DateDeparture = table.Column<DateTime>(nullable: true),
                    status = table.Column<bool>(nullable: false),
                    DateCreated = table.Column<DateTime>(nullable: false),
                    CreatedById = table.Column<string>(nullable: true),
                    DeleteReason = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trucks", x => x.TruckId);
                });

            migrationBuilder.CreateTable(
                name: "Units",
                columns: table => new
                {
                    UnitID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    UnitName = table.Column<string>(nullable: false),
                    DateCreated = table.Column<DateTime>(nullable: false),
                    Token = table.Column<string>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    DeletedById = table.Column<string>(nullable: true),
                    DateDeleted = table.Column<DateTime>(nullable: true),
                    CreatedById = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Units", x => x.UnitID);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(nullable: false),
                    UserName = table.Column<string>(maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(maxLength: 256, nullable: true),
                    Email = table.Column<string>(maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(nullable: false),
                    PasswordHash = table.Column<string>(nullable: true),
                    SecurityStamp = table.Column<string>(nullable: true),
                    ConcurrencyStamp = table.Column<string>(nullable: true),
                    PhoneNumber = table.Column<string>(nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(nullable: false),
                    TwoFactorEnabled = table.Column<bool>(nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(nullable: true),
                    LockoutEnabled = table.Column<bool>(nullable: false),
                    AccessFailedCount = table.Column<int>(nullable: false),
                    FirstName = table.Column<string>(nullable: false),
                    LastName = table.Column<string>(nullable: false),
                    Location = table.Column<int>(nullable: false),
                    UnitID = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUsers_Units_UnitID",
                        column: x => x.UnitID,
                        principalTable: "Units",
                        principalColumn: "UnitID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "waiveDays",
                columns: table => new
                {
                    WaiveDayID = table.Column<string>(nullable: false),
                    days = table.Column<int>(nullable: false),
                    status = table.Column<bool>(nullable: false),
                    DateCreated = table.Column<DateTime>(nullable: false),
                    CreatedById = table.Column<string>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    DeletedById = table.Column<string>(nullable: true),
                    DateDeleted = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_waiveDays", x => x.WaiveDayID);
                    table.ForeignKey(
                        name: "FK_waiveDays_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_waiveDays_AspNetUsers_DeletedById",
                        column: x => x.DeletedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Waivers",
                columns: table => new
                {
                    WaiverID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    TruckEntryId = table.Column<int>(nullable: false),
                    UnitID = table.Column<int>(nullable: false),
                    WaivedDays = table.Column<int>(nullable: false),
                    Token = table.Column<string>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    DeletedById = table.Column<string>(nullable: true),
                    DateDeleted = table.Column<DateTime>(nullable: true),
                    CreatedById = table.Column<string>(nullable: true),
                    DateCreated = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Waivers", x => x.WaiverID);
                    table.ForeignKey(
                        name: "FK_Waivers_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Waivers_AspNetUsers_DeletedById",
                        column: x => x.DeletedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Waivers_TruckEntries_TruckEntryId",
                        column: x => x.TruckEntryId,
                        principalTable: "TruckEntries",
                        principalColumn: "TruckEntryId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Waivers_Units_UnitID",
                        column: x => x.UnitID,
                        principalTable: "Units",
                        principalColumn: "UnitID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_UnitID",
                table: "AspNetUsers",
                column: "UnitID");

            migrationBuilder.CreateIndex(
                name: "IX_Assignments_ContainerID",
                table: "Assignments",
                column: "ContainerID");

            migrationBuilder.CreateIndex(
                name: "IX_Assignments_CreatedById",
                table: "Assignments",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Assignments_DeletedById",
                table: "Assignments",
                column: "DeletedById");

            migrationBuilder.CreateIndex(
                name: "IX_Assignments_TruckEntryId",
                table: "Assignments",
                column: "TruckEntryId");

            migrationBuilder.CreateIndex(
                name: "IX_Assignments_TruckId",
                table: "Assignments",
                column: "TruckId");

            migrationBuilder.CreateIndex(
                name: "IX_ContainerAssignments_ContainerID",
                table: "ContainerAssignments",
                column: "ContainerID");

            migrationBuilder.CreateIndex(
                name: "IX_ContainerAssignments_CreatedById",
                table: "ContainerAssignments",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ContainerAssignments_DeletedById",
                table: "ContainerAssignments",
                column: "DeletedById");

            migrationBuilder.CreateIndex(
                name: "IX_ContainerAssignments_TruckEntryId",
                table: "ContainerAssignments",
                column: "TruckEntryId");

            migrationBuilder.CreateIndex(
                name: "IX_ContainerDetails_CreatedById",
                table: "ContainerDetails",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ContainerDetails_DeletedById",
                table: "ContainerDetails",
                column: "DeletedById");

            migrationBuilder.CreateIndex(
                name: "IX_ContainerDetails_UnitID",
                table: "ContainerDetails",
                column: "UnitID");

            migrationBuilder.CreateIndex(
                name: "IX_Country_CreatedById",
                table: "Country",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Country_DeletedById",
                table: "Country",
                column: "DeletedById");

            migrationBuilder.CreateIndex(
                name: "IX_Drivers_CountryID",
                table: "Drivers",
                column: "CountryID");

            migrationBuilder.CreateIndex(
                name: "IX_Drivers_CreatedById",
                table: "Drivers",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Drivers_DeletedById",
                table: "Drivers",
                column: "DeletedById");

            migrationBuilder.CreateIndex(
                name: "IX_ExitTrucks_CreatedById",
                table: "ExitTrucks",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ExitTrucks_TruckEntryId",
                table: "ExitTrucks",
                column: "TruckEntryId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtraDays_CreatedById",
                table: "ExtraDays",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ExtraDays_DeletedById",
                table: "ExtraDays",
                column: "DeletedById");

            migrationBuilder.CreateIndex(
                name: "IX_ExtraDays_TruckId",
                table: "ExtraDays",
                column: "TruckId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtraDaysCharges_CreatedById",
                table: "ExtraDaysCharges",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ExtraDaysCharges_DeletedById",
                table: "ExtraDaysCharges",
                column: "DeletedById");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentDetails_ChargeID",
                table: "PaymentDetails",
                column: "ChargeID");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentDetails_CreatedById",
                table: "PaymentDetails",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentDetails_TruckEntryId",
                table: "PaymentDetails",
                column: "TruckEntryId");

            migrationBuilder.CreateIndex(
                name: "IX_TruckEntries_CreatedById",
                table: "TruckEntries",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_TruckEntries_DeletedById",
                table: "TruckEntries",
                column: "DeletedById");

            migrationBuilder.CreateIndex(
                name: "IX_TruckEntries_DriverID",
                table: "TruckEntries",
                column: "DriverID");

            migrationBuilder.CreateIndex(
                name: "IX_TruckEntries_TruckID",
                table: "TruckEntries",
                column: "TruckID");

            migrationBuilder.CreateIndex(
                name: "IX_TruckEntries_UnitID",
                table: "TruckEntries",
                column: "UnitID");

            migrationBuilder.CreateIndex(
                name: "IX_TruckRegisters_CountryID",
                table: "TruckRegisters",
                column: "CountryID");

            migrationBuilder.CreateIndex(
                name: "IX_TruckRegisters_CreatedById",
                table: "TruckRegisters",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_TruckRegisters_DeletedById",
                table: "TruckRegisters",
                column: "DeletedById");

            migrationBuilder.CreateIndex(
                name: "IX_Trucks_CreatedById",
                table: "Trucks",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Trucks_DeletedById",
                table: "Trucks",
                column: "DeletedById");

            migrationBuilder.CreateIndex(
                name: "IX_Trucks_UnitID",
                table: "Trucks",
                column: "UnitID");

            migrationBuilder.CreateIndex(
                name: "IX_Units_CreatedById",
                table: "Units",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Units_DeletedById",
                table: "Units",
                column: "DeletedById");

            migrationBuilder.CreateIndex(
                name: "IX_waiveDays_CreatedById",
                table: "waiveDays",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_waiveDays_DeletedById",
                table: "waiveDays",
                column: "DeletedById");

            migrationBuilder.CreateIndex(
                name: "IX_Waivers_CreatedById",
                table: "Waivers",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Waivers_DeletedById",
                table: "Waivers",
                column: "DeletedById");

            migrationBuilder.CreateIndex(
                name: "IX_Waivers_TruckEntryId",
                table: "Waivers",
                column: "TruckEntryId");

            migrationBuilder.CreateIndex(
                name: "IX_Waivers_UnitID",
                table: "Waivers",
                column: "UnitID");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                table: "AspNetUserRoles",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                table: "AspNetUserClaims",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                table: "AspNetUserLogins",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                table: "AspNetUserTokens",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Assignments_AspNetUsers_CreatedById",
                table: "Assignments",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Assignments_AspNetUsers_DeletedById",
                table: "Assignments",
                column: "DeletedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Assignments_ContainerDetails_ContainerID",
                table: "Assignments",
                column: "ContainerID",
                principalTable: "ContainerDetails",
                principalColumn: "ContainerID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Assignments_TruckEntries_TruckEntryId",
                table: "Assignments",
                column: "TruckEntryId",
                principalTable: "TruckEntries",
                principalColumn: "TruckEntryId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Assignments_Trucks_TruckId",
                table: "Assignments",
                column: "TruckId",
                principalTable: "Trucks",
                principalColumn: "TruckId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ContainerAssignments_AspNetUsers_CreatedById",
                table: "ContainerAssignments",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ContainerAssignments_AspNetUsers_DeletedById",
                table: "ContainerAssignments",
                column: "DeletedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ContainerAssignments_ContainerDetails_ContainerID",
                table: "ContainerAssignments",
                column: "ContainerID",
                principalTable: "ContainerDetails",
                principalColumn: "ContainerID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ContainerAssignments_TruckEntries_TruckEntryId",
                table: "ContainerAssignments",
                column: "TruckEntryId",
                principalTable: "TruckEntries",
                principalColumn: "TruckEntryId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ContainerDetails_AspNetUsers_CreatedById",
                table: "ContainerDetails",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ContainerDetails_AspNetUsers_DeletedById",
                table: "ContainerDetails",
                column: "DeletedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ContainerDetails_Units_UnitID",
                table: "ContainerDetails",
                column: "UnitID",
                principalTable: "Units",
                principalColumn: "UnitID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Country_AspNetUsers_CreatedById",
                table: "Country",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Country_AspNetUsers_DeletedById",
                table: "Country",
                column: "DeletedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Drivers_AspNetUsers_CreatedById",
                table: "Drivers",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Drivers_AspNetUsers_DeletedById",
                table: "Drivers",
                column: "DeletedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ExitTrucks_AspNetUsers_CreatedById",
                table: "ExitTrucks",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ExitTrucks_TruckEntries_TruckEntryId",
                table: "ExitTrucks",
                column: "TruckEntryId",
                principalTable: "TruckEntries",
                principalColumn: "TruckEntryId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ExtraDays_AspNetUsers_CreatedById",
                table: "ExtraDays",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ExtraDays_AspNetUsers_DeletedById",
                table: "ExtraDays",
                column: "DeletedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ExtraDays_Trucks_TruckId",
                table: "ExtraDays",
                column: "TruckId",
                principalTable: "Trucks",
                principalColumn: "TruckId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ExtraDaysCharges_AspNetUsers_CreatedById",
                table: "ExtraDaysCharges",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ExtraDaysCharges_AspNetUsers_DeletedById",
                table: "ExtraDaysCharges",
                column: "DeletedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentDetails_AspNetUsers_CreatedById",
                table: "PaymentDetails",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentDetails_TruckEntries_TruckEntryId",
                table: "PaymentDetails",
                column: "TruckEntryId",
                principalTable: "TruckEntries",
                principalColumn: "TruckEntryId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TruckEntries_AspNetUsers_CreatedById",
                table: "TruckEntries",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TruckEntries_AspNetUsers_DeletedById",
                table: "TruckEntries",
                column: "DeletedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TruckEntries_Units_UnitID",
                table: "TruckEntries",
                column: "UnitID",
                principalTable: "Units",
                principalColumn: "UnitID");

            migrationBuilder.AddForeignKey(
                name: "FK_TruckEntries_TruckRegisters_TruckID",
                table: "TruckEntries",
                column: "TruckID",
                principalTable: "TruckRegisters",
                principalColumn: "TruckID");

            migrationBuilder.AddForeignKey(
                name: "FK_TruckRegisters_AspNetUsers_CreatedById",
                table: "TruckRegisters",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TruckRegisters_AspNetUsers_DeletedById",
                table: "TruckRegisters",
                column: "DeletedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Trucks_AspNetUsers_CreatedById",
                table: "Trucks",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Trucks_AspNetUsers_DeletedById",
                table: "Trucks",
                column: "DeletedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Trucks_Units_UnitID",
                table: "Trucks",
                column: "UnitID",
                principalTable: "Units",
                principalColumn: "UnitID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Units_AspNetUsers_CreatedById",
                table: "Units",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Units_AspNetUsers_DeletedById",
                table: "Units",
                column: "DeletedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Units_AspNetUsers_CreatedById",
                table: "Units");

            migrationBuilder.DropForeignKey(
                name: "FK_Units_AspNetUsers_DeletedById",
                table: "Units");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "Assignments");

            migrationBuilder.DropTable(
                name: "AuditTrails");

            migrationBuilder.DropTable(
                name: "ContainerAssignments");

            migrationBuilder.DropTable(
                name: "ExitTrucks");

            migrationBuilder.DropTable(
                name: "ExtraDays");

            migrationBuilder.DropTable(
                name: "PaymentDetails");

            migrationBuilder.DropTable(
                name: "waiveDays");

            migrationBuilder.DropTable(
                name: "Waivers");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "ContainerDetails");

            migrationBuilder.DropTable(
                name: "Trucks");

            migrationBuilder.DropTable(
                name: "ExtraDaysCharges");

            migrationBuilder.DropTable(
                name: "TruckEntries");

            migrationBuilder.DropTable(
                name: "Drivers");

            migrationBuilder.DropTable(
                name: "TruckRegisters");

            migrationBuilder.DropTable(
                name: "Country");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Units");
        }
    }
}
