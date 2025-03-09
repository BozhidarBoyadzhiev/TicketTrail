using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TicketTrail.Data;
using TicketTrail.Services.Home.Contracts;
using TicketTrail.Services.Home.Models;

namespace TicketTrail.Services.Home.Internals;

public class CardsService : ICardsService
{
    private const int SlaTimeframeHours = 24;
    private readonly EntityContext context;

    public CardsService(EntityContext context)
    {
        this.context = context;
    }

    public async Task<CardsModel> GetCardsAsync()
    {
        return new CardsModel
        {
            CriticalIncidentsCard = await this.GetCriticalIncidentsCardAsync(),
            SlaComplianceCard = await this.GetSlaComplianceCardAsync(),
            SystemHealthCard = await this.GetSystemHealthCardAsync(),
        };
    }

    private async Task<CardDataModel> GetCriticalIncidentsCardAsync()
    {
        var currentCriticalIncidents = await this.context.Incidents
            .Where(i => i.Severity == TicketTrail.Common.Incident.CriticalText && i.ResolvedOn == null)
            .CountAsync();

        var oneWeekAgo = DateTime.Now.AddDays(-7);
        var previousCriticalIncidents = await this.context.Incidents
            .Where(i => i.Severity == TicketTrail.Common.Incident.CriticalText &&
                  (i.ResolvedOn == null || i.ResolvedOn > oneWeekAgo) &&
                  i.CreatedOn <= oneWeekAgo)
            .CountAsync();

        if (previousCriticalIncidents > 0)
        {
            var change = ((float)currentCriticalIncidents - previousCriticalIncidents) / previousCriticalIncidents * 100;
        }

        var thisMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
        var totalResolvedCritical = await this.context.Incidents
            .Where(i => i.Severity == TicketTrail.Common.Incident.CriticalText &&
                   i.ResolvedOn != null &&
                   i.CreatedOn >= thisMonth)
            .CountAsync();

        var resolvedWithinSla = await this.context.Incidents
            .Where(i => i.Severity == TicketTrail.Common.Incident.CriticalText &&
                        i.ResolvedOn != null &&
                        i.CreatedOn.HasValue &&
                        i.CreatedOn.Value >= thisMonth &&
                        i.ResolvedOn.Value <= i.CreatedOn.Value.AddHours(SlaTimeframeHours))
            .CountAsync();

        var slaCompliancePercent = totalResolvedCritical > 0
            ? (int)Math.Round((double)resolvedWithinSla / totalResolvedCritical * 100)
            : 100;

        return new CardDataModel
        {
            Value = currentCriticalIncidents,
            SubValue = slaCompliancePercent.ToString(),
            ColorClass = "bg-gradient-danger",
        };
    }

    private async Task<CardDataModel> GetSlaComplianceCardAsync()
    {
        var now = DateTime.Now;
        var oneMonthAgo = now.AddMonths(-1);

        var resolvedTickets = await this.context.Tickets
            .Where(t => t.Status == TicketTrail.Common.Ticket.ClosedText)
            .Where(t => t.CreatedOn >= oneMonthAgo)
            .ToListAsync();

        int totalResolved = resolvedTickets.Count;
        int resolvedWithinSla = resolvedTickets.Count(t => t.DueTo >= t.CreatedOn!.Value.AddHours(SlaTimeframeHours));

        int compliancePercentage = totalResolved > 0
            ? (int)Math.Round((double)resolvedWithinSla / totalResolved * 100)
            : 100;

        var approachingBreach = await this.context.Tickets
            .Where(t => t.Status != TicketTrail.Common.Ticket.ClosedText)
            .Where(t => t.DueTo <= now.AddHours(1) && t.DueTo > now)
            .CountAsync();

        string colorClass = compliancePercentage > 90
            ? "bg-gradient-success"
            : compliancePercentage > 75
                ? "bg-gradient-info"
                : "bg-gradient-danger";

        return new CardDataModel
        {
            Value = compliancePercentage,
            SubValue = approachingBreach.ToString(),
            ColorClass = colorClass,
        };
    }

    private async Task<CardDataModel> GetSystemHealthCardAsync()
    {
        var totalActiveIncidents = await this.context.Incidents
            .Where(i => i.ResolvedOn == null)
            .CountAsync();

        var criticalIncidents = await this.context.Incidents
            .Where(i => i.Severity == TicketTrail.Common.Incident.CriticalText && i.ResolvedOn == null)
            .CountAsync();

        var highPriorityTickets = await this.context.Tickets
            .Where(t => t.Priority == TicketTrail.Common.Ticket.HighText && t.Status != TicketTrail.Common.Ticket.ClosedText)
            .CountAsync();

        double incidentScore = 40;
        if (totalActiveIncidents > 0)
        {
            double criticalRatio = (double)(criticalIncidents + highPriorityTickets) / totalActiveIncidents;
            incidentScore = 40 * (1 - (Math.Min(criticalRatio, 0.5) / 0.5));
        }

        var tickets = await this.context.Tickets
            .Where(t => t.Status == TicketTrail.Common.Ticket.ClosedText)
            .Where(t => t.CreatedOn >= DateTime.Now.AddDays(-30))
            .ToListAsync();

        int totalResolved = tickets.Count;
        int resolvedWithinSla = tickets.Count(t => t.CreatedOn.HasValue &&
                                                   t.CreatedOn.Value.AddHours(SlaTimeframeHours) >= DateTime.Now);

        double slaScore = totalResolved > 0
            ? 30 * ((double)resolvedWithinSla / totalResolved)
            : 30;

        var totalOpenTickets = await this.context.Tickets
            .Where(t => t.Status != TicketTrail.Common.Ticket.ClosedText)
            .CountAsync();

        var unassignedTickets = await this.context.Tickets
            .Where(t => t.Status != TicketTrail.Common.Ticket.ClosedText)
            .Where(t => !t.AssignedUsers.Any())
            .CountAsync();

        double assignmentScore = 30;
        if (totalOpenTickets > 0)
        {
            double unassignedRatio = (double)unassignedTickets / totalOpenTickets;
            assignmentScore = 30 * (1 - unassignedRatio);
        }

        int healthScore = (int)Math.Round(incidentScore + slaScore + assignmentScore);

        var projectWithMostCritical = await this.context.Projects
            .Select(p => new
            {
                ProjectName = p.Name,
                CriticalCount = p.Incidents.Count(i => i.Severity == TicketTrail.Common.Incident.CriticalText && i.ResolvedOn == null),
            })
            .OrderByDescending(p => p.CriticalCount)
            .FirstOrDefaultAsync();

        string subtext = (projectWithMostCritical != null && projectWithMostCritical.CriticalCount > 0
            ? projectWithMostCritical.ProjectName
            : string.Empty)!;

        string colorClass = healthScore >= 80
            ? "bg-gradient-success"
            : healthScore >= 60
                ? "bg-gradient-info"
                : "bg-gradient-danger";

        return new CardDataModel
        {
            Value = healthScore,
            SubValue = subtext,
            ColorClass = colorClass,
        };
    }
}