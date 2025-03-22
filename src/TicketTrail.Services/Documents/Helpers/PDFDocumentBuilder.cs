using System;
using System.Linq;
using System.Threading.Tasks;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using ScottPlot;
using TicketTrail.Common;
using TicketTrail.Services.Common.Models.Filtering;
using TicketTrail.Services.Documents.Models;
using Colors = QuestPDF.Helpers.Colors;

namespace TicketTrail.Services.Documents.Helpers;

public class PDFDocumentBuilder
{
    private static SvgImage? waveBottom;
    private static SvgImage? waveTop;
    private static SvgImage? ticketsOpen;
    private static SvgImage? ticketsClosed;
    private static SvgImage? incidentsOpened;
    private static SvgImage? incidentsClosed;
    private static SvgImage? taskLevel;
    private static SvgImage? status;
    private static SvgImage? assignedUsers;
    private static SvgImage? calendar;
    private static SvgImage? check;
    private static SvgImage? nocheck;
    private static SvgImage? marked;
    private static SvgImage? incidentName;

    public PDFDocumentBuilder()
    {
        waveBottom = SvgImage.FromFile("PDFAssets/SVGs/wave-bottom.svg");
        waveTop = SvgImage.FromFile("PDFAssets/SVGs/wave-top.svg");
        ticketsOpen = SvgImage.FromFile("PDFAssets/SVGs/icons/tickets-open.svg");
        ticketsClosed = SvgImage.FromFile("PDFAssets/SVGs/icons/tickets-closed.svg");
        incidentsOpened = SvgImage.FromFile("PDFAssets/SVGs/icons/incidents-open.svg");
        incidentsClosed = SvgImage.FromFile("PDFAssets/SVGs/icons/incidents-closed.svg");
        taskLevel = SvgImage.FromFile("PDFAssets/SVGs/icons/taskLevel.svg");
        status = SvgImage.FromFile("PDFAssets/SVGs/icons/status.svg");
        assignedUsers = SvgImage.FromFile("PDFAssets/SVGs/icons/assigned-users.svg");
        calendar = SvgImage.FromFile("PDFAssets/SVGs/icons/calendar.svg");
        check = SvgImage.FromFile("PDFAssets/SVGs/icons/check.svg");
        nocheck = SvgImage.FromFile("PDFAssets/SVGs/icons/nocheck.svg");
        marked = SvgImage.FromFile("PDFAssets/SVGs/icons/marked.svg");
        incidentName = SvgImage.FromFile("PDFAssets/SVGs/icons/incident.svg");
    }

    public void CreateContentPage(IDocumentContainer container, ReportGenerationOptionsModel model, PDFSectionBuilder sectionBuilder)
    {
        container.Page(page =>
        {
            page.Content()
                .Column(c =>
                {
                    if (model.IncludeProjectSummary)
                    {
                        sectionBuilder.AddProjectSummary(c);
                    }

                    if (model.IncludeIncidentAnalytics)
                    {
                        sectionBuilder.AddIncidentAnalytics(c);
                    }

                    if (model.IncludeTicketMetrics)
                    {
                        sectionBuilder.AddTicketMetrics(c);
                    }

                    if (model.IncludeMonthlyTrends)
                    {
                        sectionBuilder.AddMonthlyTrends(c);
                    }

                    if (model.IncludeUserAssignments)
                    {
                        sectionBuilder.AddUserAssignments(c);
                    }

                    if (model.IncludeResolutionTimes)
                    {
                        sectionBuilder.AddResolutionTimes(c);
                    }

                    if (model.IncludePriorityDistribution)
                    {
                        sectionBuilder.AddPriorityDistribution(c);
                    }

                    if (model.IncludeDeadlineCompliance)
                    {
                        sectionBuilder.AddDeadlineCompliance(c);
                    }

                    if (model.IncludeRootCauseAnalysis)
                    {
                        sectionBuilder.AddRootCauseAnalysis(c);
                    }

                    if (model.IncludeDetailedDataTables)
                    {
                        sectionBuilder.AddDetailedDataTables(c);
                    }
                });
        });
    }

