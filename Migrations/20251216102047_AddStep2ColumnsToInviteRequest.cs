using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tunewave.API.Migrations
{
    /// <inheritdoc />
    public partial class AddStep2ColumnsToInviteRequest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ArtistType",
                table: "InviteRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PublicName",
                table: "InviteRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Step2CompletedAt",
                table: "InviteRequests",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ArtistType",
                table: "InviteRequests");

            migrationBuilder.DropColumn(
                name: "PublicName",
                table: "InviteRequests");

            migrationBuilder.DropColumn(
                name: "Step2CompletedAt",
                table: "InviteRequests");
        }
    }
}
