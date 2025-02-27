using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TicketTrail.Data;

namespace TicketTrail.Services.Notification.Contracts;

public interface INotificationService
{
    // Ticket-related notifications
    Task CreateTicketNotificationAsync(long ticketId, long projectId, NotificationType type, Guid userId, string createdBy, string? customMessage = null);
    Task CreateTicketAssignmentNotificationAsync(long ticketId, long projectId, Guid userId, string createdBy);
    Task CreateCommentNotificationAsync(long ticketId, long commentId, string createdBy);
    Task CreateMentionNotificationAsync(long projectId, long ticketId, long commentId, Guid mentionedUserId, string createdBy);

    // Project-related notifications
    Task CreateProjectNotificationAsync(long projectId, NotificationType type, Guid userId, string createdBy);

    // General notification management
    Task<List<Data.Notification>> GetUserNotificationsAsync(Guid userId, int take = int.MaxValue);
    Task<int> GetUnreadCountAsync(Guid userId);
    Task MarkAsReadAsync(long notificationId);
    Task MarkAllAsReadAsync(Guid userId);

    Task DeleteNotificationsForEntityAsync(NotificationType type, long entityId);
    Task DeleteNotificationsForUserAsync(Guid userId);
}