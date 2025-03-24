using System;
using System.Linq;
using System.Threading.Tasks;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using ScottPlot;
using Color = ScottPlot.Color;
using Colors = QuestPDF.Helpers.Colors;

namespace TicketTrail.Services.Documents.Helpers;

public class PDFSectionBuilder
{
    public async Task AddProjectSummary(ColumnDescriptor column)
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

    public async Task AddMonthlyTrends(ColumnDescriptor column)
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

                plot.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.NumericManual(ticks);
                plot.Axes.Bottom.MajorTickStyle.Length = 0;
                plot.Axes.Bottom.TickLabelStyle.FontName = "Lato";
                plot.Axes.Bottom.TickLabelStyle.FontSize = 16;
                plot.Axes.Bottom.TickLabelStyle.OffsetY = 8;
                plot.Grid.XAxisStyle.IsVisible = false;

                plot.Axes.Margins(bottom: 0, top: 0.25f);

                return plot.GetSvgXml((int)size.Width, (int)size.Height);
            });
    }

    public async Task AddMonthlyTrendsFooter(RowDescriptor row)
    {
    }

    public async Task AddUserAssignments(ColumnDescriptor column)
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

                plot.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.NumericManual(ticks);
                plot.Axes.Bottom.MajorTickStyle.Length = 0;
                plot.Axes.Bottom.TickLabelStyle.FontName = "Lato";
                plot.Axes.Bottom.TickLabelStyle.FontSize = 16;
                plot.Axes.Bottom.TickLabelStyle.OffsetY = 8;
                plot.Grid.XAxisStyle.IsVisible = false;

                plot.Axes.Margins(bottom: 0, top: 0.25f);

                return plot.GetSvgXml((int)size.Width, (int)size.Height);
            });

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

    public async Task AddUserAssignmentsFooter(RowDescriptor row)
    {
    }

    public async Task AddResolutionTimes(ColumnDescriptor column)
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

                plot.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.NumericManual(ticks);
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

    public async Task AddPriorityDistribution(ColumnDescriptor column)
    {
        column.Spacing(10);

        column.Item().Text("US energy consumption [%]\nby source in 2021").AlignCenter().Bold();

        column.Item()
            .AspectRatio(1)
            .Svg(size =>
            {
                Plot plot = new();

                var slices = new PieSlice[]
                {
                    new() { Value = 8, FillColor = new Color(Colors.Yellow.Medium.Hex), Label = "Nuclear" },
                    new() { Value = 12, FillColor = new Color(Colors.Green.Medium.Hex), Label = "Renewable" },
                    new() { Value = 32, FillColor = new Color(Colors.Blue.Medium.Hex), Label = "Natural gas" },
                    new() { Value = 11, FillColor = new Color(Colors.Grey.Medium.Hex), Label = "Coal" },
                    new() { Value = 36, FillColor = new Color(Colors.Brown.Medium.Hex), Label = "Petroleum" },
                };

                var pie = plot.Add.Pie(slices);
                pie.DonutFraction = 0.5;
                pie.SliceLabelDistance = 1.5;
                pie.LineColor = ScottPlot.Colors.White;
                pie.LineWidth = 3;

                foreach (var pieSlice in pie.Slices)
                {
                    pieSlice.LabelStyle.FontName = "Lato";
                    pieSlice.LabelStyle.FontSize = 16;
                }

                plot.Axes.Frameless();
                plot.HideGrid();

                return plot.GetSvgXml((int)size.Width, (int)size.Height);
            });
    }

    public async Task AddPriorityDistributionFooter(RowDescriptor row)
    {
    }

    public async Task AddDeadlineCompliance(ColumnDescriptor column, IQueryable<Data.Project> query)
    {
        var tickets = query.SelectMany(p => p.Tickets);

        var unFinishedTickets = 0;
        var finishedInDueDate = 0;
        var finishedOutsideOfDueDate = 0;

        foreach (var ticket in tickets)
        {
            if (ticket.Status == TicketTrail.Common.Incident.ClosedText)
            {
                unFinishedTickets++;
            }
            else if (ticket.Status == TicketTrail.Common.Incident.InProgressText && ticket.DueTo > DateTime.Now)
            {
                finishedInDueDate++;
            }
            else if (ticket.DueTo < DateTime.Now && ticket.Status != TicketTrail.Common.Ticket.ClosedText)
            {
                finishedOutsideOfDueDate++;
            }
        }

        column.Item().Text("Спазване на крайни\nсрокове").Bold()
            .FontSize(42)
            .FontColor(Colors.Black)
            .FontFamily("Helvetica");

        column.Item().PaddingTop(10).Row(async void (row) =>
        {
            row.RelativeItem().Column(c =>
            {
                c.Item().AlignCenter().Text($"{unFinishedTickets}")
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
                c.Item().AlignCenter().Text($"{finishedInDueDate}")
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
                c.Item().AlignCenter().Text($"{finishedOutsideOfDueDate}")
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
                    new() { Value = unFinishedTickets, FillColor = new Color("#4BC0C0") },
                    new() { Value = finishedInDueDate, FillColor = new Color("#F07185") },
                    new() { Value = finishedOutsideOfDueDate, FillColor = new Color("#CBD4E2") },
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

    public async Task AddDeadlineComplianceFooter(RowDescriptor row, SvgImage grayColor, SvgImage greenColor, SvgImage redColor)
    {
        row.AutoItem().PaddingRight(20).Column(col =>
        {
            col.Item().Width(16).Svg(greenColor!);
            col.Item().Text("Изпълнени в\nсрок")
                .FontSize(12)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica Light");
        });

        row.AutoItem().PaddingRight(20).Column(col =>
        {
            col.Item().Width(16).Svg(redColor!);
            col.Item().Text("Извън\nсрок")
                .FontSize(12)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica Light");
        });

        row.AutoItem().PaddingRight(20).Column(col =>
        {
            col.Item().Width(16).Svg(grayColor!);
            col.Item().Text("Незавършени\nкъм момента")
                .FontSize(12)
                .FontColor(Colors.Black)
                .FontFamily("Helvetica Light");
        });
    }
}