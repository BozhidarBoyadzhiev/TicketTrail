using System.Collections.Generic;
using System.Threading.Tasks;
using TicketTrail.Services.AuditLog.Contracts.Models;

namespace TicketTrail.Services.AuditLog.Contracts;

public interface IAuditLogService
{
    Task LogActionAsync(string userEmail, string actionType, string url, string targetedId, object? changes);
    public Task<List<Data.AuditLog>> GetAuditLogsAsync(int projectId);

    public Task<object> GetProjectAuditLog(int projectId, string name, string description);

    public Task<object> GetTicketAuditLog(int ticketId, string newTitle, string newDescription, string newStatus, string newPriority);
    public Task<PageResult<Data.AuditLog>> GetPagedLogsAsync(int page, int pageSize);
}