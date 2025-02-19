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

    public async Task CreateTicketNotificationAsync(long ticketId, NotificationType type, Guid userId, string createdBy, string? customMessage = null)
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
            CreatedBy = createdBy,
            CreatedOn = DateTime.UtcNow,
        };

        this.dbContext.Notifications.Add(notification);
        await this.dbContext.SaveChangesAsync();
    }

    public async Task CreateTicketAssignmentNotificationAsync(long ticketId, Guid userId, string createdBy)
    {
        await this.CreateTicketNotificationAsync(ticketId, NotificationType.TicketAssigned, userId, createdBy);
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
                Title = "New Comment Added",
                Message = $"New comment on ticket: {ticket.Title}",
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

    public async Task CreateMentionNotificationAsync(long ticketId, long commentId, Guid mentionedUserId, string createdBy)
    {
        var ticket = await this.dbContext.Tickets.FindAsync(ticketId);
        if (ticket == null)
        {
            return;
        }

        var notification = new Data.Notification
        {
            UserId = mentionedUserId,
            Title = "Mentioned in Comment",
            Message = $"You were mentioned in a comment on ticket: {ticket.Title}",
            Type = NotificationType.TicketCommentMentioned,
            TicketId = ticketId,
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
            NotificationType.NewTicketCreated => ("New Ticket Created", $"A new ticket has been created: {ticketTitle}"),
            NotificationType.TicketAssigned => ("Ticket Assigned", $"You have been assigned to ticket: {ticketTitle}"),
            NotificationType.TicketStatusChanged => ("Ticket Status Updated", $"Status changed for ticket: {ticketTitle}"),
            NotificationType.TicketPriorityUpdated => ("Ticket Priority Updated", $"Priority updated for ticket: {ticketTitle}"),
            NotificationType.TicketDeadlineApproaching => ("Deadline Approaching", $"Ticket deadline approaching: {ticketTitle}"),
            NotificationType.TicketCompleted => ("Ticket Completed", $"Ticket has been completed: {ticketTitle}"),
            NotificationType.TicketReopened => ("Ticket Reopened", $"Ticket has been reopened: {ticketTitle}"),
            NotificationType.TicketBlocked => ("Ticket Blocked", $"Ticket has been blocked: {ticketTitle}"),
            NotificationType.TicketEscalated => ("Ticket Escalated", $"Ticket has been escalated: {ticketTitle}"),
            NotificationType.BugReported => ("Bug Reported", $"A bug has been reported for ticket: {ticketTitle}"),
            NotificationType.LateTicketNotification => ("Late Ticket Alert", $"Ticket is overdue: {ticketTitle}"),
            NotificationType.TicketReassigned => ("Ticket Reassigned", $"Ticket has been reassigned: {ticketTitle}"),
            _ => (customMessage ?? "Ticket Update", $"Update for ticket: {ticketTitle}"),
        };
    }

    private (string Title, string Message) GetProjectNotificationContent(NotificationType type, string projectTitle)
    {
        return type switch
        {
            NotificationType.NewProjectCreated => ("New Project Created", $"A new project has been created: {projectTitle}"),
            NotificationType.RoleAssignmentChanged => ("Role Assignment Changed", $"Your role has been updated in project: {projectTitle}"),
            _ => ("Project Update", $"Update for project: {projectTitle}"),
        };
    }
}