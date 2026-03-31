using Microsoft.EntityFrameworkCore.Migrations;

namespace TruckSystem.Migrations
{
    public partial class update_ContainerAssignment : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContainerAssignments_ContainerDetails_ContainerID",
                table: "ContainerAssignments");

            migrationBuilder.DropIndex(
                name: "IX_ContainerAssignments_ContainerID",
                table: "ContainerAssignments");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_ContainerAssignments_ContainerID",
                table: "ContainerAssignments",
                column: "ContainerID");

            migrationBuilder.AddForeignKey(
                name: "FK_ContainerAssignments_ContainerDetails_ContainerID",
                table: "ContainerAssignments",
                column: "ContainerID",
                principalTable: "ContainerDetails",
                principalColumn: "ContainerID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
