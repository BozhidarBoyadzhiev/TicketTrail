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
using TicketTrail.Services.Common.Models.Filtering;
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
    public async Task<IActionResult> Inbox(
        [FromQuery] PaginationModel paginationParams,
        string viewType = "",
        [FromQuery] IncidentFilterModel? incidentFilter = null,
        [FromQuery] TicketFilterModel? ticketFilter = null)
    {
        var user = await this.userManager.GetUserAsync(this.User);
        if (user == null)
        {
            return this.Unauthorized();
        }

        var email = user.Email ?? string.Empty;
        bool isUser = await this.userManager.IsInRoleAsync(user, DefaultRoles.User);

        var viewModel = new InboxViewModel
        {
            ActionName = this.ControllerContext.RouteData.Values["action"]!.ToString(),
            CanToggleView = !isUser,
        };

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
            var allTicketsResult = await this.ticketService.GetFilteredTicketsByAssignedUserAsync(
                new PaginationModel { Page = 1, PageSize = int.MaxValue },
                email,
                ticketFilter);

            var pagedTicketsResult = await this.ticketService.GetFilteredTicketsByAssignedUserAsync(
                paginationParams,
                email,
                ticketFilter);

            var paginationViewModel = new PaginationViewModel
            {
                CurrentPage = pagedTicketsResult.CurrentPage,
                TotalPages = pagedTicketsResult.TotalPages,
                ActionName = this.ControllerContext.RouteData.Values["action"]!.ToString()!,
                RouteValues = new Dictionary<string, string>(),
            };

            paginationViewModel.RouteValues.Add("viewType", "tickets");

            foreach (var prop in typeof(IncidentFilterModel).GetProperties())
            {
                var value = prop.GetValue(incidentFilter);
                if (value != null)
                {
                    paginationViewModel.RouteValues.Add(prop.Name, value.ToString()!);
                }
            }

            if (allTicketsResult?.Items == null || pagedTicketsResult?.Items == null)
            {
                return this.NotFound();
            }

            viewModel.PrimaryTickets = InboxSortingHelper.GetPriorityTickets(allTicketsResult.Items);
            viewModel.AllTickets = InboxSortingHelper.MapTicketsToViewModel(pagedTicketsResult.Items);
            this.ViewBag.PaginationModel = paginationViewModel;
        }

        if (!showTickets && !isUser)
        {
            var allIncidentsResult = await this.incidentService.GetFilteredIncidentsByAssignedUserAsync(
                new PaginationModel { Page = 1, PageSize = int.MaxValue },
                email,
                incidentFilter!);

            var pagedIncidentsResult = await this.incidentService.GetFilteredIncidentsByAssignedUserAsync(
                paginationParams,
                email,
                incidentFilter!);

            var paginationViewModel = new PaginationViewModel
            {
                CurrentPage = pagedIncidentsResult.CurrentPage,
                TotalPages = pagedIncidentsResult.TotalPages,
                ActionName = this.ControllerContext.RouteData.Values["action"]!.ToString()!,
                RouteValues = new Dictionary<string, string>(),
            };

            paginationViewModel.RouteValues.Add("viewType", "incidents");

            foreach (var prop in typeof(IncidentFilterModel).GetProperties())
            {
                var value = prop.GetValue(incidentFilter);
                if (value != null)
                {
                    paginationViewModel.RouteValues.Add(prop.Name, value.ToString()!);
                }
            }

            if (allIncidentsResult?.Items == null || pagedIncidentsResult?.Items == null)
            {
                return this.NotFound();
            }

            viewModel.PrimaryIncidents = InboxSortingHelper.GetPriorityIncidents(allIncidentsResult.Items);
            viewModel.AllIncidents = InboxSortingHelper.MapIncidentsToViewModels(pagedIncidentsResult.Items);
            this.ViewBag.PaginationModel = paginationViewModel;
        }

        return this.View(viewModel);
    }
}