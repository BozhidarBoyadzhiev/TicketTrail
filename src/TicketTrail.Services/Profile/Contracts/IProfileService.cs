using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using TicketTrail.Data;
using TicketTrail.Services.Common.Models.Pagination;
using TicketTrail.Services.Profile.Contracts.Models;

namespace TicketTrail.Services.Profile.Contracts;

public interface IProfileService
{
    Task<(bool Success, IEnumerable<IdentityError> Errors)> UpdateEmailAsync(ClaimsPrincipal userPrincipal, string newEmail);
    Task<(bool Success, IEnumerable<IdentityError> Errors)> UpdatePasswordAsync(ClaimsPrincipal userPrincipal, string currentPassword, string newPassword);
    Task<IEnumerable<UserDto>> GetAllUsersWithDetailsAsync();
    Task<PageResult<ApplicationUser>> GetPagedLogsAsync(PaginationModel paginationParams);
    Task<DateTime?> GetUserCreationDateAsync(string email);
    Task<DateTime?> GetUserLastLoginAsync(string email);
    Task<(bool Success, string ErrorMessage)> UpdateUserAsync(Guid userId, string newEmail, string newPassword, string newRole);
    public Task<(bool Success, string ErrorMessage)> DeleteUserAsync(Guid userId);
}