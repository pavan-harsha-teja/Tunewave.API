using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tunewave.API.Migrations
{
    public partial class AddIsUsedToInviteRequest : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ✅ Add IsUsed column (SAFE)
            migrationBuilder.AddColumn<bool>(
                name: "IsUsed",
                table: "InviteRequests",
                type: "bit",
                nullable: false,
                defaultValue: false);

            // ✅ Create JoiningForms table
            migrationBuilder.CreateTable(
                name: "JoiningForms",
                columns: table => new
                {
                    JoiningFormId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),

                    InviteRequestId = table.Column<int>(type: "int", nullable: false),

                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Education = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Experience = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BankAccountNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IFSC = table.Column<string>(type: "nvarchar(max)", nullable: true),

                    IsCompleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JoiningForms", x => x.JoiningFormId);

                    table.ForeignKey(
                        name: "FK_JoiningForms_InviteRequests_InviteRequestId",
                        column: x => x.InviteRequestId,
                        principalTable: "InviteRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_JoiningForms_InviteRequestId",
                table: "JoiningForms",
                column: "InviteRequestId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "JoiningForms");

            migrationBuilder.DropColumn(
                name: "IsUsed",
                table: "InviteRequests");
        }
    }
}
