using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ScriptTaskExecutor.Net.Migrations
{
    /// <inheritdoc />
    public partial class entities_added : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ScriptTasks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Statement = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScriptTasks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ScriptTaskVariables",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ScriptTaskId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    DefaultValue = table.Column<string>(type: "nvarchar(2024)", maxLength: 2024, nullable: true),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Input = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Output = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScriptTaskVariables", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScriptTaskVariables_ScriptTasks_ScriptTaskId",
                        column: x => x.ScriptTaskId,
                        principalTable: "ScriptTasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ScriptTaskVariables_ScriptTaskId",
                table: "ScriptTaskVariables",
                column: "ScriptTaskId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ScriptTaskVariables");

            migrationBuilder.DropTable(
                name: "ScriptTasks");
        }
    }
}
