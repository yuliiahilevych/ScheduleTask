using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Schedule_db.Migrations
{
    /// <inheritdoc />
    public partial class AddSubjectDescription : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "description",
                table: "subject",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "description",
                table: "subject");
        }
    }
}
