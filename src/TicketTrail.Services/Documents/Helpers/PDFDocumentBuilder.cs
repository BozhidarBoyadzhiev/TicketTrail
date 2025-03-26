using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using ScottPlot;
using TicketTrail.Common;
using TicketTrail.Services.Common.Models.Filtering;
using TicketTrail.Services.Documents.Helpers.Models;
using TicketTrail.Services.Documents.Models;
using Colors = QuestPDF.Helpers.Colors;

namespace TicketTrail.Services.Documents.Helpers;

public class PDFDocumentBuilder
{
    private readonly SvgImage waveBottom;
    private readonly SvgImage waveTop;
    private readonly SvgImage ticketsOpen;
    private readonly SvgImage ticketsClosed;
    private readonly SvgImage incidentsOpened;
    private readonly SvgImage incidentsClosed;
    private readonly SvgImage taskLevel;
    private readonly SvgImage status;
    private readonly SvgImage assignedUsers;
    private readonly SvgImage calendar;
    private readonly SvgImage check;
    private readonly SvgImage nocheck;
    private readonly SvgImage marked;
    private readonly SvgImage incidentName;
    private readonly SvgImage blueColor;
    private readonly SvgImage redColor;
    private readonly SvgImage greenColor;
    private readonly SvgImage grayColor;
    private readonly SvgImage orangeColor;
    private readonly SvgImage projectsCount;
    private readonly SvgImage incidentsCount;
    private readonly SvgImage ticketsCount;
    private readonly SvgImage allTasksCount;
    private readonly SvgImage whiteTaskLevel;
    private readonly SvgImage whiteStatus;

    public PDFDocumentBuilder()
    {
        this.waveBottom = SvgImage.FromFile("PDFAssets/SVGs/wave-bottom.svg");
        this.waveTop = SvgImage.FromFile("PDFAssets/SVGs/wave-top.svg");
        this.ticketsOpen = SvgImage.FromFile("PDFAssets/SVGs/icons/tickets-open.svg");
        this.ticketsClosed = SvgImage.FromFile("PDFAssets/SVGs/icons/tickets-closed.svg");
        this.incidentsOpened = SvgImage.FromFile("PDFAssets/SVGs/icons/incidents-open.svg");
        this.incidentsClosed = SvgImage.FromFile("PDFAssets/SVGs/icons/incidents-closed.svg");
        this.taskLevel = SvgImage.FromFile("PDFAssets/SVGs/icons/taskLevel.svg");
        this.status = SvgImage.FromFile("PDFAssets/SVGs/icons/status.svg");
        this.assignedUsers = SvgImage.FromFile("PDFAssets/SVGs/icons/assigned-users.svg");
        this.calendar = SvgImage.FromFile("PDFAssets/SVGs/icons/calendar.svg");
        this.check = SvgImage.FromFile("PDFAssets/SVGs/icons/check.svg");
        this.nocheck = SvgImage.FromFile("PDFAssets/SVGs/icons/nocheck.svg");
        this.marked = SvgImage.FromFile("PDFAssets/SVGs/icons/marked.svg");
        this.incidentName = SvgImage.FromFile("PDFAssets/SVGs/icons/incident.svg");
        this.blueColor = SvgImage.FromFile("PDFAssets/SVGs/icons/blue-color.svg");
        this.redColor = SvgImage.FromFile("PDFAssets/SVGs/icons/red-color.svg");
        this.greenColor = SvgImage.FromFile("PDFAssets/SVGs/icons/green-color.svg");
        this.grayColor = SvgImage.FromFile("PDFAssets/SVGs/icons/gray-color.svg");
        this.orangeColor = SvgImage.FromFile("PDFAssets/SVGs/icons/orange-color.svg");
        this.projectsCount = SvgImage.FromFile("PDFAssets/SVGs/icons/projects-count.svg");
        this.incidentsCount = SvgImage.FromFile("PDFAssets/SVGs/icons//incidents-count.svg");
        this.ticketsCount = SvgImage.FromFile("PDFAssets/SVGs/icons/tickets-count.svg");
        this.allTasksCount = SvgImage.FromFile("PDFAssets/SVGs/icons/all-tasks-count.svg");
        this.whiteTaskLevel = SvgImage.FromFile("PDFAssets/SVGs/icons/white-taskLevel.svg");
        this.whiteStatus = SvgImage.FromFile("PDFAssets/SVGs/icons/white-status.svg");
    }

