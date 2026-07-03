using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CRM_Management.Migrations
{
    /// <inheritdoc />
    public partial class RenameCustomerStatementToConversationNotes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CustomerStatement",
                table: "Conversations",
                newName: "ConversationNotes");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ConversationNotes",
                table: "Conversations",
                newName: "CustomerStatement");
        }
    }
}
