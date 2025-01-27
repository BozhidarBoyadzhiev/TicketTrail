using System.Diagnostics;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using TicketTrail.Common;
using TicketTrail.Data;
using TicketTrail.Presentation.Extensions;
using TicketTrail.Presentation.Models;
using TicketTrail.Services.Common.Contracts;
using TicketTrail.Services.Profile.Contract;
using TicketTrail.Services.Project.Contracts;

namespace TicketTrail.Presentation.Controllers;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public class HomeController : Controller
{
    private readonly UserManager<ApplicationUser> userManager;
    private readonly SignInManager<ApplicationUser> signInManager;
    private readonly IEmailService emailService;
    private readonly ILogger<HomeController> logger;
    private readonly IProfileService profileService;

    public HomeController(
        IEmailService emailService,
        ILogger<HomeController> logger,
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IProfileService profileService)
    {
        this.emailService = emailService;
        this.logger = logger;
        this.userManager = userManager;
        this.signInManager = signInManager;
        this.profileService = profileService;
    }

    [HttpGet("/")]
    public IActionResult Index()
    {
        return this.View();
    }

    [HttpGet("/profile")]
    public IActionResult Profile()
    {
        var model = new ChangeCredentialsViewModel();
        return this.View(model);
    }

    [HttpPost("/profile/email")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateEmail(ChangeCredentialsViewModel model)
    {
        if (this.ModelState.IsValid)
        {
            var (success, errors) = await this.profileService.UpdateEmailAsync(this.User, model.EmailModel!.Email!);
            if (success)
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity!;
                var emailClaim = claimsIdentity.FindFirst(ClaimTypes.Email);

                if (emailClaim != null)
                {
                    claimsIdentity.RemoveClaim(emailClaim);
                }

                claimsIdentity.AddClaim(new Claim(ClaimTypes.Email, model.EmailModel!.Email!));

                await this.HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity));

                this.TempData["MessageText"] = T.ChangeCredentialsSuccessMessage;
                this.TempData["MessageVariant"] = "success";

                return this.RedirectToAction("Profile", "Home");
            }

            this.ModelState.AssignIdentityErrors(errors);
        }

        return this.RedirectToAction("Profile", "Home");
    }

    [HttpPost("/profile/password")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdatePassword(ChangeCredentialsViewModel model)
    {
        if (this.ModelState.IsValid)
        {
            var (success, errors) = await this.profileService.UpdatePasswordAsync(
                this.User,
                model.PasswordModel!.CurrentPassword!,
                model.PasswordModel!.Password!);

            if (success)
            {
                this.TempData["MessageText"] = T.ChangeCredentialsSuccessMessage;
                this.TempData["MessageVariant"] = "success";

                return this.RedirectToAction("Profile", "Home");
            }

            this.ModelState.AssignIdentityErrors(errors);
        }

        return this.RedirectToAction("Profile", "Home");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return this.View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? this.HttpContext.TraceIdentifier });
    }
}