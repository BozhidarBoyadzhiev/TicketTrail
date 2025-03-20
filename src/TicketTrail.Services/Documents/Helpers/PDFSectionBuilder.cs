using QuestPDF.Fluent;
using QuestPDF.Helpers;

namespace TicketTrail.Services.Documents.Helpers;

public class PDFSectionBuilder
{
    public void AddProjectSummary(ColumnDescriptor column)
    {
        this.AddReportSection(
            column,
            "Project Summary",
            "This section contains a summary of the project statistics and overview information.",
            new[]
            {
                "Total Projects: 12",
                "Active Projects: 8",
                "Completed Projects: 4",
            });
    }

    public void AddIncidentAnalytics(ColumnDescriptor column)
    {
        this.AddReportSection(
            column,
            "Incident Analytics",
            "Analysis of incidents reported in the system.",
            new[]
            {
                "Total Incidents: 87",
                "Resolved Incidents: 75",
                "Average Resolution Time: 2.3 days",
            });
    }

    public void AddTicketMetrics(ColumnDescriptor column)
    {
        this.AddReportSection(
            column,
            "Ticket Metrics",
            "Key metrics related to support tickets.",
            new[]
            {
                "Total Tickets: 245",
                "Open Tickets: 42",
                "First Response Time (avg): 4.5 hours",
            });
    }

    public void AddMonthlyTrends(ColumnDescriptor column)
    {
        this.AddReportSection(
            column,
            "Monthly Trends",
            "Trends analysis showing month-over-month changes.",
            new[]
            {
                "January: 45 tickets",
                "February: 38 tickets",
                "March: 52 tickets",
            });
    }

    public void AddUserAssignments(ColumnDescriptor column)
    {
        this.AddReportSection(
            column,
            "User Assignments",
            "Distribution of tickets across team members.",
            new[]
            {
                "John: 28 tickets",
                "Sarah: 35 tickets",
                "Mike: 19 tickets",
            });
    }

    public void AddResolutionTimes(ColumnDescriptor column)
    {
        this.AddReportSection(
            column,
            "Resolution Times",
            "Analysis of ticket resolution times.",
            new[]
            {
                "High Priority: 1.2 days (avg)",
                "Medium Priority: 3.5 days (avg)",
                "Low Priority: 5.8 days (avg)",
            });
    }

    public void AddPriorityDistribution(ColumnDescriptor column)
    {
        this.AddReportSection(
            column,
            "Priority Distribution",
            "Distribution of tickets by priority level.",
            new[]
            {
                "High: 35 tickets (14%)",
                "Medium: 125 tickets (51%)",
                "Low: 85 tickets (35%)",
            });
    }

    public void AddDeadlineCompliance(ColumnDescriptor column)
    {
        this.AddReportSection(
            column,
            "Deadline Compliance",
            "Analysis of SLA compliance and deadline adherence.",
            new[]
            {
                "Met SLA: 192 tickets (78%)",
                "Missed SLA: 53 tickets (22%)",
                "Average SLA Compliance: 78%",
            });
    }

    public void AddRootCauseAnalysis(ColumnDescriptor column)
    {
        this.AddReportSection(
            column,
            "Root Cause Analysis",
            "Breakdown of tickets by root cause categories.",
            new[]
            {
                "Software Bugs: 87 tickets (36%)",
                "User Error: 65 tickets (27%)",
                "Configuration Issues: 48 tickets (20%)",
                "Hardware Problems: 45 tickets (18%)",
            });
    }

    public void AddDetailedDataTables(ColumnDescriptor column)
    {
        column.Item().PaddingVertical(10).Element(container =>
        {
            container.Background(Colors.Grey.Lighten3).Padding(10).Column(c =>
            {
                c.Item().Text("Detailed Data Tables").Bold().FontSize(14);
                c.Item().PaddingTop(5).Text("Comprehensive data tables with detailed ticket information.");
                c.Item().PaddingTop(10).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(50);
                        columns.RelativeColumn();
                        columns.RelativeColumn();
                        columns.RelativeColumn();
                    });

                    table.Header(header =>
                    {
                        header.Cell().BorderBottom(1).Padding(5).Text("ID").Bold();
                        header.Cell().BorderBottom(1).Padding(5).Text("Title").Bold();
                        header.Cell().BorderBottom(1).Padding(5).Text("Status").Bold();
                        header.Cell().BorderBottom(1).Padding(5).Text("Assigned To").Bold();
                    });

                    this.AddDataRow(table, "001", "Login Issue", "Resolved", "John");
                    this.AddDataRow(table, "002", "Dashboard Error", "In Progress", "Sarah");
                    this.AddDataRow(table, "003", "Report Generation Fails", "Open", "Mike");
                    this.AddDataRow(table, "004", "API Connection Error", "Resolved", "John");
                    this.AddDataRow(table, "005", "Data Export Issue", "Closed", "Sarah");
                });
            });
        });
    }

    private void AddReportSection(ColumnDescriptor column, string title, string description, string[] items)
    {
        column.Item().PaddingVertical(10).Element(container =>
        {
            container.Background(Colors.Grey.Lighten3).Padding(10).Column(c =>
            {
                c.Item().Text(title).Bold().FontSize(14);
                c.Item().PaddingTop(5).Text(description);

                foreach (var item in items)
                {
                    c.Item().PaddingTop(10).Text(item);
                }
            });
        });
    }

    private void AddDataRow(TableDescriptor table, string id, string title, string status, string assignee)
    {
        table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Medium).Padding(5).Text(id);
        table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Medium).Padding(5).Text(title);
        table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Medium).Padding(5).Text(status);
        table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Medium).Padding(5).Text(assignee);
    }
}