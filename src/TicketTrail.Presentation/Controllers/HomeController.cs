using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TicketTrail.Data;
using TicketTrail.Presentation.Filters;
using TicketTrail.Presentation.Models;
using TicketTrail.Services.Home.Contracts;
using TicketTrail.Services.Incident.Contracts;
using TicketTrail.Services.Ticket.Contracts;

namespace TicketTrail.Presentation.Controllers;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public class HomeController : Controller
{
    private readonly ICalendarService calendarService;
    private readonly ITicketService ticketService;
    private readonly IIncidentService incidentService;
    private readonly UserManager<ApplicationUser> userManager;
    private readonly ICardsService cardsService;
    public HomeController(
        ICalendarService calendarService,
        ITicketService ticketService,
        UserManager<ApplicationUser> userManager,
        IIncidentService incidentService,
        ICardsService cardsService)
    {
        this.calendarService = calendarService;
        this.ticketService = ticketService;
        this.userManager = userManager;
        this.incidentService = incidentService;
        this.cardsService = cardsService;
    }

    [Breadcrumb("Home")]
    [HttpGet("/")]
    public async Task<IActionResult> Index()
    {
        var user = await this.userManager.GetUserAsync(this.User);

        var dashboardData = await this.cardsService.GetCardsAsync();
        var tickets = await this.ticketService.GetFirstTenRecentTickets(user!);
        var incidents = await this.incidentService.GetFirstTenRecentIncidents(user!);
        var importantDates = await this.calendarService.GetImportantDatesAsync(user!);

        var recentTickets = tickets.Select(ticket => new TicketViewModel
        {
            Id = ticket.Id,
            Title = ticket.Title,
            Priority = ticket.Priority,
            Status = ticket.Status,
            UpdatedOn = ticket.UpdatedOn,
            DueTo = ticket.DueTo,
            ProjectName = ticket.Project!.Name,
            IncidentName = ticket.Incident!.Title,
        }).ToList();

        var recentIncidents = incidents.Select(incident => new IncidentViewModel
        {
            Id = incident.Id,
            Title = incident.Title,
            Severity = incident.Severity,
            Status = incident.Status,
            UpdatedOn = incident.UpdatedOn,
            UnFinishedTicketCount = incident.Tickets.Count(t => t.Status != TicketTrail.Common.Ticket.ClosedText),
            TicketCount = incident.Tickets.Count,
            ProjectName = incident.Project!.Name,
        })
        .Where(incident => incident.Status != TicketTrail.Common.Ticket.ClosedText)
        .ToList();

        var cardsViewModel = new CardsViewModel()
        {
            CriticalIncidentsCard = this.MapToViewModel(dashboardData.CriticalIncidentsCard!),
            SlaComplianceCard = this.MapToViewModel(dashboardData.SlaComplianceCard!),
            SystemHealthCard = this.MapToViewModel(dashboardData.SystemHealthCard!),
        };

        var model = new HomeViewModel
        {
            Cards = cardsViewModel,
            RecentTickets = recentTickets,
            RecentIncidents = recentIncidents,
            ImportantDateModel = importantDates,
        };

        return this.View(model);
    }

    private CardDataViewModel MapToViewModel(Services.Home.Models.CardDataModel model)
    {
        return new CardDataViewModel
        {
            Value = model.Value,
            SubValue = model.SubValue,
            ColorClass = model.ColorClass,
        };
    }
}