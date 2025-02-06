using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TicketTrail.Data;
using TicketTrail.Services.TIcket.Contracts;

namespace TicketTrail.Services.TIcket.Internals;

internal class TicketService : ITicketService
{
    private readonly EntityContext dbContext;

    public TicketService(EntityContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<Data.Ticket> CreateTicketAsync(Data.Ticket ticket)
    {
        this.dbContext.Tickets.Add(ticket);
        await this.dbContext.SaveChangesAsync();
        return ticket;
    }

    public async Task<Data.Ticket> UpdateTicketAsync(Data.Ticket ticket)
    {
        var existingTicket = await this.dbContext.Tickets
            .FindAsync(ticket.Id);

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
            .FirstOrDefaultAsync(p => p.Id == ticketId);
    }

    public async Task<Data.Comment?> PostACommentAsync(Data.Comment comment)
    {
        this.dbContext.Comments.Add(comment);
        await this.dbContext.SaveChangesAsync();
        return comment;
    }
}