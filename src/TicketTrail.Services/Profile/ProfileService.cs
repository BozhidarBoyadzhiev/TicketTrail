using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using TicketTrail.Common;
using TicketTrail.Data;
using TicketTrail.Services.Profile.Contract;

namespace TicketTrail.Services.Profile;

public class ProfileService : IProfileService
{
    private readonly UserManager<ApplicationUser> userManager;

    public ProfileService(UserManager<ApplicationUser> userManager)
    {
        this.userManager = userManager;
    }

    public async Task<(bool Success, IEnumerable<IdentityError> Errors)> UpdateEmailAsync(ClaimsPrincipal userPrincipal, string newEmail)
    {
        var userEmail = userPrincipal.FindFirst(ClaimTypes.Email)?.Value ?? TicketTrail.Common.Profile.NoEmailFoundErrorMessage;
        var user = await this.userManager.FindByEmailAsync(userEmail);

        if (user == null)
        {
            return (false, new[] { new IdentityError { Description = TicketTrail.Common.Profile.UserHasNotBeenFoundErrorMessage } });
        }

        var emailChangeToken = await this.userManager.GenerateChangeEmailTokenAsync(user, newEmail);
        var emailResult = await this.userManager.ChangeEmailAsync(user, newEmail, emailChangeToken);

        if (!emailResult.Succeeded)
        {
            return (false, emailResult.Errors);
        }

        var usernameResult = await this.userManager.SetUserNameAsync(user, newEmail);
        if (!usernameResult.Succeeded)
        {
            return (false, usernameResult.Errors);
        }

        return (true, Enumerable.Empty<IdentityError>());
    }

    public async Task<(bool Success, IEnumerable<IdentityError> Errors)> UpdatePasswordAsync(ClaimsPrincipal userPrincipal, string currentPassword, string newPassword)
    {
        var userEmail = userPrincipal.FindFirst(ClaimTypes.Email)?.Value ?? TicketTrail.Common.Profile.NoEmailFoundErrorMessage;
        var user = await this.userManager.FindByEmailAsync(userEmail);

        if (user == null)
        {
            return (false, new[] { new IdentityError { Description = TicketTrail.Common.Profile.UserHasNotBeenFoundErrorMessage } });
        }

        var passwordCheck = await this.userManager.CheckPasswordAsync(user, currentPassword);
        if (!passwordCheck)
        {
            return (false, new[] { new IdentityError { Description = TicketTrail.Common.T.CurrentPasswordIsNotCorrectErrorMessage } });
        }

        var passwordResult = await this.userManager.ChangePasswordAsync(user, currentPassword, newPassword);
        if (!passwordResult.Succeeded)
        {
            return (false, passwordResult.Errors);
        }

        return (true, Enumerable.Empty<IdentityError>());
    }
}