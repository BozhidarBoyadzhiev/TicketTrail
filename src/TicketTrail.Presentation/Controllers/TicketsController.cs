using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicketTrail.Presentation.Models;
using TicketTrail.Services.Project.Contracts;
using TicketTrail.Services.TIcket.Contracts;
using Ticket = TicketTrail.Data.Ticket;

namespace TicketTrail.Presentation.Controllers;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public class TicketsController : Controller
{
    private readonly IProjectService projectService;
    private readonly ITicketService ticketService;

    public TicketsController(
        IProjectService projectService,
        ITicketService ticketService)
    {
        this.projectService = projectService;
        this.ticketService = ticketService;
    }

    [HttpGet("{projectName}/tickets")]
    public async Task<IActionResult> Tickets(string projectName, int projectId)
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

    [HttpGet("{projectName}/tickets/create")]
    public IActionResult Create(string projectName, int projectId)
    {
        this.ViewBag.ProjectName = projectName;
        this.ViewBag.ProjectId = projectId;

        return this.View(new TicketViewModel());
    }

    [HttpPost("{projectName}/tickets/create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TicketViewModel viewModel, string projectName, int projectId)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View(viewModel);
        }

        var email = this.User.FindFirstValue(ClaimTypes.Email);

        var ticket = new Ticket
        {
            Title = viewModel.Title!,
            Description = viewModel.Description,
            Status = viewModel.Status!,
            Priority = viewModel.Priority!,
            DueTo = viewModel.DueTo,
            CreatedBy = email,
            CreatedOn = DateTime.UtcNow,
            ProjectId = viewModel.ProjectId,
        };

        this.TempData["MessageText"] = Common.Ticket.CreationOfTicketSuccessMessage;
        this.TempData["MessageVariant"] = "success";

        await this.ticketService.CreateTicketAsync(ticket);

        return this.RedirectToAction(nameof(this.Tickets), new { projectName, projectId });
    }

    [HttpPost]
    public IActionResult EditTicket(TicketViewModel model)
    {
        // Edit ticket logic
        return this.RedirectToAction("Index", new { projectId = model.ProjectId });
    }

    [HttpGet]
    public IActionResult Delete(int ticketId)
    {
        // Delete ticket logic
        return this.RedirectToAction("Index");
    }
}