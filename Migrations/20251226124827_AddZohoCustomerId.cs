using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tunewave.API.Migrations
{
    /// <inheritdoc />
    public partial class AddZohoCustomerId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RegistrationId",
                table: "InviteRequests");

            migrationBuilder.AddColumn<string>(
                name: "FatherName",
                table: "InviteRequests",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FatherName",
                table: "InviteRequests");

            migrationBuilder.AddColumn<int>(
                name: "RegistrationId",
                table: "InviteRequests",
                type: "int",
                nullable: true);
        }
    }
}
