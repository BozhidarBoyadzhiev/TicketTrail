using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using QuestPDF.Drawing;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using TicketTrail.Common;
using TicketTrail.Data;
using TicketTrail.Services.Common.Models.Filtering;
using TicketTrail.Services.Documents.Contracts;
using TicketTrail.Services.Documents.Helpers;
using TicketTrail.Services.Documents.Models;

namespace TicketTrail.Services.Documents.Internals;

public class PDFGeneratorService : IPDFGeneratorService
{
    private readonly EntityContext dbContext;
    private readonly string uploadDirectory;
    private readonly PDFSectionBuilder sectionBuilder;
    private readonly PDFDocumentBuilder documentBuilder;
    private readonly PDFFileManager fileManager;

    public PDFGeneratorService(
        EntityContext dbContext,
        IConfiguration configuration)
    {
        this.dbContext = dbContext;
        this.uploadDirectory = configuration.GetValue<string>("GenerateReport:Path")!;
        this.sectionBuilder = new PDFSectionBuilder();
        this.documentBuilder = new PDFDocumentBuilder();
        this.fileManager = new PDFFileManager(this.uploadDirectory);
    }

    public async Task<PDFModel> GenerateReport(ReportGenerationOptionsModel model, Guid userId)
    {
        this.InitializeFonts();

        var document = Document.Create(container =>
        {
            this.documentBuilder.CreateLandingPage(container);
            this.documentBuilder.CreateContentPage(container, model, this.sectionBuilder);
        });

        var pdfBytes = document.GeneratePdf();
        var fileName = $"{model.ReportName!.Trim()}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
        var fullPath = await this.fileManager.SavePdfFile(pdfBytes, fileName);

        await this.SaveReportToDatabase(model, userId, fileName, fullPath);

        return new PDFModel
        {
            FileName = fileName,
            File = pdfBytes,
        };
    }

    public async Task<PDFModel> GenerateProjectPdf(ReportFilterModel filter)
    {
        IQueryable<Data.Project> query = this.dbContext.Projects
            .Include(p => p.Tickets)
            .Include(p => p.Incidents);

        if (filter.EntityType == Filtering.Incidents)
        {
            query = query.Where(p => p.Incidents.Any());
        }
        else if (filter.EntityType == Filtering.Tickets)
        {
            query = query.Where(p => p.Tickets.Any());
        }

        this.InitializeFonts();
        var document = this.documentBuilder.CreateSingleSectionDocument(filter, query);
        return await this.fileManager.CreatePdfModel(document, "Project.pdf");
    }

    public async Task<PDFModel> GenerateIncidentsPdf(ReportFilterModel filter)
    {
        var query = this.dbContext.Projects;
        if (filter.EntityType == Filtering.Incidents)
        {
            query.Where(p => p.Incidents.Any());
        }
        else if (filter.EntityType == Filtering.Tickets)
        {
            query.Where(p => p.Tickets.Any());
        }

        this.InitializeFonts();
        var document = this.documentBuilder.CreateSingleSectionDocument(filter, query);
        return await this.fileManager.CreatePdfModel(document, "Incident.pdf");
    }

    public async Task<PDFModel> GenerateTicketsPdf(ReportFilterModel filter)
    {
        var query = this.dbContext.Projects;
        if (filter.EntityType == Filtering.Incidents)
        {
             query.Where(p => p.Incidents.Any());
        }
        else if (filter.EntityType == Filtering.Tickets)
        {
            query.Where(p => p.Tickets.Any());
        }

        this.InitializeFonts();
        var document = this.documentBuilder.CreateSingleSectionDocument(filter, query);
        return await this.fileManager.CreatePdfModel(document, "Tickets.pdf");
    }

    public async Task<PDFModel> GenerateTicketsByStatusPdf(ReportFilterModel filter)
    {
        var query = this.dbContext.Projects;
        if (filter.EntityType == Filtering.Incidents)
        {
            query.Where(p => p.Incidents.Any());
        }
        else if (filter.EntityType == Filtering.Tickets)
        {
            query.Where(p => p.Tickets.Any());
        }

        this.InitializeFonts();
        var document = this.documentBuilder.CreateSingleSectionDocument(filter, query);
        return await this.fileManager.CreatePdfModel(document, "TicketsByStatus.pdf");
    }

    public async Task<PDFModel> GenerateIncidentsBySeverityPdf(ReportFilterModel filter)
    {
        var query = this.dbContext.Projects;
        if (filter.EntityType == Filtering.Incidents)
        {
            query.Where(p => p.Incidents.Any());
        }
        else if (filter.EntityType == Filtering.Tickets)
        {
            query.Where(p => p.Tickets.Any());
        }

        this.InitializeFonts();
        var document = this.documentBuilder.CreateSingleSectionDocument(filter, query);
        return await this.fileManager.CreatePdfModel(document, "IncidentsBySeverity.pdf");
    }

    public async Task<PDFModel> GenerateMonthlyTrendsPdf(ReportFilterModel filter)
    {
        var query = this.dbContext.Projects;
        if (filter.EntityType == Filtering.Incidents)
        {
            query.Where(p => p.Incidents.Any()).Include(p => p.Incidents);
        }
        else if (filter.EntityType == Filtering.Tickets)
        {
            query.Where(p => p.Tickets.Any()).Include(p => p.Tickets);
        }

        this.InitializeFonts();
        var document = this.documentBuilder.CreateSingleSectionDocument(filter, query);
        return await this.fileManager.CreatePdfModel(document, "MonthlyTrends.pdf");
    }

    private async Task SaveReportToDatabase(ReportGenerationOptionsModel model, Guid userId, string fileName, string fullPath)
    {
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
    }

    private void InitializeFonts()
    {
        using var fontStream = File.OpenRead("PDFAssets/Fonts/helvetica.ttf");
        using var fontStreamLight = File.OpenRead("PDFAssets/Fonts/helveticalight.otf");
        FontManager.RegisterFontWithCustomName("Helvetica", fontStream);
        FontManager.RegisterFontWithCustomName("Helvetica Light", fontStreamLight);
    }
}