    public async Task<Document> CreateSingleSectionDocument<TEntity>(ReportFilterModel filter, IQueryable<TEntity> query, string? type = null)
        where TEntity : class
    {
        return Document.Create(container =>
        {
            this.CreateLandingPage(container);
            container.Page(async void (page) =>
            {
                page.Size(PageSizes.A4);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(20));

                page.MarginLeft(0);
                page.MarginRight(0);
                page.MarginTop(0);
                page.MarginBottom(0);

                page.Header()
                .AlignCenter()
                .Column(column =>
                {
                    column.Item().Svg(waveTop!);
                });

                if (type == null)
                {
                    if (filter.EntityType == Filtering.Incidents && query is IQueryable<TicketTrail.Data.Incident> incidents)
                    {
                        await this.CreateIncidentCard(page, incidents);
                    }
                    else if (filter.EntityType == Filtering.Tickets && query is IQueryable<TicketTrail.Data.Ticket> tickets)
                    {
                        await this.CreateTicketCard(page, tickets);
                    }
                    else if (query is IQueryable<TicketTrail.Data.Project> projects)
                    {
                        await this.CreateProjectCard(page, filter, projects);
                    }
                    else
                    {
                        throw new InvalidOperationException("Unsupported entity type.");
                    }
                }
                else
                {
                    if (filter.EntityType == Filtering.Incidents && query is IQueryable<TicketTrail.Data.Incident> incidents)
                    {
                        await this.CreateIncidentBySeverity(page, incidents);
                    }
                    else if (filter.EntityType == Filtering.Tickets && query is IQueryable<TicketTrail.Data.Ticket> tickets)
                    {
                        await this.CreateTicketByStatus(page, tickets);
                    }
                }

                page.Footer()
                .AlignBottom()
                .Column(column =>
                {
                    column.Item().PaddingLeft(20).PaddingBottom(10).Row(async void (row) =>
                    {
                        if (type == null)
                        {
                            if (filter.EntityType == Filtering.Incidents && query is IQueryable<TicketTrail.Data.Incident>)
                            {
                                await this.IncidentCardFooter(row);
                            }
                            else if (filter.EntityType == Filtering.Tickets && query is IQueryable<TicketTrail.Data.Ticket>)
                            {
                                await this.TicketCardFooter(row);
                            }
                            else if (query is IQueryable<TicketTrail.Data.Project>)
                            {
                                await this.ProjectCardFooter(row, filter);
                            }
                        }

                        row.RelativeItem().AlignRight().Column(col =>
                        {
                            col.Item().PaddingRight(15)
                            .Text(text =>
                            {
                                text.CurrentPageNumber().Format(FormatWithLeadingZeros)
                                    .FontSize(20)
                                    .FontColor(Colors.Black)
                                    .FontFamily("Helvetica");
                            });
                        });
                    });

                    column.Item().Svg(waveBottom!);
                });
            });
        });
    }

    public void CreateLandingPage(IDocumentContainer container)
    {
        container.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.PageColor("#69B1FF");
            page.DefaultTextStyle(x => x.FontSize(20));

            page.MarginLeft(0);
            page.MarginRight(0);
            page.MarginTop(0);
            page.MarginBottom(0);

            page.Content()
                .PaddingLeft(50)
                .PaddingTop(50)
                .Column(column =>
                {
                    column.Item().Row(row =>
                    {
                        row.RelativeItem().Text("TicketTrail")
                            .FontSize(72)
                            .FontColor(Colors.White)
                            .FontFamily("Helvetica");

                        row.ConstantItem(50).Text("01")
                            .FontSize(32)
                            .FontColor(Colors.White)
                            .FontFamily("Helvetica");
                    });

                    column.Item().Text("Проекти (Отчет)")
                        .FontSize(36)
                        .FontColor(Colors.White)
                        .FontFamily("Helvetica Light");
                });

            page.Footer()
            .AlignBottom()
            .PaddingBottom(-30)
            .Column(column =>
            {
                column.Item().PaddingBottom(-50)
                    .Text("25\u202F2025\u202F202")
                    .FontSize(112)
                    .FontColor(Colors.Transparent)
                    .FontFamily("Helvetica");

                column.Item()
                    .Text("025\u202F2025\u202F20")
                    .FontSize(112)
                    .FontColor(Colors.Transparent)
                    .FontFamily("Helvetica");
            });
        });
    }

    private static string FormatWithLeadingZeros(int? pageNumber)
    {
        const int expectedLength = 2;
        pageNumber ??= 1;
        return pageNumber.Value.ToString($"D{expectedLength}");
    }

    private async Task CreateProjectCard<TEntity>(PageDescriptor page, ReportFilterModel filter, IQueryable<TEntity> projects)
        where TEntity : Data.Project
    {
        page.Content()
        .PaddingLeft(45)
        .PaddingBottom(10)
        .PaddingRight(45)
        .PaddingTop(25)
        .Column(column =>
        {
            column.Item().Text("Проекти").Bold()
                .FontSize(42)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica");

            column.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.ConstantColumn(45);
                    columns.RelativeColumn();
                    if (filter.EntityType != Filtering.Incidents)
                    {
                        columns.ConstantColumn(45);
                        columns.ConstantColumn(45);
                    }

                    if (filter.EntityType != Filtering.Tickets)
                    {
                        columns.ConstantColumn(45);
                        columns.ConstantColumn(45);
                    }
                });

                table.Header(header =>
                {
                    header.Cell().BorderBottom(2).AlignRight().Padding(8).Text("#");
                    header.Cell().BorderBottom(2).Padding(8).Text("Име");

                    if (filter.EntityType != Filtering.Incidents)
                    {
                        header.Cell().BorderBottom(2).Padding(8).AlignRight().Width(20).Svg(ticketsOpen!);
                        header.Cell().BorderBottom(2).Padding(8).AlignRight().Width(20).Svg(ticketsClosed!);
                    }

                    if (filter.EntityType != Filtering.Tickets)
                    {
                        header.Cell().BorderBottom(2).Padding(8).AlignRight().Width(20).Svg(incidentsOpened!);
                        header.Cell().BorderBottom(2).Padding(8).AlignRight().Width(20).Svg(incidentsClosed!);
                    }
                });

                var counter = 1;
                foreach (var project in projects)
                {
                    table.Cell().AlignRight().Padding(8).Text($"{counter}");
                    table.Cell().ShowEntire().Padding(8).Text(project.Name);
                    if (filter.EntityType != Filtering.Incidents)
                    {
                        table.Cell().Padding(8).AlignCenter()
                            .Text(filter.Status != TicketTrail.Common.Ticket.ClosedText
                                ? $"{project.Tickets.Count(t => t.Status != TicketTrail.Common.Ticket.ClosedText)}"
                                : $"{project.Tickets.Count(t => t.Status != TicketTrail.Common.Ticket.ClosedText)}");

                        table.Cell().Padding(8).AlignCenter()
                            .Text(filter.Status == TicketTrail.Common.Ticket.ClosedText
                                ? $"{project.Tickets.Count(t => t.Status == TicketTrail.Common.Ticket.ClosedText)}"
                                : $"{project.Tickets.Count(t => t.Status == TicketTrail.Common.Ticket.ClosedText)}");
                    }

                    if (filter.EntityType != Filtering.Tickets)
                    {
                        table.Cell().Padding(8).AlignCenter()
                            .Text(filter.Status != TicketTrail.Common.Ticket.ClosedText
                                ? $"{project.Incidents.Count(i => i.Status != TicketTrail.Common.Incident.ClosedText)}"
                                : $"{project.Incidents.Count(i => i.Status != TicketTrail.Common.Incident.ClosedText)}");

                        table.Cell().Padding(8).AlignCenter()
                            .Text(filter.Status == TicketTrail.Common.Ticket.ClosedText
                                ? $"{project.Incidents.Count(i => i.Status == TicketTrail.Common.Incident.ClosedText)}"
                                : $"{project.Incidents.Count(i => i.Status == TicketTrail.Common.Incident.ClosedText)}");
                    }

                    counter++;
                }
            });
        });
    }

    private async Task CreateTicketCard<TEntity>(PageDescriptor page, IQueryable<TEntity> tickets)
        where TEntity : Data.Ticket
    {
        page.Content()
         .PaddingLeft(45)
        .PaddingBottom(10)
        .PaddingRight(45)
        .PaddingTop(25)
        .Column(column =>
        {
            column.Item().Text("Задачи").Bold()
                .FontSize(42)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica");

            column.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.ConstantColumn(40);
                    columns.RelativeColumn(8);
                    columns.RelativeColumn(3);
                    columns.RelativeColumn(2);
                    columns.RelativeColumn(2);
                    columns.RelativeColumn(2);
                    columns.RelativeColumn(3);
                });

                table.Header(header =>
            {
                header.Cell().BorderBottom(2).AlignRight().Padding(12).PaddingBottom(0).Text("#").FontSize(12);
                header.Cell().BorderBottom(2).PaddingTop(12).PaddingBottom(0).Text("Заглавие").FontSize(12);

                header.Cell().BorderBottom(2).Padding(8).Row(row =>
                {
                    row.RelativeItem().AlignCenter().AlignMiddle().Width(20).Svg(incidentName!);
                });

                header.Cell().BorderBottom(2).Padding(8).Row(row =>
                {
                    row.RelativeItem().AlignCenter().AlignMiddle().Width(20).Svg(taskLevel!);
                });

                header.Cell().BorderBottom(2).Padding(8).Row(row =>
                {
                    row.RelativeItem().AlignCenter().AlignMiddle().Width(20).Svg(status!);
                });

                header.Cell().BorderBottom(2).Padding(8).Row(row =>
                {
                    row.RelativeItem().AlignCenter().AlignMiddle().Width(20).Svg(marked!);
                });

                header.Cell().BorderBottom(2).Padding(8).Row(row =>
                {
                    row.RelativeItem().AlignCenter().AlignMiddle().Width(20).Svg(calendar!);
                });
            });

                var counter = 1;
                foreach (var ticket in tickets)
                {
                    table.Cell().Padding(8).AlignRight().Text($"{counter}");
                    table.Cell().MinHeight(30).Element(cell =>
                    {
                        cell.AlignMiddle().Text(text =>
                        {
                            text.Span(ticket.Title).FontSize(9);
                        });
                    });
                    table.Cell().AlignCenter().AlignMiddle().Text(ticket.Incident!.Title).FontSize(9);
                    table.Cell().AlignCenter().AlignMiddle().Text(ticket.Priority).FontSize(9);
                    table.Cell().AlignCenter().AlignMiddle().Text(ticket.Status).FontSize(9);
                    table.Cell().AlignCenter().AlignMiddle().Width(15).Svg((ticket.MarkForReview ? check : nocheck)!);
                    table.Cell().AlignCenter().AlignMiddle().Text(ticket.DueTo.ToString("dd.MM.yyyy")).FontSize(9);
                    counter++;
                }
            });
        });
    }

    private async Task CreateIncidentCard<TEntity>(PageDescriptor page, IQueryable<TEntity> incidents)
        where TEntity : Data.Incident
    {
        page.Content()
        .PaddingLeft(45)
        .PaddingBottom(10)
        .PaddingRight(45)
        .PaddingTop(25)
        .Column(column =>
        {
            column.Item().Text("Проблеми").Bold()
                .FontSize(42)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica");

            column.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.ConstantColumn(40);
                    columns.ConstantColumn(150);
                    columns.ConstantColumn(50);
                    columns.ConstantColumn(50);
                    columns.ConstantColumn(80);
                    columns.ConstantColumn(80);
                    columns.ConstantColumn(50);
                });

                table.Header(header =>
                {
                    header.Cell().BorderBottom(2).AlignRight().Padding(8).Text("#").FontSize(12);
                    header.Cell().BorderBottom(2).Padding(8).Text("Заглавие").FontSize(12);

                    header.Cell().BorderBottom(2).Padding(8).Row(row =>
                    {
                        row.RelativeItem().AlignCenter().AlignMiddle().Width(20).Svg(ticketsOpen!);
                    });

                    header.Cell().BorderBottom(2).Padding(8).Row(row =>
                    {
                        row.RelativeItem().AlignCenter().AlignMiddle().Width(20).Svg(ticketsClosed!);
                    });

                    header.Cell().BorderBottom(2).Padding(8).Row(row =>
                    {
                        row.RelativeItem().AlignCenter().AlignMiddle().Width(20).Svg(taskLevel!);
                    });

                    header.Cell().BorderBottom(2).Padding(8).Row(row =>
                    {
                        row.RelativeItem().AlignCenter().AlignMiddle().Width(20).Svg(status!);
                    });

                    header.Cell().BorderBottom(2).Padding(8).Row(row =>
                    {
                        row.RelativeItem().AlignCenter().AlignMiddle().Width(20).Svg(assignedUsers!);
                    });
                });

                var counter = 1;
                foreach (var incident in incidents)
                {
                    table.Cell().Padding(8).AlignRight().Text($"{counter}");
                    table.Cell().Padding(8).MinHeight(25).Element(cell =>
                    {
                        cell.AlignMiddle().Text(text =>
                        {
                            text.Span(incident.Title).FontSize(10);
                        });
                    });
                    table.Cell().Padding(8).AlignCenter().AlignMiddle().Text($"{incident.Tickets.Count(i => i.Status == TicketTrail.Common.Incident.ClosedText)}").FontSize(12);
                    table.Cell().Padding(8).AlignCenter().AlignMiddle().Text($"{incident.Tickets.Count(i => i.Status != TicketTrail.Common.Incident.ClosedText)}").FontSize(12);
                    table.Cell().Padding(8).AlignCenter().AlignMiddle().Text(incident.Severity).FontSize(12);
                    table.Cell().Padding(8).AlignCenter().AlignMiddle().Text(incident.Status).FontSize(12);
                    table.Cell().Padding(8).AlignCenter().AlignMiddle().Text($"{incident.AssignedUsers.Count()}").FontSize(12);
                    counter++;
                }
            });
        });
    }

    private async Task CreateIncidentBySeverity(PageDescriptor page, IQueryable<Data.Incident> incidents)
    {
        var lowIncidents = 0;
        var mediumIncidents = 0;
        var criticalIncidents = 0;
        var resolvedIncidents = 0;

        foreach (var incident in incidents)
        {
            if (incident.Severity == TicketTrail.Common.Incident.LowText && incident.Resolution == null)
            {
                lowIncidents++;
            }
            else if (incident.Severity == TicketTrail.Common.Incident.MediumText && incident.Resolution == null)
            {
                mediumIncidents++;
            }
            else if (incident.Severity == TicketTrail.Common.Incident.CriticalText && incident.Resolution == null)
            {
                criticalIncidents++;
            }
            else if (incident.Resolution != null)
            {
                resolvedIncidents++;
            }
        }

        page.Content()
        .PaddingLeft(45)
        .PaddingRight(45)
        .PaddingTop(25)
        .PaddingBottom(50)
        .Column(column =>
        {
            column.Item().Text("Графа на Сериозност").Bold()
                .FontSize(42)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica");

            column.Item().PaddingTop(10).Row(row =>
            {
                row.RelativeItem().Column(c =>
                {
                    c.Item().AlignCenter().Text($"{lowIncidents}")
                        .FontSize(36)
                        .FontColor("#5ECBCD")
                        .Bold();
                    c.Item().AlignCenter().Text("ниски")
                        .FontSize(14)
                        .FontColor("#5ECBCD");
                    c.Item().AlignCenter().Text("проблеми")
                        .FontSize(14)
                        .FontColor("#5ECBCD");
                });

                row.RelativeItem().Column(c =>
                {
                    c.Item().AlignCenter().Text($"{mediumIncidents}")
                        .FontSize(36)
                        .FontColor("#F2A354")
                        .Bold();
                    c.Item().AlignCenter().Text("средни")
                        .FontSize(14)
                        .FontColor("#F2A354");
                    c.Item().AlignCenter().Text("проблеми")
                        .FontSize(14)
                        .FontColor("#F2A354");
                });

                row.RelativeItem().Column(c =>
                {
                    c.Item().AlignCenter().Text($"{criticalIncidents}")
                        .FontSize(36)
                        .FontColor("#F47C7C")
                        .Bold();
                    c.Item().AlignCenter().Text("критични")
                        .FontSize(14)
                        .FontColor("#F47C7C");
                    c.Item().AlignCenter().Text("проблеми")
                        .FontSize(14)
                        .FontColor("#F47C7C");
                });

                row.RelativeItem().Column(c =>
                {
                    c.Item().AlignCenter().Text($"{resolvedIncidents}")
                        .FontSize(36)
                        .FontColor("#4A9FF9")
                        .Bold();
                    c.Item().AlignCenter().Text("разрешени")
                        .FontSize(14)
                        .FontColor("#4A9FF9");
                    c.Item().AlignCenter().Text("проблеми")
                        .FontSize(14)
                        .FontColor("#4A9FF9");
                });
            });

            column.Item()
                .AspectRatio(1.22f)
                .Svg(size =>
                {
                    Plot plot = new();

                    var slices = new PieSlice[]
                    {
                        new() { Value = lowIncidents, FillColor = new ScottPlot.Color("#5ECBCD") },
                        new() { Value = mediumIncidents, FillColor = new ScottPlot.Color("#F2A354") },
                        new() { Value = criticalIncidents, FillColor = new ScottPlot.Color("#F47C7C") },
                        new() { Value = resolvedIncidents, FillColor = new ScottPlot.Color("#4A9FF9") },
                    };

                    var pie = plot.Add.Pie(slices);
                    pie.SliceLabelDistance = 0.5;
                    pie.LineColor = ScottPlot.Colors.White;
                    pie.LineWidth = 3;

                    plot.Axes.Frameless();
                    plot.HideGrid();
                    return plot.GetSvgXml((int)(size.Width * 1.5), (int)(size.Height * 1.5));
                });

            column.Item()
                .AlignCenter()
                .Text("Фиг. 1: Разпределение на проблеми по сериозност")
                .FontSize(16);
        });
    }

    private async Task CreateTicketByStatus(PageDescriptor page, IQueryable<Data.Ticket> tickets)
    {
        var finishedTickets = 0;
        var inProgressTickets = 0;
        var overDueTickets = 0;

        foreach (var ticket in tickets)
        {
            if (ticket.Status == TicketTrail.Common.Incident.ClosedText)
            {
                finishedTickets++;
            }
            else if (ticket.Status == TicketTrail.Common.Incident.InProgressText && ticket.DueTo > DateTime.Now)
            {
                inProgressTickets++;
            }
            else if (ticket.DueTo < DateTime.Now && ticket.Status != TicketTrail.Common.Ticket.ClosedText)
            {
                overDueTickets++;
            }
        }

        page.Content()
        .PaddingLeft(45)
        .PaddingRight(45)
        .PaddingTop(25)
        .PaddingBottom(50)
        .Column(column =>
        {
            column.Item().Text("Графа на Статус").Bold()
                .FontSize(42)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica");

            column.Item().PaddingTop(10).Row(row =>
            {
                row.RelativeItem().Column(c =>
                {
                    c.Item().AlignCenter().Text($"{finishedTickets}")
                        .FontSize(36)
                        .FontColor("#4BC0C0")
                        .Bold();
                    c.Item().AlignCenter().Text("завършени")
                        .FontSize(14)
                        .FontColor("#4BC0C0");
                    c.Item().AlignCenter().Text("задачи")
                        .FontSize(14)
                        .FontColor("#4BC0C0");
                });

                row.RelativeItem().Column(c =>
                {
                    c.Item().AlignCenter().Text($"{inProgressTickets}")
                        .FontSize(36)
                        .FontColor("#F2A354")
                        .Bold();
                    c.Item().AlignCenter().Text("задачи")
                        .FontSize(14)
                        .FontColor("#F2A354");
                    c.Item().AlignCenter().Text("в прогрес")
                        .FontSize(14)
                        .FontColor("#F2A354");
                });

                row.RelativeItem().Column(c =>
                {
                    c.Item().AlignCenter().Text($"{overDueTickets}")
                        .FontSize(36)
                        .FontColor("#F47C7C")
                        .Bold();
                    c.Item().AlignCenter().Text("просрочени")
                        .FontSize(14)
                        .FontColor("#F47C7C");
                    c.Item().AlignCenter().Text("задачи")
                        .FontSize(14)
                        .FontColor("#F47C7C");
                });
            });

            column.Item()
                .AspectRatio(1.22f)
                .Svg(size =>
                {
                    Plot plot = new();

                    var slices = new PieSlice[]
                    {
                        new() { Value = finishedTickets, FillColor = new ScottPlot.Color("#4BC0C0") },
                        new() { Value = inProgressTickets, FillColor = new ScottPlot.Color("#F2A354") },
                        new() { Value = overDueTickets, FillColor = new ScottPlot.Color("#F47C7C") },
                    };

                    var pie = plot.Add.Pie(slices);
                    pie.DonutFraction = 0.5;
                    pie.SliceLabelDistance = 0.5;
                    pie.LineColor = ScottPlot.Colors.White;
                    pie.LineWidth = 3;

                    plot.Axes.Frameless();
                    plot.HideGrid();
                    return plot.GetSvgXml((int)(size.Width * 1.5), (int)(size.Height * 1.5));
                });

            column.Item()
                .AlignCenter()
                .Text("Фиг. 1: Разпределение на задачи по статус")
                .FontSize(16);
        });
    }

    private async Task ProjectCardFooter(RowDescriptor row, ReportFilterModel filter)
    {
        if (filter.EntityType != Filtering.Incidents)
        {
            row.AutoItem().PaddingRight(20).Column(col =>
            {
                col.Item().Width(16).Svg(ticketsOpen!);
                col.Item().Text("Недовършени\nзадачи")
                    .FontSize(12)
                    .FontColor(Colors.Black)
                    .FontFamily("Helvetica Light");
            });

            row.AutoItem().PaddingRight(20).Column(col =>
            {
                col.Item().Width(16).Svg(ticketsClosed!);
                col.Item().Text("Завършени\nзадачи")
                    .FontSize(12)
                    .FontColor(Colors.Black)
                    .FontFamily("Helvetica Light");
            });
        }

        if (filter.EntityType != Filtering.Tickets)
        {
            row.AutoItem().PaddingRight(20).Column(col =>
            {
                col.Item().Width(16).Svg(incidentsOpened!);
                col.Item().Text("Недовършени\nпроблеми")
                    .FontSize(12)
                    .FontColor(Colors.Black)
                    .FontFamily("Helvetica Light");
            });

            row.AutoItem().Column(col =>
            {
                col.Item().Width(16).Svg(incidentsClosed!);
                col.Item().Text("Завършени\nпроблеми")
                    .FontSize(12)
                    .FontColor(Colors.Black)
                    .FontFamily("Helvetica Light");
            });
        }
    }

    private async Task IncidentCardFooter(RowDescriptor row)
    {
        row.AutoItem().PaddingRight(20).Column(col =>
        {
            col.Item().Width(16).Svg(ticketsOpen!);
            col.Item().Text("Недовършени\nзадачи")
                .FontSize(12)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica Light");
        });

        row.AutoItem().PaddingRight(20).Column(col =>
        {
            col.Item().Width(16).Svg(ticketsClosed!);
            col.Item().Text("Завършени\nзадачи")
                .FontSize(12)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica Light");
        });

        row.AutoItem().PaddingRight(20).Column(col =>
        {
            col.Item().Width(16).Svg(taskLevel!);
            col.Item().Text("Сериозност")
                .FontSize(12)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica Light");
        });

        row.AutoItem().PaddingRight(20).Column(col =>
        {
            col.Item().Width(16).Svg(status!);
            col.Item().Text("Статус")
                .FontSize(12)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica Light");
        });

        row.AutoItem().PaddingRight(20).Column(col =>
        {
            col.Item().Width(16).Svg(assignedUsers!);
            col.Item().Text("Брой назначени\nпотребители")
                .FontSize(12)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica Light");
        });
    }

    private async Task TicketCardFooter(RowDescriptor row)
    {
        row.AutoItem().PaddingRight(20).Column(col =>
        {
            col.Item().Width(16).Svg(incidentName!);
            col.Item().Text("Име на\nпроблема")
                .FontSize(12)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica Light");
        });

        row.AutoItem().PaddingRight(20).Column(col =>
        {
            col.Item().Width(16).Svg(taskLevel!);
            col.Item().Text("Приоритет")
                .FontSize(12)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica Light");
        });

        row.AutoItem().PaddingRight(20).Column(col =>
        {
            col.Item().Width(16).Svg(status!);
            col.Item().Text("Статус")
                .FontSize(12)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica Light");
        });

        row.AutoItem().PaddingRight(20).Column(col =>
        {
            col.Item().Width(16).Svg(marked!);
            col.Item().Text("Маркиран за\nпреглед")
                .FontSize(12)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica Light");
        });

        row.AutoItem().PaddingRight(20).Column(col =>
        {
            col.Item().Width(16).Svg(calendar!);
            col.Item().Text("Краен\nсрок")
                .FontSize(12)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica Light");
        });
    }
}