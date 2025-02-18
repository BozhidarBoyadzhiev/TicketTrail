using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicketTrail.Common;
using TicketTrail.Presentation.Models;
using TicketTrail.Services.Common.Models.Pagination;
using TicketTrail.Services.TIcket.Contracts;

namespace TicketTrail.Presentation.Controllers;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public class InboxController : Controller
{
    private readonly ITicketService ticketService;

    public InboxController(
        ITicketService ticketService)
    {
        this.ticketService = ticketService;
    }

    [HttpGet("/inbox")]
    public async Task<IActionResult> Inbox([FromQuery] PaginationModel paginationParams)
    {
        var email = this.User.FindFirstValue(ClaimTypes.Email);
        var ticketsDb = await this.ticketService.GetPagedTicketsByAssignedUserAsync(paginationParams, email!);

        var tickets = ticketsDb.Items!
            .Select(t => new TicketViewModel
            {
                TicketId = t.Id,
                TicketName = t.Title,
                ProjectName = t.Project!.Name,
                Priority = t.Priority,
                Status = t.Status,
                DueTo = t.DueTo,
                UpdatedOn = t.UpdatedOn,
            }).ToList();

        var priorityOrder = new Dictionary<string, int>
        {
            { Ticket.HighText, 1 },
            { Ticket.MediumText, 2 },
            { Ticket.LowText, 3 },
        };

        var statusOrder = new Dictionary<string, int>
        {
            { Ticket.OpenText, 1 },
            { Ticket.InProgressText, 2 },
            { Ticket.ClosedText, 3 },
        };

        var primaryTasks = tickets
            .Where(t => t.Status != Ticket.ClosedText)
            .OrderBy(t => priorityOrder!.GetValueOrDefault(t.Priority, int.MaxValue))
            .ThenBy(t => statusOrder!.GetValueOrDefault(t.Status, int.MaxValue))
            .ThenByDescending(t => t.DueTo ?? DateTime.MaxValue)
            .Take(5)
            .ToList();

        var viewModel = new InboxViewModel
        {
            PrimaryTasks = primaryTasks,
            AllTickets = tickets,
            CurrentPage = ticketsDb.CurrentPage,
            TotalPages = ticketsDb.TotalPages,
            ActionName = this.ControllerContext.RouteData.Values["action"]!.ToString(),
        };

        return this.View(viewModel);
    }
}
