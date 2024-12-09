using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TicketTrail.Presentation.Models;
using TicketTrail.Services.Common.Contracts;
using TicketTrail.Services.Common.Models;

namespace TicketTrail.Presentation.Controllers;

public class HomeController(
    IEmailService emailService)
    : Controller
{
    [HttpGet("/")]
    public async Task<IActionResult> Index()
    {
        var emailSent = await emailService.SendEmailAsync(new EmailModel
        {
            Subject = "Test Subject",
            Email = "sinbashta@gmail.com",
            Body = "Test Body",
        });

        return this.View();
    }

    [HttpGet("/login")]
    public async Task<IActionResult> Login()
    {
        return this.View();
    }

    [HttpGet("/activitylog")]
    public async Task<IActionResult> ActivityLog()
    {
        return this.View();
    }

    [HttpPost("/login")]
    public IActionResult Login(string username, string password)
    {
        return this.RedirectToAction("Index");
    }

    [HttpGet("/logout")]
    public IActionResult Logout()
    {
        return this.RedirectToAction("Login");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return this.View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? this.HttpContext.TraceIdentifier });
    }
}