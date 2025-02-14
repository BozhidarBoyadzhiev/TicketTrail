using System;
using System.Security.Claims;
using Microsoft.Extensions.Localization;
using TicketTrail.Common;

namespace TicketTrail.Presentation.Helpers;

public class CommonHelper
{
    private readonly ClaimsPrincipal user;

    public CommonHelper(ClaimsPrincipal user)
    {
        this.user = user ?? throw new ArgumentNullException(nameof(user));
    }

    public string GetUserEmail()
    {
        return this.user.FindFirst(ClaimTypes.Email)?.Value ?? @Profile.NoEmailFoundErrorMessage;
    }

    public string GetUserRole()
    {
        return this.user.FindFirst(ClaimTypes.Role)?.Value ?? @Profile.RoleIsNotRecognizedErrorMessage;
    }
}