using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicketTrail.Presentation.Filters;
using TicketTrail.Presentation.Helpers;
using TicketTrail.Presentation.Models;
using TicketTrail.Services.Common.Models.Pagination;
using TicketTrail.Services.Incident.Contracts;

namespace TicketTrail.Presentation.Controllers;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public class InboxController : Controller
{
    private readonly IIncidentService incidentService;

    public InboxController(
        IIncidentService incidentService)
    {
        this.incidentService = incidentService;
    }

    [Breadcrumb("Inbox")]
    [HttpGet("/inbox")]
    public async Task<IActionResult> Inbox([FromQuery] PaginationModel paginationParams)
    {
        var email = this.User.FindFirstValue(ClaimTypes.Email)!;
        var (primaryIncidents, allIncidents, pageInfo) = await this.GetIncidentDataAsync(email, paginationParams);

        if ((primaryIncidents, allIncidents, pageInfo) == (null, null, default))
        {
            return this.NotFound();
        }

        var viewModel = new InboxViewModel
        {
            PrimaryIncidents = primaryIncidents,
            AllIncidents = allIncidents,
            CurrentPage = pageInfo.CurrentPage,
            TotalPages = pageInfo.TotalPages,
            ActionName = this.ControllerContext.RouteData.Values["action"]!.ToString(),
        };

        return this.View(viewModel);
    }

    private async Task<(List<IncidentViewModel> PrimaryIncidents, List<IncidentViewModel> AllIncidents,
        (int CurrentPage, int TotalPages) PageInfo)> GetIncidentDataAsync(string email, PaginationModel paginationParams)
    {
        var allIncidentsResult = await this.incidentService.GetPagedIncidentsByAssignedUserAsync(
            new PaginationModel { Page = 1, PageSize = int.MaxValue },
            email);

        var pagedIncidentsResult = await this.incidentService.GetPagedIncidentsByAssignedUserAsync(
            paginationParams,
            email);

        var primaryIncidents = IncidentSortingHelper.GetPriorityIncidents(allIncidentsResult.Items!);
        var allIncidents = IncidentSortingHelper.MapIncidentsToViewModels(pagedIncidentsResult.Items!);
        var pageInfo = (pagedIncidentsResult.CurrentPage, pagedIncidentsResult.TotalPages);

        return (primaryIncidents, allIncidents, pageInfo);
    }
}