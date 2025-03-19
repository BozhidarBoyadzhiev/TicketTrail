using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using TicketTrail.Data;
using TicketTrail.Services.Documents.Contracts;
using TicketTrail.Services.Documents.Models;

namespace TicketTrail.Services.Documents.Internals;

public class PDFGeneratorService : IPDFGeneratorService
{
    private readonly EntityContext dbContext;
    private readonly string uploadDirectory;
    public PDFGeneratorService(
        EntityContext dbContext,
        IWebHostEnvironment environment,
        IConfiguration configuration)
    {
        this.dbContext = dbContext;
        this.uploadDirectory = configuration.GetValue<string>("GenerateReport:Path")!;
    }

    public async Task<PDFModel> GenerateReport(ReportGenerationOptionsModel model, Guid userId)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2.5f, Unit.Centimetre);
                page.Header()
                    .Text(model.ReportName ?? "Ticket Report")
                    .AlignCenter()
                    .Bold()
                    .FontSize(18);

                page.Content()
                    .Column(c =>
                    {
                        c.Item().PaddingBottom(10).Text(text =>
                        {
                            text.Span("Report Period: ").Bold();
                            text.Span($"{model.DateRangeAfter:d} - {model.DateRangeBefore:d}");
                        });

                        if (model.IncludeProjectSummary)
                        {
                            this.AddProjectSummary(c);
                        }

                        if (model.IncludeIncidentAnalytics)
                        {
                            this.AddIncidentAnalytics(c);
                        }

                        if (model.IncludeTicketMetrics)
                        {
                            this.AddTicketMetrics(c);
                        }

                        if (model.IncludeMonthlyTrends)
                        {
                            this.AddMonthlyTrends(c);
                        }

                        if (model.IncludeUserAssignments)
                        {
                            this.AddUserAssignments(c);
                        }

                        if (model.IncludeResolutionTimes)
                        {
                            this.AddResolutionTimes(c);
                        }

                        if (model.IncludePriorityDistribution)
                        {
                            this.AddPriorityDistribution(c);
                        }

                        if (model.IncludeDeadlineCompliance)
                        {
                            this.AddDeadlineCompliance(c);
                        }

                        if (model.IncludeRootCauseAnalysis)
                        {
                            this.AddRootCauseAnalysis(c);
                        }

                        if (model.IncludeDetailedDataTables)
                        {
                            this.AddDetailedDataTables(c);
                        }
                    });

                page.Footer()
                    .AlignCenter()
                    .Text(text =>
                    {
                        text.Span("Generated on: ");
                        text.Span(DateTime.Now.ToString("g"));
                        text.Span(" | ");
                        text.Span("Page ");
                        text.CurrentPageNumber();
                        text.Span(" of ");
                        text.TotalPages();
                    });
            });
        });

        var pdfBytes = document.GeneratePdf();
        string directoryPath = Path.Combine(this.uploadDirectory);
        Directory.CreateDirectory(directoryPath);
        string fileName = $"{model.ReportName!.Trim()}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

        string fullPath = Path.Combine(directoryPath, fileName);

        await File.WriteAllBytesAsync(fullPath, pdfBytes);

        var generateReport = new Data.GenerateReport
        {
            ReportName = model.ReportName,
            DateRangeAfter = model.DateRangeAfter,
            DateRangeBefore = model.DateRangeBefore,
            IncludeProjectSummary = model.IncludeProjectSummary,
            IncludeIncidentAnalytics = model.IncludeIncidentAnalytics,
            IncludeTicketMetrics = model.IncludeTicketMetrics,
            IncludeMonthlyTrends = model.IncludeMonthlyTrends,
            IncludeUserAssignments = model.IncludeUserAssignments,
            IncludeResolutionTimes = model.IncludeResolutionTimes,
            IncludePriorityDistribution = model.IncludePriorityDistribution,
            IncludeDeadlineCompliance = model.IncludeDeadlineCompliance,
            IncludeRootCauseAnalysis = model.IncludeRootCauseAnalysis,
            IncludeDetailedDataTables = model.IncludeDetailedDataTables,
            FilePath = Path.Combine(this.uploadDirectory, fileName),
            GeneratedBy = userId,
            CreatedOn = DateTime.Now,
        };

        this.dbContext.GenerateReports.Add(generateReport);
        await this.dbContext.SaveChangesAsync();

        return new PDFModel
        {
            FileName = fileName,
            File = pdfBytes,
        };
    }

    public async Task<PDFModel> GenerateProjectPdf()
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2.5f, Unit.Centimetre);
                page.Header()
                    .Text("Project")
                    .AlignCenter()
                    .Bold()
                    .FontSize(18);
            });
        });

        var pdfBytes = document.GeneratePdf();
        var fileName = $"Project.pdf";

        return new PDFModel
        {
            FileName = fileName,
            File = pdfBytes,
        };
    }

    public async Task<PDFModel> GenerateIncidentsPdf()
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2.5f, Unit.Centimetre);
                page.Header()
                    .Text("Incident")
                    .AlignCenter()
                    .Bold()
                    .FontSize(18);
            });
        });

        var pdfBytes = document.GeneratePdf();
        var fileName = $"Incident.pdf";

        return new PDFModel
        {
            FileName = fileName,
            File = pdfBytes,
        };
    }

    public async Task<PDFModel> GenerateTicketsPdf()
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2.5f, Unit.Centimetre);
                page.Header()
                    .Text("Tickets")
                    .AlignCenter()
                    .Bold()
                    .FontSize(18);
            });
        });

        var pdfBytes = document.GeneratePdf();
        var fileName = $"Tickets.pdf";

        return new PDFModel
        {
            FileName = fileName,
            File = pdfBytes,
        };
    }

    public async Task<PDFModel> GenerateTicketsByStatusPdf()
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2.5f, Unit.Centimetre);
                page.Header()
                    .Text("TicketsBystatus")
                    .AlignCenter()
                    .Bold()
                    .FontSize(18);
            });
        });

        var pdfBytes = document.GeneratePdf();
        var fileName = $"TicketsBystatus.pdf";

        return new PDFModel
        {
            FileName = fileName,
            File = pdfBytes,
        };
    }

    public async Task<PDFModel> GenerateIncidentsBySeverityPdf()
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2.5f, Unit.Centimetre);
                page.Header()
                    .Text("IncidentsBySeverity")
                    .AlignCenter()
                    .Bold()
                    .FontSize(18);
            });
        });

        var pdfBytes = document.GeneratePdf();
        var fileName = $"IncidentsBySeverity.pdf";

        return new PDFModel
        {
            FileName = fileName,
            File = pdfBytes,
        };
    }

    public async Task<PDFModel> GenerateMonthlyTrendsPdf()
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2.5f, Unit.Centimetre);
                page.Header()
                    .Text("MonthlyTrends")
                    .AlignCenter()
                    .Bold()
                    .FontSize(18);
            });
        });

        var pdfBytes = document.GeneratePdf();
        var fileName = $"MonthlyTrends.pdf";

        return new PDFModel
        {
            FileName = fileName,
            File = pdfBytes,
        };
    }

    private void AddProjectSummary(ColumnDescriptor column)
    {
        column.Item().PaddingVertical(10).Element(container =>
        {
            container.Background(Colors.Grey.Lighten3).Padding(10).Column(c =>
            {
                c.Item().Text("Project Summary").Bold().FontSize(14);
                c.Item().PaddingTop(5).Text("This section contains a summary of the project statistics and overview information.");
                c.Item().PaddingTop(10).Text("Total Projects: 12");
                c.Item().Text("Active Projects: 8");
                c.Item().Text("Completed Projects: 4");
            });
        });
    }

    private void AddIncidentAnalytics(ColumnDescriptor column)
    {
        column.Item().PaddingVertical(10).Element(container =>
        {
            container.Background(Colors.Grey.Lighten3).Padding(10).Column(c =>
            {
                c.Item().Text("Incident Analytics").Bold().FontSize(14);
                c.Item().PaddingTop(5).Text("Analysis of incidents reported in the system.");
                c.Item().PaddingTop(10).Text("Total Incidents: 87");
                c.Item().Text("Resolved Incidents: 75");
                c.Item().Text("Average Resolution Time: 2.3 days");
            });
        });
    }

    private void AddTicketMetrics(ColumnDescriptor column)
    {
        column.Item().PaddingVertical(10).Element(container =>
        {
            container.Background(Colors.Grey.Lighten3).Padding(10).Column(c =>
            {
                c.Item().Text("Ticket Metrics").Bold().FontSize(14);
                c.Item().PaddingTop(5).Text("Key metrics related to support tickets.");
                c.Item().PaddingTop(10).Text("Total Tickets: 245");
                c.Item().Text("Open Tickets: 42");
                c.Item().Text("First Response Time (avg): 4.5 hours");
            });
        });
    }

    private void AddMonthlyTrends(ColumnDescriptor column)
    {
        column.Item().PaddingVertical(10).Element(container =>
        {
            container.Background(Colors.Grey.Lighten3).Padding(10).Column(c =>
            {
                c.Item().Text("Monthly Trends").Bold().FontSize(14);
                c.Item().PaddingTop(5).Text("Trends analysis showing month-over-month changes.");
                c.Item().PaddingTop(10).Text("January: 45 tickets");
                c.Item().Text("February: 38 tickets");
                c.Item().Text("March: 52 tickets");
            });
        });
    }

    private void AddUserAssignments(ColumnDescriptor column)
    {
        column.Item().PaddingVertical(10).Element(container =>
        {
            container.Background(Colors.Grey.Lighten3).Padding(10).Column(c =>
            {
                c.Item().Text("User Assignments").Bold().FontSize(14);
                c.Item().PaddingTop(5).Text("Distribution of tickets across team members.");
                c.Item().PaddingTop(10).Text("John: 28 tickets");
                c.Item().Text("Sarah: 35 tickets");
                c.Item().Text("Mike: 19 tickets");
            });
        });
    }

    private void AddResolutionTimes(ColumnDescriptor column)
    {
        column.Item().PaddingVertical(10).Element(container =>
        {
            container.Background(Colors.Grey.Lighten3).Padding(10).Column(c =>
            {
                c.Item().Text("Resolution Times").Bold().FontSize(14);
                c.Item().PaddingTop(5).Text("Analysis of ticket resolution times.");
                c.Item().PaddingTop(10).Text("High Priority: 1.2 days (avg)");
                c.Item().Text("Medium Priority: 3.5 days (avg)");
                c.Item().Text("Low Priority: 5.8 days (avg)");
            });
        });
    }

    private void AddPriorityDistribution(ColumnDescriptor column)
    {
        column.Item().PaddingVertical(10).Element(container =>
        {
            container.Background(Colors.Grey.Lighten3).Padding(10).Column(c =>
            {
                c.Item().Text("Priority Distribution").Bold().FontSize(14);
                c.Item().PaddingTop(5).Text("Distribution of tickets by priority level.");
                c.Item().PaddingTop(10).Text("High: 35 tickets (14%)");
                c.Item().Text("Medium: 125 tickets (51%)");
                c.Item().Text("Low: 85 tickets (35%)");
            });
        });
    }

    private void AddDeadlineCompliance(ColumnDescriptor column)
    {
        column.Item().PaddingVertical(10).Element(container =>
        {
            container.Background(Colors.Grey.Lighten3).Padding(10).Column(c =>
            {
                c.Item().Text("Deadline Compliance").Bold().FontSize(14);
                c.Item().PaddingTop(5).Text("Analysis of SLA compliance and deadline adherence.");
                c.Item().PaddingTop(10).Text("Met SLA: 192 tickets (78%)");
                c.Item().Text("Missed SLA: 53 tickets (22%)");
                c.Item().Text("Average SLA Compliance: 78%");
            });
        });
    }

    private void AddRootCauseAnalysis(ColumnDescriptor column)
    {
        column.Item().PaddingVertical(10).Element(container =>
        {
            container.Background(Colors.Grey.Lighten3).Padding(10).Column(c =>
            {
                c.Item().Text("Root Cause Analysis").Bold().FontSize(14);
                c.Item().PaddingTop(5).Text("Breakdown of tickets by root cause categories.");
                c.Item().PaddingTop(10).Text("Software Bugs: 87 tickets (36%)");
                c.Item().Text("User Error: 65 tickets (27%)");
                c.Item().Text("Configuration Issues: 48 tickets (20%)");
                c.Item().Text("Hardware Problems: 45 tickets (18%)");
            });
        });
    }

    private void AddDetailedDataTables(ColumnDescriptor column)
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

    private void AddDataRow(TableDescriptor table, string id, string title, string status, string assignee)
    {
        table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Medium).Padding(5).Text(id);
        table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Medium).Padding(5).Text(title);
        table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Medium).Padding(5).Text(status);
        table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Medium).Padding(5).Text(assignee);
    }
}