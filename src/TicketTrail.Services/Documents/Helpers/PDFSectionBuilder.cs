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

namespace TicketTrail.Services.Documents.Helpers;

public class PDFSectionBuilder
{
    private UserManager<ApplicationUser> userManager;
    public PDFSectionBuilder(UserManager<ApplicationUser> userManager)
    {
        this.userManager = userManager;
    }

    public async Task AddProjectSummary(ColumnDescriptor column, List<Data.Project> query)
    {
        column.Item().Table(table =>
        {
            table.ColumnsDefinition(columns =>
            {
                columns.ConstantColumn(50);
                columns.RelativeColumn();
                columns.ConstantColumn(125);
            });

            table.Header(header =>
            {
                header.Cell().BorderBottom(2).Padding(8).Text("#");
                header.Cell().BorderBottom(2).Padding(8).Text("Product");
                header.Cell().BorderBottom(2).Padding(8).AlignRight().Text("Price");
            });

            foreach (var i in Enumerable.Range(0, 6))
            {
                var price = Math.Round(Random.Shared.NextDouble() * 100, 2);

                table.Cell().Padding(8).Text($"{i + 1}");
                table.Cell().Padding(8).Text(Placeholders.Label());
                table.Cell().Padding(8).AlignRight().Text($"${price}");
            }
        });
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

    public async Task AddResolutionTimes(ColumnDescriptor column, List<Data.Incident> incidents)
    {
        column.Spacing(10);

        column.Item().Text("Popularity of C# versions in 2023").AlignCenter().Bold();

        column.Item()
            .AspectRatio(2)
            .Svg(size =>
            {
                Plot plot = new();

                var bars = new Bar[]
                {
                    new() { Position = 1, Value = 2 },
                    new() { Position = 2, Value = 3 },
                    new() { Position = 3, Value = 8 },
                    new() { Position = 4, Value = 13 },
                    new() { Position = 5, Value = 17 },
                    new() { Position = 6, Value = 17 },
                    new() { Position = 7, Value = 32 },
                    new() { Position = 8, Value = 42 },
                };

                foreach (var bar in bars)
                {
                    bar.FillColor = new Color(Colors.Grey.Medium.Hex);
                    bar.LineWidth = 0;
                    bar.Size = 0.5;
                }

                plot.Add.Bars(bars);
                Tick[] ticks = [
                    new(1, "Other"),
                    new(2, "C# 5"),
                    new(3, "C# 6"),
                    new(4, "C# 7"),
                    new(5, "C# 8"),
                    new(6, "C# 9"),
                    new(7, "C# 10"),
                    new(8, "C# 11")
                ];

                plot.Axes.Bottom.TickGenerator = new NumericManual(ticks);
                plot.Axes.Bottom.MajorTickStyle.Length = 0;
                plot.Axes.Bottom.TickLabelStyle.FontName = "Lato";
                plot.Axes.Bottom.TickLabelStyle.FontSize = 16;
                plot.Axes.Bottom.TickLabelStyle.OffsetY = 8;
                plot.Grid.XAxisStyle.IsVisible = false;

                plot.Axes.Margins(bottom: 0, top: 0.25f);

                return plot.GetSvgXml((int)size.Width, (int)size.Height);
            });
    }

    public async Task AddResolutionTimesFooter(RowDescriptor row)
    {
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
}