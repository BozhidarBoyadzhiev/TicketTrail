using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using TicketTrail.Data;
using TicketTrail.Services.AuditLog.Contracts;
using TicketTrail.Services.Common.Contracts;
using TicketTrail.Services.Common.Models.Pagination;
using TicketTrail.Services.Incident.Contracts;
using TicketTrail.Services.Project.Contracts;
using TicketTrail.Services.Ticket.Contracts;

namespace TicketTrail.Services.AuditLog.Internals;

internal class AuditLogService : IAuditLogService
{
    private readonly EntityContext dbContext;
    private readonly IProjectService projectService;
    private readonly ITicketService ticketService;
    private readonly IServiceProvider serviceProvider;
    private readonly UserManager<ApplicationUser> userManager;
    private readonly IPaginationService<Data.AuditLog> paginationService;

    public AuditLogService(
        EntityContext context,
        IProjectService projectService,
        ITicketService ticketService,
        IServiceProvider serviceProvider,
        UserManager<ApplicationUser> userManager,
        IPaginationService<Data.AuditLog> paginationService)
    {
        this.dbContext = context;
        this.projectService = projectService;
        this.ticketService = ticketService;
        this.serviceProvider = serviceProvider;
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

    public async Task<object> GetAuditLog<TEntity>(
        long entityId,
        Dictionary<string, object> newValues)
        where TEntity : class
    {
        var serviceType = typeof(TEntity).Name switch
        {
            nameof(Incident) => typeof(IIncidentService),
            nameof(Project) => typeof(IProjectService),
            nameof(Ticket) => typeof(ITicketService),

            _ => throw new ArgumentException($"Unsupported entity type: {typeof(TEntity).Name}"),
        };

        var service = this.serviceProvider.GetService(serviceType)
                      ?? throw new InvalidOperationException($"Service for {typeof(TEntity).Name} not registered");

        var methodName = $"Get{typeof(TEntity).Name}ByIdAsync";
        var getEntityMethod = serviceType.GetMethod(methodName)
                              ?? throw new InvalidOperationException($"Method {methodName} not found on {serviceType.Name}");

        var existingEntity = await (Task<TEntity>)getEntityMethod.Invoke(service, new object[] { entityId })!;

        if (existingEntity == null)
        {
            return new Dictionary<string, object>
            {
                ["Before"] = new Dictionary<string, object>(),
                ["After"] = this.FormatValues(newValues),
            };
        }

        var oldValues = this.ExtractProperties(existingEntity);

        var changes = new Dictionary<string, object>
        {
            ["Before"] = this.FormatValues(oldValues),
            ["After"] = this.FormatValues(newValues),
        };

        return changes;
    }

    public async Task<object> RecordUpdateAuditLogAsync<TEntity, TViewModel>(
        ControllerBase controller,
        TViewModel viewModel,
        string entityIdPropertyName = "Id")
        where TEntity : class
        where TViewModel : class
    {
        var idProperty = typeof(TViewModel).GetProperty(entityIdPropertyName)
                         ?? throw new ArgumentException($"Property {entityIdPropertyName} not found on {typeof(TViewModel).Name}");

        var entityId = Convert.ToInt64(idProperty.GetValue(viewModel));

        var newValues = this.ExtractProperties(viewModel, "Password", "PasswordHash");

        var changes = await this.GetAuditLog<TEntity>(entityId, newValues);

        await this.RecordAuditLog(controller, entityId.ToString(), changes);

        return changes;
    }

    public async Task<object> RecordCreateAuditLogAsync<TEntity>(
        ControllerBase controller,
        TEntity entity)
        where TEntity : class
    {
        var values = this.ExtractProperties(entity);

        var changes = new Dictionary<string, object>
        {
            ["Before"] = new Dictionary<string, object>(),
            ["After"] = this.FormatValues(values),
        };

        await this.RecordAuditLog(controller, null!, changes);

        return changes;
    }

    public async Task<object> RecordDeleteAuditLogAsync<TEntity>(
        ControllerBase controller,
        long entityId)
        where TEntity : class
    {
        var entityValues = await this.GetEntitySnapshot<TEntity>(entityId);

        var changes = new Dictionary<string, object>
        {
            ["Before"] = this.FormatValues(entityValues),
            ["After"] = new Dictionary<string, object>(),
        };

        await this.RecordAuditLog(controller, entityId.ToString(), changes);

        return changes;
    }

    public Dictionary<string, object> ExtractProperties<T>(T model, params string[] excludeProperties)
    {
        if (model == null)
        {
            return new Dictionary<string, object>();
        }

        var values = new Dictionary<string, object>();

        var properties = typeof(T).GetProperties()
            .Where(p => p.CanRead && !excludeProperties.Contains(p.Name));

        foreach (var prop in properties)
        {
            var value = prop.GetValue(model);
            values[prop.Name] = value ?? string.Empty;
        }

        return values;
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

    private async Task<Dictionary<string, object>> GetEntitySnapshot<TEntity>(long entityId)
        where TEntity : class
    {
        var serviceType = typeof(TEntity).Name switch
        {
            nameof(Incident) => typeof(IIncidentService),
            nameof(Project) => typeof(IProjectService),
            nameof(Ticket) => typeof(ITicketService),

            _ => throw new ArgumentException($"Unsupported entity type: {typeof(TEntity).Name}"),
        };

        var service = this.serviceProvider.GetService(serviceType)
            ?? throw new InvalidOperationException($"Service for {typeof(TEntity).Name} not registered");

        var methodName = $"Get{typeof(TEntity).Name}ByIdAsync";
        var getEntityMethod = serviceType.GetMethod(methodName)
            ?? throw new InvalidOperationException($"Method {methodName} not found on {serviceType.Name}");

        var existingEntity = await (Task<TEntity>)getEntityMethod.Invoke(service, new object[] { entityId })!;

        return this.ExtractProperties(existingEntity);
    }

    private async Task RecordAuditLog(ControllerBase controller, string entityId, object changes)
    {
        var user = await controller.HttpContext.RequestServices
            .GetRequiredService<UserManager<ApplicationUser>>()
            .GetUserAsync(controller.User);

        var currentUrl = System.Web.HttpUtility.UrlDecode(controller.HttpContext.Request.Path);
        var actionName = controller.ControllerContext.ActionDescriptor.ActionName;

        await this.LogActionAsync(
            user?.Email ?? "system",
            actionName,
            currentUrl,
            entityId ?? string.Empty,
            changes);
    }

    private Dictionary<string, object> FormatValues(Dictionary<string, object> values)
    {
        var result = new Dictionary<string, object>();

        foreach (var kvp in values)
        {
            // Skip certain system fields
            if (kvp.Key == "UpdatedBy" || kvp.Key == "UpdatedOn" ||
                kvp.Key == "CreatedOn" || kvp.Key == "CreatedBy")
            {
                continue;
            }

            // Handle collections specifically for users
            if (kvp.Key == "AssignedUsers" || kvp.Key == "AssignedUserEmails" ||
                kvp.Key == "AssignedProjMaster")
            {
                if (kvp.Value is IEnumerable<string> emails)
                {
                    result["AssignedUsers"] = string.Join(", ", emails);
                    continue;
                }
                else if (kvp.Value is IEnumerable<ApplicationUser> users)
                {
                    var userEmails = users.Select(u => u.Email).Where(e => e != null).ToList();
                    result["AssignedUsers"] = string.Join(", ", userEmails);
                    continue;
                }
                else if (kvp.Value is IEnumerable enumerable && !(kvp.Value is string))
                {
                    var emailsCollection = new List<string>();
                    foreach (var item in enumerable)
                    {
                        if (item != null)
                        {
                            var emailProp = item.GetType().GetProperty("Email");
                            if (emailProp != null)
                            {
                                var email = emailProp.GetValue(item)?.ToString();
                                if (!string.IsNullOrEmpty(email))
                                {
                                    emailsCollection.Add(email);
                                }
                            }
                        }
                    }

                    if (emailsCollection.Any())
                    {
                        result["AssignedUsers"] = string.Join(", ", emailsCollection);
                        continue;
                    }
                }
            }

            // Handle basic value types and strings
            if (kvp.Value is string || kvp.Value is ValueType)
            {
                result[kvp.Key] = kvp.Value;
            }
            else if (kvp.Value != null && !(kvp.Value is IEnumerable && !(kvp.Value is string)))
            {
                // For non-collection complex types, try to get their string representation
                result[kvp.Key] = kvp.Value.ToString() ?? string.Empty;
            }
        }

        return result;
    }
}