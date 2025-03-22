using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using QuestPDF.Drawing;
using QuestPDF.Fluent;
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
        var query = this.ProjectFilters(filter);

        this.InitializeFonts();
        var document = this.documentBuilder.CreateSingleSectionDocument(filter, query);
        return await this.fileManager.CreatePdfModel(await document, "Project.pdf");
    }

    public async Task<PDFModel> GenerateIncidentsPdf(ReportFilterModel filter)
    {
        IQueryable<Data.Incident> incidents = this.dbContext.Incidents
            .Include(i => i.AssignedUsers)
            .Include(i => i.Tickets);

        filter.EntityType = Filtering.Incidents;

        if (filter.CreatedAfter.HasValue && filter.CreatedBefore.HasValue)
        {
            incidents = incidents.Where(i => i.CreatedOn >= filter.CreatedAfter.Value && i.CreatedOn <= filter.CreatedBefore.Value);
        }

        if (!string.IsNullOrEmpty(filter.Status))
        {
            incidents = incidents.Where(i => i.Status == filter.Status);
        }

        this.InitializeFonts();
        var document = this.documentBuilder.CreateSingleSectionDocument(filter, incidents);
        return await this.fileManager.CreatePdfModel(await document, "Incident.pdf");
    }

    public async Task<PDFModel> GenerateTicketsPdf(ReportFilterModel filter)
    {
        IQueryable<Data.Ticket> tickets = this.dbContext.Tickets
            .Include(t => t.Incident)
            .Include(i => i.AssignedUsers);

        filter.EntityType = Filtering.Tickets;

        if (filter.CreatedAfter.HasValue && filter.CreatedBefore.HasValue)
        {
            tickets = tickets.Where(i => i.CreatedOn >= filter.CreatedAfter.Value && i.CreatedOn <= filter.CreatedBefore.Value);
        }

        if (!string.IsNullOrEmpty(filter.Status))
        {
            tickets = tickets.Where(i => i.Status == filter.Status);
        }

        this.InitializeFonts();
        var document = this.documentBuilder.CreateSingleSectionDocument(filter, tickets);
        return await this.fileManager.CreatePdfModel(await document, "Ticket.pdf");
    }

    public async Task<PDFModel> GenerateTicketsByStatusPdf(ReportFilterModel filter)
    {
        IQueryable<Data.Incident> incidents = this.dbContext.Incidents
            .Include(i => i.AssignedUsers)
            .Include(i => i.Tickets);

        filter.EntityType = Filtering.Incidents;

        if (filter.CreatedAfter.HasValue && filter.CreatedBefore.HasValue)
        {
            incidents = incidents.Where(i => i.CreatedOn >= filter.CreatedAfter.Value && i.CreatedOn <= filter.CreatedBefore.Value);
        }

        if (!string.IsNullOrEmpty(filter.Status))
        {
            incidents = incidents.Where(i => i.Status == filter.Status);
        }

        this.InitializeFonts();
        var document = this.documentBuilder.CreateSingleSectionDocument(filter, incidents);
        return await this.fileManager.CreatePdfModel(await document, "Incident.pdf");
    }

    public async Task<PDFModel> GenerateIncidentsBySeverityPdf(ReportFilterModel filter)
    {
        IQueryable<Data.Incident> incidents = this.dbContext.Incidents
            .Include(i => i.AssignedUsers)
            .Include(i => i.Tickets);

        filter.EntityType = Filtering.Incidents;

        if (filter.CreatedAfter.HasValue && filter.CreatedBefore.HasValue)
        {
            incidents = incidents.Where(i => i.CreatedOn >= filter.CreatedAfter.Value && i.CreatedOn <= filter.CreatedBefore.Value);
        }

        if (!string.IsNullOrEmpty(filter.Status))
        {
            incidents = incidents.Where(i => i.Status == filter.Status);
        }

        this.InitializeFonts();
        var document = this.documentBuilder.CreateSingleSectionDocument(filter, incidents);
        return await this.fileManager.CreatePdfModel(await document, "Incident.pdf");
    }

    public async Task<PDFModel> GenerateMonthlyTrendsPdf(ReportFilterModel filter)
    {
        IQueryable<Data.Incident> incidents = this.dbContext.Incidents
            .Include(i => i.AssignedUsers)
            .Include(i => i.Tickets);

        filter.EntityType = Filtering.Incidents;

        if (filter.CreatedAfter.HasValue && filter.CreatedBefore.HasValue)
        {
            incidents = incidents.Where(i => i.CreatedOn >= filter.CreatedAfter.Value && i.CreatedOn <= filter.CreatedBefore.Value);
        }

        if (!string.IsNullOrEmpty(filter.Status))
        {
            incidents = incidents.Where(i => i.Status == filter.Status);
        }

        this.InitializeFonts();
        var document = this.documentBuilder.CreateSingleSectionDocument(filter, incidents);
        return await this.fileManager.CreatePdfModel(await document, "Incident.pdf");
    }

    private IQueryable<Data.Project> ProjectFilters(ReportFilterModel filter)
    {
        IQueryable<Data.Project> query = this.dbContext.Projects
            .Include(p => p.Incidents).ThenInclude(i => i.AssignedUsers)
            .Include(p => p.Tickets).ThenInclude(i => i.AssignedUsers);

        if (filter.CreatedAfter.HasValue && filter.CreatedBefore.HasValue)
        {
            query = query.Where(p => p.CreatedOn >= filter.CreatedAfter.Value && p.CreatedOn <= filter.CreatedBefore.Value);
        }

        if (filter.EntityType == Filtering.Incidents)
        {
            query = query.Where(p => p.Incidents.Any());

            if (filter.CreatedAfter.HasValue && filter.CreatedBefore.HasValue)
            {
                query = query.Where(p => p.Incidents.Any(i => i.CreatedOn >= filter.CreatedAfter.Value && i.CreatedOn <= filter.CreatedBefore.Value));
            }

            if (!string.IsNullOrEmpty(filter.Status))
            {
                query = query.Where(p => p.Incidents.Any(i => i.Status == filter.Status));
            }
        }
        else if (filter.EntityType == Filtering.Tickets)
        {
            query = query.Where(p => p.Tickets.Any());

            if (filter.CreatedAfter.HasValue && filter.CreatedBefore.HasValue)
            {
                query = query.Where(p => p.Tickets.Any(t => t.CreatedOn >= filter.CreatedAfter.Value && t.CreatedOn <= filter.CreatedBefore.Value));
            }

            if (!string.IsNullOrEmpty(filter.Status))
            {
                query = query.Where(p => p.Tickets.Any(t => t.Status == filter.Status));
            }
        }

        return query;
    }

    private void InitializeFonts()
    {
        using var fontStream = File.OpenRead("PDFAssets/Fonts/helvetica.ttf");
        using var fontStreamLight = File.OpenRead("PDFAssets/Fonts/helveticalight.otf");
        FontManager.RegisterFontWithCustomName("Helvetica", fontStream);
        FontManager.RegisterFontWithCustomName("Helvetica Light", fontStreamLight);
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
}