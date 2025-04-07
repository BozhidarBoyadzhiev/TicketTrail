using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TicketTrail.Data;
using TicketTrail.Services.Common.Contracts;
using TicketTrail.Services.Common.Extensions;
using TicketTrail.Services.Common.Models.Filtering;
using TicketTrail.Services.Common.Models.Pagination;
using TicketTrail.Services.Identity.Constants;
using TicketTrail.Services.Notification.Contracts;
using TicketTrail.Services.Ticket.Contracts;

namespace TicketTrail.Services.TIcket.Internals;

internal class TicketService : ITicketService
{
    private readonly EntityContext dbContext;
    private readonly long maxFileSize;
    private readonly string[] allowedExtensions;
    private readonly string uploadDirectory;
    private readonly IPaginationService<Data.Ticket> paginationService;
    private readonly INotificationService notificationService;
    private readonly UserManager<ApplicationUser> userManager;

    public TicketService(
        EntityContext dbContext,
        IWebHostEnvironment environment,
        IConfiguration configuration,
        IPaginationService<Data.Ticket> paginationService,
        INotificationService notificationService,
        UserManager<ApplicationUser> userManager)
    {
        this.dbContext = dbContext;
        this.maxFileSize = configuration.GetValue<long>("FileUpload:MaxFileSizeMB") * 1024 * 1024;
        this.allowedExtensions = configuration.GetSection("FileUpload:AllowedExtensions").Get<string[]>()!;
        this.uploadDirectory = Path.Combine(environment.ContentRootPath, "Uploads");
        Directory.CreateDirectory(this.uploadDirectory);
        this.paginationService = paginationService;
        this.notificationService = notificationService;
        this.userManager = userManager;
    }

    public async Task<Data.Ticket> CreateTicketAsync(Data.Ticket ticket, List<IFormFile>? attachments)
    {
        this.dbContext.Tickets.Add(ticket);
        await this.dbContext.SaveChangesAsync();

        if (ticket.AssignedUsers?.Any() == true)
        {
            foreach (var user in ticket.AssignedUsers)
            {
                await this.notificationService.CreateNotificationAsync(
                    NotificationType.NewTicketCreated,
                    user.Id,
                    ticket.CreatedBy!,
                    ticketId: ticket.Id,
                    incidentId: ticket.IncidentId,
                    projectId: ticket.ProjectId);
            }
        }

        if (attachments != null)
        {
            string safeTicketName = string.Concat(ticket.Title?.Split(Path.GetInvalidFileNameChars())!);

            foreach (var file in attachments)
            {
                var attachment = await this.SaveFileAsync(file, ticket.Id, safeTicketName);
                if (attachment != null)
                {
                    this.dbContext.TicketAttachments.Add(attachment);
                }
            }

            await this.dbContext.SaveChangesAsync();
        }

        return ticket;
    }

    public async Task<Data.Ticket> UpdateTicketAsync(Data.Ticket ticket, List<IFormFile>? attachments, List<string>? attachmentsToDelete)
    {
        var existingTicket = await this.dbContext.Tickets
            .Include(t => t.AssignedUsers)
            .FirstOrDefaultAsync(t => t.Id == ticket.Id);

        if (existingTicket == null)
        {
            throw new Exception();
        }

        bool statusChanged = existingTicket.Status != ticket.Status;
        bool priorityChanged = existingTicket.Priority != ticket.Priority;
        var existingUserIds = existingTicket.AssignedUsers.Select(u => u.Id).ToHashSet();
        var newUserIds = ticket.AssignedUsers.Select(u => u.Id).ToHashSet();

        bool significantUpdate = existingTicket.Title != ticket.Title ||
                                 existingTicket.Description != ticket.Description;

        existingTicket.Title = ticket.Title;
        existingTicket.Description = ticket.Description;
        existingTicket.Status = ticket.Status!;
        existingTicket.Priority = ticket.Priority!;

        if (existingTicket.DueTo != ticket.DueTo)
        {
            existingTicket.DueTo = ticket.DueTo;
        }

        existingTicket.UpdatedBy = ticket.UpdatedBy;
        existingTicket.UpdatedOn = ticket.UpdatedOn;
        existingTicket.AssignedUsers = ticket.AssignedUsers;

        if (statusChanged)
        {
            foreach (var user in existingTicket.AssignedUsers)
            {
                await this.notificationService.CreateNotificationAsync(
                    NotificationType.TicketStatusChanged,
                    user.Id,
                    ticket.UpdatedBy!,
                    ticketId: existingTicket.Id,
                    incidentId: existingTicket.IncidentId,
                    projectId: existingTicket.ProjectId);
            }
        }

        if (priorityChanged)
        {
            foreach (var user in existingTicket.AssignedUsers)
            {
                await this.notificationService.CreateNotificationAsync(
                    NotificationType.TicketPriorityUpdated,
                    user.Id,
                    ticket.UpdatedBy!,
                    ticketId: existingTicket.Id,
                    incidentId: existingTicket.IncidentId,
                    projectId: existingTicket.ProjectId);
            }
        }

        if (significantUpdate)
        {
            foreach (var userId in newUserIds)
            {
                await this.notificationService.CreateNotificationAsync(
                    NotificationType.TicketAssigned,
                    userId,
                    ticket.UpdatedBy!,
                    ticketId: existingTicket.Id,
                    incidentId: existingTicket.IncidentId,
                    projectId: existingTicket.ProjectId);
            }
        }
        else
        {
            foreach (var userId in existingUserIds)
            {
                await this.notificationService.CreateNotificationAsync(
                    type: NotificationType.UpdateTicket,
                    userId: userId,
                    createdBy: existingTicket.UpdatedBy!,
                    ticketId: existingTicket.Id,
                    incidentId: existingTicket.IncidentId,
                    projectId: existingTicket.ProjectId);
            }
        }

        if (attachmentsToDelete?.Any() == true)
        {
            foreach (var filePath in attachmentsToDelete)
            {
                var attachmentToDelete = existingTicket.Attachments.FirstOrDefault(a => a.FilePath == filePath);
                if (attachmentToDelete != null)
                {
                    var physicalPath = Path.Combine(this.uploadDirectory, filePath);
                    if (File.Exists(physicalPath))
                    {
                        File.Delete(physicalPath);
                    }

                    this.dbContext.TicketAttachments.Remove(attachmentToDelete);
                }
            }
        }

        if (attachments?.Any() == true)
        {
            string safeTicketName = string.Concat(existingTicket.Title?.Split(Path.GetInvalidFileNameChars())!);

            foreach (var file in attachments)
            {
                var attachment = await this.SaveFileAsync(file, existingTicket.Id, safeTicketName);
                if (attachment != null)
                {
                    this.dbContext.TicketAttachments.Add(attachment);
                }
            }
        }

        await this.dbContext.SaveChangesAsync();
        return existingTicket;
    }

