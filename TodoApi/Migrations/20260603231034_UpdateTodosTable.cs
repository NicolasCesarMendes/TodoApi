using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TodoApi.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTodosTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Email",
                table: "Todos");

            migrationBuilder.RenameColumn(
                name: "Data",
                table: "Todos",
                newName: "Deadline");

            migrationBuilder.AddColumn<int>(
                name: "StudentId",
                table: "Todos",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StudentId",
                table: "Todos");

            migrationBuilder.RenameColumn(
                name: "Deadline",
                table: "Todos",
                newName: "Data");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Todos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
