using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TicketTrail.Common;
using TicketTrail.Data;
using TicketTrail.Presentation.Models;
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

        this.ViewBag.ProjectName = projectName;
        this.ViewBag.ProjectId = projectId;
        this.ViewBag.CurrentPage = pagedProjects.CurrentPage;
        this.ViewBag.TotalPages = pagedProjects.TotalPages;
        this.ViewBag.ActionName = this.ControllerContext.RouteData.Values["action"]!.ToString()!;

        return this.View(pagedProjects.Items);
    }

    [HttpGet("{projectName}/incidents/create")]
    public async Task<IActionResult> Create(string projectName, long projectId)
    {
        var users = await this.userManager.Users.ToListAsync();
        var userSelectList = users.Select(u => new SelectListItem
        {
            Value = u.Email,
            Text = u.Email,
        }).ToList();

        var incident = new IncidentViewModel()
        {
            AvailableUsers = userSelectList,
            ProjectName = projectName,
            ProjectId = projectId,
        };

        return this.View(incident);
    }

    [HttpPost("{projectName}/incidents/create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string projectName, IncidentViewModel viewModel)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View(viewModel);
        }

        var email = this.User.FindFirstValue(ClaimTypes.Email);

        var incident = new Data.Incident
        {
            Title = viewModel.Title!,
            Description = viewModel.Description,
            Status = viewModel.Status,
            Severity = viewModel.Severity,
            RootCause = viewModel.RootCause,
            CreatedBy = email,
            CreatedOn = DateTime.UtcNow,
            ProjectId = viewModel.ProjectId,
        };

        if (viewModel.AssignedUserEmails != null && viewModel.AssignedUserEmails.Any())
        {
            var assignedUsers = await this.userManager.Users
                .Where(u => viewModel.AssignedUserEmails.Contains(u.Email!))
                .ToListAsync();

            foreach (var assignedUser in assignedUsers)
            {
                incident.AssignedUsers.Add(assignedUser);
            }
        }

        this.TempData["MessageText"] = Common.Incident.CreationOfIncidentSuccessMessage;
        this.TempData["MessageVariant"] = "success";

        var user = await this.userManager.GetUserAsync(this.User);

        var currentUrl = System.Web.HttpUtility.UrlDecode(this.HttpContext.Request.Path);
        var actionName = this.ControllerContext.ActionDescriptor.ActionName;
        await this.auditLogService.LogActionAsync(
            user!.Email!,
            actionName,
            currentUrl,
            null!,
            new { incident.Title, incident.Description });

        await this.incidentService.CreateIncidentAsync(incident);

        return this.RedirectToAction(nameof(this.Incidents), new { projectName, viewModel.ProjectId });
    }
}