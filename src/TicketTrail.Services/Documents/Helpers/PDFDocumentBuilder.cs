using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using TicketTrail.Common;
using TicketTrail.Services.Common.Models.Filtering;
using TicketTrail.Services.Documents.Models;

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
    private static SvgImage? incident;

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
        incident = SvgImage.FromFile("PDFAssets/SVGs/icons/incident.svg");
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

    public async Task<Document> CreateSingleSectionDocument<TEntity>(ReportFilterModel filter, IQueryable<TEntity> query)
        where TEntity : class
    {
        return Document.Create(container =>
        {
            this.CreateLandingPage(container);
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
                    column.Item().Svg(waveTop!);
                });

                if (filter.EntityType == Filtering.Incidents && query is IQueryable<TicketTrail.Data.Incident> incidents)
                {
                    this.CreateIncidentCard(page, incidents);
                }
                else if (filter.EntityType == Filtering.Tickets && query is IQueryable<TicketTrail.Data.Ticket> tickets)
                {
                    this.CreateTicketCard(page, tickets);
                }
                else if (query is IQueryable<TicketTrail.Data.Project> projects)
                {
                    this.CreateProjectCard(page, filter, projects);
                }
                else
                {
                    throw new InvalidOperationException("Unsupported entity type.");
                }

                page.Footer()
                .AlignBottom()
                .Column(column =>
                {
                    column.Item().PaddingLeft(20).PaddingBottom(10).Row(row =>
                    {
                        if (filter.EntityType == Filtering.Incidents && query is IQueryable<TicketTrail.Data.Incident>)
                        {
                            this.IncidentCardFooter(row);
                        }
                        else if (filter.EntityType == Filtering.Tickets && query is IQueryable<TicketTrail.Data.Ticket>)
                        {
                            this.TicketCardFooter(row, filter);
                        }
                        else if (query is IQueryable<TicketTrail.Data.Project>)
                        {
                            this.ProjectCardFooter(row, filter);
                        }
                        else
                        {
                            throw new InvalidOperationException("Unsupported entity type.");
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

    private void CreateProjectCard<TEntity>(PageDescriptor page, ReportFilterModel filter, IQueryable<TEntity> projects)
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

    private void CreateTicketCard<TEntity>(PageDescriptor page, IQueryable<TEntity> tickets)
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
                    row.RelativeItem().AlignCenter().AlignMiddle().Width(20).Svg(incident!);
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

    private void CreateIncidentCard<TEntity>(PageDescriptor page, IQueryable<TEntity> incidents)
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

    private void ProjectCardFooter(RowDescriptor row, ReportFilterModel filter)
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

    private void IncidentCardFooter(RowDescriptor row)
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

    private void TicketCardFooter(RowDescriptor row, ReportFilterModel filter)
    {
        row.AutoItem().PaddingRight(20).Column(col =>
        {
            col.Item().Width(16).Svg(incident!);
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