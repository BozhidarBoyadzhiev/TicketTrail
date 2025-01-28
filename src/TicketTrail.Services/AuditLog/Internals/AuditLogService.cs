using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using TicketTrail.Data;
using TicketTrail.Services.AuditLog.Contracts;
using TicketTrail.Services.Project.Contracts;

namespace TicketTrail.Services.AuditLog.Internals;

public class AuditLogService : IAuditLogService
{
    private readonly EntityContext dbContext;
    private readonly IProjectService projectService;

    public AuditLogService(
        EntityContext context,
        IProjectService projectService)
    {
        this.dbContext = context;
        this.projectService = projectService;
    }

    public async Task LogActionAsync(
        string userEmail,
        string actionType,
        string entityName,
        string entityId,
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
            EntityName = entityName,
            EntityId = entityId,
            Changes = serializedChanges,
            Timestamp = DateTime.UtcNow,
        };

        this.dbContext.AuditLogs.Add(log);
        await this.dbContext.SaveChangesAsync();
    }

    public async Task<object> GetProjectAuditLog(int projectId, string newName, string newDescription)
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

    public async Task<List<Data.AuditLog>> GetAuditLogsAsync(string entityName, string entityId, string actionType)
    {
        return await this.dbContext.AuditLogs
            .Where(log => log.EntityName == entityName &&
                          log.EntityId == entityId &&
                          log.ActionType == actionType)
            .OrderByDescending(log => log.Timestamp)
            .ToListAsync();
    }
}