    public async Task CreateContentPage(
        IDocumentContainer container,
        ReportGenerationOptionsModel model,
        PDFSectionBuilder sectionBuilder,
        List<Data.Project> projects,
        List<Data.Incident> incidents,
        List<Data.Ticket> tickets,
        List<YearlyReportDataModel> yearlyData)
    {
        if (model.IncludeProjectSummary)
        {
            container.Page(page =>
            {
                _ = this.ConfigurePage(page);
                page.Content().PaddingLeft(45).PaddingRight(45).PaddingTop(25).PaddingBottom(50)
                    .Column(c => _ = sectionBuilder.AddProjectSummary(c, projects, this.incidentName));
                _ = this.AddProjectSummaryFooter(page, sectionBuilder);
            });
        }

        if (model.IncludeMonthlyTrends)
        {
            container.Page(page =>
            {
                _ = this.ConfigurePage(page);
                page.Content().PaddingLeft(45).PaddingRight(45).PaddingTop(25).PaddingBottom(50)
                    .Column(c => _ = sectionBuilder.AddMonthlyTrends(c, yearlyData));
                _ = this.AddMonthlyTrendsFooter(page);
            });
        }

        if (model.IncludeUserAssignments)
        {
            container.Page(page =>
            {
                List<UserStatModel> userStats = sectionBuilder.GetUserAssignmentStatsAsync(projects, incidents, tickets).Result;
                _ = this.ConfigurePage(page);
                page.Content().PaddingLeft(45).PaddingRight(45).PaddingTop(25).PaddingBottom(50)
                    .Column(c => _ = sectionBuilder.AddUserAssignments(c, userStats, this.projectsCount, this.incidentsCount, this.ticketsCount, this.allTasksCount));
                _ = this.AddUserAssignmentsFooter(page, sectionBuilder);
            });
        }

        if (model.IncludeAnalyzeIncidents)
        {
            container.Page(page =>
            {
                _ = this.ConfigurePage(page);
                page.Content().PaddingLeft(45).PaddingRight(45).PaddingTop(25).PaddingBottom(50).AlignCenter().AlignMiddle()
                    .Column(c => _ = sectionBuilder.AddAnalyzeIncidents(c, incidents, this.incidentName, this.whiteTaskLevel, this.whiteStatus));
                _ = this.AddResolutionTimesFooter(page, sectionBuilder);
            });
        }

        if (model.IncludePriorityDistribution)
        {
            container.Page(page =>
            {
                _ = this.ConfigurePage(page);
                page.Content().PaddingLeft(45).PaddingRight(45).PaddingTop(25).PaddingBottom(50)
                    .Column(c => _ = sectionBuilder.AddPriorityDistribution(c, tickets));
                _ = this.AddPriorityDistributionFooter(page, sectionBuilder);
            });
        }

        if (model.IncludeDeadlineCompliance)
        {
            container.Page(page =>
            {
                _ = this.ConfigurePage(page);
                page.Content().PaddingLeft(45).PaddingRight(45).PaddingTop(25).PaddingBottom(50)
                    .Column(c => _ = sectionBuilder.AddDeadlineCompliance(c, tickets));
                _ = this.AddDeadlineComplianceFooter(page, sectionBuilder);
            });
        }
    }

