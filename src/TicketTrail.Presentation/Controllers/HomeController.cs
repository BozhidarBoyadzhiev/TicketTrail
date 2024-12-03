using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TicketTrail.Presentation.Models;
using TicketTrail.Services.Common.Contracts;
using TicketTrail.Services.Common.Models;
namespace TicketTrail.Presentation.Controllers;

public class HomeController(
#pragma warning disable CS9113 // Parameter is unread.
    IEmailService emailService)
#pragma warning restore CS9113 // Parameter is unread.
    : Controller
{
    /// <summary>
    ///
    /// </summary>
    /// <returns>A <see cref="Task{TResult}"/> representing the result of the asynchronous operation.</returns>
    [HttpGet("/")]
    public async Task<IActionResult> Index()
    {
        /*var emailSent = await emailService.SendEmailAsync(new EmailModel
        {
            Subject = "Test Subject",
            Email = "sinbashta@gmail.com",
            Body = "Test Body",
        });*/
        return this.View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return this.View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? this.HttpContext.TraceIdentifier });
    }
}