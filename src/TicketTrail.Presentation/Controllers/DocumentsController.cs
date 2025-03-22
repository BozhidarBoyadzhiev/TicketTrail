using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using TicketTrail.Data;
using TicketTrail.Presentation.Filters;
using TicketTrail.Presentation.Models;
using TicketTrail.Services.AuditLog.Contracts;
using TicketTrail.Services.Common.Models.Filtering;
using TicketTrail.Services.Common.Models.Pagination;
using TicketTrail.Services.Documents.Contracts;
using TicketTrail.Services.Documents.Models;

namespace TicketTrail.Presentation.Controllers;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public class DocumentsController : Controller
{
    private readonly IDocumentsService documentsService;
    private readonly IPDFGeneratorService pdfGeneratorService;
    private readonly UserManager<ApplicationUser> userManager;
    private readonly IAuditLogService auditLogService;
    public DocumentsController(
        IConfiguration configuration,
        IDocumentsService documentsService,
        IPDFGeneratorService pdfGeneratorService,
        UserManager<ApplicationUser> userManager,
        IAuditLogService auditLogService)
    {
        this.documentsService = documentsService;
        this.pdfGeneratorService = pdfGeneratorService;
        this.userManager = userManager;
        this.auditLogService = auditLogService;
    }

    [Breadcrumb("Documents")]
    [HttpGet("documents/")]
    public async Task<IActionResult> Documents(
        [FromQuery] PaginationModel paginationParams,
        [FromQuery] ReportFilterModel reportFilterModel,
        [FromQuery] GeneratedReportsFilterModel generatedReportsFilterModel)
    {
        var document = await this.documentsService.GetSystemStatistics(paginationParams, reportFilterModel, generatedReportsFilterModel);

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
            Reports = document.ReportData,
        };

        var paginationViewModel = new PaginationViewModel
        {
            CurrentPage = document.ReportData.CurrentPage,
            TotalPages = document.ReportData.TotalPages,
            ActionName = this.ControllerContext.RouteData.Values["action"]!.ToString()!,
            RouteValues = new Dictionary<string, string>(),
        };

        foreach (var prop in typeof(GeneratedReportsFilterModel).GetProperties())
        {
            var value = prop.GetValue(generatedReportsFilterModel);
            if (value != null)
            {
                paginationViewModel.RouteValues.Add(prop.Name, value.ToString()!);
            }
        }

        var filterWithDefaults = new ReportFilterModel
        {
            EntityType = reportFilterModel.EntityType,
            Status = reportFilterModel.Status,
            CreatedAfter = reportFilterModel.CreatedAfter ?? DateTime.Now.AddMonths(-1),
            CreatedBefore = reportFilterModel.CreatedBefore ?? DateTime.Now,
        };

        this.ViewBag.CurrentFilterDocuments = filterWithDefaults;
        this.ViewBag.CurrentFilterGeneratedReports = generatedReportsFilterModel;
        this.ViewBag.GeneratePDFModel = new GeneratePDFViewModel
        {
            DateRangeAfter = DateTime.Now.AddMonths(-1),
            DateRangeBefore = DateTime.Now,
        };
        this.ViewBag.PaginationModel = paginationViewModel;

        return this.View(model);
    }

    [HttpGet("{fileName}")]
    public async Task<IActionResult> GetUploadedFile(string fileName)
    {
        if (!System.IO.File.Exists(fileName))
        {
            return this.NotFound();
        }

        var contentType = this.GetContentType(fileName);
        var fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
        return this.File(fileStream, contentType);
    }

    [HttpPost("report/delete")]
    public async Task<IActionResult> Delete(long reportId)
    {
        var report = await this.documentsService.GetReportById(reportId);

        if (!this.ModelState.IsValid)
        {
            return this.RedirectToAction(nameof(this.Documents));
        }

        this.TempData["TicketMessageText"] = Common.Ticket.DeletionOfTicketSuccessMessage;
        this.TempData["TicketMessageVariant"] = "success";

        await this.auditLogService.RecordCreateAuditLogAsync<Data.GenerateReport>(this, report!);
        await this.documentsService.DeleteReportAsync(reportId);

        return this.RedirectToAction(nameof(this.Documents));
    }

    [HttpPost("documents/generatepdf")]
    public async Task<IActionResult> GeneratePdf(GeneratePDFViewModel model)
    {
        var user = await this.userManager.GetUserAsync(this.User);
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

        await this.auditLogService.RecordCreateAuditLogAsync<ReportGenerationOptionsModel>(this, options);

        await this.pdfGeneratorService.GenerateReport(options, user!.Id);
        return this.RedirectToAction(nameof(this.Documents));
    }

    [HttpPost("documents/generate-projects-pdf")]
    public async Task<IActionResult> GenerateProjectPdf(ReportFilterModel filter)
    {
        var pdfModel = await this.pdfGeneratorService.GenerateProjectPdf(filter);
        return this.File(pdfModel.File!, "application/pdf", pdfModel.FileName);
    }

    [HttpPost("documents/generate-incidents-pdf")]
    public async Task<IActionResult> GenerateIncidentsPdf(ReportFilterModel filter)
    {
        var pdfModel = await this.pdfGeneratorService.GenerateIncidentsPdf(filter);
        return this.File(pdfModel.File!, "application/pdf", pdfModel.FileName);
    }

    [HttpPost("documents/generate-tickets-pdf")]
    public async Task<IActionResult> GenerateTicketsPdf(ReportFilterModel filter)
    {
        var pdfModel = await this.pdfGeneratorService.GenerateTicketsPdf(filter);
        return this.File(pdfModel.File!, "application/pdf", pdfModel.FileName);
    }

    [HttpPost("documents/generate-tickets-by-status-pdf")]
    public async Task<IActionResult> GenerateTicketsByStatusPdf()
    {
        var currentFilter = this.ViewBag.CurrentFilterDocuments as ReportFilterModel ?? new ReportFilterModel();
        var pdfModel = await this.pdfGeneratorService.GenerateTicketsByStatusPdf(currentFilter);
        return this.File(pdfModel.File!, "application/pdf", pdfModel.FileName);
    }

    [HttpPost("documents/generate-incidents-by-severity-pdf")]
    public async Task<IActionResult> GenerateIncidentsBySeverityPdf()
    {
        var currentFilter = this.ViewBag.CurrentFilterDocuments as ReportFilterModel ?? new ReportFilterModel();
        var pdfModel = await this.pdfGeneratorService.GenerateIncidentsBySeverityPdf(currentFilter);
        return this.File(pdfModel.File!, "application/pdf", pdfModel.FileName);
    }

    [HttpPost("documents/generate-monthly-trends-pdf")]
    public async Task<IActionResult> GenerateMonthlyTrendsPdf()
    {
        var currentFilter = this.ViewBag.CurrentFilterDocuments as ReportFilterModel ?? new ReportFilterModel();
        var pdfModel = await this.pdfGeneratorService.GenerateMonthlyTrendsPdf(currentFilter);
        return this.File(pdfModel.File!, "application/pdf", pdfModel.FileName);
    }

    private string GetContentType(string path)
    {
        var provider = new Microsoft.AspNetCore.StaticFiles.FileExtensionContentTypeProvider();
        if (!provider.TryGetContentType(path, out var contentType))
        {
            contentType = "application/octet-stream";
        }

        return contentType;
    }
}