    public async Task<Document> CreateSingleSectionDocument<TEntity>(ReportFilterModel? filter = null, IQueryable<TEntity>? query = null, string? type = null, Task<MonthlyTrendModel>? monthlyTrend = null)
        where TEntity : class
    {
        return Document.Create(container =>
        {
            _ = this.CreateLandingPage(container);
            container.Page(page =>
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
                    column.Item().Svg(this.waveTop);
                });

                if (type == null)
                {
                    if (filter?.EntityType == Filtering.Incidents && query is IQueryable<TicketTrail.Data.Incident> incidents)
                    {
                        _ = this.CreateIncidentCard(page, incidents);
                    }
                    else if (filter?.EntityType == Filtering.Tickets && query is IQueryable<TicketTrail.Data.Ticket> tickets)
                    {
                        _ = this.CreateTicketCard(page, tickets);
                    }
                    else if (query is IQueryable<TicketTrail.Data.Project> projects)
                    {
                        _ = this.CreateProjectCard(page, filter!, projects);
                    }
                    else if (monthlyTrend != null)
                    {
                        _ = this.CreateLastSixthMonth(page, monthlyTrend);
                    }
                }
                else
                {
                    if (filter?.EntityType == Filtering.Incidents && query is IQueryable<TicketTrail.Data.Incident> incidents)
                    {
                        _ = this.CreateIncidentBySeverity(page, incidents);
                    }
                    else if (filter?.EntityType == Filtering.Tickets && query is IQueryable<TicketTrail.Data.Ticket> tickets)
                    {
                        _ = this.CreateTicketByStatus(page, tickets);
                    }
                }

                page.Footer()
                .AlignBottom()
                .Column(column =>
                {
                    column.Item().PaddingLeft(20).PaddingBottom(10).Row(row =>
                    {
                        if (type == null)
                        {
                            if (filter?.EntityType == Filtering.Incidents && query is IQueryable<TicketTrail.Data.Incident>)
                            {
                                _ = this.IncidentCardFooter(row);
                            }
                            else if (filter?.EntityType == Filtering.Tickets && query is IQueryable<TicketTrail.Data.Ticket>)
                            {
                                _ = this.TicketCardFooter(row);
                            }
                            else if (query is IQueryable<TicketTrail.Data.Project>)
                            {
                                _ = this.ProjectCardFooter(row, filter!);
                            }
                            else if (monthlyTrend != null)
                            {
                                _ = this.CreateLastSixthMonthFooter(row);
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

                    column.Item().Svg(this.waveBottom);
                });
            });
        });
    }

    public async Task CreateLandingPage(IDocumentContainer container)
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

                    column.Item().Text($"Отчет на {DateTime.Now.ToString(T.DateFormat)}")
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

    private static void ReturnLines(Plot plot, double[] positions, List<double[]> valuesList)
    {
        ScottPlot.Color[] colors =
        {
            new(0, 120, 212),
            new(240, 113, 133),
            new(104, 189, 191),
        };

        for (int i = 0; i < 3; i++)
        {
            var values = valuesList[i];
            var color = colors[i];

            var scatter = plot.Add.Scatter(positions, values);
            scatter.LineColor = color;
            scatter.LineWidth = 2;
            scatter.MarkerSize = 10;
            scatter.MarkerShape = MarkerShape.OpenCircle;
            scatter.MarkerLineWidth = 2;
            scatter.MarkerLineColor = color;

            var outline = plot.Add.Scatter(positions, values);
            outline.LineWidth = 0;
            outline.MarkerSize = 8;
            outline.MarkerShape = MarkerShape.FilledCircle;
            outline.MarkerFillColor = ScottPlot.Colors.White;
            outline.MarkerLineColor = color;
            outline.MarkerLineWidth = 2;
        }
    }

    private async Task AddProjectSummaryFooter(PageDescriptor page, PDFSectionBuilder sectionBuilder)
    {
        page.Footer().AlignBottom().Column(column =>
        {
            column.Item().PaddingLeft(20).PaddingBottom(10).Row(row =>
            {
                _ = sectionBuilder.AddProjectSummaryFooter(row);
                _ = this.AddPageNumber(row);
            });

            column.Item().Svg(this.waveBottom);
        });
    }

    private async Task AddMonthlyTrendsFooter(PageDescriptor page)
    {
        page.Footer().AlignBottom().Column(column =>
        {
            column.Item().PaddingLeft(20).PaddingBottom(10).Row(row =>
            {
                _ = this.AddPageNumber(row);
            });

            column.Item().Svg(this.waveBottom);
        });
    }

    private async Task AddUserAssignmentsFooter(PageDescriptor page, PDFSectionBuilder sectionBuilder)
    {
        page.Footer().AlignBottom().Column(column =>
        {
            column.Item().PaddingLeft(20).PaddingBottom(10).Row(row =>
            {
                _ = sectionBuilder.AddUserAssignmentsFooter(row, this.projectsCount, this.incidentsCount, this.ticketsCount, this.allTasksCount);
                _ = this.AddPageNumber(row);
            });

            column.Item().Svg(this.waveBottom);
        });
    }

    private async Task AddResolutionTimesFooter(PageDescriptor page, PDFSectionBuilder sectionBuilder)
    {
        page.Footer().AlignBottom().Column(column =>
        {
            column.Item().PaddingLeft(20).PaddingBottom(10).Row(row =>
            {
                _ = sectionBuilder.AddAnalyzeIncidentsFooter(row, this.incidentName, this.taskLevel, this.status);
                _ = this.AddPageNumber(row);
            });

            column.Item().Svg(this.waveBottom);
        });
    }

    private async Task AddPriorityDistributionFooter(PageDescriptor page, PDFSectionBuilder sectionBuilder)
    {
        page.Footer().AlignBottom().Column(column =>
        {
            column.Item().PaddingLeft(20).PaddingBottom(10).Row(row =>
            {
                _ = sectionBuilder.AddPriorityDistributionFooter(row, this.greenColor, this.orangeColor, this.redColor);
                _ = this.AddPageNumber(row);
            });

            column.Item().Svg(this.waveBottom);
        });
    }

    private async Task AddDeadlineComplianceFooter(PageDescriptor page, PDFSectionBuilder sectionBuilder)
    {
        page.Footer().AlignBottom().Column(column =>
        {
            column.Item().PaddingLeft(20).PaddingBottom(10).Row(row =>
            {
                _ = sectionBuilder.AddDeadlineComplianceFooter(row, this.greenColor, this.redColor, this.grayColor);
                _ = this.AddPageNumber(row);
            });

            column.Item().Svg(this.waveBottom);
        });
    }

    private async Task AddPageNumber(RowDescriptor row)
    {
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
    }

    private async Task CreateLastSixthMonthFooter(RowDescriptor row)
    {
        row.AutoItem().PaddingRight(20).Column(col =>
        {
            col.Item().Width(16).Svg(this.blueColor);
            col.Item().Text("Брой проекти\nна месец")
                .FontSize(12)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica Light");
        });

        row.AutoItem().PaddingRight(20).Column(col =>
        {
            col.Item().Width(16).Svg(this.redColor);
            col.Item().Text("Брой проблеми\nна месец")
                .FontSize(12)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica Light");
        });

        row.AutoItem().PaddingRight(20).Column(col =>
        {
            col.Item().Width(16).Svg(this.greenColor);
            col.Item().Text("Брой задачи\nна месец")
                .FontSize(12)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica Light");
        });
    }

    private async Task CreateLastSixthMonth(PageDescriptor page, Task<MonthlyTrendModel> monthlyTrendTask)
    {
        var monthlyTrend = await monthlyTrendTask;

        page.Content()
            .PaddingLeft(45)
            .PaddingRight(45)
            .PaddingTop(25)
            .PaddingBottom(50)
            .Column(column =>
            {
                column.Item().Text("Графа на последните 6 месеца").Bold()
                    .FontSize(30)
                    .FontColor(Colors.Black)
                    .FontFamily("Helvetica");

                column.Item().Column(chartColumn =>
                {
                    chartColumn.Item()
                        .PaddingTop(20)
                        .AspectRatio(1.2f)
                        .Svg(size =>
                        {
                            Plot plot = new();

                            int monthCount = Math.Min(monthlyTrend.Months?.Count ?? 0, 6);

                            double[] positions = Enumerable.Range(1, monthCount).Select(i => (double)i).ToArray();

                            List<double[]> valuesList = new List<double[]>();

                            if (monthlyTrend.NewProjects != null && monthlyTrend.NewProjects.Count > 0)
                            {
                                valuesList.Add(monthlyTrend.NewProjects.Take(monthCount).Select(v => (double)v).ToArray());
                            }

                            if (monthlyTrend.NewIncidents != null && monthlyTrend.NewIncidents.Count > 0)
                            {
                                valuesList.Add(monthlyTrend.NewIncidents.Take(monthCount).Select(v => (double)v).ToArray());
                            }

                            if (monthlyTrend.NewTickets != null && monthlyTrend.NewTickets.Count > 0)
                            {
                                valuesList.Add(monthlyTrend.NewTickets.Take(monthCount).Select(v => (double)v).ToArray());
                            }

                            ReturnLines(plot, positions, valuesList);

                            Tick[] ticks = monthlyTrend.Months?
                                .Take(monthCount)
                                .Select((month, index) => new Tick(index + 1, month))
                                .ToArray() ?? Array.Empty<Tick>();

                            plot.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.NumericManual(ticks);
                            plot.Axes.Bottom.MajorTickStyle.Length = 0;
                            plot.Axes.Bottom.TickLabelStyle.FontName = "Helvetica";
                            plot.Axes.Bottom.TickLabelStyle.FontSize = 12;
                            plot.Axes.Bottom.TickLabelStyle.OffsetY = 8;
                            plot.Axes.Right.IsVisible = false;
                            plot.Axes.Top.IsVisible = false;
                            plot.HideGrid();

                            return plot.GetSvgXml((int)size.Width, (int)size.Height);
                        });
                });

                column.Item()
                    .PaddingTop(10)
                    .AlignCenter()
                    .Text(
                        $"Фиг. 1: За период от {monthlyTrend.Months?.FirstOrDefault() ?? "януари"} до {monthlyTrend.Months?.LastOrDefault() ?? "юни"}")
                    .FontSize(16)
                    .FontColor(Colors.Black);
            });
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
                        header.Cell().BorderBottom(2).Padding(8).AlignRight().Width(20).Svg(this.ticketsOpen);
                        header.Cell().BorderBottom(2).Padding(8).AlignRight().Width(20).Svg(this.ticketsClosed);
                    }

                    if (filter.EntityType != Filtering.Tickets)
                    {
                        header.Cell().BorderBottom(2).Padding(8).AlignRight().Width(20).Svg(this.incidentsOpened);
                        header.Cell().BorderBottom(2).Padding(8).AlignRight().Width(20).Svg(this.incidentsClosed);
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
                    row.RelativeItem().AlignCenter().AlignMiddle().Width(20).Svg(this.incidentName);
                });

