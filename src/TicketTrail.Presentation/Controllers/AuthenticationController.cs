using System;
using System.Linq;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Essentials.Extensions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TicketTrail.Common;
using TicketTrail.Data;
using TicketTrail.Presentation.Extensions;
using TicketTrail.Presentation.Filters;
using TicketTrail.Presentation.Models;
using TicketTrail.Services.AuditLog.Contracts;
using TicketTrail.Services.Common.Contracts;
using TicketTrail.Services.Identity.Constants;
using TicketTrail.Services.Identity.Extensions;

namespace TicketTrail.Presentation.Controllers;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public class AuthenticationController : Controller
{
    private readonly UserManager<ApplicationUser> userManager;
    private readonly SignInManager<ApplicationUser> signInManager;
    private readonly IEmailService emailService;
    private readonly UrlEncoder urlEncoder;
    private readonly ILogger<AuthenticationController> logger;
    private readonly IAuditLogService auditLogService;

    public AuthenticationController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IEmailService emailService,
        UrlEncoder urlEncoder,
        ILogger<AuthenticationController> logger,
        IAuditLogService auditLogService)
    {
        this.userManager = userManager;
        this.signInManager = signInManager;
        this.emailService = emailService;
        this.urlEncoder = urlEncoder;
        this.logger = logger;
        this.auditLogService = auditLogService;
    }

    [HttpGet("not-found")]
    public new IActionResult NotFound()
    {
        return this.View();
    }

    [HttpGet("/login")]
    [AllowAnonymous]
    public IActionResult Login()
    {
        if (this.IsUserAuthenticated())
        {
            return this.RedirectToDefault();
        }

        var model = new LoginViewModel();
        return this.View(model);
    }

    [HttpPost("/login")]
    [ValidateAntiForgeryToken]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (this.IsUserAuthenticated())
        {
            return this.RedirectToDefault();
        }

        if (this.ModelState.IsValid)
        {
            var user = await this.userManager.FindByEmailAsync(model.Email!);
            if (user == null || !(await this.userManager.CheckPasswordAsync(user, model.Password!)))
            {
                this.ModelState.AddModelError(string.Empty, Common.T.InvalidLoginErrorMessage);
                return this.View(model);
            }

            if (await this.userManager.IsLockedOutAsync(user))
            {
                this.ModelState.AddModelError(string.Empty, Common.T.UserLockedOutErrorMessage);
                return this.View(model);
            }

            await this.SignInAsync(user, model.RememberMe);

            var currentUrl = System.Web.HttpUtility.UrlDecode(this.HttpContext.Request.Path);
            var actionName = this.ControllerContext.ActionDescriptor.ActionName;
            await this.auditLogService.LogActionAsync(
                user.Email!,
                actionName,
                currentUrl,
                user.Id.ToString(),
                new { Email = user.Email, RememberMe = model.RememberMe });

            return this.RedirectToDefault();
        }

        return this.View(model);
    }

    [Breadcrumb("Registration")]
    [HttpGet("/register")]
    [Authorize(Policy = DefaultPolicies.AdminPolicy)]
    public IActionResult Register()
    {
        var model = new RegisterViewModel();
        return this.View(model);
    }

    [HttpPost("/register")]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = DefaultPolicies.AdminPolicy)]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (this.ModelState.IsValid)
        {
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                CreatedOn = DateTime.Now,
            };

            model.Password = this.GeneratePassword();

            var result = await this.userManager.CreateAsync(
                user,
                model.Password!);

            if (result.Succeeded)
            {
                await this.emailService.SendEmailAsync(user.Email!, model.Password!);
                await this.userManager.AddToRoleAsync(user, model.Role!);
                await this.userManager.GetUserAsync(this.User);

                var currentUrl = System.Web.HttpUtility.UrlDecode(this.HttpContext.Request.Path);
                var actionName = this.ControllerContext.ActionDescriptor.ActionName;
                await this.auditLogService.LogActionAsync(
                    user.Email!,
                    actionName,
                    currentUrl,
                    user.Id.ToString(),
                    new { user.Email, model.Role });

                this.TempData["MessageText"] = T.RegisteredSuccessMessage;
                this.TempData["MessageVariant"] = "success";

                return this.RedirectToAction(nameof(this.Register));
            }

            this.ModelState.AssignIdentityErrors(result.Errors);
        }

        return this.View(model);
    }

    [HttpGet("/forgot-password")]
    [AllowAnonymous]
    public IActionResult ForgotPassword()
    {
        if (this.IsUserAuthenticated())
        {
            return this.RedirectToDefault();
        }

        var model = new ForgotPasswordViewModel();
        return this.View(model);
    }

    [HttpPost("/forgot-password")]
    [ValidateAntiForgeryToken]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
    {
        if (this.IsUserAuthenticated())
        {
            return this.RedirectToDefault();
        }

        if (this.ModelState.IsValid)
        {
            var user = await this.userManager.FindByEmailAsync(model.Email!);
            if (user != null)
            {
                var resetPasswordToken = await this.userManager.GeneratePasswordResetTokenAsync(user);
                var resetPasswordEncodedToken = UrlEncoder.Default.Encode(resetPasswordToken);
                var resetPasswordUrl = this.HttpContext
                    .GetAbsoluteRoute($"/reset-password?email={user.Email}&token={resetPasswordEncodedToken}");

                var currentUrl = System.Web.HttpUtility.UrlDecode(this.HttpContext.Request.Path);
                var actionName = this.ControllerContext.ActionDescriptor.ActionName;
                await this.auditLogService.LogActionAsync(
                    user!.Email!,
                    actionName,
                    currentUrl,
                    user.Id.ToString(),
                    new { Email = model.Email });

                await this.emailService.SendResetPasswordEmailAsync(
                    user.Email!,
                    resetPasswordUrl);
            }

            this.TempData["MessageText"] = T.ForgotPasswordSuccessMessage;
            this.TempData["MessageVariant"] = "success";

            return this.RedirectToAction(nameof(this.Login));
        }

        return this.View(model);
    }

    [AllowAnonymous]
    [HttpGet("/reset-password")]
    public async Task<IActionResult> ResetPassword(string email, string token)
    {
        if (this.IsUserAuthenticated())
        {
            return this.RedirectToDefault();
        }

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(token))
        {
            return this.NotFound();
        }

        var user = await this.userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return this.NotFound();
        }

        var model = new ResetPasswordViewModel
        {
            Token = token,
            Email = email,
        };

        return this.View(model);
    }

    [HttpPost("/reset-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        if (this.IsUserAuthenticated())
        {
            return this.RedirectToDefault();
        }

        if (this.ModelState.IsValid)
        {
            var user = await this.userManager.FindByEmailAsync(model.Email!);
            if (user == null)
            {
                return this.NotFound();
            }

            var result = await this.userManager.ResetPasswordAsync(user, model.Token!, model.Password!);
            if (result.Succeeded)
            {
                var currentUrl = System.Web.HttpUtility.UrlDecode(this.HttpContext.Request.Path);
                var actionName = this.ControllerContext.ActionDescriptor.ActionName;
                await this.auditLogService.LogActionAsync(
                    user.Email!,
                    actionName,
                    currentUrl,
                    user.Id.ToString(),
                    new { Email = user.Email, PasswordResetSucceeded = result.Succeeded });

                this.TempData["MessageText"] = T.ResetPasswordSuccessMessage;
                this.TempData["MessageVariant"] = "success";

                return this.RedirectToAction(nameof(this.Login));
            }

            this.ModelState.AssignIdentityErrors(result.Errors);
        }

        return this.View(model);
    }

    [HttpPost("/logout")]
    public async Task<IActionResult> Logout()
    {
        var user = await this.userManager.GetUserAsync(this.User);
        if (user != null)
        {
            var currentUrl = System.Web.HttpUtility.UrlDecode(this.HttpContext.Request.Path);
            var actionName = this.ControllerContext.ActionDescriptor.ActionName;
            await this.auditLogService.LogActionAsync(
                user.Email!,
                actionName,
                currentUrl,
                user.Id.ToString(),
                null);
        }

        await this.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return this.RedirectToAction(nameof(this.Login));
    }

    [HttpGet("/access-denied")]
    public IActionResult AccessDenied()
    {
        return this.View();
    }

    private async Task SignInAsync(
        ApplicationUser user,
        bool rememberMe)
    {
        var claimsPrinciple = await this.signInManager
            .ClaimsFactory
            .CreateAsync(user);

        await this.HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            claimsPrinciple,
            new AuthenticationProperties
            {
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(30),
                IsPersistent = rememberMe,
            });
    }

    private string GeneratePassword()
    {
        var rng = new Random();
        const string lower = "abcdefghijklmnopqrstuvwxyz";
        const string upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        const string digits = "0123456789";
        const string special = "!@#$%^&*()-_=+[]{}|;:,.<>?/";
        var allChars = lower + upper + digits + special;
        return new string(Enumerable.Range(0, 20).Select(_ => allChars[rng.Next(allChars.Length)]).ToArray());
    }
}