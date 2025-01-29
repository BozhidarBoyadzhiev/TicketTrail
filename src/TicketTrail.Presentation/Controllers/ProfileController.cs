using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TicketTrail.Common;
using TicketTrail.Data;
using TicketTrail.Presentation.Extensions;
using TicketTrail.Presentation.Models;
using TicketTrail.Services.AuditLog.Contracts;
using TicketTrail.Services.Profile.Contract;

namespace TicketTrail.Presentation.Controllers;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public class ProfileController : Controller
{
    private readonly UserManager<ApplicationUser> userManager;
    private readonly IProfileService profileService;
    private readonly IAuditLogService auditLogService;

    public ProfileController(
        UserManager<ApplicationUser> userManager,
        IProfileService profileService,
        IAuditLogService auditLogService)
    {
        this.userManager = userManager;
        this.profileService = profileService;
        this.auditLogService = auditLogService;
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
            var existingUser = await this.userManager.FindByEmailAsync(model.EmailModel!.Email!);
            if (existingUser != null)
            {
                this.TempData["MessageText"] = T.EmailCannotBeChangedErrorMessage;
                this.TempData["MessageVariant"] = "danger";
                return this.RedirectToAction(nameof(this.Profile));
            }

            var (success, errors) = await this.profileService.UpdateEmailAsync(this.User, model.EmailModel!.Email!);
            if (success)
            {
                var user = await this.userManager.GetUserAsync(this.User);

                var currentUrl = System.Web.HttpUtility.UrlDecode(this.HttpContext.Request.Path);
                var actionName = this.ControllerContext.ActionDescriptor.ActionName;
                await this.auditLogService.LogActionAsync(
                    user!.Email!,
                    actionName,
                    currentUrl,
                    user.Id.ToString(),
                    new { OldEmail = this.User.FindFirst(ClaimTypes.Email)?.Value, NewEmail = model.EmailModel!.Email });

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

                this.TempData["MessageText"] = T.ChangeEmailSuccessMessage;
                this.TempData["MessageVariant"] = "success";

                return this.RedirectToAction(nameof(this.Profile));
            }

            this.ModelState.AssignIdentityErrors(errors);
        }

        return this.RedirectToAction(nameof(this.Profile));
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
                this.TempData["MessageText"] = T.ChangePasswordSuccessMessage;
                this.TempData["MessageVariant"] = "success";

                var user = await this.userManager.GetUserAsync(this.User);

                var currentUrl = System.Web.HttpUtility.UrlDecode(this.HttpContext.Request.Path);
                var actionName = this.ControllerContext.ActionDescriptor.ActionName;
                await this.auditLogService.LogActionAsync(
                    user!.Email!,
                    actionName,
                    currentUrl,
                    user.Id.ToString(),
                    null);

                return this.RedirectToAction(nameof(this.Profile));
            }

            this.ModelState.AssignIdentityErrors(errors);
        }

        return this.RedirectToAction(nameof(this.Profile));
    }
}