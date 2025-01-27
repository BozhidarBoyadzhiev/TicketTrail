using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TicketTrail.Common;
using TicketTrail.Data;
using TicketTrail.Presentation.Models;
using TicketTrail.Services.Project.Contracts;
using Project = TicketTrail.Data.Project;

namespace TicketTrail.Presentation.Controllers;

[Authorize(Roles="Admin")]
[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public class AdminProjectsController : Controller
{
    private readonly UserManager<ApplicationUser> userManager;
    private readonly IProjectService projectService;

    public AdminProjectsController(
        IProjectService projectService,
        UserManager<ApplicationUser> userManager)
    {
        this.projectService = projectService;
        this.userManager = userManager;
    }

    [HttpGet("/projects")]
    public async Task<IActionResult> Projects()
    {
        var projects = await this.projectService.GetAllProjectsAsync();

        return this.View(projects);
    }

    [HttpGet("/projects/view")]
    public async Task<IActionResult> Read(int projectId)
    {
        var projectDb = await this.projectService.GetProjectByIdAsync(projectId);

        var project = new ProjectsViewModel()
        {
            Id = (int)projectDb!.Id,
            Name = projectDb.Name,
            Description = projectDb.Description,
            CreatedAt = projectDb.CreatedOn,
            CreatedBy = projectDb.CreatedBy,
            UpdatedOn = projectDb.UpdatedOn,
            UpdatedBy = projectDb.UpdatedBy,
            TicketCount = projectDb.Tickets.Count,
        };

        return this.View(project);
    }

    [HttpGet("/projects/create")]
    public IActionResult Create()
    {
        return this.View(new ProjectsViewModel());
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

        this.TempData["MessageText"] = Admin.CreationOfProjectSuccessMessage;
        this.TempData["MessageVariant"] = "success";

        await this.projectService.CreateProjectAsync(project);

        return this.RedirectToAction(nameof(this.Projects));
    }

    [HttpGet("/projects/update")]
    public async Task<IActionResult> Update(int projectId)
    {
        var projectDb = await this.projectService.GetProjectByIdAsync(projectId);

        var project = new ProjectsViewModel()
        {
            Id = (int)projectDb!.Id,
            Name = projectDb!.Name,
            Description = projectDb!.Description,
        };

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

        var project = new Project
        {
            Id = viewModel.Id,
            Name = viewModel.Name,
            Description = viewModel.Description,
            UpdatedBy = email,
            UpdatedOn = DateTime.UtcNow,
        };

        this.TempData["MessageText"] = Admin.UpdateOfProjectSuccessMessage;
        this.TempData["MessageVariant"] = "success";

        await this.projectService.UpdateProjectAsync(project);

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

        this.TempData["MessageText"] = Admin.DeletionOfProjectSuccessMessage;
        this.TempData["MessageVariant"] = "success";

        await this.projectService.DeleteProjectAsync(projectId);

        return this.RedirectToAction(nameof(this.Projects));
    }
}