using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace TicketTrail.Services.Profile.Contract;

public interface IProfileService
{
    Task<(bool Success, IEnumerable<IdentityError> Errors)> UpdateEmailAsync(ClaimsPrincipal userPrincipal, string newEmail);
    Task<(bool Success, IEnumerable<IdentityError> Errors)> UpdatePasswordAsync(ClaimsPrincipal userPrincipal, string currentPassword, string newPassword);
}