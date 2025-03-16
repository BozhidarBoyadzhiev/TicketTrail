using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TicketTrail.Data;
using TicketTrail.Presentation.Helpers;
using TicketTrail.Presentation.Models;
using TicketTrail.Services.Common.Models.Pagination;
using TicketTrail.Services.Ticket.Contracts;

namespace TicketTrail.Presentation.Components;
public class PrimaryTicketsViewComponent : ViewComponent
{
    private readonly ITicketService ticketService;
    private readonly UserManager<ApplicationUser> userManager;

    public PrimaryTicketsViewComponent(
        ITicketService ticketService,
        UserManager<ApplicationUser> userManager)
    {
        this.ticketService = ticketService;
        this.userManager = userManager;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var user = await this.userManager.GetUserAsync(this.HttpContext.User);
        if (user == null)
        {
            return this.View(new List<TicketViewModel>());
        }

        var email = user.Email ?? string.Empty;
        var allTicketsResult = await this.ticketService.GetFilteredTicketsByAssignedUserAsync(
            new PaginationModel { Page = 1, PageSize = int.MaxValue },
            email);

        if (allTicketsResult?.Items == null)
        {
            return this.View(new List<TicketViewModel>());
        }

        var priorityTickets = InboxSortingHelper.GetPriorityTickets(allTicketsResult.Items);
        return this.View(priorityTickets);
    }
}