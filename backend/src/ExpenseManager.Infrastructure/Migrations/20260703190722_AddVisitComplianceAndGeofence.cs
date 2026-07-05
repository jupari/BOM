using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExpenseManager.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddVisitComplianceAndGeofence : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "CheckInDistanceMeters",
                table: "Visits",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "CheckInWithinGeofence",
                table: "Visits",
                type: "boolean",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ComplianceStatus",
                table: "Visits",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "GeofenceRadiusMeters",
                table: "Visits",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CheckInDistanceMeters",
                table: "Visits");

            migrationBuilder.DropColumn(
                name: "CheckInWithinGeofence",
                table: "Visits");

            migrationBuilder.DropColumn(
                name: "ComplianceStatus",
                table: "Visits");

            migrationBuilder.DropColumn(
                name: "GeofenceRadiusMeters",
                table: "Visits");
        }
    }
}
