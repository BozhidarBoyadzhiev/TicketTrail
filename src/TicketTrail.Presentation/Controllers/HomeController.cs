using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TicketTrail.Presentation.Models;
using TicketTrail.Services.Common.Contracts;

namespace TicketTrail.Presentation.Controllers;

public class HomeController(
#pragma warning disable CS9113 // Parameter is unread.
    IEmailService emailService)
#pragma warning restore CS9113 // Parameter is unread.
    : Controller
{
    private static bool isLoggedIn = false;

    /// <summary>
    ///
    /// </summary>
    /// <returns>A <see cref="Task{TResult}"/> representing the result of the asynchronous operation.</returns>
    [HttpGet("/")]
    public async Task<IActionResult> Index()
    {
        this.ViewBag.IsLogged = isLoggedIn;
        /*var emailSent = await emailService.SendEmailAsync(new EmailModel
        {
            Subject = "Test Subject",
            Email = "sinbashta@gmail.com",
            Body = "Test Body",
        });*/
        if (!isLoggedIn)
        {
            return this.RedirectToAction("Login");
        }

        return this.View();
    }

    [HttpGet("/login")]
    public async Task<IActionResult> Login()
    {
        this.ViewBag.IsLogged = isLoggedIn;
        return this.View();
    }

    [HttpPost("/login")]
    public IActionResult Login(string username, string password)
    {
        isLoggedIn = true;

        return this.RedirectToAction("Index");
    }

    [HttpGet("/logout")]
    public IActionResult Logout()
    {
        isLoggedIn = false;

        return this.RedirectToAction("Login");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return this.View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? this.HttpContext.TraceIdentifier });
    }
}