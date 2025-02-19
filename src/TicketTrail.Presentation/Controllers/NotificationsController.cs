using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TicketTrail.Data;
using TicketTrail.Services.Notification.Contracts;

namespace TicketTrail.Presentation.Controllers;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public class NotificationsController : Controller
{
    private readonly INotificationService notificationService;
    private readonly UserManager<ApplicationUser> userManager;

    public NotificationsController(
        INotificationService notificationService,
        UserManager<ApplicationUser> userManager)
    {
        this.notificationService = notificationService;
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

        // Fetch the latest 5 notifications
        var notifications = await this.notificationService.GetUserNotificationsAsync(user.Id, 5);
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
    public async Task<IActionResult> MarkAsRead(long notificationId)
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
            NotificationType.TicketAssigned or
            NotificationType.TicketStatusChanged or
            NotificationType.NewCommentAdded =>
                notification.TicketId.HasValue ? $"/Tickets/Details/{notification.TicketId}" : "#",

            NotificationType.NewProjectCreated or
            NotificationType.ProjectUpdated =>
                notification.ProjectId.HasValue ? $"/Projects/Details/{notification.ProjectId}" : "#",

            _ => "#",
        };
    }
}