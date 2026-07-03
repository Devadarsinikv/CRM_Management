using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CRM_Management.Migrations
{
    /// <inheritdoc />
    public partial class ConnectProductToLead : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PreferredProductId",
                table: "Leads",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Leads_PreferredProductId",
                table: "Leads",
                column: "PreferredProductId");

            migrationBuilder.AddForeignKey(
                name: "FK_Leads_Products_PreferredProductId",
                table: "Leads",
                column: "PreferredProductId",
                principalTable: "Products",
                principalColumn: "ProductId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Leads_Products_PreferredProductId",
                table: "Leads");

            migrationBuilder.DropIndex(
                name: "IX_Leads_PreferredProductId",
                table: "Leads");

            migrationBuilder.DropColumn(
                name: "PreferredProductId",
                table: "Leads");
        }
    }
}
