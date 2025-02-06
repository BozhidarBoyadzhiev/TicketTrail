using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using TicketTrail.Data;
using TicketTrail.Services.AuditLog.Contracts;
using TicketTrail.Services.AuditLog.Contracts.Models;
using TicketTrail.Services.Project.Contracts;
using TicketTrail.Services.TIcket.Contracts;

namespace TicketTrail.Services.AuditLog.Internals;

public class AuditLogService : IAuditLogService
{
    private readonly EntityContext dbContext;
    private readonly IProjectService projectService;
    private readonly ITicketService ticketService;

    public AuditLogService(
        EntityContext context,
        IProjectService projectService,
        ITicketService ticketService)
    {
        this.dbContext = context;
        this.projectService = projectService;
        this.ticketService = ticketService;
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

    public async Task<object> GetProjectAuditLog(long projectId, string newName, string newDescription)
    {
        var existingProject = await this.projectService.GetProjectByIdAsync(projectId);

        var changes = new Dictionary<string, object>
        {
            ["Before"] = new Dictionary<string, string>
            {
                ["Name"] = existingProject?.Name ?? string.Empty,
                ["Description"] = existingProject?.Description ?? string.Empty,
            },
            ["After"] = new Dictionary<string, string>
            {
                ["Name"] = newName,
                ["Description"] = newDescription,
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
                ["AssignedUsers"] = string.Join(", ", existingTicket?.AssignedUsers.Select(u => u.Email) ?? Enumerable.Empty<string>()),
            },
            ["After"] = new Dictionary<string, string>
            {
                ["Title"] = newTitle,
                ["Description"] = newDescription,
                ["Status"] = newStatus,
                ["Priority"] = newPriority,
                ["AssignedUsers"] = (newAssignedUsers != null ? string.Join(", ", newAssignedUsers) : null)!,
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

    public async Task<PageResult<Data.AuditLog>> GetPagedLogsAsync(int page, int pageSize)
    {
        var query = this.dbContext.AuditLogs.OrderByDescending(l => l.Timestamp);

        var totalItems = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PageResult<Data.AuditLog>
        {
            Items = items,
            TotalItems = totalItems,
            TotalPages = totalPages,
        };
    }
}