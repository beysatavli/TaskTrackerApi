using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace TaskTracker.Api.Migrations;

/// <inheritdoc />
public partial class _20261230064540_AddUserAuthentication : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "AppUserId",
            table: "AppTasks",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.CreateTable(
            name: "AppUsers",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Username = table.Column<string>(type: "text", nullable: false),
                PasswordHash = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AppUsers", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_AppTasks_AppUserId",
            table: "AppTasks",
            column: "AppUserId");

        migrationBuilder.AddForeignKey(
            name: "FK_AppTasks_AppUsers_AppUserId",
            table: "AppTasks",
            column: "AppUserId",
            principalTable: "AppUsers",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_AppTasks_AppUsers_AppUserId",
            table: "AppTasks");

        migrationBuilder.DropTable(
            name: "AppUsers");

        migrationBuilder.DropIndex(
            name: "IX_AppTasks_AppUserId",
            table: "AppTasks");

        migrationBuilder.DropColumn(
            name: "AppUserId",
            table: "AppTasks");
    }
}
