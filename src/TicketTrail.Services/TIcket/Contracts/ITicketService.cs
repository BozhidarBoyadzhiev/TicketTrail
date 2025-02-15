using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using TicketTrail.Data;

namespace TicketTrail.Services.TIcket.Contracts;

public interface ITicketService
{
    Task<Ticket> CreateTicketAsync(Ticket ticket, List<IFormFile>? attachments);
    Task<Data.Ticket> UpdateTicketAsync(Data.Ticket ticket, List<IFormFile>? attachments,  List<string>? attachmentsToDelete);
    Task<Data.Ticket> DeleteTicketAsync(long ticketId);
    Task<List<Ticket>> GetTicketsByAssignedUserAsync(string email);
    Task<IEnumerable<Data.Ticket>> GetAllTicketsByProjectIdAsync(long projectId);
    Task<Data.Ticket?> GetTicketByIdAsync(long id);
    Task<Data.Comment?> PostACommentAsync(Data.Comment comment);
    Task DeleteAttachmentsAsync(long ticketId);
    Task DeleteAttachmentAsync(long attachmentId);
    Task AddAttachmentsToTicketAsync(long ticketId, List<IFormFile> attachments);
}