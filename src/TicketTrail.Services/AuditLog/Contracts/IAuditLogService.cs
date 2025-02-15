using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TicketTrail.Services.AuditLog.Contracts.Models;

namespace TicketTrail.Services.AuditLog.Contracts;

public interface IAuditLogService
{
    Task LogActionAsync(string userEmail, string actionType, string url, string targetedId, object? changes);
    public Task<List<Data.AuditLog>> GetAuditLogsAsync(long projectId);

    public Task<object> GetProjectAuditLog(long projectId, string name, string description, List<string> newAssignedUsers);
    public Task<object> GetTicketAuditLog(long ticketId, string newTitle, string newDescription, string newStatus, string newPriority, List<string> newAssignedUsers);
    Task<Dictionary<string, object>> CreateUserUpdateAuditLogAsync(Guid userId, string newEmail, string newRole, bool updatePassword);
    public Task<PageResult<Data.AuditLog>> GetPagedLogsAsync(int page, int pageSize);
    Task<DateTime?> GetFirstActionTimestampAsync(string email, string action);
    Task<DateTime?> GetLastActionTimestampAsync(string email, string action);
    Task<Dictionary<string, object>> CreateUserDeleteAuditLogAsync(Guid userId);
}