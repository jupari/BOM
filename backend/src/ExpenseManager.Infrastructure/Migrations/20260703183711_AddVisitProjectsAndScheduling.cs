using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExpenseManager.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddVisitProjectsAndScheduling : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "AssignedByUserId",
                table: "Visits",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ScheduledEnd",
                table: "Visits",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ScheduledStart",
                table: "Visits",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "VisitProjectId",
                table: "Visits",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "VisitProjects",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    StartDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    EndDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VisitProjects", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VisitProjects_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VisitProjects_Users_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Visits_AssignedByUserId",
                table: "Visits",
                column: "AssignedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Visits_VisitProjectId_ScheduledStart",
                table: "Visits",
                columns: new[] { "VisitProjectId", "ScheduledStart" });

            migrationBuilder.CreateIndex(
                name: "IX_VisitProjects_CompanyId_Status",
                table: "VisitProjects",
                columns: new[] { "CompanyId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_VisitProjects_CreatedByUserId",
                table: "VisitProjects",
                column: "CreatedByUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Visits_Users_AssignedByUserId",
                table: "Visits",
                column: "AssignedByUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Visits_VisitProjects_VisitProjectId",
                table: "Visits",
                column: "VisitProjectId",
                principalTable: "VisitProjects",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Visits_Users_AssignedByUserId",
                table: "Visits");

            migrationBuilder.DropForeignKey(
                name: "FK_Visits_VisitProjects_VisitProjectId",
                table: "Visits");

            migrationBuilder.DropTable(
                name: "VisitProjects");

            migrationBuilder.DropIndex(
                name: "IX_Visits_AssignedByUserId",
                table: "Visits");

            migrationBuilder.DropIndex(
                name: "IX_Visits_VisitProjectId_ScheduledStart",
                table: "Visits");

            migrationBuilder.DropColumn(
                name: "AssignedByUserId",
                table: "Visits");

            migrationBuilder.DropColumn(
                name: "ScheduledEnd",
                table: "Visits");

            migrationBuilder.DropColumn(
                name: "ScheduledStart",
                table: "Visits");

            migrationBuilder.DropColumn(
                name: "VisitProjectId",
                table: "Visits");
        }
    }
}
