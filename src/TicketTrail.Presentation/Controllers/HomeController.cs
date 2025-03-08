using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TicketTrail.Data;
using TicketTrail.Presentation.Filters;
using TicketTrail.Presentation.Models;
using TicketTrail.Services.Home.Contracts;

namespace TicketTrail.Presentation.Controllers;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public class HomeController : Controller
{
    private readonly ICalendarService calendarService;
    private readonly UserManager<ApplicationUser> userManager;
    public HomeController(ICalendarService calendarService, UserManager<ApplicationUser> userManager)
    {
        this.calendarService = calendarService;
        this.userManager = userManager;
    }

    [Breadcrumb("Home")]
    [HttpGet("/")]
    public async Task<IActionResult> Index()
    {
        var user = await this.userManager.GetUserAsync(this.User);

        var importantDates = await this.calendarService.GetImportantDatesAsync(user!);

        return this.View(importantDates);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return this.View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? this.HttpContext.TraceIdentifier });
    }
}