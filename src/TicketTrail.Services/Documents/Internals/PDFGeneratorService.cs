using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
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
    private static readonly Lazy<Task> FontInitialization = new Lazy<Task>(InitializeFontsAsync);
    private readonly EntityContext dbContext;
    private readonly string uploadDirectory;
    private readonly PDFSectionBuilder sectionBuilder;
    private readonly PDFDocumentBuilder documentBuilder;
    private readonly PDFFileManager fileManager;
    private readonly IDocumentsService documentsService;

    public PDFGeneratorService(
        EntityContext dbContext,
        IConfiguration configuration,
        IDocumentsService documentsService,
        UserManager<ApplicationUser> userManager)
    {
        this.dbContext = dbContext;
        this.documentsService = documentsService;
        this.uploadDirectory = configuration.GetValue<string>("GenerateReport:Path")!;
        this.sectionBuilder = new PDFSectionBuilder(userManager);
        this.documentBuilder = new PDFDocumentBuilder();
        this.fileManager = new PDFFileManager(this.uploadDirectory);
    }

    public async Task<PDFModel> GenerateReport(ReportGenerationOptionsModel model, Guid userId)
    {
        var projectsQuery = this.dbContext.Projects
            .AsSplitQuery()
            .Where(p =>
                (p.CreatedOn >= model.DateRangeAfter && p.CreatedOn <= model.DateRangeBefore) ||
                p.Incidents.Any(i => i.CreatedOn >= model.DateRangeAfter && i.CreatedOn <= model.DateRangeBefore) ||
                p.Tickets.Any(t => t.CreatedOn >= model.DateRangeAfter && t.CreatedOn <= model.DateRangeBefore))
            .Include(p => p.AssignedProjMaster)
            .Include(p => p.Incidents)
            .ThenInclude(i => i.AssignedUsers)
            .Include(p => p.Tickets)
            .ThenInclude(t => t.Incident!)
            .ThenInclude(t => t.AssignedUsers)
            .AsNoTracking();

        var incidentsQuery = this.dbContext.Incidents
            .AsSplitQuery()
            .Where(i =>
                i.CreatedOn >= model.DateRangeAfter && i.CreatedOn <= model.DateRangeBefore)
            .Include(i => i.Project)
            .Include(i => i.AssignedUsers)
            .Include(i => i.Tickets)
            .AsNoTracking();

        var ticketsQuery = this.dbContext.Tickets
            .AsSplitQuery()
            .Where(t =>
                t.CreatedOn >= model.DateRangeAfter && t.CreatedOn <= model.DateRangeBefore)
            .Include(t => t.Project)
            .Include(t => t.AssignedUsers)
            .Include(t => t.Incident)
            .AsNoTracking();

        var projects = await projectsQuery.ToListAsync();
        var incidents = await incidentsQuery.ToListAsync();
        var tickets = await ticketsQuery.ToListAsync();
        var yearlyData = await this.GetYearlyDataAsync();

        await FontInitialization.Value;

        var document = Document.Create(container =>
        {
            _ = this.documentBuilder.CreateLandingPage(container);
            _ = this.documentBuilder.CreateContentPage(container, model, this.sectionBuilder, projects, incidents, tickets, yearlyData);
        });

        var pdfBytes = document.GeneratePdf();
        var fileName = $"{model.ReportName!.Trim()}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
        await this.fileManager.SavePdfFile(pdfBytes, fileName);

        await this.SaveReportToDatabase(model, userId, fileName);

        return new PDFModel
        {
            FileName = fileName,
            File = pdfBytes,
        };
    }

    public async Task<PDFModel> GenerateProjectPdf(ReportFilterModel filter)
    {
        var query = this.ProjectFilters(filter);

        await FontInitialization.Value;
        var document = this.documentBuilder.CreateSingleSectionDocument(filter, query);
        return await this.fileManager.CreatePdfModel(await document, "Project.pdf");
    }

    public async Task<PDFModel> GenerateIncidentsPdf(ReportFilterModel filter)
    {
        IQueryable<Data.Incident> incidents = this.dbContext.Incidents.AsNoTracking()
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

        await FontInitialization.Value;
        var document = this.documentBuilder.CreateSingleSectionDocument(filter, incidents);
        return await this.fileManager.CreatePdfModel(await document, "Incident.pdf");
    }

    public async Task<PDFModel> GenerateTicketsPdf(ReportFilterModel filter)
    {
        IQueryable<Data.Ticket> tickets = this.dbContext.Tickets.AsNoTracking()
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

        await FontInitialization.Value;
        var document = this.documentBuilder.CreateSingleSectionDocument(filter, tickets);
        return await this.fileManager.CreatePdfModel(await document, "Ticket.pdf");
    }

    public async Task<PDFModel> GenerateTicketsByStatusPdf(ReportFilterModel filter)
    {
        IQueryable<Data.Ticket> tickets = this.dbContext.Tickets
            .Include(t => t.Incident)
            .AsNoTracking();

        filter.EntityType = Filtering.Tickets;

        if (filter.CreatedAfter.HasValue && filter.CreatedBefore.HasValue)
        {
            tickets = tickets.Where(i => i.CreatedOn >= filter.CreatedAfter.Value && i.CreatedOn <= filter.CreatedBefore.Value);
        }

        await FontInitialization.Value;
        var document = this.documentBuilder.CreateSingleSectionDocument(filter, tickets, "ticketbystatus");
        return await this.fileManager.CreatePdfModel(await document, "TicketsByStatus.pdf");
    }

    public async Task<PDFModel> GenerateIncidentsBySeverityPdf(ReportFilterModel filter)
    {
        IQueryable<Data.Incident> incidents = this.dbContext.Incidents.AsNoTracking();

        filter.EntityType = Filtering.Incidents;

        if (filter.CreatedAfter.HasValue && filter.CreatedBefore.HasValue)
        {
            incidents = incidents.Where(i => i.CreatedOn >= filter.CreatedAfter.Value && i.CreatedOn <= filter.CreatedBefore.Value);
        }

        await FontInitialization.Value;
        var document = this.documentBuilder.CreateSingleSectionDocument(filter, incidents, "incidentsbyseverity");
        return await this.fileManager.CreatePdfModel(await document, "IncidentsBySeverity.pdf");
    }

    public async Task<PDFModel> GenerateMonthlyTrendsPdf()
    {
        var data = await this.documentsService.GetMonthlyTrends();

        await FontInitialization.Value;
        var document = await this.documentBuilder.CreateSingleSectionDocument<Data.Project>(monthlyTrend: Task.FromResult(data));
        return await this.fileManager.CreatePdfModel(document, "LastSixMonths.pdf");
    }

    private static async Task InitializeFontsAsync()
    {
        using var fontStream = File.OpenRead("PDFAssets/Fonts/helvetica.ttf");
        using var fontStreamLight = File.OpenRead("PDFAssets/Fonts/helveticalight.otf");
        FontManager.RegisterFontWithCustomName("Helvetica", fontStream);
        FontManager.RegisterFontWithCustomName("Helvetica Light", fontStreamLight);
    }

    private IQueryable<Data.Project> ProjectFilters(ReportFilterModel filter)
    {
        IQueryable<Data.Project> query = this.dbContext.Projects.AsNoTracking()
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

    private async Task<List<YearlyReportDataModel>> GetYearlyDataAsync()
    {
        var yearAgo = DateTime.Now.AddYears(-1).AddMonths(1);
        var today = DateTime.Now.AddMonths(1);

        var allMonths = this.GenerateAllMonths(yearAgo);

        var monthlyData = await this.GetMonthlyCountsAsync(yearAgo, today);

        var yearlyData = allMonths
            .GroupJoin(
                monthlyData,
                m => new { m.Year, m.Month },
                d => new { d.Year, d.Month },
                (m, data) => data.FirstOrDefault() ?? new YearlyReportDataModel
                {
                    Year = m.Year,
                    Month = m.Month,
                    AllTasks = 0,
                })
            .OrderBy(x => x.Year)
            .ThenBy(x => x.Month)
            .ToList();

        return yearlyData;
    }

    private List<YearlyReportDataModel> GenerateAllMonths(DateTime startDate)
    {
        return Enumerable.Range(0, 12)
            .Select(i => new YearlyReportDataModel
            {
                Year = startDate.AddMonths(i).Year,
                Month = startDate.AddMonths(i).Month,
                AllTasks = 0,
            })
            .ToList();
    }

    private async Task<List<YearlyReportDataModel>> GetMonthlyCountsAsync(DateTime startDate, DateTime endDate)
    {
        return await this.dbContext.Projects
            .Where(p => p.CreatedOn >= startDate && p.CreatedOn <= endDate)
            .Select(p => new YearlyReportDataModel { Year = p.CreatedOn!.Value.Year, Month = p.CreatedOn!.Value.Month, Type = "Project" })
            .Concat(
                this.dbContext.Incidents
                    .Where(i => i.CreatedOn >= startDate && i.CreatedOn <= endDate)
                    .Select(i => new YearlyReportDataModel { Year = i.CreatedOn!.Value.Year, Month = i.CreatedOn!.Value.Month, Type = "Incident" }))
            .Concat(
                this.dbContext.Tickets
                    .Where(t => t.CreatedOn >= startDate && t.CreatedOn <= endDate)
                    .Select(t => new YearlyReportDataModel { Year = t.CreatedOn!.Value.Year, Month = t.CreatedOn!.Value.Month, Type = "Ticket" }))
            .GroupBy(x => new { x.Year, x.Month })
            .Select(g => new YearlyReportDataModel
            {
                Year = g.Key.Year,
                Month = g.Key.Month,
                AllTasks = g.Count(x => x.Type == "Project")
                           + g.Count(x => x.Type == "Incident")
                           + g.Count(x => x.Type == "Ticket"),
            })
            .ToListAsync();
    }

    private async Task SaveReportToDatabase(ReportGenerationOptionsModel model, Guid userId, string fileName)
    {
        var generateReport = new Data.GenerateReport
        {
            ReportName = model.ReportName,
            DateRangeAfter = model.DateRangeAfter,
            DateRangeBefore = model.DateRangeBefore,
            IncludeProjectSummary = model.IncludeProjectSummary,
            IncludeMonthlyTrends = model.IncludeMonthlyTrends,
            IncludeUserAssignments = model.IncludeUserAssignments,
            IncludeResolutionTimes = model.IncludeAnalyzeIncidents,
            IncludePriorityDistribution = model.IncludePriorityDistribution,
            IncludeDeadlineCompliance = model.IncludeDeadlineCompliance,
            FilePath = Path.Combine(this.uploadDirectory, fileName),
            GeneratedBy = userId,
            CreatedOn = DateTime.Now,
        };

        this.dbContext.GenerateReports.Add(generateReport);
        await this.dbContext.SaveChangesAsync();
    }
}