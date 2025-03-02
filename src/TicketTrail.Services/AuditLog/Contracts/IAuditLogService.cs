using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TicketTrail.Services.Common.Models.Pagination;

namespace TicketTrail.Services.AuditLog.Contracts;

public interface IAuditLogService
{
    Task LogActionAsync(string userEmail, string actionType, string url, string targetedId, object? changes);

    Task<object> RecordCreateAuditLogAsync<TEntity>(
        ControllerBase controller,
        TEntity entity)
        where TEntity : class;
    Task<object> RecordUpdateAuditLogAsync<TEntity, TViewModel>(
        ControllerBase controller,
        TViewModel viewModel,
        string entityIdPropertyName = "Id")
        where TEntity : class
        where TViewModel : class;

    Task<object> RecordDeleteAuditLogAsync<TEntity>(
        ControllerBase controller,
        long entityId)
        where TEntity : class;

    Task<Dictionary<string, object>> CreateUserUpdateAuditLogAsync(Guid userId, string newEmail, string newRole, bool updatePassword);
    Task<PageResult<Data.AuditLog>> GetPagedLogsAsync(PaginationModel paginationParams, long? projectId = null);
    Task<DateTime?> GetFirstActionTimestampAsync(string email, string action);
    Task<DateTime?> GetLastActionTimestampAsync(string email, string action);
    Task<Dictionary<string, object>> CreateUserDeleteAuditLogAsync(Guid userId);
}