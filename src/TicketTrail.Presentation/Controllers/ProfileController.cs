using System;
using System.Linq;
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
using TicketTrail.Presentation.Filters;
using TicketTrail.Presentation.Models;
using TicketTrail.Services.AuditLog.Contracts;
using TicketTrail.Services.Common.Models.Pagination;
using TicketTrail.Services.Identity.Constants;
using TicketTrail.Services.Profile.Contracts;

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

    [Breadcrumb("Profile")]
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

    [Breadcrumb("ManageUsers")]
    [Authorize(Policy = DefaultPolicies.AdminPolicy)]
    [HttpGet("/manage-users")]
    public async Task<IActionResult> Read([FromQuery] PaginationModel paginationParams)
    {
        var userDtos = await this.profileService.GetAllUsersWithDetailsAsync();
        var pagedResult = await this.profileService.GetPagedLogsAsync(paginationParams);

        var viewModels = userDtos.Select(dto => new UsersTableViewModel
        {
            Id = dto.Id,
            Email = dto.Email,
            Role = string.Join(", ", dto.Role!),
            CreatedOn = dto.CreatedOn?.ToString(T.DateFormat) ?? "---",
            LastLogin = dto.LastLogin?.ToString(T.DateFormat) ?? "---",
            IsActive = dto.LastLogin.HasValue,
            CurrentPage = pagedResult.CurrentPage,
            TotalPages = pagedResult.TotalPages,
            ActionName = this.ControllerContext.RouteData.Values["action"]!.ToString(),
        });

        return this.View(viewModels);
    }

    [Breadcrumb("UpdateUser")]
    [Authorize(Roles = DefaultRoles.Admin)]
    [HttpGet("/update-user")]
    public async Task<IActionResult> Update(Guid userId)
    {
        var userDb = await this.userManager.FindByIdAsync(userId.ToString());
        if (userDb == null)
        {
            return this.NotFound();
        }

        var role = (await this.userManager.GetRolesAsync(userDb)).FirstOrDefault();

        var user = new UserViewModel
        {
            Id = userDb.Id,
            Email = userDb.Email,
            Role = role,
            UpdatePassword = false,
        };

        return this.View(user);
    }

    [Authorize(Roles = DefaultRoles.Admin)]
    [HttpPost("/update-user")]
    public async Task<IActionResult> Update(UserViewModel model)
    {
        var user = await this.userManager.FindByIdAsync(model.Id.ToString());
        if (user == null)
        {
            return this.NotFound();
        }

        var currentAdmin = await this.userManager.GetUserAsync(this.User);

        var changes = await this.auditLogService.CreateUserUpdateAuditLogAsync(
            model.Id,
            model.Email ?? string.Empty,
            model.Role ?? string.Empty,
            model.UpdatePassword);

        var result = await this.profileService.UpdateUserAsync(
            model.Id,
            model.Email!,
            (model.UpdatePassword ? model.NewPassword : null)!,
            model.Role!);

        if (!result.Success)
        {
            this.ModelState.AddModelError(string.Empty, result.ErrorMessage);
            return this.View(model);
        }

        await this.auditLogService.LogActionAsync(
            currentAdmin!.Email!,
            nameof(this.Update),
            this.HttpContext.Request.Path,
            model.Id.ToString(),
            changes);

        this.TempData["MessageText"] = TicketTrail.Common.Profile.UpdateUserSuccessMessage;
        this.TempData["MessageVariant"] = "success";
        return this.RedirectToAction(nameof(this.Read));
    }

    [Authorize(Roles = DefaultRoles.Admin)]
    [HttpPost("/delete-user")]
    public async Task<IActionResult> Delete(UserViewModel model)
    {
        var user = await this.userManager.FindByIdAsync(model.Id.ToString());
        if (user == null)
        {
            return this.NotFound();
        }

        var currentAdmin = await this.userManager.GetUserAsync(this.User);

        var changes = await this.auditLogService.CreateUserDeleteAuditLogAsync(model.Id);

        var result = await this.profileService.DeleteUserAsync(model.Id);

        if (!result.Success)
        {
            this.ModelState.AddModelError(string.Empty, result.ErrorMessage);
            return this.View(model);
        }

        await this.auditLogService.LogActionAsync(
            currentAdmin!.Email!,
            nameof(this.Delete),
            this.HttpContext.Request.Path,
            model.Id.ToString(),
            changes);

        this.TempData["MessageText"] = Common.Profile.DeleteUserSuccessMessage;
        this.TempData["MessageVariant"] = "success";
        return this.RedirectToAction(nameof(this.Read));
    }
}