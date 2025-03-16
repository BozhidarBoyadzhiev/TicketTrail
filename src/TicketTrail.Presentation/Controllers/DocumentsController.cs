using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicketTrail.Presentation.Filters;
using TicketTrail.Presentation.Models;

namespace TicketTrail.Presentation.Controllers;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public class DocumentsController : Controller
{
    [Breadcrumb("Documents")]
    [HttpGet("documents/")]
    public IActionResult Documents()
    {
        return this.View(new StatisticsViewModel());
    }
}