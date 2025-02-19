using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using TicketTrail.Data;
using TicketTrail.Services.Common.Models.Pagination;

namespace TicketTrail.Services.Ticket.Contracts;

public interface ITicketService
{
    Task<Data.Ticket> CreateTicketAsync(Data.Ticket ticket, List<IFormFile>? attachments);
    Task<Data.Ticket> UpdateTicketAsync(Data.Ticket ticket, List<IFormFile>? attachments,  List<string>? attachmentsToDelete);
    Task<Data.Ticket> DeleteTicketAsync(long ticketId);
    Task<PageResult<Data.Ticket>> GetPagedTicketsByAssignedUserAsync(PaginationModel paginationParams, string email);
    Task<IEnumerable<Data.Ticket>> GetAllTicketsByProjectIdAsync(long projectId);
    Task<Data.Ticket?> GetTicketByIdAsync(long id);
    Task<Data.Comment?> PostACommentAsync(Data.Comment comment);
    Task<PageResult<Data.Ticket>> GetPagedTicketsByProjectIdAsync(long projectId, PaginationModel paginationParams);
    Task DeleteAttachmentsAsync(long ticketId);
    Task DeleteAttachmentAsync(long attachmentId);
    Task AddAttachmentsToTicketAsync(long ticketId, List<IFormFile> attachments);
}