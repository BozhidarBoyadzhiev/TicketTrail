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
using TicketTrail.Presentation.Models;
using TicketTrail.Services.AuditLog.Contracts;
using TicketTrail.Services.Common.Models.Pagination;
using TicketTrail.Services.Project.Contracts;
using Project = TicketTrail.Data.Project;

namespace TicketTrail.Presentation.Controllers;

[Authorize(Roles="Admin")]
[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public class AdminProjectsController : Controller
{
    private readonly UserManager<ApplicationUser> userManager;
    private readonly IProjectService projectService;
    private readonly IAuditLogService auditLogService;

    public AdminProjectsController(
        IProjectService projectService,
        UserManager<ApplicationUser> userManager,
        IAuditLogService auditLogService)
    {
        this.projectService = projectService;
        this.userManager = userManager;
        this.auditLogService = auditLogService;
    }

    [HttpGet("/projects")]
    public async Task<IActionResult> Projects([FromQuery] PaginationModel paginationParams)
    {
        var pagedProjects = await this.projectService.GetPagedProjectsAsync(paginationParams);

        this.ViewBag.CurrentPage = pagedProjects.CurrentPage;
        this.ViewBag.TotalPages = pagedProjects.TotalPages;
        this.ViewBag.ActionName = this.ControllerContext.RouteData.Values["action"]!.ToString();

        return this.View(pagedProjects.Items);
    }

    [HttpGet("/projects/view")]
    public async Task<IActionResult> Read(int projectId, [FromQuery] PaginationModel paginationParams)
    {
        var projectDb = await this.projectService.GetProjectByIdAsync(projectId);
        if (projectDb == null)
        {
            return this.NotFound();
        }

        var users = await this.userManager.Users.ToListAsync();
        var availableUsers = users.Select(u => new SelectListItem
        {
            Value = u.Email,
            Text = u.Email,
        }).ToList();

        var pagedAuditLogs = await this.auditLogService.GetPagedLogsAsync(paginationParams);

        var updates = pagedAuditLogs.Items!.ToProjectUpdateInfo();

        var projectViewModel = projectDb.ToViewModel(projectDb.Tickets);

        var paginationViewModel = new PaginationViewModel
        {
            CurrentPage = pagedAuditLogs.CurrentPage,
            TotalPages = pagedAuditLogs.TotalPages,
            ActionName = this.ControllerContext.RouteData.Values["action"]!.ToString(),
            RouteValues = new Dictionary<string, string>
            {
                { "projectId", projectId.ToString() },
            },
        };

        projectViewModel.Updates = updates;
        projectViewModel.AssignedUserEmails = (projectDb.AssignedProjMaster?
            .Select(u => u.Email)
            .ToList() ?? new List<string>()!)!;
        projectViewModel.AvailableUsers = availableUsers;

        this.ViewBag.Pagination = paginationViewModel;

        return this.View(projectViewModel);
    }

    [HttpGet("/projects/create")]
    public async Task<IActionResult> Create()
    {
        var users = await this.userManager.Users.ToListAsync();
        var userSelectList = users.Select(u => new SelectListItem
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
            CreatedOn = DateTime.UtcNow,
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

        this.TempData["MessageText"] = Admin.CreationOfProjectSuccessMessage;
        this.TempData["MessageVariant"] = "success";

        var user = await this.userManager.GetUserAsync(this.User);

        var currentUrl = System.Web.HttpUtility.UrlDecode(this.HttpContext.Request.Path);
        var actionName = this.ControllerContext.ActionDescriptor.ActionName;
        await this.auditLogService.LogActionAsync(
            user!.Email!,
            actionName,
            currentUrl,
            null!,
            new { project.Name, project.Description });

        await this.projectService.CreateProjectAsync(project);

        return this.RedirectToAction(nameof(this.Projects));
    }

    [HttpGet("/projects/update")]
    public async Task<IActionResult> Update(int projectId)
    {
        var projectDb = await this.projectService.GetProjectByIdAsync(projectId);
        var allUsers = await this.userManager.Users.ToListAsync();

        var project = new ProjectsViewModel()
        {
            Id = (int)projectDb!.Id,
            Name = projectDb!.Name,
            Description = projectDb!.Description,
            AssignedUserEmails = (projectDb.AssignedProjMaster?.Select(u => u.Email).ToList() ?? new List<string?>())!,
        };

        project.AvailableUsers = allUsers.Select(u => new SelectListItem
        {
            Value = u.Email,
            Text = u.Email,
            Selected = project.AssignedUserEmails.Contains(u.Email!),
        }).ToList();

        return this.View(project);
    }

    [HttpPost("/projects/update")]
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
            UpdatedOn = DateTime.UtcNow,
        };

        var changes = await this.auditLogService.GetProjectAuditLog(
            viewModel.Id,
            viewModel.Name!,
            viewModel.Description!,
            viewModel.AssignedUserEmails!);

        var currentUrl = System.Web.HttpUtility.UrlDecode(this.HttpContext.Request.Path);
        var actionName = this.ControllerContext.ActionDescriptor.ActionName;
        await this.auditLogService.LogActionAsync(
            user!.Email!,
            actionName,
            currentUrl,
            viewModel.Id.ToString(),
            changes);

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

    [HttpPost("/projects/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int projectId)
    {
        if (!this.ModelState.IsValid)
        {
            return this.RedirectToAction(nameof(this.Projects));
        }

        var project = await this.projectService.GetProjectByIdAsync(projectId);

        var user = await this.userManager.GetUserAsync(this.User);

        var currentUrl = System.Web.HttpUtility.UrlDecode(this.HttpContext.Request.Path);
        var actionName = this.ControllerContext.ActionDescriptor.ActionName;
        await this.auditLogService.LogActionAsync(
            user!.Email!,
            actionName,
            currentUrl,
            projectId.ToString(),
            new { project!.Name, project.Description });

        this.TempData["MessageText"] = Admin.DeletionOfProjectSuccessMessage;
        this.TempData["MessageVariant"] = "success";

        await this.projectService.DeleteProjectAsync(projectId);

        return this.RedirectToAction(nameof(this.Projects));
    }
}