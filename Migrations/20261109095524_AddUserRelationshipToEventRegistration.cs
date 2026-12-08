using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Evebt_Registration_System.Migrations
{
    /// <inheritdoc />
    public partial class AddUserRelationshipToEventRegistration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserRegistrations_UserEvents_EventId",
                table: "UserRegistrations");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "UserRegistrations",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_UserRegistrations_UserId_EventId",
                table: "UserRegistrations",
                columns: new[] { "UserId", "EventId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_UserRegistrations_AspNetUsers_UserId",
                table: "UserRegistrations",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UserRegistrations_UserEvents_EventId",
                table: "UserRegistrations",
                column: "EventId",
                principalTable: "UserEvents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserRegistrations_AspNetUsers_UserId",
                table: "UserRegistrations");

            migrationBuilder.DropForeignKey(
                name: "FK_UserRegistrations_UserEvents_EventId",
                table: "UserRegistrations");

            migrationBuilder.DropIndex(
                name: "IX_UserRegistrations_UserId_EventId",
                table: "UserRegistrations");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "UserRegistrations",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddForeignKey(
                name: "FK_UserRegistrations_UserEvents_EventId",
                table: "UserRegistrations",
                column: "EventId",
                principalTable: "UserEvents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
