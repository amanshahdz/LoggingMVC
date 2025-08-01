using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LoggingMVC.Migrations
{
    /// <inheritdoc />
    public partial class AddRequestLogChanges2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Password",
                table: "RequestLog");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Password",
                table: "RequestLog",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
