using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Evebt_Registration_System.Migrations
{
    /// <inheritdoc />
    public partial class UpdateRegistrationUniqueIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserRegistrations_UserId_EventId",
                table: "UserRegistrations");

            migrationBuilder.CreateIndex(
                name: "IX_UserRegistrations_UserId_EventId",
                table: "UserRegistrations",
                columns: new[] { "UserId", "EventId" },
                unique: true,
                filter: "[Status] = 'Confirmed'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserRegistrations_UserId_EventId",
                table: "UserRegistrations");

            migrationBuilder.CreateIndex(
                name: "IX_UserRegistrations_UserId_EventId",
                table: "UserRegistrations",
                columns: new[] { "UserId", "EventId" },
                unique: true);
        }
    }
}
