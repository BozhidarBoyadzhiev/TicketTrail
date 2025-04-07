using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TicketTrail.Data;
using TicketTrail.Services.Notification.Contracts;

namespace TicketTrail.Services.Notification.Internals;

internal class NotificationService : INotificationService
{
    private readonly EntityContext dbContext;
    private readonly UserManager<ApplicationUser> userManager;

    public NotificationService(EntityContext context, UserManager<ApplicationUser> userManager)
    {
        this.dbContext = context;
        this.userManager = userManager;
    }

    public async Task CreateNotificationAsync(
        NotificationType type,
        Guid userId,
        string createdBy,
        long? incidentId = null,
        long? ticketId = null,
        long? commentId = null,
        long? projectId = null)
    {
        var createdByUser = await this.dbContext.Users.FirstOrDefaultAsync(u => u.UserName == createdBy || u.Email == createdBy);
        var (title, message) = await this.GetNotificationContentAsync(projectId, ticketId, incidentId, commentId, type, createdBy);

        if (createdByUser != null && userId == createdByUser.Id)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            return;
        }

        var notification = new Data.Notification
        {
            UserId = userId,
            Title = title,
            Message = message,
            Type = type,
            ProjectId = projectId,
            IncidentId = incidentId,
            TicketId = ticketId,
            CommentId = commentId,
            CreatedBy = createdBy,
            CreatedOn = DateTime.Now,
        };

        this.dbContext.Notifications.Add(notification);
        await this.dbContext.SaveChangesAsync();
    }

    public async Task<List<Data.Notification>> GetUserNotificationsAsync(Guid userId, int? take = null, int? skip = null)
    {
        var query = this.dbContext.Notifications
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedOn);

        if (skip.HasValue)
        {
            query = (IOrderedQueryable<Data.Notification>)query.Skip(skip.Value);
        }

        if (take.HasValue)
        {
            query = (IOrderedQueryable<Data.Notification>)query.Take(take.Value);
        }

        return await query
            .Include(n => n.Project)
            .Include(n => n.Incident)
            .Include(n => n.Ticket)
            .Include(n => n.Comment)
            .ToListAsync();
    }

    public async Task<int> GetUnreadCountAsync(Guid userId)
    {
        return await this.dbContext.Notifications.AsNoTracking().AsSplitQuery()
            .CountAsync(n => n.UserId == userId && !n.IsRead);
    }

    public async Task MarkAsReadAsync(long notificationId)
    {
        var notification = await this.dbContext.Notifications.FindAsync(notificationId);
        if (notification != null)
        {
            notification.IsRead = true;
            notification.ReadOn = DateTime.Now;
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
            notification.ReadOn = DateTime.Now;
        }

        await this.dbContext.SaveChangesAsync();
    }

    public async Task DeleteNotificationsForEntityAsync(NotificationType type, long entityId)
    {
        var notifications = type switch
        {
            NotificationType.IncidentUpdated or
                NotificationType.NewIncidentCreated =>
                await this.dbContext.Notifications.Where(n => n.IncidentId == entityId).ToListAsync(),

            NotificationType.TicketAssigned or
                NotificationType.TicketStatusChanged or
                NotificationType.NewCommentAdded or
                NotificationType.TicketPriorityUpdated or
                NotificationType.MarkedForReview =>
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

    private async Task<(string Title, string Message)> GetNotificationContentAsync(
        long? projectId, long? ticketId, long? incidentId, long? commentId, NotificationType type, string email)
    {
        return (commentId, ticketId, incidentId, projectId) switch
        {
            (long cId, long tId, _, _) => await this.GetCommentContentAsync(cId, tId, type),
            (_, long tId, _, _) => await this.GetTicketContentAsync(tId, type, email),
            (_, _, long iId, _) => await this.GetIncidentContentAsync(iId, type),
            _ => await this.GetProjectContentAsync(projectId, type),
        };
    }

    private async Task<(string Title, string Message)> GetTicketContentAsync(long ticketId, NotificationType type, string email)
    {
        var ticket = await this.dbContext.Tickets.FindAsync(ticketId);
        return ticket is not null
            ? this.GetTicketNotificationContent(type, ticket.Title!, email)
            : (string.Empty, string.Empty);
    }

    private async Task<(string Title, string Message)> GetCommentContentAsync(long commentId, long ticketId, NotificationType type)
    {
        var ticket = await this.dbContext.Tickets.FindAsync(ticketId);
        return ticket is not null
            ? this.GetCommentNotificationContent(type, ticket.Title!)
            : (string.Empty, string.Empty);
    }

    private async Task<(string Title, string Message)> GetIncidentContentAsync(long incidentId, NotificationType type)
    {
        var incident = await this.dbContext.Incidents.FindAsync(incidentId);

        return incident is not null
            ? this.GetIncidentNotificationContent(type, incident.Title!)
            : (string.Empty, string.Empty);
    }

    private async Task<(string Title, string Message)> GetProjectContentAsync(long? projectId, NotificationType type)
    {
        var project = await this.dbContext.Projects.FindAsync(projectId);
        return project is not null
            ? this.GetProjectNotificationContent(type, project.Name!)
            : (string.Empty, string.Empty);
    }

    private (string Title, string Message) GetCommentNotificationContent(NotificationType type, string ticketTitle)
    {
        return type switch
        {
            NotificationType.TicketCommentMentioned => (TicketTrail.Common.Notification.MentionedCommentTitle, string.Format(TicketTrail.Common.Notification.MentionedCommentMessage, ticketTitle)),
            NotificationType.NewCommentAdded => (TicketTrail.Common.Notification.NewCommentAddedTitle, string.Format(TicketTrail.Common.Notification.NewCommentAddedMessage, ticketTitle)),
            _ => (TicketTrail.Common.Notification.UpdatedCommentTitle, string.Format(TicketTrail.Common.Notification.UpdatedCommentMessage, ticketTitle)),
        };
    }

    private (string Title, string Message) GetIncidentNotificationContent(NotificationType type, string incidentTitle)
    {
        return type switch
        {
            NotificationType.IncidentUpdated => (TicketTrail.Common.Notification.IncidentUpdateTitle, string.Format(TicketTrail.Common.Notification.IncidentUpdateMessage, incidentTitle)),
            NotificationType.NewIncidentCreated => (TicketTrail.Common.Notification.IncidentCreateTitle, string.Format(TicketTrail.Common.Notification.IncidentCreateMessage, incidentTitle)),
            _ => (TicketTrail.Common.Notification.UpdatedIncidentTitle, string.Format(TicketTrail.Common.Notification.UpdatedIncidentMessage, incidentTitle)),
        };
    }

    private (string Title, string Message) GetTicketNotificationContent(NotificationType type, string ticketTitle, string email)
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
            NotificationType.TicketDeleted => (TicketTrail.Common.Notification.TicketDeletedTitle, string.Format(TicketTrail.Common.Notification.TicketDeletedMessage, ticketTitle)),
            NotificationType.MarkedForReview => (TicketTrail.Common.Notification.MarkedForReviewTitle, string.Format(TicketTrail.Common.Notification.MarkedForReviewMessage, ticketTitle, email)),
            _ => (TicketTrail.Common.Notification.UpdatedTicketTitle, string.Format(TicketTrail.Common.Notification.UpdatedTicketMessage, ticketTitle)),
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