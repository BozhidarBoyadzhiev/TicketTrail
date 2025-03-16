using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using TicketTrail.Data;
using TicketTrail.Services.Common.Models.Filtering;
using TicketTrail.Services.Common.Models.Pagination;

namespace TicketTrail.Services.Ticket.Contracts;

public interface ITicketService
{
    Task<Data.Ticket> CreateTicketAsync(Data.Ticket ticket, List<IFormFile>? attachments);
    Task<Data.Ticket> UpdateTicketAsync(Data.Ticket ticket, List<IFormFile>? attachments,  List<string>? attachmentsToDelete);
    Task<Data.Ticket> DeleteTicketAsync(long ticketId);
    Task<PageResult<Data.Ticket>> GetFilteredTicketsByAssignedUserAsync(PaginationModel paginationParams, string email, TicketFilterModel? ticketFilterModel = null);
    Task<Data.Ticket?> GetTicketByIdAsync(long ticketId);
    Task<Data.Comment?> PostACommentAsync(Data.Comment comment);
    Task<PageResult<Data.Ticket>> GetFilteredTicketsByProjectIdAndIncidentIdAsync(long projectId, long incidentId, PaginationModel paginationParams, TicketFilterModel filterModel);
    Task<List<Data.Ticket>> GetFirstTenRecentTickets(ApplicationUser user);
    Task<Data.Ticket> MarkForReview(string email, long ticketId);
}