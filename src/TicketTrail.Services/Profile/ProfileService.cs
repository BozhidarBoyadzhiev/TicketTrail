using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TicketTrail.Data;
using TicketTrail.Services.AuditLog.Contracts;
using TicketTrail.Services.Common.Contracts;
using TicketTrail.Services.Common.Models.Pagination;
using TicketTrail.Services.Profile.Contracts;
using TicketTrail.Services.Profile.Contracts.Models;

namespace TicketTrail.Services.Profile;

public class ProfileService : IProfileService
{
    private readonly UserManager<ApplicationUser> userManager;
    private readonly IAuditLogService auditLogService;
    private readonly EntityContext dbContext;
    private readonly IPaginationService<ApplicationUser> paginationService;

    public ProfileService(
        UserManager<ApplicationUser> userManager,
        IAuditLogService auditLogService,
        EntityContext dbContext,
        IPaginationService<ApplicationUser> paginationService)
    {
        this.userManager = userManager;
        this.auditLogService = auditLogService;
        this.dbContext = dbContext;
        this.paginationService = paginationService;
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

    public async Task<IEnumerable<UserDto>> GetAllUsersWithDetailsAsync()
    {
        var users = this.userManager.Users.ToList();
        var userDtos = new List<UserDto>();

        foreach (var user in users)
        {
            var role = await this.userManager.GetRolesAsync(user);
            var createdOn = await this.auditLogService.GetFirstActionTimestampAsync(user.Email!, "Register");
            var lastLogin = await this.auditLogService.GetLastActionTimestampAsync(user.Email!, "Login");

            userDtos.Add(new UserDto
            {
                Id = user.Id,
                Email = user.Email,
                Role = role,
                CreatedOn = createdOn,
                LastLogin = lastLogin,
            });
        }

        return userDtos;
    }

    public async Task<PageResult<ApplicationUser>> GetPagedLogsAsync(PaginationModel paginationParams)
    {
        var query = this.userManager.Users;

        return await this.paginationService.GetPagedAsync(query, paginationParams);
    }

    public async Task<DateTime?> GetUserCreationDateAsync(string email)
    {
        return await this.auditLogService.GetFirstActionTimestampAsync(email, "Register");
    }

    public async Task<DateTime?> GetUserLastLoginAsync(string email)
    {
        return await this.auditLogService.GetLastActionTimestampAsync(email, "Login");
    }

    public async Task<(bool Success, string ErrorMessage)> UpdateUserAsync(Guid userId, string? newEmail, string? newPassword, string? newRole)
    {
        var user = await this.dbContext.Users.FindAsync(userId);
        if (user == null)
        {
            return (false, TicketTrail.Common.Profile.UserHasNotBeenFoundErrorMessage);
        }

        using var transaction = await this.dbContext.Database.BeginTransactionAsync();

        if (!string.IsNullOrEmpty(newEmail) && newEmail != user.Email)
        {
            var existingUser = await this.userManager.FindByEmailAsync(newEmail);
            if (existingUser != null && existingUser.Id != userId)
            {
                return (false, TicketTrail.Common.Profile.EmailAlreadyInUseErrorMessage);
            }

            await this.dbContext.Database.ExecuteSqlRawAsync(
                "UPDATE AspNetUsers SET Email = {0}, NormalizedEmail = {1}, UserName = {0}, NormalizedUserName = {1} WHERE Id = {2}",
                newEmail,
                newEmail.ToUpper(),
                userId.ToString());
        }

        if (!string.IsNullOrEmpty(newPassword))
        {
            var token = await this.userManager.GeneratePasswordResetTokenAsync(user);
            await this.userManager.ResetPasswordAsync(user, token, newPassword);
        }

        if (!string.IsNullOrEmpty(newRole))
        {
            var currentRoles = await this.userManager.GetRolesAsync(user);
            if (!currentRoles.Contains(newRole))
            {
                if (currentRoles.Any())
                {
                    await this.userManager.RemoveFromRolesAsync(user, currentRoles);
                }

                await this.userManager.AddToRoleAsync(user, newRole);
            }
        }

        await transaction.CommitAsync();
        return (true, string.Empty);
    }

    public async Task<(bool Success, string ErrorMessage)> DeleteUserAsync(Guid userId)
    {
        var user = await this.userManager.FindByIdAsync(userId.ToString());
        if (user == null)
        {
            return (false, "User not found.");
        }

        var deleteResult = await this.userManager.DeleteAsync(user);
        if (!deleteResult.Succeeded)
        {
            return (false, string.Join(", ", deleteResult.Errors.Select(e => e.Description)));
        }

        return (true, string.Empty);
    }
}