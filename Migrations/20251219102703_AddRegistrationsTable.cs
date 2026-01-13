using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tunewave.API.Migrations
{
    public partial class AddRegistrationsTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Registrations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),

                    InviteRequestId = table.Column<int>(type: "int", nullable: false),

                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),

                    EkycStatus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EkycRemarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EkycCompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),

                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Registrations", x => x.Id);

                    table.ForeignKey(
                        name: "FK_Registrations_InviteRequests_InviteRequestId",
                        column: x => x.InviteRequestId,
                        principalTable: "InviteRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Registrations_InviteRequestId",
                table: "Registrations",
                column: "InviteRequestId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Registrations");
        }
    }
}
