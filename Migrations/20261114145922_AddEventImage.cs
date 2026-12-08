using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Evebt_Registration_System.Migrations
{
    /// <inheritdoc />
    public partial class AddEventImage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "eventImage",
                table: "UserEvents",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "eventImage",
                table: "UserEvents");
        }
    }
}
