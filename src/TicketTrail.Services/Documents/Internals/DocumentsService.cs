using System;
using System.Linq;
using TicketTrail.Data;
using TicketTrail.Services.Documents.Contracts;
using TicketTrail.Services.Documents.Models;

namespace TicketTrail.Services.Documents.Internals;

public class DocumentsService : IDocumentsService
{
    private readonly EntityContext dbContext;

    public DocumentsService(EntityContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public SystemStatisticsModel GetSystemStatistics()
    {
        DateTime today = DateTime.Today;
        DateTime firstDayOfLastMonth = new DateTime(today.Year, today.Month, 1).AddMonths(-1);
        DateTime lastDayOfLastMonth = firstDayOfLastMonth.AddMonths(1).AddDays(-1);

        var totalProjects = this.dbContext.Projects.Count();

        var incidents = this.dbContext.Incidents
            .Where(i => i.CreatedOn >= firstDayOfLastMonth && i.CreatedOn <= lastDayOfLastMonth)
            .ToList();

        if (!incidents.Any())
        {
            incidents = this.dbContext.Incidents.ToList();
        }

        var totalIncidents = incidents.Count;
        var resolvedIncidents = incidents.Count(i => i.Status == TicketTrail.Common.Incident.ClosedText);
        var criticalIncidents = incidents.Count(i => i.Severity == TicketTrail.Common.Incident.CriticalText);
        var mediumIncidents = incidents.Count(i => i.Severity == TicketTrail.Common.Incident.MediumText);
        var lowIncidents = incidents.Count(i => i.Severity == TicketTrail.Common.Incident.LowText);

        var tickets = this.dbContext.Tickets
            .Where(t => t.CreatedOn >= firstDayOfLastMonth && t.CreatedOn <= lastDayOfLastMonth)
            .ToList();

        if (!tickets.Any())
        {
            tickets = this.dbContext.Tickets.ToList();
        }

        var totalTickets = tickets.Count;
        var openTickets = tickets.Count(t => t.Status == TicketTrail.Common.Ticket.OpenText || t.Status == TicketTrail.Common.Ticket.InProgressText);
        var closedTickets = tickets.Count(t => t.Status == TicketTrail.Common.Ticket.ClosedText);
        var overdueTickets = tickets.Count(t => t.DueTo < today && t.Status != TicketTrail.Common.Ticket.ClosedText);

        var model = new SystemStatisticsModel()
        {
            TotalProjects = totalProjects,
            TotalIncidents = totalIncidents,
            ResolvedIncidents = resolvedIncidents,
            CriticalIncidents = criticalIncidents,
            MediumIncidents = mediumIncidents,
            LowIncidents = lowIncidents,
            TotalTickets = totalTickets,
            OpenTickets = openTickets,
            ClosedTickets = closedTickets,
            OverdueTickets = overdueTickets,
        };

        return model;
    }
}