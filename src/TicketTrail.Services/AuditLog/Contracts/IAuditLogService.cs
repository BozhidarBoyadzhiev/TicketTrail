using System.Collections.Generic;
using System.Threading.Tasks;

namespace TicketTrail.Services.AuditLog.Contracts;

public interface IAuditLogService
{
    Task LogActionAsync(string userEmail, string actionType, string entityName, string entityId, object? changes);
    public Task<List<Data.AuditLog>> GetAuditLogsAsync(string entityName, string entityId, string actionType);

    public Task<object> GetProjectAuditLog(int projectId, string name, string description);
}