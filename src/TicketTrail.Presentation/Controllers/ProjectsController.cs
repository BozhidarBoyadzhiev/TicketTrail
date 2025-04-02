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
using TicketTrail.Common;
using TicketTrail.Data;
using TicketTrail.Presentation.Extensions;
using TicketTrail.Presentation.Filters;
using TicketTrail.Presentation.Models;
using TicketTrail.Services.AuditLog.Contracts;
using TicketTrail.Services.Common.Models.Filtering;
using TicketTrail.Services.Common.Models.Pagination;
using TicketTrail.Services.Identity.Constants;
using TicketTrail.Services.Project.Contracts;
using Incident = TicketTrail.Common.Incident;
using Project = TicketTrail.Data.Project;

namespace TicketTrail.Presentation.Controllers;

[Authorize(Roles = "Admin,ProjectManager")]
[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public class ProjectsController : Controller
{
    private readonly UserManager<ApplicationUser> userManager;
    private readonly IProjectService projectService;
    private readonly IAuditLogService auditLogService;

    public ProjectsController(
        IProjectService projectService,
        UserManager<ApplicationUser> userManager,
        IAuditLogService auditLogService)
    {
        this.projectService = projectService;
        this.userManager = userManager;
        this.auditLogService = auditLogService;
    }

    [Breadcrumb("Projects")]
    [HttpGet("/projects")]
    public async Task<IActionResult> Projects([FromQuery] PaginationModel paginationParams, [FromQuery] ProjectFilterModel filterModel)
    {
        var user = await this.userManager.GetUserAsync(this.User);
        var pagedProjects = await this.projectService.GetFilteredPagedProjectsAsync(paginationParams, user!, filterModel);

        var paginationViewModel = new PaginationViewModel
        {
            CurrentPage = pagedProjects.CurrentPage,
            TotalPages = pagedProjects.TotalPages,
            ActionName = this.ControllerContext.RouteData.Values["action"]!.ToString()!,
            RouteValues = new Dictionary<string, string>(),
        };

        foreach (var prop in typeof(ProjectFilterModel).GetProperties())
        {
            var value = prop.GetValue(filterModel);
            if (value != null)
            {
                paginationViewModel.RouteValues.Add(prop.Name, value.ToString()!);
            }
        }

        this.ViewBag.CurrentFilter = filterModel;
        this.ViewBag.PaginationModel = paginationViewModel;

        return this.View(pagedProjects.Items);
    }

    [Breadcrumb("ViewProject")]
    [HttpGet("/projects/{projectId}")]
    public async Task<IActionResult> Read(long projectId, [FromQuery] PaginationModel paginationParams)
    {
        var user = await this.userManager.GetUserAsync(this.User);
        var projectDb = await this.projectService.GetProjectByIdAsync(projectId);
        if (projectDb == null)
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

        var pagedAuditLogs = await this.auditLogService.GetPagedLogsAsync(paginationParams, projectId);

        var updates = pagedAuditLogs.Items!.ToProjectUpdateInfo();

        var pagination = new PaginationViewModel
        {
            CurrentPage = pagedAuditLogs.CurrentPage,
            TotalPages = pagedAuditLogs.TotalPages,
            ActionName = this.ControllerContext.RouteData.Values["action"]!.ToString(),
            RouteValues = new Dictionary<string, string>
            {
                { "projectId", projectId.ToString() },
            },
        };

        var projectViewModel = projectDb.ToViewModel(incidents: projectDb.Incidents, pagination: pagination);

        projectViewModel.Updates = updates;
        projectViewModel.AssignedUserEmails = (projectDb.AssignedProjMaster?
            .Select(u => u.Email)
            .ToList() ?? new List<string>()!)!;
        projectViewModel.AvailableUsers = availableUsers;

        return await this.CheckUserAccess(projectViewModel, projectDb, user!);
    }

    [Breadcrumb("CreateProject")]
    [HttpGet("/projects/create")]
    public async Task<IActionResult> Create()
    {
        var admins = await this.userManager.GetUsersInRoleAsync(DefaultRoles.Admin);
        var projectManagers = await this.userManager.GetUsersInRoleAsync(DefaultRoles.ProjectManager);

        var combinedUsers = admins.Union(projectManagers).ToList();

        var userSelectList = combinedUsers.Select(u => new SelectListItem
        {
            Value = u.Email,
            Text = u.Email,
        }).ToList();

        var project = new ProjectsViewModel()
        {
            AvailableUsers = userSelectList,
        };

        return this.View(project);
    }

    [HttpPost("/projects/create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProjectsViewModel viewModel)
    {
        var user = await this.userManager.GetUserAsync(this.User);
        if (!this.ModelState.IsValid)
        {
            return this.View(viewModel);
        }

        var email = this.User.FindFirstValue(ClaimTypes.Email);

        var project = new Project
        {
            Name = viewModel.Name,
            Description = viewModel.Description,
            CreatedBy = email,
            CreatedOn = DateTime.Now,
        };

        if (viewModel.AssignedUserEmails != null && viewModel.AssignedUserEmails.Any())
        {
            var assignedUsers = await this.userManager.Users
                .Where(u => viewModel.AssignedUserEmails.Contains(u.Email!))
                .ToListAsync();

            foreach (var assignedUser in assignedUsers)
            {
                project.AssignedProjMaster.Add(assignedUser);
            }
        }

        if (viewModel.AssignedUserEmails == null)
        {
            project.AssignedProjMaster.Add(user!);
        }

        await this.projectService.CreateProjectAsync(project);

        await this.auditLogService.RecordCreateAuditLogAsync(this, project);

        this.TempData["MessageText"] = Admin.CreationOfProjectSuccessMessage;
        this.TempData["MessageVariant"] = "success";

        return this.RedirectToAction(nameof(this.Projects));
    }

    [Breadcrumb("UpdateProject")]
    [HttpGet("/projects/{projectId}/update")]
    public async Task<IActionResult> Update(int projectId)
    {
        var user = await this.userManager.GetUserAsync(this.User);
        var projectDb = await this.projectService.GetProjectByIdAsync(projectId);
        if (projectDb == null)
        {
            return this.NotFound();
        }

        var admins = await this.userManager.GetUsersInRoleAsync(DefaultRoles.Admin);
        var projectManagers = await this.userManager.GetUsersInRoleAsync(DefaultRoles.ProjectManager);

        var project = new ProjectsViewModel()
        {
            Id = projectDb!.Id,
            Name = projectDb.Name,
            Description = projectDb.Description,
            AssignedUserEmails = (projectDb.AssignedProjMaster?.Select(u => u.Email).ToList() ?? new List<string?>())!,
        };

        var combinedUsers = admins.Union(projectManagers).ToList();

        var userSelectList = combinedUsers.Select(u => new SelectListItem
        {
            Value = u.Email,
            Text = u.Email,
            Selected = project.AssignedUserEmails.Contains(u.Email!),
        }).ToList();

        project.AvailableUsers = userSelectList;

        return await this.CheckUserAccess(project, projectDb, user!);
    }

    [HttpPost("/projects/{projectId}/update")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(ProjectsViewModel viewModel)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View(viewModel);
        }

        var email = this.User.FindFirstValue(ClaimTypes.Email);
        var user = await this.userManager.GetUserAsync(this.User);

        var project = new Project
        {
            Id = viewModel.Id,
            Name = viewModel.Name,
            Description = viewModel.Description,
            UpdatedBy = email,
            UpdatedOn = DateTime.Now,
        };

        await this.auditLogService.RecordUpdateAuditLogAsync<Project, ProjectsViewModel>(this, viewModel);

        var selectedEmails = viewModel.AssignedUserEmails ?? new List<string>();
        project.AssignedProjMaster.Clear();

        foreach (var userEmail in selectedEmails)
        {
            var assignedUser = await this.userManager.FindByEmailAsync(userEmail);
            if (assignedUser != null)
            {
                project.AssignedProjMaster.Add(assignedUser);
            }
        }

        await this.projectService.UpdateProjectAsync(project);
        this.TempData["MessageText"] = Admin.UpdateOfProjectSuccessMessage;
        this.TempData["MessageVariant"] = "success";

        return this.RedirectToAction(nameof(this.Projects));
    }

    [HttpPost("/projects/{projectId}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int projectId)
    {
        if (!this.ModelState.IsValid)
        {
            return this.RedirectToAction(nameof(this.Projects));
        }

        await this.auditLogService.RecordDeleteAuditLogAsync<Project>(this, projectId);

        this.TempData["MessageText"] = Admin.DeletionOfProjectSuccessMessage;
        this.TempData["MessageVariant"] = "success";

        await this.projectService.DeleteProjectAsync(projectId);

        return this.RedirectToAction(nameof(this.Projects));
    }

    private async Task<IActionResult> CheckUserAccess(ProjectsViewModel project, Project projectDb, ApplicationUser user)
    {
        bool isAdmin = await this.userManager.IsInRoleAsync(user!, DefaultRoles.Admin);
        bool isAssignedToProjManager = projectDb.AssignedProjMaster.Contains(user);
        bool isProjManager = await this.userManager.IsInRoleAsync(user, DefaultRoles.ProjectManager);

        if (isAdmin)
        {
            return this.View(project);
        }

        if (isProjManager && isAssignedToProjManager)
        {
            return this.View(project);
        }

        return this.NotFound();
    }
}