using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TicketTrail.Data.Migration
{
    /// <inheritdoc />
    public partial class AddGenerateReportTable : Microsoft.EntityFrameworkCore.Migrations.Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GenerateReports",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReportName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DateRangeAfter = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateRangeBefore = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IncludeProjectSummary = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IncludeIncidentAnalytics = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IncludeTicketMetrics = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IncludeMonthlyTrends = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IncludeUserAssignments = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IncludeResolutionTimes = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IncludePriorityDistribution = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IncludeDeadlineCompliance = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IncludeRootCauseAnalysis = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IncludeDetailedDataTables = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    FilePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    GeneratedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GenerateReports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GenerateReports_AspNetUsers_GeneratedBy",
                        column: x => x.GeneratedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_GenerateReports_GeneratedBy_CreatedOn",
                table: "GenerateReports",
                columns: new[] { "GeneratedBy", "CreatedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_GenerateReports_ReportName",
                table: "GenerateReports",
                column: "ReportName");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GenerateReports");
        }
    }
}
