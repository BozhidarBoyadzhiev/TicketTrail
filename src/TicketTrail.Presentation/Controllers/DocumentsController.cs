using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicketTrail.Presentation.Filters;
using TicketTrail.Presentation.Models;
using TicketTrail.Services.Common.Models.Filtering;
using TicketTrail.Services.Documents.Contracts;
using TicketTrail.Services.Documents.Models;

namespace TicketTrail.Presentation.Controllers;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public class DocumentsController : Controller
{
    private readonly IDocumentsService documentsService;
    private readonly IPDFGeneratorService pdfGeneratorService;
    public DocumentsController(IDocumentsService documentsService, IPDFGeneratorService pdfGeneratorService)
    {
        this.documentsService = documentsService;
        this.pdfGeneratorService = pdfGeneratorService;
    }

    [Breadcrumb("Documents")]
    [HttpGet("documents/")]
    public async Task<IActionResult> Documents([FromQuery] ReportFilterModel reportFilterModel)
    {
        var document = await this.documentsService.GetSystemStatistics(reportFilterModel);

        var model = new StatisticsViewModel()
        {
            TotalProjects = document.TotalProjects,
            TotalIncidents = document.TotalIncidents,
            ResolvedIncidents = document.ResolvedIncidents,
            CriticalIncidents = document.CriticalIncidents,
            MediumIncidents = document.MediumIncidents,
            LowIncidents = document.LowIncidents,
            TotalTickets = document.TotalTickets,
            OpenTickets = document.OpenTickets,
            ClosedTickets = document.ClosedTickets,
            OverdueTickets = document.OverdueTickets,
        };

        this.ViewBag.CurrentFilter = reportFilterModel;

        this.ViewBag.GeneratePDFModel = new GeneratePDFViewModel
        {
            ReportName = null!,
            DateRangeAfter = DateTime.Now.AddMonths(-1),
            DateRangeBefore = DateTime.Now,
        };

        return this.View(model);
    }

    [HttpPost("documents/generatepdf")]
    public async Task<IActionResult> GeneratePdf(GeneratePDFViewModel model)
    {
        var options = new ReportGenerationOptionsModel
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
        };

        await this.pdfGeneratorService.GenerateReport(options);
        return this.RedirectToAction(nameof(this.Documents));
    }

    [HttpPost("documents/generate-projects-pdf")]
    public async Task<IActionResult> GenerateProjectPdf()
    {
        var pdfModel = await this.pdfGeneratorService.GenerateProjectPdf();
        return this.File(pdfModel.File!, "application/pdf", pdfModel.FileName);
    }

    [HttpPost("documents/generate-incidents-pdf")]
    public async Task<IActionResult> GenerateIncidentsPdf()
    {
        var pdfModel = await this.pdfGeneratorService.GenerateIncidentsPdf();
        return this.File(pdfModel.File!, "application/pdf", pdfModel.FileName);
    }

    [HttpPost("documents/generate-tickets-pdf")]
    public async Task<IActionResult> GenerateTicketsPdf()
    {
        var pdfModel = await this.pdfGeneratorService.GenerateTicketsPdf();
        return this.File(pdfModel.File!, "application/pdf", pdfModel.FileName);
    }

    [HttpPost("documents/generate-tickets-by-status-pdf")]
    public async Task<IActionResult> GenerateTicketsByStatusPdf()
    {
        var pdfModel = await this.pdfGeneratorService.GenerateTicketsByStatusPdf();
        return this.File(pdfModel.File!, "application/pdf", pdfModel.FileName);
    }

    [HttpPost("documents/generate-incidents-by-severity-pdf")]
    public async Task<IActionResult> GenerateIncidentsBySeverityPdf()
    {
        var pdfModel = await this.pdfGeneratorService.GenerateIncidentsBySeverityPdf();
        return this.File(pdfModel.File!, "application/pdf", pdfModel.FileName);
    }

    [HttpPost("documents/generate-monthly-trends-pdf")]
    public async Task<IActionResult> GenerateMonthlyTrendsPdf()
    {
        var pdfModel = await this.pdfGeneratorService.GenerateMonthlyTrendsPdf();
        return this.File(pdfModel.File!, "application/pdf", pdfModel.FileName);
    }
}