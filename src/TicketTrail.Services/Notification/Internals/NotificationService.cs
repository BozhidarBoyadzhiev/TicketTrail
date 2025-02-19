using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TicketTrail.Data;
using TicketTrail.Services.Notification.Contracts;

namespace TicketTrail.Services.Notification.Internals;

public class NotificationService : INotificationService
{
    private readonly EntityContext dbContext;

    public NotificationService(EntityContext context)
    {
        this.dbContext = context;
    }

    public async Task CreateTicketNotificationAsync(long ticketId, long projectId, NotificationType type, Guid userId, string createdBy, string? customMessage = null)
    {
        var ticket = await this.dbContext.Tickets.FindAsync(ticketId);
        if (ticket == null)
        {
            return;
        }

        var (title, message) = this.GetTicketNotificationContent(type, ticket.Title!, customMessage);

        var notification = new Data.Notification
        {
            UserId = userId,
            Title = title,
            Message = message,
            Type = type,
            TicketId = ticketId,
            ProjectId = projectId,
            CreatedBy = createdBy,
            CreatedOn = DateTime.UtcNow,
        };

        this.dbContext.Notifications.Add(notification);
        await this.dbContext.SaveChangesAsync();
    }

    public async Task CreateTicketAssignmentNotificationAsync(long ticketId, long projectId, Guid userId, string createdBy)
    {
        await this.CreateTicketNotificationAsync(ticketId,  projectId, NotificationType.TicketAssigned, userId, createdBy);
    }

    public async Task CreateCommentNotificationAsync(long ticketId, long commentId, string createdBy)
    {
        var ticket = await this.dbContext.Tickets
            .Include(t => t.AssignedUsers)
            .FirstOrDefaultAsync(t => t.Id == ticketId);

        if (ticket == null)
        {
            return;
        }

        foreach (var user in ticket.AssignedUsers)
        {
            var notification = new Data.Notification
            {
                UserId = user.Id,
                Title = @TicketTrail.Common.Notification.NewCommentAddedTitle,
                Message = string.Format(@TicketTrail.Common.Notification.NewCommentAddedMessage, ticket.Title),
                Type = NotificationType.NewCommentAdded,
                TicketId = ticketId,
                CommentId = commentId,
                CreatedBy = createdBy,
                CreatedOn = DateTime.UtcNow,
            };

            this.dbContext.Notifications.Add(notification);
        }

        await this.dbContext.SaveChangesAsync();
    }

    public async Task CreateMentionNotificationAsync(long projectId, long ticketId, long commentId, Guid mentionedUserId, string createdBy)
    {
        var ticket = await this.dbContext.Tickets.FindAsync(ticketId);
        if (ticket == null)
        {
            return;
        }

        var notification = new Data.Notification
        {
            UserId = mentionedUserId,
            Title = @TicketTrail.Common.Notification.MentionedCommentTitle,
            Message = string.Format(@TicketTrail.Common.Notification.MentionedCommentMessage, ticket.Title),
            Type = NotificationType.TicketCommentMentioned,
            TicketId = ticketId,
            ProjectId = projectId,
            CommentId = commentId,
            CreatedBy = createdBy,
            CreatedOn = DateTime.UtcNow,
        };

        this.dbContext.Notifications.Add(notification);
        await this.dbContext.SaveChangesAsync();
    }

    public async Task CreateProjectNotificationAsync(long projectId, NotificationType type, Guid userId, string createdBy)
    {
        var project = await this.dbContext.Projects.FindAsync(projectId);
        if (project == null)
        {
            return;
        }

        var (title, message) = this.GetProjectNotificationContent(type, project.Name!);

        var notification = new Data.Notification
        {
            UserId = userId,
            Title = title,
            Message = message,
            Type = type,
            ProjectId = projectId,
            CreatedBy = createdBy,
            CreatedOn = DateTime.UtcNow,
        };

        this.dbContext.Notifications.Add(notification);
        await this.dbContext.SaveChangesAsync();
    }

