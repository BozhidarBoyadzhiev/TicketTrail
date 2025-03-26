using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using ScottPlot;
using ScottPlot.TickGenerators;
using TicketTrail.Data;
using TicketTrail.Services.Documents.Helpers.Models;
using TicketTrail.Services.Documents.Models;
using Color = ScottPlot.Color;
using Colors = QuestPDF.Helpers.Colors;
using CustomColor = QuestPDF.Infrastructure.Color;

namespace TicketTrail.Services.Documents.Helpers;

public class PDFSectionBuilder
{
    private UserManager<ApplicationUser> userManager;
    public PDFSectionBuilder(UserManager<ApplicationUser> userManager)
    {
        this.userManager = userManager;
    }

    public async Task AddProjectSummary(ColumnDescriptor column, List<Data.Project> projects, SvgImage projectIcon)
    {
        column.Item().Text("Анализ на проектите").Bold()
            .FontSize(36)
            .FontColor(Colors.Black)
            .FontFamily("Helvetica");

        column.Item().Height(20);

        foreach (var project in projects)
        {
            column.Item().ShowEntire().Background(Colors.Grey.Lighten5)
                .Border(1)
                .BorderColor(Colors.Grey.Lighten2)
                .Padding(15)
                .Column(projectColumn =>
                {
                    projectColumn.Item().Row(row =>
                    {
                        row.AutoItem().AlignMiddle().Width(16).Svg(projectIcon);
                        row.ConstantItem(10);
                        row.RelativeItem().Text(project.Name)
                            .FontSize(16)
                            .SemiBold();
                    });

                    projectColumn.Item().Height(10);

                    if (!string.IsNullOrEmpty(project.Description))
                    {
                        projectColumn.Item()
                            .Text(text =>
                            {
                                text.Span("Описание:\n").SemiBold().FontSize(14);
                                text.Span(project.Description).FontSize(14);
                            });

                        projectColumn.Item().Height(10);
                    }

                    if (project.AssignedProjMaster.Any())
                    {
                        projectColumn.Item()
                            .Text(text =>
                            {
                                text.Span("Отговорници:\n").SemiBold().FontSize(14);
                                text.Span(string.Join(", ", project.AssignedProjMaster.Select(u => u.UserName)))
                                    .FontSize(14);
                            });

                        projectColumn.Item().Height(10);
                    }

                    if (project.Incidents.Any())
                    {
                        projectColumn.Item()
                            .Text("Проблеми")
                            .SemiBold()
                            .FontSize(15)
                            .FontColor(Colors.Green.Medium);

                        projectColumn.Item().Height(5);

                        foreach (var incident in project.Incidents)
                        {
                            projectColumn.Item().Background(Colors.Grey.Lighten4)
                                .Padding(10)
                                .Column(incidentColumn =>
                                {
                                    incidentColumn.Item().Row(row =>
                                    {
                                        row.RelativeItem().Text(incident.Title)
                                            .FontSize(14)
                                            .SemiBold();

                                        row.AutoItem()
                                            .Padding(5)
                                            .Width(110)
                                            .Background(this.GetSeverityColor(incident.Severity))
                                            .AlignCenter()
                                            .AlignMiddle()
                                            .Text(incident.Severity)
                                            .FontColor(Colors.White)
                                            .FontSize(12)
                                            .SemiBold();
                                    });

                                    incidentColumn.Item().PaddingTop(5)
                                        .Row(row =>
                                        {
                                            row.RelativeItem()
                                                .Text(text =>
                                                {
                                                    text.Span("Статус: ").SemiBold().FontSize(12);
                                                    text.Span(incident.Status).FontSize(12);
                                                });

                                            row.AutoItem()
                                                .Text(text =>
                                                {
                                                    text.Span("Разрешен на: ").SemiBold().FontSize(12);
                                                    text.Span(incident.ResolvedOn?.ToString(TicketTrail.Common.T.DateFormat) ?? "Не е разрешен")
                                                        .FontSize(12);
                                                });
                                        });

                                    if (!string.IsNullOrEmpty(incident.Description) || !string.IsNullOrEmpty(incident.RootCause))
                                    {
                                        incidentColumn.Item().PaddingTop(5)
                                            .Text(text =>
                                            {
                                                if (!string.IsNullOrEmpty(incident.Description))
                                                {
                                                    text.Span("Описание:\n").SemiBold().FontSize(12);
                                                    text.Span(incident.Description).FontSize(12);
                                                    text.EmptyLine();
                                                }

                                                if (!string.IsNullOrEmpty(incident.RootCause))
                                                {
                                                    text.Span("Причина:\n").SemiBold().FontSize(12);
                                                    text.Span(incident.RootCause).FontSize(12);
                                                }
                                            });
                                    }
                                });

                            projectColumn.Item().Height(5);
                        }

                        projectColumn.Item().Height(10);
                    }

                    if (project.Tickets.Any())
                    {
                        projectColumn.Item()
                            .Text("Задачи")
                            .SemiBold()
                            .FontSize(15)
                            .FontColor(Colors.Blue.Medium);

                        projectColumn.Item().Height(5);

                        foreach (var ticket in project.Tickets)
                        {
                            projectColumn.Item().Background(Colors.Grey.Lighten4)
                                .Padding(10)
                                .Column(ticketColumn =>
                                {
                                    ticketColumn.Item().Row(row =>
                                    {
                                        row.RelativeItem().Text(ticket.Title)
                                            .FontSize(14)
                                            .SemiBold();

                                        row.AutoItem()
                                            .Padding(5)
                                            .Width(110)
                                            .Background(this.GetSeverityColor(ticket.Priority))
                                            .AlignCenter()
                                            .AlignMiddle()
                                            .Text(ticket.Priority)
                                            .FontColor(Colors.White)
                                            .FontSize(12)
                                            .SemiBold();
                                    });

                                    ticketColumn.Item().PaddingTop(5)
                                        .Row(row =>
                                        {
                                            row.RelativeItem()
                                                .Text(text =>
                                                {
                                                    text.Span("Статус: ").SemiBold().FontSize(12);
                                                    text.Span(ticket.Status).FontSize(12);
                                                });

                                            row.AutoItem()
                                                .Text(text =>
                                                {
                                                    text.Span("Краен срок: ").SemiBold().FontSize(12);
                                                    text.Span(ticket.DueTo.ToString(TicketTrail.Common.T.DateFormat))
                                                        .FontSize(12);
                                                });
                                        });

                                    if (!string.IsNullOrEmpty(ticket.Description))
                                    {
                                        ticketColumn.Item().PaddingTop(5)
                                            .Text(text =>
                                            {
                                                text.Span("Описание:\n").SemiBold().FontSize(12);
                                                text.Span(ticket.Description).FontSize(12);
                                            });
                                    }

                                    if (ticket.AssignedUsers.Any())
                                    {
                                        ticketColumn.Item().PaddingTop(5)
                                            .Text(text =>
                                            {
                                                text.Span("Отговорни потребители:\n").SemiBold().FontSize(12);
                                                text.Span(string.Join(", ", ticket.AssignedUsers.Select(u => u.UserName)))
                                                    .FontSize(12);
                                            });
                                    }
                                });

                            projectColumn.Item().Height(5);
                        }
                    }
                });

            column.Item().Height(15);
        }
    }

