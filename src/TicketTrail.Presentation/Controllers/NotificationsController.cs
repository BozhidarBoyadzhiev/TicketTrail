using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TicketTrail.Data;
using TicketTrail.Services.Notification.Contracts;
using TicketTrail.Services.Project.Contracts;

namespace TicketTrail.Presentation.Controllers;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public class NotificationsController : Controller
{
    private readonly INotificationService notificationService;
    private readonly IProjectService projectService;
    private readonly UserManager<ApplicationUser> userManager;

    public NotificationsController(
        INotificationService notificationService,
        IProjectService projectService,
        UserManager<ApplicationUser> userManager)
    {
        this.notificationService = notificationService;
        this.projectService = projectService;
        this.userManager = userManager;
    }

    [HttpGet("get-notifications")]
    public async Task<IActionResult> GetNotifications()
    {
        var user = await this.userManager.GetUserAsync(this.User);
        if (user == null)
        {
            return this.Unauthorized();
        }

        var notifications = await this.notificationService.GetUserNotificationsAsync(user.Id, 5);

        foreach (var notification in notifications)
        {
            if (notification.ProjectId.HasValue)
            {
                notification.Project = await this.projectService.GetProjectByIdAsync(notification.ProjectId.Value);
            }
        }

        var unreadCount = await this.notificationService.GetUnreadCountAsync(user.Id);

        var notificationViewModels = notifications.Select(n => new
        {
            id = n.Id,
            title = n.Title,
            message = n.Message,
            type = n.Type.ToString(),
            isRead = n.IsRead,
            createdAt = n.CreatedOn,
            link = this.GetNotificationLink(n),
        });

        return this.Json(new { notifications = notificationViewModels, unreadCount });
    }

    [HttpGet("get-all-notifications")]
    public async Task<IActionResult> GetAllNotifications()
    {
        var user = await this.userManager.GetUserAsync(this.User);
        if (user == null)
        {
            return this.Unauthorized();
        }

        var notifications = await this.notificationService.GetUserNotificationsAsync(user.Id);

        var notificationViewModels = notifications.Select(n => new
        {
            id = n.Id,
            title = n.Title,
            message = n.Message,
            type = n.Type.ToString(),
            isRead = n.IsRead,
            createdAt = n.CreatedOn,
            link = this.GetNotificationLink(n),
        });

        return this.Json(new { notifications = notificationViewModels });
    }

    [HttpPost("mark-as-read")]
    public async Task<IActionResult> MarkAsRead([FromBody] long notificationId)
    {
        await this.notificationService.MarkAsReadAsync(notificationId);
        return this.Ok();
    }

    [HttpPost("mark-all-read")]
    public async Task<IActionResult> MarkAllAsRead()
    {
        var user = await this.userManager.GetUserAsync(this.User);
        if (user == null)
        {
            return this.Unauthorized();
        }

        await this.notificationService.MarkAllAsReadAsync(user.Id);
        return this.Ok();
    }

    private string GetNotificationLink(Notification notification)
    {
        return notification.Type switch
        {
            NotificationType.NewTicketCreated or
                NotificationType.TicketAssigned or
                NotificationType.TicketStatusChanged or
                NotificationType.TicketCommentMentioned or
                NotificationType.NewCommentAdded =>
                notification.TicketId.HasValue ? $"/{notification.Project?.Name}/tickets/view?ticketId={notification.TicketId}" : "#",

            NotificationType.NewProjectCreated or
            NotificationType.ProjectUpdated =>
                notification.ProjectId.HasValue ? $"/projects/view?projectId={notification.ProjectId}" : "#",

            _ => "#",
        };
    }
}