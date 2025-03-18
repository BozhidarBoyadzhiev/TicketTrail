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

    public static (int StartPage, int EndPage) GetPaginationRange(int currentPage, int totalPages, int maxPagesToShow = 5)
    {
        int startPage = Math.Max(1, currentPage - (maxPagesToShow / 2));
        int endPage = Math.Min(totalPages, startPage + maxPagesToShow - 1);

        if (endPage - startPage + 1 < maxPagesToShow)
        {
            startPage = Math.Max(1, endPage - maxPagesToShow + 1);
        }

        return (startPage, endPage);
    }

    public string GetUserEmail()
    {
        return this.user.FindFirst(ClaimTypes.Email)?.Value ?? @Profile.NoEmailFoundErrorMessage;
    }

    public string GetUserRole()
    {
        return RoleTranslator.TranslateRole(this.user.FindFirst(ClaimTypes.Role)?.Value ?? @Profile.RoleIsNotRecognizedErrorMessage);
    }
}