    public async Task AddProjectSummaryFooter(RowDescriptor row)
    {
    }

    public async Task AddMonthlyTrends(ColumnDescriptor column, List<YearlyReportDataModel> yearlyData)
    {
        column.Item().Text("Месечни тенденции")
            .Bold()
            .FontSize(36)
            .FontColor(Colors.Black)
            .FontFamily("Helvetica");

        var firstHalfData = yearlyData.Take(6).ToList();

        var secondHalfData = yearlyData.Skip(6).Take(6).ToList();

        column.Item().PaddingTop(40).Column(chartSection =>
        {
            chartSection.Item()
                .PaddingTop(20)
                .AspectRatio(2.75f)
                .Svg(size =>
                {
                    return GenerateMonthlyChart(
                        size,
                        firstHalfData.Select(y => this.GetMonthName(y.Month)).ToArray(),
                        firstHalfData.Select(y => y.AllTasks).ToArray());
                });

            chartSection.Item()
                .PaddingTop(10)
                .AlignCenter()
                .Text("Фиг. 1: Първа половина на годината")
                .FontSize(16)
                .FontColor(Colors.Black);
        });

        column.Item().Height(20);

        column.Item().Column(chartSection =>
        {
            chartSection.Item()
                .PaddingTop(20)
                .AspectRatio(2.75f)
                .Svg(size =>
                {
                    return GenerateMonthlyChart(
                        size,
                        secondHalfData.Select(y => this.GetMonthName(y.Month)).ToArray(),
                        secondHalfData.Select(y => y.AllTasks).ToArray());
                });

            chartSection.Item()
                .PaddingTop(10)
                .AlignCenter()
                .Text("Фиг. 2: Втора половина на годината")
                .FontSize(16)
                .FontColor(Colors.Black);
        });
    }

