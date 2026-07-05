using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExpenseManager.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddFieldSessionsAndLocationPings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FieldSessions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    FieldAgentId = table.Column<Guid>(type: "uuid", nullable: false),
                    StartedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    StartLatitude = table.Column<decimal>(type: "numeric(10,6)", nullable: false),
                    StartLongitude = table.Column<decimal>(type: "numeric(10,6)", nullable: false),
                    EndedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    EndLatitude = table.Column<decimal>(type: "numeric(10,6)", nullable: true),
                    EndLongitude = table.Column<decimal>(type: "numeric(10,6)", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FieldSessions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FieldSessions_Users_FieldAgentId",
                        column: x => x.FieldAgentId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LocationPings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    FieldAgentId = table.Column<Guid>(type: "uuid", nullable: false),
                    FieldSessionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Latitude = table.Column<decimal>(type: "numeric(10,6)", nullable: false),
                    Longitude = table.Column<decimal>(type: "numeric(10,6)", nullable: false),
                    AccuracyMeters = table.Column<double>(type: "double precision", nullable: true),
                    SpeedMps = table.Column<double>(type: "double precision", nullable: true),
                    RecordedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ReceivedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocationPings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LocationPings_FieldSessions_FieldSessionId",
                        column: x => x.FieldSessionId,
                        principalTable: "FieldSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LocationPings_Users_FieldAgentId",
                        column: x => x.FieldAgentId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FieldSessions_CompanyId_Status",
                table: "FieldSessions",
                columns: new[] { "CompanyId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_FieldSessions_FieldAgentId_StartedAt",
                table: "FieldSessions",
                columns: new[] { "FieldAgentId", "StartedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_LocationPings_CompanyId_FieldAgentId_RecordedAt",
                table: "LocationPings",
                columns: new[] { "CompanyId", "FieldAgentId", "RecordedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_LocationPings_FieldAgentId",
                table: "LocationPings",
                column: "FieldAgentId");

            migrationBuilder.CreateIndex(
                name: "IX_LocationPings_FieldSessionId_RecordedAt",
                table: "LocationPings",
                columns: new[] { "FieldSessionId", "RecordedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LocationPings");

            migrationBuilder.DropTable(
                name: "FieldSessions");
        }
    }
}
