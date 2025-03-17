using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicketTrail.Presentation.Filters;
using TicketTrail.Presentation.Models;
using TicketTrail.Services.Common.Models.Filtering;
using TicketTrail.Services.Documents.Contracts;

namespace TicketTrail.Presentation.Controllers;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public class DocumentsController : Controller
{
    private readonly IDocumentsService documentsService;
    public DocumentsController(IDocumentsService documentsService)
    {
        this.documentsService = documentsService;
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

        return this.View(model);
    }
}