    public async Task<List<Data.Notification>> GetUserNotificationsAsync(Guid userId, int take = 10)
    {
        return await this.dbContext.Notifications
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedOn)
            .Take(take)
            .Include(n => n.Ticket)
            .Include(n => n.Comment)
            .Include(n => n.Project)
            .ToListAsync();
    }

    public async Task<int> GetUnreadCountAsync(Guid userId)
    {
        return await this.dbContext.Notifications
            .CountAsync(n => n.UserId == userId && !n.IsRead);
    }

    public async Task MarkAsReadAsync(long notificationId)
    {
        var notification = await this.dbContext.Notifications.FindAsync(notificationId);
        if (notification != null)
        {
            notification.IsRead = true;
            notification.ReadOn = DateTime.UtcNow;
            await this.dbContext.SaveChangesAsync();
        }
    }

    public async Task MarkAllAsReadAsync(Guid userId)
    {
        var notifications = await this.dbContext.Notifications
            .Where(n => n.UserId == userId && !n.IsRead)
            .ToListAsync();

        foreach (var notification in notifications)
        {
            notification.IsRead = true;
            notification.ReadOn = DateTime.UtcNow;
        }

        await this.dbContext.SaveChangesAsync();
    }

    public async Task DeleteNotificationsForEntityAsync(NotificationType type, long entityId)
    {
        var notifications = type switch
        {
            NotificationType.TicketAssigned or
                NotificationType.TicketStatusChanged or
                NotificationType.NewCommentAdded or
                NotificationType.TicketPriorityUpdated =>
                await this.dbContext.Notifications.Where(n => n.TicketId == entityId).ToListAsync(),

            NotificationType.NewProjectCreated or
                NotificationType.ProjectUpdated =>
                await this.dbContext.Notifications.Where(n => n.ProjectId == entityId).ToListAsync(),

            NotificationType.TicketCommentMentioned =>
                await this.dbContext.Notifications.Where(n => n.CommentId == entityId).ToListAsync(),

            _ => new List<Data.Notification>(),
        };

        this.dbContext.Notifications.RemoveRange(notifications);
        await this.dbContext.SaveChangesAsync();
    }

    public async Task DeleteNotificationsForUserAsync(Guid userId)
    {
        var notifications = await this.dbContext.Notifications
            .Where(n => n.UserId == userId)
            .ToListAsync();

        this.dbContext.Notifications.RemoveRange(notifications);
        await this.dbContext.SaveChangesAsync();
    }

    private (string Title, string Message) GetTicketNotificationContent(NotificationType type, string ticketTitle, string? customMessage = null)
    {
        return type switch
        {
            NotificationType.NewTicketCreated => (TicketTrail.Common.Notification.NewTicketCreatedTitle, string.Format(TicketTrail.Common.Notification.NewTicketCreatedMessage, ticketTitle)),
            NotificationType.TicketAssigned => (TicketTrail.Common.Notification.TicketAssignedTitle, string.Format(TicketTrail.Common.Notification.TicketAssignedMessage, ticketTitle)),
            NotificationType.TicketStatusChanged => (TicketTrail.Common.Notification.TicketStatusChangedTitle, string.Format(TicketTrail.Common.Notification.TicketStatusChangedMessage, ticketTitle)),
            NotificationType.TicketPriorityUpdated => (TicketTrail.Common.Notification.TicketPriorityUpdatedTitle, string.Format(TicketTrail.Common.Notification.TicketPriorityUpdatedMessage, ticketTitle)),
            NotificationType.TicketDeadlineApproaching => (TicketTrail.Common.Notification.TicketDeadlineApproachingTitle, string.Format(TicketTrail.Common.Notification.TicketDeadlineApproachingMessage, ticketTitle)),
            NotificationType.TicketCompleted => (TicketTrail.Common.Notification.TicketCompletedTitle, string.Format(TicketTrail.Common.Notification.TicketCompletedMessage, ticketTitle)),
            NotificationType.TicketReopened => (TicketTrail.Common.Notification.TicketReopenedTitle, string.Format(TicketTrail.Common.Notification.TicketReopenedMessage, ticketTitle)),
            NotificationType.TicketReassigned => (TicketTrail.Common.Notification.TicketReassignedTitle, string.Format(TicketTrail.Common.Notification.TicketReassignedMessage, ticketTitle)),
            _ => (customMessage ?? TicketTrail.Common.Notification.UpdatedTicketTitle, string.Format(TicketTrail.Common.Notification.UpdatedTicketMessage, ticketTitle)),
        };
    }

    private (string Title, string Message) GetProjectNotificationContent(NotificationType type, string projectTitle)
    {
        return type switch
        {
            NotificationType.NewProjectCreated => (TicketTrail.Common.Notification.NewProjectCreatedTitle, string.Format(TicketTrail.Common.Notification.NewProjectCreatedMessage, projectTitle)),
            NotificationType.RoleAssignmentChanged => (TicketTrail.Common.Notification.RoleAssignmentChangedTitle, string.Format(TicketTrail.Common.Notification.RoleAssignmentChangedMessage, projectTitle)),
            _ => (TicketTrail.Common.Notification.UpdatedProjectTitle, string.Format(TicketTrail.Common.Notification.UpdatedProjectMessage, projectTitle)),
        };
    }
}