    public async Task AddUserAssignments(
        ColumnDescriptor column,
        List<UserStatModel> userStats,
        SvgImage projectsCount,
        SvgImage incidentsCount,
        SvgImage ticketsCount,
        SvgImage allTasksCount)
    {
        column.Item().Text("Разпределение по потребители").Bold()
            .FontSize(38)
            .FontColor(Colors.Black)
            .FontFamily("Helvetica");

        column.Item()
            .Width(500)
            .Height(200)
            .PaddingBottom(50)
            .Svg(size =>
            {
                Plot plot = new();
                double[] values = userStats.Select(item => (double)item.AllTasksCount).ToArray();
                var barPlot = plot.Add.Bars(values);

                for (int i = 0; i < userStats.Count; i++)
                {
                    barPlot.Bars[i].Label = values[i].ToString();
                    barPlot.Bars[i].FillColor = new Color(18, 132, 255);
                    barPlot.Bars[i].LineColor = new Color(18, 132, 255);
                }

                plot.Axes.Bottom.TickLabelStyle.Rotation = -45;
                plot.Axes.Bottom.TickLabelStyle.Alignment = Alignment.MiddleRight;
                plot.Axes.Bottom.TickLabelStyle.FontSize = 7.5f;

                var ticks = userStats.Select((item, index) => new Tick(index, item.Email!)).ToArray();
                plot.Axes.Bottom.TickGenerator = new NumericManual(ticks);
                plot.Axes.Bottom.MajorTickStyle.Length = 0;
                plot.HideGrid();

                barPlot.ValueLabelStyle.Bold = true;
                barPlot.ValueLabelStyle.FontSize = 14;

                plot.Axes.Margins(bottom: 0, top: .2);

                return plot.GetSvgXml((int)(size.Width * 1.5), (int)(size.Height * 1.5));
            });

        column.Item().Table(table =>
        {
            table.ColumnsDefinition(columns =>
            {
                columns.ConstantColumn(50);
                columns.RelativeColumn(4.8f);
                columns.RelativeColumn(2.5f);
                columns.RelativeColumn();
                columns.RelativeColumn();
                columns.RelativeColumn();
                columns.RelativeColumn();
            });

            table.Header(header =>
            {
                header.Cell().BorderBottom(2).Padding(8).Text("#").FontSize(11);
                header.Cell().BorderBottom(2).Padding(8).Text("Email").FontSize(11);
                header.Cell().BorderBottom(2).PaddingLeft(6).AlignCenter().Row(row =>
                {
                    row.AutoItem().AlignCenter().AlignMiddle().Text("Роля").FontSize(11);
                });
                header.Cell().BorderBottom(2).PaddingLeft(6).AlignCenter().Row(row =>
                {
                    row.RelativeItem().AlignCenter().AlignMiddle().Width(11).Svg(projectsCount);
                });
                header.Cell().BorderBottom(2).PaddingLeft(6).Row(row =>
                {
                    row.RelativeItem().AlignCenter().AlignMiddle().Width(15).Svg(incidentsCount);
                });
                header.Cell().BorderBottom(2).PaddingLeft(6).Row(row =>
                {
                    row.RelativeItem().AlignCenter().AlignMiddle().Width(11).Svg(ticketsCount);
                });
                header.Cell().BorderBottom(2).PaddingLeft(6).Row(row =>
                {
                    row.RelativeItem().AlignCenter().AlignMiddle().Width(11).Svg(allTasksCount);
                });
            });

            int counter = 1;
            foreach (var user in userStats)
            {
                table.Cell().Padding(8).Text($"{counter}").FontSize(11);
                table.Cell().ShowEntire().Padding(8).Text(user.Email).FontSize(11);
                table.Cell().Padding(8).AlignCenter().AlignMiddle().Text(user.Role).FontSize(11);
                table.Cell().Padding(8).AlignRight().Text($"{user.ProjectsCount}").FontSize(11);
                table.Cell().Padding(8).AlignRight().Text($"{user.IncidentsCount}").FontSize(11);
                table.Cell().Padding(8).AlignRight().Text($"{user.TicketsCount}").FontSize(11);
                table.Cell().Padding(8).AlignRight().Text($"{user.AllTasksCount}").FontSize(11);
                counter++;
            }
        });
    }

