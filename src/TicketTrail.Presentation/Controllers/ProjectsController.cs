using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicketTrail.Data;
using TicketTrail.Presentation.Models;
using TicketTrail.Services.Project.Contracts;

namespace TicketTrail.Presentation.Controllers;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public class ProjectsController : Controller
{
    private readonly IProjectService projectService;

    public ProjectsController(IProjectService projectService)
    {
        this.projectService = projectService;
    }

    [HttpGet("/projects")]
    public async Task<IActionResult> Projects()
    {
        var projects = await this.projectService.GetAllProjectsAsync();
        return this.View(projects);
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

        var userId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);

        var project = new Project
        {
            Name = viewModel.Name,
            Description = viewModel.Description,
            CreatedBy = userId,
            CreatedOn = DateTime.UtcNow,
        };

        await this.projectService.CreateProjectAsync(project);

        return this.RedirectToAction(nameof(this.Projects));
    }
}