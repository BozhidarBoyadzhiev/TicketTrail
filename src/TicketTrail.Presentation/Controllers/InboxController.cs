using System;
using System.Collections.Generic;
using System.Security.Claims;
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
        IIncidentService incidentService, ITicketService ticketService, UserManager<ApplicationUser> userManager)
    {
        this.incidentService = incidentService;
        this.ticketService = ticketService;
        this.userManager = userManager;
    }

    [Breadcrumb("Inbox")]
    [HttpGet("/inbox")]
    public async Task<IActionResult> Inbox([FromQuery] PaginationModel paginationParams)
    {
        var user = await this.userManager.GetUserAsync(this.User);
        dynamic primaryItems;
        dynamic allItems;
        (int CurrentPage, int TotalPages) pageInfo;

        bool isQaTester = await this.userManager.IsInRoleAsync(user!, DefaultRoles.QaTester);
        bool isUser = await this.userManager.IsInRoleAsync(user!, DefaultRoles.User);
        if (isQaTester || isUser)
        {
            var ticketResult = await this.GetDataAsync(
                user!.Email!,
                paginationParams,
                (model, userEmail) => this.ticketService.GetPagedTicketsByAssignedUserAsync(model, userEmail),
                items => InboxSortingHelper.GetPriorityTickets(items),
                items => InboxSortingHelper.MapTicketsToViewModel(items));

            primaryItems = ticketResult.PrimaryItems;
            allItems = ticketResult.AllItems;
            pageInfo = ticketResult.PageInfo;
        }
        else
        {
            var incidentResult = await this.GetDataAsync(
                user!.Email!,
                paginationParams,
                (model, userEmail) => (this.incidentService.GetPagedIncidentsByAssignedUserAsync(model, userEmail) as Task<PageResult<Incident>>)!,
                items => InboxSortingHelper.GetPriorityIncidents(items),
                items => InboxSortingHelper.MapIncidentsToViewModels(items));

            primaryItems = incidentResult.PrimaryItems;
            allItems = incidentResult.AllItems;
            pageInfo = incidentResult.PageInfo;
        }

        if ((primaryItems, allItems, pageInfo) == (null, null, default))
        {
            return this.NotFound();
        }

        var viewModel = new InboxViewModel<dynamic>
        {
            PrimaryTasks = primaryItems,
            AllTasks = allItems,
            CurrentPage = pageInfo.CurrentPage,
            TotalPages = pageInfo.TotalPages,
            ActionName = this.ControllerContext.RouteData.Values["action"]!.ToString(),
        };

        return this.View(viewModel);
    }

    private async Task<(List<TViewModel> PrimaryItems, List<TViewModel> AllItems,
        (int CurrentPage, int TotalPages) PageInfo)> GetDataAsync<TData, TViewModel>(
        string email,
        PaginationModel paginationParams,
        Func<PaginationModel, string, Task<PageResult<TData>>> getPagedData,
        Func<IList<TData>, List<TViewModel>> getPriorityItems,
        Func<IEnumerable<TData>, List<TViewModel>> mapItemsToViewModel)
    {
        var allItemsResult = await getPagedData(
            new PaginationModel { Page = 1, PageSize = int.MaxValue },
            email);

        var pagedItemsResult = await getPagedData(
            paginationParams,
            email);

        var primaryItems = getPriorityItems(allItemsResult.Items!);
        var allItems = mapItemsToViewModel(pagedItemsResult.Items!);
        var pageInfo = (pagedItemsResult.CurrentPage, pagedItemsResult.TotalPages);

        return (primaryItems, allItems, pageInfo);
    }
}