using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicketTrail.Common;
using TicketTrail.Presentation.Helpers;
using TicketTrail.Presentation.Models;
using TicketTrail.Services.Common.Models.Pagination;
using TicketTrail.Services.Ticket.Contracts;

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
        var email = this.User.FindFirstValue(ClaimTypes.Email)!;
        var (primaryTasks, allTickets, pageInfo) = await this.GetTicketDataAsync(email, paginationParams);

        var viewModel = new InboxViewModel
        {
            PrimaryTasks = primaryTasks,
            AllTickets = allTickets,
            CurrentPage = pageInfo.CurrentPage,
            TotalPages = pageInfo.TotalPages,
            ActionName = this.ControllerContext.RouteData.Values["action"]!.ToString(),
        };

        return this.View(viewModel);
    }

    private async Task<(List<TicketViewModel> PrimaryTasks, List<TicketViewModel> AllTickets,
        (int CurrentPage, int TotalPages) PageInfo)> GetTicketDataAsync(string email, PaginationModel paginationParams)
    {
        var allTicketsResult = await this.ticketService.GetPagedTicketsByAssignedUserAsync(
            new PaginationModel { Page = 1, PageSize = int.MaxValue },
            email);

        var pagedTicketsResult = await this.ticketService.GetPagedTicketsByAssignedUserAsync(
            paginationParams,
            email);

        var primaryTasks = TicketSortingHelper.GetPriorityTasks(allTicketsResult.Items!);
        var allTickets = TicketSortingHelper.MapTicketsToViewModels(pagedTicketsResult.Items!);
        var pageInfo = (pagedTicketsResult.CurrentPage, pagedTicketsResult.TotalPages);

        return (primaryTasks, allTickets, pageInfo);
    }
}