                header.Cell().BorderBottom(2).Padding(8).Row(row =>
                {
                    row.RelativeItem().AlignCenter().AlignMiddle().Width(20).Svg(this.taskLevel);
                });

                header.Cell().BorderBottom(2).Padding(8).Row(row =>
                {
                    row.RelativeItem().AlignCenter().AlignMiddle().Width(20).Svg(this.status);
                });

                header.Cell().BorderBottom(2).Padding(8).Row(row =>
                {
                    row.RelativeItem().AlignCenter().AlignMiddle().Width(20).Svg(this.marked);
                });

                header.Cell().BorderBottom(2).Padding(8).Row(row =>
                {
                    row.RelativeItem().AlignCenter().AlignMiddle().Width(20).Svg(this.calendar);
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
                    table.Cell().AlignCenter().AlignMiddle().Width(15).Svg(ticket.MarkForReview ? this.check : this.nocheck);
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
                        row.RelativeItem().AlignCenter().AlignMiddle().Width(20).Svg(this.ticketsOpen);
                    });

                    header.Cell().BorderBottom(2).Padding(8).Row(row =>
                    {
                        row.RelativeItem().AlignCenter().AlignMiddle().Width(20).Svg(this.ticketsClosed);
                    });

                    header.Cell().BorderBottom(2).Padding(8).Row(row =>
                    {
                        row.RelativeItem().AlignCenter().AlignMiddle().Width(20).Svg(this.taskLevel);
                    });

