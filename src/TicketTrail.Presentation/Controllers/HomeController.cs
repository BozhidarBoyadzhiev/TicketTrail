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

namespace TicketTrail.Presentation.Controllers;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public class HomeController : Controller
{
    private readonly UserManager<ApplicationUser> userManager;
    private readonly SignInManager<ApplicationUser> signInManager;
    private readonly IEmailService emailService;
    private readonly ILogger<HomeController> logger;

    public HomeController(
        IEmailService emailService,
        ILogger<HomeController> logger,
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager)
    {
        this.emailService = emailService;
        this.logger = logger;
        this.userManager = userManager;
        this.signInManager = signInManager;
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

    [HttpPost("/profile")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(ChangeCredentialsViewModel model)
    {
        if (this.ModelState.IsValid)
        {
            var userEmail = this.User.FindFirst(ClaimTypes.Email)?.Value ?? "No Email";
            var user = await this.userManager.FindByEmailAsync(userEmail);

            if (user == null)
            {
                return this.NotFound();
            }

            var passwordCheck = await this.userManager.CheckPasswordAsync(user, model.CurrentPassword!);
            if (!passwordCheck)
            {
                this.ModelState.AddModelError(string.Empty, @T.CurrentPasswordIsNotCorrectErrorMessage);
                return this.View(model);
            }
            else if (model.CurrentPassword == model.Password)
            {
                this.ModelState.AddModelError(string.Empty, @T.NewPasswordIsEqualToTheOldPasswordErrorMessage);
                return this.View(model);
            }

            var emailChangeToken = await this.userManager.GenerateChangeEmailTokenAsync(user, model.Email!);
            var emailResult = await this.userManager.ChangeEmailAsync(user, model.Email!, emailChangeToken);
            if (!emailResult.Succeeded)
            {
                this.ModelState.AssignIdentityErrors(emailResult.Errors);
            }

            var usernameResult = await this.userManager.SetUserNameAsync(user, model.Email!);

            var passwordResult = await this.userManager.ChangePasswordAsync(user, model.CurrentPassword!, model.Password!);
            if (!passwordResult.Succeeded)
            {
                this.ModelState.AssignIdentityErrors(passwordResult.Errors);
            }

            if (emailResult.Succeeded && usernameResult.Succeeded && passwordResult.Succeeded)
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity!;
                var emailClaim = claimsIdentity.FindFirst(ClaimTypes.Email);

                if (emailClaim != null)
                {
                    claimsIdentity.RemoveClaim(emailClaim);
                }

                claimsIdentity.AddClaim(new Claim(ClaimTypes.Email, model.Email!));

                await this.HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity));

                this.TempData["MessageText"] = T.ChangeCredentialsSuccessMessage;
                this.TempData["MessageVariant"] = "success";

                return this.RedirectToAction(nameof(this.Profile));
            }

            this.ModelState.AssignIdentityErrors(usernameResult.Errors);
            this.ModelState.AssignIdentityErrors(emailResult.Errors);
            this.ModelState.AssignIdentityErrors(passwordResult.Errors);
        }

        return this.View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return this.View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? this.HttpContext.TraceIdentifier });
    }
}