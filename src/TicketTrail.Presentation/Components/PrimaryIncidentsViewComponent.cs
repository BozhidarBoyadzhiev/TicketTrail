using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TicketTrail.Data;
using TicketTrail.Presentation.Helpers;
using TicketTrail.Presentation.Models;
using TicketTrail.Services.Common.Models.Pagination;
using TicketTrail.Services.Incident.Contracts;
using TicketTrail.Services.Ticket.Contracts;

namespace TicketTrail.Presentation.Components;

public class PrimaryIncidentsViewComponent : ViewComponent
{
    private readonly IIncidentService incidentService;
    private readonly UserManager<ApplicationUser> userManager;

    public PrimaryIncidentsViewComponent(
        IIncidentService incidentService,
        UserManager<ApplicationUser> userManager)
    {
        this.incidentService = incidentService;
        this.userManager = userManager;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var user = await this.userManager.GetUserAsync(this.HttpContext.User);
        if (user == null)
        {
            return this.View(new List<IncidentViewModel>());
        }

        var email = user.Email ?? string.Empty;
        var allTicketsResult = await this.incidentService.GetFilteredIncidentsByAssignedUserAsync(
            new PaginationModel { Page = 1, PageSize = int.MaxValue },
            email);

        if (allTicketsResult?.Items == null)
        {
            return this.View(new List<IncidentViewModel>());
        }

        var priorityTickets = InboxSortingHelper.GetPriorityIncidents(allTicketsResult.Items);
        return this.View(priorityTickets);
    }
}