    public async Task AddUserAssignmentsFooter(RowDescriptor row, SvgImage projectsCount, SvgImage incidentsCount, SvgImage ticketsCount, SvgImage allTasksCount)
    {
        row.AutoItem().PaddingRight(20).Column(col =>
        {
            col.Item().Width(16).Svg(projectsCount);
            col.Item().Text("Брой\nпроекти")
                .FontSize(10)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica Light");
        });

        row.AutoItem().PaddingRight(20).Column(col =>
        {
            col.Item().Width(16).Svg(incidentsCount);
            col.Item().Text("Брой\nпроблеми")
                .FontSize(10)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica Light");
        });

        row.AutoItem().PaddingRight(20).Column(col =>
        {
            col.Item().Width(16).Svg(ticketsCount);
            col.Item().Text("Брой\nзадачи")
                .FontSize(10)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica Light");
        });

        row.AutoItem().PaddingRight(20).Column(col =>
        {
            col.Item().Width(16).Svg(allTasksCount);
            col.Item().Text("Общо")
                .FontSize(10)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica Light");
        });
    }

    public async Task AddAnalyzeIncidents(ColumnDescriptor column, List<Data.Incident> incidents, SvgImage incidentIcon, SvgImage whiteTaskLevel, SvgImage whiteStatus)
    {
        column.Item().Text("Анализ на проблемите").Bold()
            .FontSize(36)
            .FontColor(Colors.Black)
            .FontFamily("Helvetica");

        column.Item().Height(20);

        foreach (var incident in incidents)
        {
            incident.Resolution = StripHtmlTags(incident.Resolution);
            incident.Description = StripHtmlTags(incident.Description);
            incident.RootCause = StripHtmlTags(incident.RootCause);
            if (incident.Resolution != null)
            {
                incident.Status = "Разрешен";
            }

            column.Item().ShowEntire().Background(Colors.Grey.Lighten5)
                .Border(1)
                .BorderColor(Colors.Grey.Lighten2)
                .Padding(15)
                .Column(incidentColumn =>
                {
                    incidentColumn.Item().Row(row =>
                    {
                        row.AutoItem().AlignMiddle().Width(16).Svg(incidentIcon);
                        row.ConstantItem(10);
                        row.RelativeItem().Text(incident.Title)
                            .FontSize(16)
                            .SemiBold();
                    });

                    incidentColumn.Item().Height(10);

                    incidentColumn.Item().Row(attributeRow =>
                    {
                        attributeRow.AutoItem()
                            .Padding(5)
                            .Width(110)
                            .Background(this.GetSeverityColor(incident.Severity))
                            .AlignCenter()
                            .AlignMiddle()
                            .Row(attRow =>
                            {
                                attRow.AutoItem().Width(20)
                                    .Padding(2)
                                    .AlignMiddle()
                                    .Svg(whiteTaskLevel);

                                attRow.AutoItem()
                                    .AlignMiddle()
                                    .AlignCenter()
                                    .Text(incident.Severity)
                                    .FontColor(Colors.White)
                                    .FontSize(16)
                                    .SemiBold();
                            });

                        attributeRow.RelativeItem();

                        attributeRow.AutoItem()
                            .Padding(5)
                            .Width(130)
                            .Background(this.GetStatusColor(incident.Status))
                            .AlignCenter()
                            .AlignMiddle()
                            .Row(attRow =>
                            {
                                attRow.AutoItem().Width(20)
                                    .Padding(2)
                                    .AlignMiddle()
                                    .Svg(whiteStatus);

                                attRow.AutoItem()
                                    .AlignMiddle()
                                    .AlignCenter()
                                    .Text(incident.Status)
                                    .FontColor(Colors.White)
                                    .FontSize(16)
                                    .SemiBold();
                            });
                    });

                    incidentColumn.Item().Height(10);

                    if (incident.Resolution != null)
                    {
                        incidentColumn.Item().Background(Colors.Green.Lighten4)
                            .Padding(10)
                            .Text(text =>
                            {
                                text.Span("✓ Разрешен на: ").SemiBold().FontColor(Colors.Green.Medium).FontSize(14);
                                text.Span(incident.ResolvedOn?.ToString(TicketTrail.Common.T.DateFormat)).FontSize(14);

                                if (!string.IsNullOrEmpty(incident.Resolution))
                                {
                                    text.EmptyLine();
                                    text.Span("Разрешение:\n").SemiBold().FontSize(14);
                                    text.Span(incident.Resolution).FontSize(14);
                                }
                            });
                    }
                    else
                    {
                        incidentColumn.Item().Background(Colors.Orange.Lighten4)
                            .Padding(10)
                            .Text(text =>
                            {
                                text.Span("⚠ Неразрешен").SemiBold().FontColor(Colors.Orange.Medium).FontSize(14);
                            });

                        if (!string.IsNullOrEmpty(incident.Description))
                        {
                            incidentColumn.Item()
                                .PaddingTop(5)
                                .Text(text =>
                                {
                                    text.Span("Описание:\n").SemiBold().FontSize(14);
                                    text.Span(incident.Description)
                                        .FontSize(14);
                                });
                        }

                        if (!string.IsNullOrEmpty(incident.RootCause))
                        {
                            incidentColumn.Item()
                                .PaddingTop(10)
                                .Text(text =>
                                {
                                    text.Span("Причина:\n").SemiBold().FontSize(14);
                                    text.Span(incident.RootCause)
                                        .FontSize(14);
                                });
                        }
                    }
                });

            column.Item().Height(15);
        }
    }

