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
using TicketTrail.Services.Ticket.Contracts;

namespace TicketTrail.Presentation.Controllers;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public class HomeController : Controller
{
    private readonly ICalendarService calendarService;
    private readonly ITicketService ticketService;
    private readonly UserManager<ApplicationUser> userManager;
    public HomeController(ICalendarService calendarService, ITicketService ticketService, UserManager<ApplicationUser> userManager)
    {
        this.calendarService = calendarService;
        this.ticketService = ticketService;
        this.userManager = userManager;
    }

    [Breadcrumb("Home")]
    [HttpGet("/")]
    public async Task<IActionResult> Index()
    {
        var user = await this.userManager.GetUserAsync(this.User);

        var tickets = await this.ticketService.GetFirstTenRecentTickets(user!);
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

        var model = new HomeViewModel
        {
            RecentTickets = recentTickets,
            ImportantDateModel = importantDates,
        };

        return this.View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return this.View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? this.HttpContext.TraceIdentifier });
    }
}