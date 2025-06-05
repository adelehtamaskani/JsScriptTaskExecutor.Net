using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ScriptTaskExecutor.Net.Migrations
{
    /// <inheritdoc />
    public partial class Libraries_field_added_to_scriptTask : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Libraries",
                table: "ScriptTasks",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Libraries",
                table: "ScriptTasks");
        }
    }
}
