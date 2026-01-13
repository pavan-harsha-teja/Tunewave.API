using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tunewave.API.Migrations
{
    /// <inheritdoc />
    public partial class AddOtpAndStatusColumnsToInviteRequests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FatherMotherName",
                table: "InviteRequests",
                newName: "OtpCode");

            migrationBuilder.AddColumn<string>(
                name: "FatherName",
                table: "InviteRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsOtpVerified",
                table: "InviteRequests",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "OtpExpiresAt",
                table: "InviteRequests",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "InviteRequests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FatherName",
                table: "InviteRequests");

            migrationBuilder.DropColumn(
                name: "IsOtpVerified",
                table: "InviteRequests");

            migrationBuilder.DropColumn(
                name: "OtpExpiresAt",
                table: "InviteRequests");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "InviteRequests");

            migrationBuilder.RenameColumn(
                name: "OtpCode",
                table: "InviteRequests",
                newName: "FatherMotherName");
        }
    }
}
