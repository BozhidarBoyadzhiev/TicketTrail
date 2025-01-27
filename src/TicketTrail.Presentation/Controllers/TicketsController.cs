using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicketTrail.Presentation.Extensions;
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

        var ticketsDb = await this.ticketService.GetAllTicketsByProjectIdAsync(projectId);
        var projectViewModel = projectDb!.ToViewModel(ticketsDb);

        return this.View(projectViewModel);
    }

    [HttpGet("{projectName}/tickets/create")]
    public IActionResult Create(string projectName, int projectId)
    {
        this.ViewBag.ProjectName = projectName;

        return this.View(new TicketViewModel());
    }

    [HttpGet("{projectName}/tickets/update")]
    public async Task<IActionResult> Update(string projectName, int projectId)
    {
        var ticketDb = await this.ticketService.GetTicketByIdAsync(projectId);

        var ticket = new TicketViewModel()
        {
            Id = (int)ticketDb!.Id,
            Title = ticketDb.Title,
            Description = ticketDb.Description,
            Status = ticketDb.Status,
            Priority = ticketDb.Priority!,
            DueTo = ticketDb.DueTo,
            ProjectId = (int)ticketDb.ProjectId,
        };

        return this.View(ticket);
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
            DueTo = (DateTime)viewModel.DueTo!,
            CreatedBy = email,
            CreatedOn = DateTime.UtcNow,
            ProjectId = viewModel.ProjectId,
        };

        this.TempData["MessageText"] = Common.Ticket.CreationOfTicketSuccessMessage;
        this.TempData["MessageVariant"] = "success";

        await this.ticketService.CreateTicketAsync(ticket);

        return this.RedirectToAction(nameof(this.Tickets), new { projectName, projectId });
    }

    [HttpPost("{projectName}/tickets/update")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(TicketViewModel viewModel, string projectName, int projectId)
    {
        if (!this.ModelState.IsValid)
        {
            return this.RedirectToAction(nameof(this.Tickets), new { projectName, projectId });
        }

        var email = this.User.FindFirstValue(ClaimTypes.Email);

        var ticket = new Ticket
        {
            Id = viewModel.Id,
            Title = viewModel.Title!,
            Description = viewModel.Description,
            Status = viewModel.Status!,
            Priority = viewModel.Priority!,
            UpdatedBy = email,
            UpdatedOn = DateTime.UtcNow,
        };

        this.TempData["MessageText"] = Common.Ticket.UpdateOfTicketSuccessMessage;
        this.TempData["MessageVariant"] = "success";

        await this.ticketService.UpdateTicketAsync(ticket);

        return this.RedirectToAction(nameof(this.Tickets), new { projectName, projectId });
    }

    [HttpPost("{projectName}/tickets/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string projectName, int projectId)
    {
        if (!this.ModelState.IsValid)
        {
            return this.RedirectToAction(nameof(this.Tickets), new { projectName, projectId });
        }

        this.TempData["MessageText"] = Common.Ticket.DeletionOfTicketSuccessMessage;
        this.TempData["MessageVariant"] = "success";

        await this.ticketService.DeleteTicketAsync(projectId);

        return this.RedirectToAction(nameof(this.Tickets), new { projectName, projectId });
    }
}