                    header.Cell().BorderBottom(2).Padding(8).Row(row =>
                    {
                        row.RelativeItem().AlignCenter().AlignMiddle().Width(20).Svg(this.status);
                    });

                    header.Cell().BorderBottom(2).Padding(8).Row(row =>
                    {
                        row.RelativeItem().AlignCenter().AlignMiddle().Width(20).Svg(this.assignedUsers);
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
                col.Item().Width(16).Svg(this.ticketsOpen);
                col.Item().Text("Недовършени\nзадачи")
                    .FontSize(12)
                    .FontColor(Colors.Black)
                    .FontFamily("Helvetica Light");
            });

            row.AutoItem().PaddingRight(20).Column(col =>
            {
                col.Item().Width(16).Svg(this.ticketsClosed);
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
                col.Item().Width(16).Svg(this.incidentsOpened);
                col.Item().Text("Недовършени\nпроблеми")
                    .FontSize(12)
                    .FontColor(Colors.Black)
                    .FontFamily("Helvetica Light");
            });

            row.AutoItem().Column(col =>
            {
                col.Item().Width(16).Svg(this.incidentsClosed);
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
            col.Item().Width(16).Svg(this.ticketsOpen);
            col.Item().Text("Недовършени\nзадачи")
                .FontSize(12)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica Light");
        });

