using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using TicketTrail.Data;
using TicketTrail.Services.AuditLog.Contracts;
using TicketTrail.Services.Common.Contracts;
using TicketTrail.Services.Common.Models.Pagination;
using TicketTrail.Services.Project.Contracts;
using TicketTrail.Services.Ticket.Contracts;

namespace TicketTrail.Services.AuditLog.Internals;

internal class AuditLogService : IAuditLogService
{
    private readonly EntityContext dbContext;
    private readonly IProjectService projectService;
    private readonly ITicketService ticketService;
    private readonly UserManager<ApplicationUser> userManager;
    private readonly IPaginationService<Data.AuditLog> paginationService;

    public AuditLogService(
        EntityContext context,
        IProjectService projectService,
        ITicketService ticketService,
        UserManager<ApplicationUser> userManager,
        IPaginationService<Data.AuditLog> paginationService)
    {
        this.dbContext = context;
        this.projectService = projectService;
        this.ticketService = ticketService;
        this.userManager = userManager;
        this.paginationService = paginationService;
    }

    public async Task LogActionAsync(
        string userEmail,
        string actionType,
        string url,
        string targetedId,
        object? changes)
    {
        var settings = new JsonSerializerSettings
        {
            ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
            NullValueHandling = NullValueHandling.Ignore,
            Formatting = Formatting.Indented,
        };

        var serializedChanges = changes != null
            ? JsonConvert.SerializeObject(changes, settings)
            : null;

        var log = new Data.AuditLog
        {
            UserEmail = userEmail,
            ActionType = actionType,
            Url = url,
            TargetedId = targetedId,
            Changes = serializedChanges,
            Timestamp = DateTime.UtcNow,
        };

        this.dbContext.AuditLogs.Add(log);
        await this.dbContext.SaveChangesAsync();
    }

    public async Task<object> GetProjectAuditLog(long projectId, string newName, string newDescription, List<string> newAssignedUsers)
    {
        var existingProject = await this.projectService.GetProjectByIdAsync(projectId);

        var changes = new Dictionary<string, object>
        {
            ["Before"] = new Dictionary<string, string>
            {
                ["Name"] = existingProject?.Name ?? string.Empty,
                ["Description"] = existingProject?.Description ?? string.Empty,
                ["AssignedUsers"] = string.Join(", ", existingProject?.AssignedProjMaster.Select(u => u.Email) ?? null!),
            },
            ["After"] = new Dictionary<string, string>
            {
                ["Name"] = newName,
                ["Description"] = newDescription,
                ["AssignedUsers"] = (newAssignedUsers != null ? string.Join(", ", newAssignedUsers) : string.Empty)!,
            },
        };

        return changes;
    }

    public async Task<object> GetTicketAuditLog(
        long ticketId,
        string newTitle,
        string newDescription,
        string newStatus,
        string newPriority,
        List<string> newAssignedUsers)
    {
        var existingTicket = await this.ticketService.GetTicketByIdAsync(ticketId);

        var changes = new Dictionary<string, object>
        {
            ["Before"] = new Dictionary<string, string>
            {
                ["Title"] = existingTicket?.Title ?? string.Empty,
                ["Description"] = existingTicket?.Description ?? string.Empty,
                ["Status"] = existingTicket?.Status ?? string.Empty,
                ["Priority"] = existingTicket?.Priority ?? string.Empty,
                ["AssignedUsers"] = string.Join(", ", existingTicket?.AssignedUsers.Select(u => u.Email) ?? null!),
            },
            ["After"] = new Dictionary<string, string>
            {
                ["Title"] = newTitle,
                ["Description"] = newDescription,
                ["Status"] = newStatus,
                ["Priority"] = newPriority,
                ["AssignedUsers"] = (newAssignedUsers != null ? string.Join(", ", newAssignedUsers) : string.Empty)!,
            },
        };

        return changes;
    }

    public async Task<Dictionary<string, object>> CreateUserUpdateAuditLogAsync(Guid userId, string newEmail, string newRole, bool updatePassword)
    {
        var user = await this.userManager.FindByIdAsync(userId.ToString());
        var currentRole = (await this.userManager.GetRolesAsync(user!)).FirstOrDefault() ?? string.Empty;

        var changes = new Dictionary<string, object>
        {
            ["Before"] = new Dictionary<string, string>
            {
                ["Email"] = user!.Email ?? string.Empty,
                ["Role"] = currentRole,
                ["PasswordChanged"] = "false",
            },
            ["After"] = new Dictionary<string, string>
            {
                ["Email"] = newEmail ?? string.Empty,
                ["Role"] = newRole ?? string.Empty,
                ["PasswordChanged"] = updatePassword ? "true" : "false",
            },
        };

        return changes;
    }

    public async Task<Dictionary<string, object>> CreateUserDeleteAuditLogAsync(Guid userId)
    {
        var user = await this.userManager.FindByIdAsync(userId.ToString());
        var currentRole = (await this.userManager.GetRolesAsync(user!)).FirstOrDefault() ?? string.Empty;

        var changes = new Dictionary<string, object>
        {
            ["Before"] = new Dictionary<string, string>
            {
                ["Email"] = user!.Email ?? string.Empty,
                ["Role"] = currentRole,
            },
            ["After"] = new Dictionary<string, string>
            {
                ["Status"] = "Deleted",
            },
        };

        return changes;
    }

    public async Task<List<Data.AuditLog>> GetAuditLogsAsync(long projectId)
    {
        var projectIdStr = projectId.ToString();
        return await this.dbContext.AuditLogs
            .Where(log => log.TargetedId == projectIdStr &&
                          (log.ActionType == "Create" ||
                           log.ActionType == "Update" ||
                           log.ActionType == "Delete"))
            .OrderByDescending(log => log.Timestamp)
            .ToListAsync();
    }

    public async Task<PageResult<Data.AuditLog>> GetPagedLogsAsync(PaginationModel paginationParams, long? projectId = null)
    {
        var query = this.dbContext.AuditLogs.AsQueryable();

        if (projectId.HasValue)
        {
            query = query.Where(l => l.TargetedId == projectId.Value.ToString());
        }

        query = query.OrderByDescending(l => l.Timestamp);

        return await this.paginationService.GetPagedAsync(query, paginationParams);
    }

    public async Task<DateTime?> GetFirstActionTimestampAsync(string email, string action)
    {
        return await this.dbContext.AuditLogs
            .Where(l => l.UserEmail == email && l.ActionType == action)
            .OrderBy(l => l.Timestamp)
            .Select(l => l.Timestamp)
            .FirstOrDefaultAsync();
    }

    public async Task<DateTime?> GetLastActionTimestampAsync(string email, string action)
    {
        return await this.dbContext.AuditLogs
            .Where(l => l.UserEmail == email && l.ActionType == action)
            .OrderByDescending(l => l.Timestamp)
            .Select(l => l.Timestamp)
            .FirstOrDefaultAsync();
    }
}