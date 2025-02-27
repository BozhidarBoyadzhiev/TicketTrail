using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TicketTrail.Data;
using TicketTrail.Services.AuditLog.Contracts;
using TicketTrail.Services.Common.Models.Pagination;
using TicketTrail.Services.Incident.Contracts;

namespace TicketTrail.Presentation.Controllers;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public class IncidentController : Controller
{
    private readonly UserManager<ApplicationUser> userManager;
    private readonly IIncidentService incidentService;
    private readonly IAuditLogService auditLogService;

    public IncidentController(
        IIncidentService projectService,
        UserManager<ApplicationUser> userManager,
        IAuditLogService auditLogService)
    {
        this.incidentService = projectService;
        this.userManager = userManager;
        this.auditLogService = auditLogService;
    }

    [HttpGet("{projectName}/incidents")]
    public async Task<IActionResult> Incidents(string projectName, long projectId, [FromQuery] PaginationModel paginationParams)
    {
        var pagedProjects = await this.incidentService.GetPagedIncidentsAsync(paginationParams);

        this.ViewBag.CurrentPage = pagedProjects.CurrentPage;
        this.ViewBag.TotalPages = pagedProjects.TotalPages;
        this.ViewBag.ActionName = this.ControllerContext.RouteData.Values["action"]!.ToString()!;

        return this.View(pagedProjects.Items);
    }
}