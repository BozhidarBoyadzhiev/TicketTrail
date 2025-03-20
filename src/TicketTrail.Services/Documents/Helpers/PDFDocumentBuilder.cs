using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using TicketTrail.Services.Documents.Models;

namespace TicketTrail.Services.Documents.Helpers;

public class PDFDocumentBuilder
{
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

    public Document CreateSingleSectionDocument(string title)
    {
        return Document.Create(container =>
        {
            this.CreateLandingPage(container);
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2.5f, Unit.Centimetre);
                page.Header()
                    .Text(title)
                    .AlignCenter()
                    .Bold()
                    .FontSize(18);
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
}