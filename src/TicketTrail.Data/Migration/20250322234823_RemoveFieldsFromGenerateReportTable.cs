using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TicketTrail.Data.Migration
{
    /// <inheritdoc />
    public partial class RemoveFieldsFromGenerateReportTable : Microsoft.EntityFrameworkCore.Migrations.Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IncludeDetailedDataTables",
                table: "GenerateReports");

            migrationBuilder.DropColumn(
                name: "IncludeIncidentAnalytics",
                table: "GenerateReports");

            migrationBuilder.DropColumn(
                name: "IncludeRootCauseAnalysis",
                table: "GenerateReports");

            migrationBuilder.DropColumn(
                name: "IncludeTicketMetrics",
                table: "GenerateReports");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IncludeDetailedDataTables",
                table: "GenerateReports",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IncludeIncidentAnalytics",
                table: "GenerateReports",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IncludeRootCauseAnalysis",
                table: "GenerateReports",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IncludeTicketMetrics",
                table: "GenerateReports",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
