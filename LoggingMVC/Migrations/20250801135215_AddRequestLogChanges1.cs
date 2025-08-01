using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LoggingMVC.Migrations
{
    /// <inheritdoc />
    public partial class AddRequestLogChanges1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Password",
                table: "RequestLog",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Password",
                table: "RequestLog");
        }
    }
}