        row.AutoItem().PaddingRight(20).Column(col =>
        {
            col.Item().Width(16).Svg(this.ticketsClosed);
            col.Item().Text("Завършени\nзадачи")
                .FontSize(12)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica Light");
        });

        row.AutoItem().PaddingRight(20).Column(col =>
        {
            col.Item().Width(16).Svg(this.taskLevel);
            col.Item().Text("Приоритет")
                .FontSize(12)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica Light");
        });

        row.AutoItem().PaddingRight(20).Column(col =>
        {
            col.Item().Width(16).Svg(this.status);
            col.Item().Text("Статус")
                .FontSize(12)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica Light");
        });

        row.AutoItem().PaddingRight(20).Column(col =>
        {
            col.Item().Width(16).Svg(this.assignedUsers);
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
            col.Item().Width(16).Svg(this.incidentName);
            col.Item().Text("Име на\nпроблема")
                .FontSize(12)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica Light");
        });

        row.AutoItem().PaddingRight(20).Column(col =>
        {
            col.Item().Width(16).Svg(this.taskLevel);
            col.Item().Text("Приоритет")
                .FontSize(12)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica Light");
        });

        row.AutoItem().PaddingRight(20).Column(col =>
        {
            col.Item().Width(16).Svg(this.status);
            col.Item().Text("Статус")
                .FontSize(12)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica Light");
        });

        row.AutoItem().PaddingRight(20).Column(col =>
        {
            col.Item().Width(16).Svg(this.marked);
            col.Item().Text("Маркиран за\nпреглед")
                .FontSize(12)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica Light");
        });

        row.AutoItem().PaddingRight(20).Column(col =>
        {
            col.Item().Width(16).Svg(this.calendar);
            col.Item().Text("Краен\nсрок")
                .FontSize(12)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica Light");
        });
    }

    private async Task ConfigurePage(PageDescriptor page)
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
                column.Item().Svg(this.waveTop);
            });
    }
}