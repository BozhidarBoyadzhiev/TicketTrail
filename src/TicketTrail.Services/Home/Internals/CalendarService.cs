using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TicketTrail.Data;
using TicketTrail.Services.Home.Contracts;
using TicketTrail.Services.Home.Models;
using TicketTrail.Services.Incident.Contracts;
using TicketTrail.Services.Project.Contracts;
using TicketTrail.Services.Ticket.Contracts;

namespace TicketTrail.Services.Home.Internals;

public class CalendarService : ICalendarService
{
    private readonly EntityContext dbContext;
    private readonly IProjectService projectService;
    private readonly IIncidentService incidentService;
    private readonly ITicketService ticketService;

    public CalendarService(EntityContext dbContext, IProjectService projectService, IIncidentService incidentService, ITicketService ticketService)
    {
        this.dbContext = dbContext;
        this.projectService = projectService;
        this.incidentService = incidentService;
        this.ticketService = ticketService;
    }

    public async Task<List<ImportantDateModel>> GetImportantDatesAsync(ApplicationUser user)
    {
        var incidents = await this.dbContext.Incidents
            .Where(i => i.AssignedUsers.Any(u => u.Id == user.Id) && i.Status != TicketTrail.Common.Incident.ClosedText)
            .Include(i => i.Project)
            .Select(i => new ImportantDateModel
            {
                Id = i.Id,
                CreatedOn = i.CreatedOn,
                DueTo = null,
                Type = "Incident",
                Title = i.Title,
                Severity = i.Severity,
                Status = i.Status,
                ProjectName = i.Project!.Name,
            })
            .ToListAsync();

        var tickets = await this.dbContext.Tickets
            .Where(t => t.AssignedUsers.Any(u => u.Id == user.Id) && t.Status != TicketTrail.Common.Ticket.ClosedText)
            .Include(t => t.Project)
            .Include(t => t.Incident)
            .Select(t => new ImportantDateModel
            {
                Id = t.Id,
                CreatedOn = t.CreatedOn,
                DueTo = t.DueTo,
                Type = "Ticket",
                Title = t.Title,
                Priority = t.Priority,
                Status = t.Status,
                ProjectName = t.Project!.Name,
                IncidentName = t.Incident!.Title,
            })
            .ToListAsync();

        return incidents.Concat(tickets).ToList();
    }
}