    public async Task AddAnalyzeIncidentsFooter(RowDescriptor row, SvgImage incidentIcon, SvgImage taskLevel, SvgImage status)
    {
        row.AutoItem().PaddingRight(20).Column(col =>
        {
            col.Item().Width(16).Svg(incidentIcon);
            col.Item().Text("Име на\nпроблема")
                .FontSize(10)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica Light");
        });

        row.AutoItem().PaddingRight(20).Column(col =>
        {
            col.Item().Width(16).Svg(taskLevel);
            col.Item().Text("Приоритет")
                .FontSize(10)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica Light");
        });

        row.AutoItem().PaddingRight(20).Column(col =>
        {
            col.Item().Width(16).Svg(status);
            col.Item().Text("Статус")
                .FontSize(10)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica Light");
        });
    }

    public async Task AddPriorityDistribution(ColumnDescriptor column, List<Data.Ticket> tickets)
    {
        var lowPriority = tickets.Count(t => t.Priority == TicketTrail.Common.Ticket.LowText);
        var mediumPriority = tickets.Count(t => t.Priority == TicketTrail.Common.Ticket.MediumText);
        var highPriority = tickets.Count(t => t.Priority == TicketTrail.Common.Ticket.HighText);

        column.Item().Text("Разпределение на задачите по приоритет").Bold()
            .FontSize(36)
            .FontColor(Colors.Black)
            .FontFamily("Helvetica");

        column.Item().PaddingTop(10).Row(row =>
        {
            row.RelativeItem().Column(c =>
            {
                c.Item().AlignCenter().Text($"{lowPriority}")
                    .FontSize(36)
                    .FontColor("#5ECBCD")
                    .Bold();
                c.Item().AlignCenter().Text("нисък")
                    .FontSize(14)
                    .FontColor("#5ECBCD");
                c.Item().AlignCenter().Text("приоритет")
                    .FontSize(14)
                    .FontColor("#5ECBCD");
            });

            row.RelativeItem().Column(c =>
            {
                c.Item().AlignCenter().Text($"{mediumPriority}")
                    .FontSize(36)
                    .FontColor("#F2A354")
                    .Bold();
                c.Item().AlignCenter().Text("среден")
                    .FontSize(14)
                    .FontColor("#F2A354");
                c.Item().AlignCenter().Text("приоритет")
                    .FontSize(14)
                    .FontColor("#F2A354");
            });

            row.RelativeItem().Column(c =>
            {
                c.Item().AlignCenter().Text($"{highPriority}")
                    .FontSize(36)
                    .FontColor("#F47C7C")
                    .Bold();
                c.Item().AlignCenter().Text("висок")
                    .FontSize(14)
                    .FontColor("#F47C7C");
                c.Item().AlignCenter().Text("приоритет")
                    .FontSize(14)
                    .FontColor("#F47C7C");
            });
        });

        column.Item()
            .AspectRatio(1.41f)
            .Svg(size =>
            {
                Plot plot = new();

                var slices = new PieSlice[]
                {
                    new() { Value = lowPriority, FillColor = new Color("#5ECBCD") },
                    new() { Value = mediumPriority, FillColor = new Color("#F2A354") },
                    new() { Value = highPriority, FillColor = new Color("#F47C7C") },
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
            .Text("Фиг. 1: Разпределение на проблеми по сериозност")
            .FontSize(16);
    }

    public async Task AddPriorityDistributionFooter(RowDescriptor row, SvgImage greenColor, SvgImage orangeColor, SvgImage redColor)
    {
        row.AutoItem().PaddingRight(20).Column(col =>
        {
            col.Item().Width(16).Svg(greenColor);
            col.Item().Text("Нисък\nприоритет")
                .FontSize(12)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica Light");
        });

        row.AutoItem().PaddingRight(20).Column(col =>
        {
            col.Item().Width(16).Svg(orangeColor);
            col.Item().Text("Среден\nприоритет")
                .FontSize(12)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica Light");
        });

        row.AutoItem().PaddingRight(20).Column(col =>
        {
            col.Item().Width(16).Svg(redColor);
            col.Item().Text("Висок\nприоритет")
                .FontSize(12)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica Light");
        });
    }

    public async Task AddDeadlineCompliance(ColumnDescriptor column, List<Data.Ticket> tickets)
    {
        var unFinishedTickets = tickets.Count(t => t.Status != TicketTrail.Common.Ticket.ClosedText);
        var finishedInDueDate = tickets.Count(t => t.Status == TicketTrail.Common.Incident.ClosedText && t.DueTo > t.UpdatedOn);
        var finishedOutsideOfDueDate = tickets.Count(t => t.Status == TicketTrail.Common.Incident.ClosedText && t.DueTo < t.UpdatedOn);

        column.Item().Text("Спазване на крайни\nсрокове").Bold()
            .FontSize(42)
            .FontColor(Colors.Black)
            .FontFamily("Helvetica");

        column.Item().PaddingTop(10).Row(row =>
        {
            row.RelativeItem().Column(c =>
            {
                c.Item().AlignCenter().Text($"{finishedInDueDate}")
                    .FontSize(36)
                    .FontColor("#4BC0C0")
                    .Bold();
                c.Item().AlignCenter().Text("завършени")
                    .FontSize(14)
                    .FontColor("#4BC0C0")
                    .Bold();
                c.Item().AlignCenter().Text("в срок")
                    .FontSize(14)
                    .FontColor("#4BC0C0")
                    .Bold();
            });

            row.RelativeItem().Column(c =>
            {
                c.Item().AlignCenter().Text($"{finishedOutsideOfDueDate}")
                    .FontSize(36)
                    .FontColor("#F07185")
                    .Bold();
                c.Item().AlignCenter().Text("завършени")
                    .FontSize(14)
                    .FontColor("#F07185")
                    .Bold();
                c.Item().AlignCenter().Text("извън срок")
                    .FontSize(14)
                    .FontColor("#F07185")
                    .Bold();
            });

            row.RelativeItem().Column(c =>
            {
                c.Item().AlignCenter().Text($"{unFinishedTickets}")
                    .FontSize(36)
                    .FontColor("#CBD4E2")
                    .Bold();
                c.Item().AlignCenter().Text("незавършени")
                    .FontSize(14)
                    .FontColor("#CBD4E2")
                    .Bold();
                c.Item().AlignCenter().Text("задачи")
                    .FontSize(14)
                    .FontColor("#CBD4E2")
                    .Bold();
            });
        });

        column.Item()
            .AspectRatio(1.46f)
            .Svg(size =>
            {
                Plot plot = new();

                var slices = new PieSlice[]
                {
                    new() { Value = finishedInDueDate, FillColor = new Color("#4BC0C0") },
                    new() { Value = finishedOutsideOfDueDate, FillColor = new Color("#F07185") },
                    new() { Value = unFinishedTickets, FillColor = new Color("#CBD4E2") },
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
            .Text("Фиг. 1: Изпълнение на задачи спрямо спазването на крайния срок")
            .FontSize(16);
    }

    public async Task AddDeadlineComplianceFooter(RowDescriptor row, SvgImage greenColor,  SvgImage redColor, SvgImage grayColor)
    {
        row.AutoItem().PaddingRight(20).Column(col =>
        {
            col.Item().Width(16).Svg(greenColor);
            col.Item().Text("Изпълнени в\nсрок")
                .FontSize(12)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica Light");
        });

        row.AutoItem().PaddingRight(20).Column(col =>
        {
            col.Item().Width(16).Svg(redColor);
            col.Item().Text("Извън\nсрок")
                .FontSize(12)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica Light");
        });

        row.AutoItem().PaddingRight(20).Column(col =>
        {
            col.Item().Width(16).Svg(grayColor);
            col.Item().Text("Незавършени\nкъм момента")
                .FontSize(12)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica Light");
        });
    }

    public async Task<List<UserStatModel>> GetUserAssignmentStatsAsync(
        List<Data.Project> projects,
        List<Data.Incident> incidents,
        List<Data.Ticket> tickets)
    {
        var userIds = projects
            .SelectMany(p => p.AssignedProjMaster.Select(u => u.Id))
            .Concat(incidents.SelectMany(i => i.AssignedUsers.Select(u => u.Id)))
            .Concat(tickets.SelectMany(t => t.AssignedUsers.Select(u => u.Id)))
            .Distinct()
            .ToList();

        var userStats = new List<UserStatModel>();

        foreach (var userId in userIds)
        {
            var user = await this.userManager.FindByIdAsync(userId.ToString());

            if (user == null)
            {
                continue;
            }

            var projectsCount = projects.Count(p =>
                p.AssignedProjMaster.Any(u => u.Id == userId));

            var incidentsCount = incidents.Count(i =>
                i.AssignedUsers.Any(u => u.Id == userId));

            var ticketsCount = tickets.Count(t =>
                t.AssignedUsers.Any(u => u.Id == userId));

            var roles = await this.userManager.GetRolesAsync(user);

            userStats.Add(new UserStatModel
            {
                Email = user.Email,
                Role = roles.FirstOrDefault(),
                ProjectsCount = projectsCount,
                IncidentsCount = incidentsCount,
                TicketsCount = ticketsCount,
                AllTasksCount = projectsCount + incidentsCount + ticketsCount,
            });
        }

        return userStats;
    }

    private static string GenerateMonthlyChart(Size size, string[] months, int[] values)
    {
        Plot plot = new();

        double[] positions = Enumerable.Range(1, months.Length).Select(i => (double)i).ToArray();

        var scatter = plot.Add.Scatter(positions, values);
        scatter.LineColor = new Color(0, 120, 212);
        scatter.LineWidth = 2;
        scatter.MarkerSize = 10;
        scatter.MarkerShape = MarkerShape.OpenCircle;
        scatter.MarkerLineWidth = 2;
        scatter.MarkerLineColor = new Color(0, 120, 212);

        var outline = plot.Add.Scatter(positions, values);
        outline.LineWidth = 0;
        outline.MarkerSize = 8;
        outline.MarkerShape = MarkerShape.FilledCircle;
        outline.MarkerFillColor = ScottPlot.Colors.White;
        outline.MarkerLineColor = new Color(0, 120, 212);
        outline.MarkerLineWidth = 2;

        plot.Axes.Left.Min = 0;
        plot.Axes.Left.Max = 50;
        plot.Axes.Left.MajorTickStyle.Length = 0;

        Tick[] ticks = months
            .Select((month, index) => new Tick(index + 1, month))
            .ToArray();

        plot.Axes.Bottom.TickGenerator = new NumericManual(ticks);
        plot.Axes.Bottom.MajorTickStyle.Length = 0;
        plot.Axes.Bottom.TickLabelStyle.FontName = "Helvetica";
        plot.Axes.Bottom.TickLabelStyle.FontSize = 12;
        plot.Axes.Bottom.TickLabelStyle.OffsetY = 8;

        plot.Axes.Right.IsVisible = false;
        plot.Axes.Top.IsVisible = false;

        plot.HideGrid();

        return plot.GetSvgXml((int)size.Width, (int)size.Height);
    }

    private static string StripHtmlTags(string? input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return input!;
        }

        return System.Text.RegularExpressions.Regex.Replace(input, "<.*?>", string.Empty);
    }

    private string GetMonthName(int month)
    {
        return month switch
        {
            1 => "Януари",
            2 => "Февруари",
            3 => "Март",
            4 => "Април",
            5 => "Май",
            6 => "Юни",
            7 => "Юли",
            8 => "Август",
            9 => "Септември",
            10 => "Октомври",
            11 => "Ноември",
            12 => "Декември",
            _ => string.Empty,
        };
    }

    private CustomColor GetSeverityColor(string? severity)
    {
        return severity?.ToLower() switch
        {
            "критичен" => CustomColor.FromHex("#e21838"),
            "среден" => CustomColor.FromHex("#F2A354"),
            "нисък" => CustomColor.FromHex("#8C8C8C"),
            _ => CustomColor.FromHex("#539FE7"),
        };
    }

    private CustomColor GetStatusColor(string? status)
    {
        return status?.ToLower() switch
        {
            "отворен" => CustomColor.FromHex("#68BDBF"),
            "в процес" => CustomColor.FromHex("#F2A354"),
            "затворен" => CustomColor.FromHex("#F07185"),
            _ => CustomColor.FromHex("#539FE7"),
        };
    }
}