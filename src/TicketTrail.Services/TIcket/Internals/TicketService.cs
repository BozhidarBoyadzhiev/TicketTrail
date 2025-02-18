using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TicketTrail.Data;
using TicketTrail.Services.Common.Contracts;
using TicketTrail.Services.Common.Models.Pagination;
using TicketTrail.Services.TIcket.Contracts;

namespace TicketTrail.Services.TIcket.Internals;

internal class TicketService : ITicketService
{
    private readonly EntityContext dbContext;
    private readonly IWebHostEnvironment environment;
    private readonly IConfiguration configuration;
    private readonly long maxFileSize;
    private readonly string[] allowedExtensions;
    private readonly string uploadDirectory;
    private readonly IPaginationService<Data.Ticket> paginationService;

    public TicketService(
        EntityContext dbContext,
        IWebHostEnvironment environment,
        IConfiguration configuration,
        IPaginationService<Data.Ticket> paginationService)
    {
        this.dbContext = dbContext;
        this.environment = environment;
        this.configuration = configuration;
        this.maxFileSize = configuration.GetValue<long>("FileUpload:MaxFileSizeMB") * 1024 * 1024;
        this.allowedExtensions = configuration.GetSection("FileUpload:AllowedExtensions").Get<string[]>()!;
        this.uploadDirectory = Path.Combine(environment.ContentRootPath, "Uploads");
        Directory.CreateDirectory(this.uploadDirectory);
        this.paginationService = paginationService;
    }

    public async Task<Ticket> CreateTicketAsync(Ticket ticket, List<IFormFile>? attachments)
    {
        this.dbContext.Tickets.Add(ticket);
        await this.dbContext.SaveChangesAsync();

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

    public async Task<Ticket> UpdateTicketAsync(Ticket ticket, List<IFormFile>? attachments, List<string>? attachmentsToDelete)
    {
        var existingTicket = await this.dbContext.Tickets.FindAsync(ticket.Id);

        if (existingTicket == null)
        {
            throw new Exception();
        }

        existingTicket.Title = ticket.Title;
        existingTicket.Description = ticket.Description;
        existingTicket.Status = ticket.Status!;
        existingTicket.Priority = ticket.Priority!;
        existingTicket.DueTo = ticket.DueTo;
        existingTicket.UpdatedBy = ticket.UpdatedBy;
        existingTicket.UpdatedOn = ticket.UpdatedOn;
        existingTicket.AssignedUsers = ticket.AssignedUsers;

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
        var ticket = await this.dbContext.Tickets
            .Include(p => p.Comments)
            .Include(t => t.AssignedUsers)
            .FirstOrDefaultAsync(p => p.Id == ticketId);

        this.dbContext.Tickets.Remove(ticket!);
        await this.dbContext.SaveChangesAsync();
        return ticket!;
    }

    public async Task<PageResult<Data.Ticket>> GetPagedTicketsByAssignedUserAsync(PaginationModel paginationParams, string email)
    {
        var query = this.dbContext.Tickets
            .Include(t => t.AssignedUsers)
            .Include(t => t.Project)
            .Where(t => t.AssignedUsers.Any(u => u.Email == email))
            .OrderByDescending(t => t.CreatedOn);

        return await this.paginationService.GetPagedAsync(query, paginationParams);
    }

    public async Task<IEnumerable<Data.Ticket>> GetAllTicketsByProjectIdAsync(long projectId)
    {
        return await this.dbContext.Tickets
            .Include(t => t.Comments)
            .Where(t => t.ProjectId == projectId)
            .ToListAsync();
    }

    public async Task<Data.Ticket?> GetTicketByIdAsync(long ticketId)
    {
        return await this.dbContext.Tickets
            .Include(t => t.Comments)
            .Include(t => t.AssignedUsers)
            .Include(t => t.Attachments)
            .FirstOrDefaultAsync(p => p.Id == ticketId);
    }

    public async Task<Data.Comment?> PostACommentAsync(Data.Comment comment)
    {
        this.dbContext.Comments.Add(comment);
        await this.dbContext.SaveChangesAsync();
        return comment;
    }

    public async Task<PageResult<Data.Ticket>> GetPagedTicketsByProjectIdAsync(long projectId, PaginationModel paginationParams)
    {
        var query = this.dbContext.Tickets
            .Where(t => t.ProjectId == projectId)
            .OrderByDescending(t => t.CreatedOn);

        return await this.paginationService.GetPagedAsync(query, paginationParams);
    }

    public async Task DeleteAttachmentsAsync(long ticketId)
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

    public async Task AddAttachmentsToTicketAsync(long ticketId, List<IFormFile> attachments)
    {
        var ticket = await this.GetTicketByIdAsync(ticketId);
        if (ticket == null)
        {
            return;
        }

        foreach (var file in attachments)
        {
            var attachment = await this.SaveFileAsync(file, ticketId, file.FileName);
            ticket.Attachments.Add(attachment!);
        }

        await this.dbContext.SaveChangesAsync();
    }

    public async Task DeleteAttachmentAsync(long attachmentId)
    {
        var attachment = await this.dbContext.TicketAttachments.FindAsync(attachmentId);
        if (attachment == null)
        {
            return;
        }

        if (File.Exists(attachment.FilePath))
        {
            File.Delete(attachment.FilePath);
        }

        this.dbContext.TicketAttachments.Remove(attachment);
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
}