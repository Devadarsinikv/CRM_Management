using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CRM_Management.Migrations
{
    /// <inheritdoc />
    public partial class AddFollowUp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "FollowUps",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_FollowUps_EmployeeId",
                table: "FollowUps",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_FollowUps_LeadId",
                table: "FollowUps",
                column: "LeadId");

            migrationBuilder.AddForeignKey(
                name: "FK_FollowUps_Employees_EmployeeId",
                table: "FollowUps",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FollowUps_Leads_LeadId",
                table: "FollowUps",
                column: "LeadId",
                principalTable: "Leads",
                principalColumn: "LeadId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FollowUps_Employees_EmployeeId",
                table: "FollowUps");

            migrationBuilder.DropForeignKey(
                name: "FK_FollowUps_Leads_LeadId",
                table: "FollowUps");

            migrationBuilder.DropIndex(
                name: "IX_FollowUps_EmployeeId",
                table: "FollowUps");

            migrationBuilder.DropIndex(
                name: "IX_FollowUps_LeadId",
                table: "FollowUps");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "FollowUps");
        }
    }
}
