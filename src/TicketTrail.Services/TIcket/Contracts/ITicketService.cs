using System.Collections.Generic;
using System.Threading.Tasks;
using TicketTrail.Data;

namespace TicketTrail.Services.TIcket.Contracts;

public interface ITicketService
{
    Task<Data.Ticket> CreateTicketAsync(Data.Ticket ticket);
    public Task<Data.Ticket> UpdateTicketAsync(Data.Ticket ticket);
    Task<Data.Ticket> DeleteTicketAsync(long ticketId);
    Task<IEnumerable<Data.Ticket>> GetAllTicketsByProjectIdAsync(long projectId);
    Task<Data.Ticket?> GetTicketByIdAsync(long id);
    Task<Data.Comment?> PostACommentAsync(Data.Comment comment);
}