    public async Task<Data.Ticket> DeleteTicketAsync(long ticketId)
    {
        await this.notificationService.DeleteNotificationsForEntityAsync(
            NotificationType.TicketAssigned, ticketId);

        var ticket = await this.dbContext.Tickets
            .Include(p => p.Comments)
            .Include(t => t.AssignedUsers)
            .FirstOrDefaultAsync(p => p.Id == ticketId);

        if (ticket != null)
        {
            foreach (var user in ticket.AssignedUsers)
            {
                await this.notificationService.CreateNotificationAsync(
                    NotificationType.TicketDeleted,
                    user.Id,
                    ticket.UpdatedBy ?? ticket.CreatedBy!,
                    ticketId: ticketId,
                    incidentId: ticket.IncidentId,
                    projectId: ticket.ProjectId);
            }
        }

        await this.DeleteAttachmentsAsync(ticketId);

        this.dbContext.Tickets.Remove(ticket!);
        await this.dbContext.SaveChangesAsync();
        return ticket!;
    }

    public async Task<PageResult<Data.Ticket>> GetFilteredTicketsByAssignedUserAsync(PaginationModel paginationParams, string email, TicketFilterModel? ticketFilterModel = null)
    {
        var query = this.dbContext.Tickets.AsNoTracking().AsSplitQuery()
            .Include(t => t.AssignedUsers)
            .Include(t => t.Incident)
            .Include(t => t.Project)
            .Where(t => t.AssignedUsers.Any(u => u.Email == email));

        query = query.ApplyFilters(ticketFilterModel!);

        query = query.ApplySort(ticketFilterModel!);

        return await this.paginationService.GetPagedAsync(query, paginationParams);
    }

    public async Task<Data.Ticket?> GetTicketByIdAsync(long ticketId)
    {
        return await this.dbContext.Tickets.AsNoTracking().AsSplitQuery()
            .Include(t => t.Project)
            .ThenInclude(p => p!.AssignedProjMaster)
            .Include(t => t.Incident)
            .ThenInclude(i => i!.AssignedUsers)
            .Include(t => t.Comments)
            .Include(t => t.AssignedUsers)
            .Include(t => t.Attachments)
            .FirstOrDefaultAsync(p => p.Id == ticketId);
    }

    public async Task<Data.Comment?> PostACommentAsync(Data.Comment comment)
    {
        this.dbContext.Comments.Add(comment);
        await this.dbContext.SaveChangesAsync();

        var ticket = await this.dbContext.Tickets.AsNoTracking().AsSplitQuery()
            .Include(t => t.AssignedUsers)
            .Include(t => t.Comments)
            .FirstOrDefaultAsync(t => t.Id == comment.TicketId);

        if (ticket!.AssignedUsers.Any())
        {
            foreach (var user in ticket!.AssignedUsers)
            {
                await this.notificationService.CreateNotificationAsync(
                    NotificationType.NewCommentAdded,
                    user.Id,
                    comment.CreatedBy!,
                    projectId: ticket!.ProjectId,
                    incidentId: ticket!.IncidentId,
                    ticketId: comment.TicketId,
                    commentId: comment.Id);
            }
        }

        await this.ProcessMentionsInComment(comment, ticket.IncidentId);

        return comment;
    }

