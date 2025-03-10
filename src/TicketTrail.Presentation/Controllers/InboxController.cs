using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TicketTrail.Data;
using TicketTrail.Presentation.Filters;
using TicketTrail.Presentation.Helpers;
using TicketTrail.Presentation.Models;
using TicketTrail.Services.Common.Models.Pagination;
using TicketTrail.Services.Identity.Constants;
using TicketTrail.Services.Incident.Contracts;
using TicketTrail.Services.Ticket.Contracts;

namespace TicketTrail.Presentation.Controllers;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public class InboxController : Controller
{
    private readonly IIncidentService incidentService;
    private readonly ITicketService ticketService;
    private readonly UserManager<ApplicationUser> userManager;

    public InboxController(
        IIncidentService incidentService,
        ITicketService ticketService,
        UserManager<ApplicationUser> userManager)
    {
        this.incidentService = incidentService;
        this.ticketService = ticketService;
        this.userManager = userManager;
    }

    [Breadcrumb("Inbox")]
    [HttpGet("/inbox")]
    public async Task<IActionResult> Inbox([FromQuery] PaginationModel paginationParams, [FromQuery] string viewType = "")
    {
        var user = await this.userManager.GetUserAsync(this.User);
        if (user == null)
        {
            return this.Unauthorized();
        }

        var email = user.Email ?? string.Empty;
        bool isUser = await this.userManager.IsInRoleAsync(user, DefaultRoles.User);
        bool isQaTester = await this.userManager.IsInRoleAsync(user, DefaultRoles.QaTester);
        bool isQaTesterOrUser = isQaTester || isUser;

        var viewModel = new InboxViewModel
        {
            ActionName = this.ControllerContext.RouteData.Values["action"]?.ToString() ?? "Inbox",
            CanToggleView = !isUser,
        };

        // Determine which view to show
        bool showTickets = true;
        if (!isUser)
        {
            if (!string.IsNullOrEmpty(viewType) && viewType.Equals("incidents", StringComparison.OrdinalIgnoreCase))
            {
                showTickets = false;
            }
        }

        viewModel.ItemType = showTickets ? InboxItemType.Ticket : InboxItemType.Incident;

        if (showTickets || isUser)
        {
            var allTicketsResult = await this.ticketService.GetPagedTicketsByAssignedUserAsync(
                new PaginationModel { Page = 1, PageSize = int.MaxValue },
                email);

            var pagedTicketsResult = await this.ticketService.GetPagedTicketsByAssignedUserAsync(
                paginationParams,
                email);

            if (allTicketsResult?.Items == null || pagedTicketsResult?.Items == null)
            {
                return this.NotFound();
            }

            viewModel.PrimaryTickets = InboxSortingHelper.GetPriorityTickets(allTicketsResult.Items);
            viewModel.AllTickets = InboxSortingHelper.MapTicketsToViewModel(pagedTicketsResult.Items);
            viewModel.CurrentPage = pagedTicketsResult.CurrentPage;
            viewModel.TotalPages = pagedTicketsResult.TotalPages;
        }

        if (!showTickets && !isUser)
        {
            var allIncidentsResult = await this.incidentService.GetPagedIncidentsByAssignedUserAsync(
                new PaginationModel { Page = 1, PageSize = int.MaxValue },
                email);

            var pagedIncidentsResult = await this.incidentService.GetPagedIncidentsByAssignedUserAsync(
                paginationParams,
                email);

            if (allIncidentsResult?.Items == null || pagedIncidentsResult?.Items == null)
            {
                return this.NotFound();
            }

            viewModel.PrimaryIncidents = InboxSortingHelper.GetPriorityIncidents(allIncidentsResult.Items);
            viewModel.AllIncidents = InboxSortingHelper.MapIncidentsToViewModels(pagedIncidentsResult.Items);
            viewModel.CurrentPage = pagedIncidentsResult.CurrentPage;
            viewModel.TotalPages = pagedIncidentsResult.TotalPages;
        }

        if (!isUser)
        {
            viewModel.RouteValues = new Dictionary<string, string>
            {
                { "viewType", showTickets ? "tickets" : "incidents" },
            };
        }

        return this.View(viewModel);
    }
}