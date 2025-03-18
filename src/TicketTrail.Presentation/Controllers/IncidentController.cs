using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TicketTrail.Data;
using TicketTrail.Presentation.Filters;
using TicketTrail.Presentation.Models;
using TicketTrail.Services.AuditLog.Contracts;
using TicketTrail.Services.Common.Models.Filtering;
using TicketTrail.Services.Common.Models.Pagination;
using TicketTrail.Services.Identity.Constants;
using TicketTrail.Services.Incident.Contracts;

namespace TicketTrail.Presentation.Controllers;

[Authorize(Roles = "Admin,ProjectManager,QaTester")]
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

    [Authorize(Roles = "Admin,ProjectManager")]
    [Breadcrumb("Incidents")]
    [HttpGet("{projectName}/incidents")]
    public async Task<IActionResult> Incidents(
        string projectName,
        long projectId,
        [FromQuery] PaginationModel paginationParams,
        [FromQuery] IncidentFilterModel filterModel)
    {
        var pagedIncidents = await this.incidentService.GetFilteredPagedIncidentsAsync(projectId, paginationParams, filterModel);

        var paginationViewModel = new PaginationViewModel
        {
            CurrentPage = pagedIncidents.CurrentPage,
            TotalPages = pagedIncidents.TotalPages,
            ActionName = this.ControllerContext.RouteData.Values["action"]!.ToString()!,
            RouteValues = new Dictionary<string, string>(),
        };

        paginationViewModel.RouteValues.Add("projectName", projectName);
        paginationViewModel.RouteValues.Add("projectId", projectId.ToString());

        foreach (var prop in typeof(IncidentFilterModel).GetProperties())
        {
            var value = prop.GetValue(filterModel);
            if (value != null)
            {
                paginationViewModel.RouteValues.Add(prop.Name, value.ToString()!);
            }
        }

        this.ViewBag.ProjectName = projectName;
        this.ViewBag.ProjectId = projectId;
        this.ViewBag.CurrentFilter = filterModel;
        this.ViewBag.PaginationModel = paginationViewModel;

        this.TempData["IncidentSourcePage"] = "Incidents";

        return this.View(pagedIncidents.Items);
    }

    [Breadcrumb("ViewIncident")]
    [HttpGet("{projectName}/incidents/view")]
    public async Task<IActionResult> Read(string projectName, long incidentId)
    {
        var user = await this.userManager.GetUserAsync(this.User);
        var incidentDb = await this.incidentService.GetIncidentByIdAsync(incidentId);
        if (incidentDb == null)
        {
            return this.NotFound();
        }

        var users = await this.userManager.Users.ToListAsync();
        var availableUsers = users
            .Select(u => new SelectListItem
            {
                Value = u.Email,
                Text = u.Email,
            }).ToList();

        var incidentViewModel = new IncidentViewModel()
        {
            Id = incidentId,
            Title = incidentDb.Title,
            Description = incidentDb.Description,
            Data = incidentDb.Data,
            Status = incidentDb.Status,
            Severity = incidentDb.Severity,
            RootCause = incidentDb.RootCause,
            Resolution = incidentDb.Resolution,
            CreatedOn = incidentDb.CreatedOn,
            TicketCount = incidentDb.Tickets.Count(),
            Tickets = incidentDb.Tickets.Select(t => new TicketViewModel
            {
                Id = (int)t.Id,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status,
                Priority = t.Priority,
                DueTo = t.DueTo,
                CreatedOn = t.CreatedOn,
            }).ToList(),
            ProjectName = projectName,
            ProjectId = incidentDb.ProjectId,
        };

        incidentViewModel.AssignedUserEmails = (incidentDb.AssignedUsers?
            .Select(u => u.Email)
            .ToList() ?? new List<string>()!)!;
        incidentViewModel.AvailableUsers = availableUsers;

        this.TempData["IncidentSourcePage"] = "Read";

        return await this.CheckUserAccess(incidentViewModel, incidentDb, user!);
    }

    [Authorize(Roles = "Admin,ProjectManager")]
    [Breadcrumb("CreateIncident")]
    [HttpGet("{projectName}/incidents/create")]
    public async Task<IActionResult> Create(string projectName, long projectId)
    {
        var admins = await this.userManager.GetUsersInRoleAsync(DefaultRoles.Admin);
        var projectManagers = await this.userManager.GetUsersInRoleAsync(DefaultRoles.ProjectManager);
        var qaTesters = await this.userManager.GetUsersInRoleAsync(DefaultRoles.QaTester);

        var combinedUsers = admins.Union(projectManagers).Union(qaTesters).ToList();

        var userSelectList = combinedUsers.Select(u => new SelectListItem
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

    [Breadcrumb("UpdateIncident")]
    [HttpGet("{projectName}/incidents/update")]
    public async Task<IActionResult> Update(string projectName, long projectId, long incidentId)
    {
        var user = await this.userManager.GetUserAsync(this.User);
        var incidentDb = await this.incidentService.GetIncidentByIdAsync(incidentId);
        if (incidentDb == null)
        {
            return this.NotFound();
        }

        var admins = await this.userManager.GetUsersInRoleAsync(DefaultRoles.Admin);
        var projectManagers = await this.userManager.GetUsersInRoleAsync(DefaultRoles.ProjectManager);
        var qaTesters = await this.userManager.GetUsersInRoleAsync(DefaultRoles.QaTester);

        var combinedUsers = admins.Union(projectManagers).Union(qaTesters).ToList();

        var incident = new IncidentViewModel()
        {
            Id = incidentDb!.Id,
            ProjectId = projectId,
            Title = incidentDb!.Title,
            Description = incidentDb!.Description,
            Data = incidentDb.Data,
            ResolvedOn = incidentDb!.ResolvedOn,
            Status = incidentDb!.Status,
            Severity = incidentDb!.Severity,
            RootCause = incidentDb!.RootCause,
            Resolution = incidentDb!.Resolution,
            AssignedUserEmails = (incidentDb.AssignedUsers?.Select(u => u.Email).ToList() ?? new List<string?>())!,
        };

        incident.AvailableUsers = combinedUsers.Select(u => new SelectListItem
        {
            Value = u.Email,
            Text = u.Email,
            Selected = incident.AssignedUserEmails.Contains(u.Email!),
        }).ToList();

        if (this.TempData.Peek("IncidentSourcePage") == null)
        {
            this.TempData["IncidentSourcePage"] = "Update";
        }
        else
        {
            this.TempData.Keep("IncidentSourcePage");
        }

        return await this.CheckUserAccess(incident, incidentDb, user!);
    }

    [Authorize(Roles = "Admin,ProjectManager")]
    [HttpPost("{projectName}/incidents/create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string projectName, IncidentViewModel viewModel)
    {
        var user = await this.userManager.GetUserAsync(this.User);
        if (!this.ModelState.IsValid)
        {
            return this.View(viewModel);
        }

        var email = this.User.FindFirstValue(ClaimTypes.Email);

        var incident = new Data.Incident
        {
            Title = viewModel.Title!,
            Description = viewModel.Description,
            Data = viewModel.Data,
            Status = viewModel.Status,
            Severity = viewModel.Severity,
            RootCause = viewModel.RootCause,
            CreatedBy = email,
            CreatedOn = DateTime.Now,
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

        if (viewModel.AssignedUserEmails == null)
        {
            incident.AssignedUsers.Add(user!);
        }

        await this.incidentService.CreateIncidentAsync(incident);

        await this.auditLogService.RecordCreateAuditLogAsync<Incident>(this, incident);

        this.TempData["MessageText"] = Common.Incident.CreationOfIncidentSuccessMessage;
        this.TempData["MessageVariant"] = "success";

        return this.RedirectToAction(nameof(this.Incidents), new { projectName, viewModel.ProjectId });
    }

    [HttpPost("{projectName}/incidents/update")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(string projectName, IncidentViewModel viewModel)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View(viewModel);
        }

        var email = this.User.FindFirstValue(ClaimTypes.Email);

        if (!string.IsNullOrWhiteSpace(viewModel.Resolution))
        {
            viewModel.ResolvedOn = DateTime.Now;
            viewModel.Status = Common.Incident.ClosedText;
        }
        else
        {
            viewModel.ResolvedOn = null;
        }

        var incident = new Data.Incident
        {
            Id = viewModel.Id,
            Title = viewModel.Title!,
            Description = viewModel.Description,
            Data = viewModel.Data,
            Status = viewModel.Status,
            Severity = viewModel.Severity,
            RootCause = viewModel.RootCause,
            ResolvedOn = viewModel.ResolvedOn,
            Resolution = viewModel.Resolution,
            UpdatedBy = email,
            UpdatedOn = DateTime.Now,
        };

        await this.auditLogService.RecordUpdateAuditLogAsync<Incident, IncidentViewModel>(this, viewModel);

        var selectedEmails = viewModel.AssignedUserEmails ?? new List<string>();
        incident.AssignedUsers.Clear();

        foreach (var userEmail in selectedEmails)
        {
            var assignedUser = await this.userManager.FindByEmailAsync(userEmail);
            if (assignedUser != null)
            {
                incident.AssignedUsers.Add(assignedUser);
            }
        }

        await this.incidentService.UpdateIncidentAsync(incident);

        this.TempData.Keep("IncidentSourcePage");
        if (this.TempData.ContainsKey("IncidentSourcePage"))
        {
            string sourcePage = this.TempData["IncidentSourcePage"]!.ToString()!;
            if (sourcePage == "Read")
            {
                this.TempData["IncidentSourcePage"] = string.Empty;
                return this.RedirectToAction(nameof(this.Read), new { projectName, incidentId = viewModel.Id });
            }
        }

        this.TempData["IncidentSourcePage"] = string.Empty;
        this.TempData["MessageText"] = Common.Incident.UpdateOfIncidentSuccessMessage;
        this.TempData["MessageVariant"] = "success";
        return this.RedirectToAction(nameof(this.Incidents), new { projectName, viewModel.ProjectId });
    }

    [HttpPost("{projectName}/incidents/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string projectName, long projectId, long incidentId)
    {
        if (!this.ModelState.IsValid)
        {
            return this.RedirectToAction(nameof(this.Incidents), new { projectName, projectId });
        }

        await this.auditLogService.RecordDeleteAuditLogAsync<Incident>(this, incidentId);

        this.TempData["MessageText"] = Common.Incident.DeletionOfIncidentSuccessMessage;
        this.TempData["MessageVariant"] = "success";

        await this.incidentService.DeleteIncidentAsync(incidentId);

        if (this.TempData.ContainsKey("IncidentSourcePage"))
        {
            string sourcePage = this.TempData["IncidentSourcePage"]!.ToString()!;
            if (sourcePage == "Read")
            {
                this.TempData["IncidentSourcePage"] = string.Empty;
                return this.RedirectToAction("Inbox", "Inbox");
            }
        }

        this.TempData["IncidentSourcePage"] = string.Empty;
        return this.RedirectToAction(nameof(this.Incidents), new { projectName, projectId });
    }

    private async Task<IActionResult> CheckUserAccess(IncidentViewModel incident, Incident incidentDb, ApplicationUser user)
    {
        bool isAdmin = await this.userManager.IsInRoleAsync(user!, DefaultRoles.Admin);
        bool isAssignedToUser = incident.AssignedUserEmails!.Contains(user!.Email!);
        bool isAssignedToQaTester = incidentDb.AssignedUsers.Contains(user);
        bool isAssignedToProjManager = incidentDb.Project!.AssignedProjMaster.Contains(user);
        bool isUser = await this.userManager.IsInRoleAsync(user, DefaultRoles.User);
        bool isQaTester = await this.userManager.IsInRoleAsync(user, DefaultRoles.QaTester);
        bool isProjManager = await this.userManager.IsInRoleAsync(user, DefaultRoles.ProjectManager);

        if (isAdmin)
        {
            return this.View(incident);
        }

        if (isUser && isAssignedToUser)
        {
            return this.View(incident);
        }

        if (isQaTester && isAssignedToQaTester)
        {
            return this.View(incident);
        }

        if (isAssignedToUser || (isProjManager && isAssignedToProjManager))
        {
            return this.View(incident);
        }

        return this.NotFound();
    }
}