    public async Task<PageResult<Data.Ticket>> GetFilteredTicketsByProjectIdAndIncidentIdAsync(long projectId, long incidentId, PaginationModel paginationParams, TicketFilterModel filterModel)
    {
        var query = this.dbContext.Tickets.Include(t => t.Incident).AsNoTracking().AsSplitQuery()
            .Where(t => t.ProjectId == projectId && t.IncidentId == incidentId);

        query = query.ApplyFilters(filterModel);

        query = query.ApplySort(filterModel);

        return await this.paginationService.GetPagedAsync(query, paginationParams);
    }

    public async Task<List<Data.Ticket>> GetFirstTenRecentTickets(ApplicationUser user)
    {
        bool isQaTester = await this.userManager.IsInRoleAsync(user, DefaultRoles.QaTester);

        var query = this.dbContext.Tickets.AsNoTracking().AsSplitQuery()
            .Include(t => t.Project)
            .Include(t => t.Incident)
            .Include(t => t.AssignedUsers)
            .OrderByDescending(t => t.CreatedOn)
            .Take(8);

        if (isQaTester)
        {
            query = query.Where(t => t.Incident!.AssignedUsers.Any(u => u.Email == user.Email) && t.MarkForReview == true);
        }
        else
        {
            query = query.Where(t => t.AssignedUsers.Any(u => u.Email == user.Email) && t.Status != TicketTrail.Common.Ticket.ClosedText);
        }

        return await query.ToListAsync();
    }

    public async Task<Data.Ticket> MarkForReview(string email, long ticketId)
    {
        var ticket = await this.dbContext.Tickets
            .Include(t => t.Incident)
            .ThenInclude(i => i!.AssignedUsers)
            .FirstOrDefaultAsync(p => p.Id == ticketId);

        if (ticket != null)
        {
            foreach (var user in ticket.Incident!.AssignedUsers)
            {
                await this.notificationService.CreateNotificationAsync(
                    NotificationType.MarkedForReview,
                    user.Id,
                    email,
                    ticketId: ticketId,
                    incidentId: ticket.IncidentId,
                    projectId: ticket.ProjectId);
            }
        }

        ticket!.MarkForReview = true;
        ticket!.MarkedForReviewBy = email;
        await this.dbContext.SaveChangesAsync();
        return ticket!;
    }

    private async Task DeleteAttachmentsAsync(long ticketId)
    {
        var attachments = this.dbContext.TicketAttachments.Where(a => a.TicketId == ticketId).ToList();
        foreach (var attachment in attachments)
        {
            if (File.Exists(attachment.FilePath))
            {
                File.Delete(attachment.FilePath);
            }
        }

        this.dbContext.TicketAttachments.RemoveRange(attachments);
        await this.dbContext.SaveChangesAsync();
    }

    private async Task<TicketAttachment?> SaveFileAsync(IFormFile file, long ticketId, string safeTicketName)
    {
        if (file == null || file.Length == 0)
        {
            return null;
        }

        var extension = Path.GetExtension(file.FileName).ToLower();
        if (!this.allowedExtensions.Contains(extension) || file.Length > this.maxFileSize)
        {
            return null;
        }

        string ticketFolder = Path.Combine(this.uploadDirectory, $"{safeTicketName}-{ticketId}");
        Directory.CreateDirectory(ticketFolder);

        string uniqueFileName = $"{Guid.NewGuid()}{extension}";
        string filePath = Path.Combine(ticketFolder, uniqueFileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        var attachment = new TicketAttachment
        {
            TicketId = ticketId,
            FileName = file.FileName,
            FilePath = Path.Combine($"{safeTicketName}-{ticketId}", uniqueFileName),
            ContentType = file.ContentType,
            FileSize = file.Length,
        };

        return attachment;
    }

    private async Task ProcessMentionsInComment(Data.Comment comment, long? incidentId)
    {
        if (string.IsNullOrEmpty(comment.Content))
        {
            return;
        }

        var words = comment.Content.Split(' ');
        foreach (var word in words)
        {
            if (word.StartsWith("@"))
            {
                var email = word.Substring(1);

                var user = await this.dbContext.Users.FirstOrDefaultAsync(u => u.Email == email);
                if (user != null)
                {
                    var ticket = await this.dbContext.Tickets
                        .Include(t => t.AssignedUsers)
                        .FirstOrDefaultAsync(t => t.Id == comment.TicketId);

                    if (ticket != null)
                    {
                        if (ticket.AssignedUsers != null && ticket.AssignedUsers.Any(u => u.Id == user.Id))
                        {
                            await this.notificationService.CreateNotificationAsync(
                                NotificationType.TicketCommentMentioned,
                                user.Id,
                                comment.CreatedBy!,
                                projectId: incidentId,
                                ticketId: comment.TicketId,
                                commentId: comment.Id);
                        }
                    }
                }
            }
        }
    }
}