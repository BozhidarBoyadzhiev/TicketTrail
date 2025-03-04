using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TicketTrail.Data;

namespace TicketTrail.Services.Notification.Contracts;

public interface INotificationService
{
    Task CreateNotificationAsync(NotificationType type, Guid userId, string createdBy, long? incidentId = null, long? ticketId = null, long? commentId = null, long? projectId = null);
    Task<List<Data.Notification>> GetUserNotificationsAsync(Guid userId, int? take = null, int? skip = null);
    Task<int> GetUnreadCountAsync(Guid userId);
    Task MarkAsReadAsync(long notificationId);
    Task MarkAllAsReadAsync(Guid userId);

    Task DeleteNotificationsForEntityAsync(NotificationType type, long entityId);
}