using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TicketTrail.Data;
using TicketTrail.Services.Common.Contracts;
using TicketTrail.Services.Common.Models.Pagination;
using TicketTrail.Services.Incident.Contracts;
using TicketTrail.Services.Notification.Contracts;

namespace TicketTrail.Services.Incident.Internals;

internal class IncidentService : IIncidentService
{
    private readonly EntityContext dbContext;
    private readonly IPaginationService<Data.Incident> paginationService;
    private readonly INotificationService notificationService;

    public IncidentService(
        EntityContext dbContext,
        IPaginationService<Data.Incident> paginationService,
        INotificationService notificationService)
    {
        this.dbContext = dbContext;
        this.paginationService = paginationService;
        this.notificationService = notificationService;
    }

    public async Task<Data.Incident> CreateIncidentAsync(Data.Incident incident)
    {
        incident.OccurredOn = DateTime.UtcNow;

        this.dbContext.Incidents.Add(incident);
        await this.dbContext.SaveChangesAsync();

        var ticket = await this.dbContext.Incidents
            .Include(i => i.AssignedUsers)
            .FirstOrDefaultAsync(i => i.Id == incident.Id);

        foreach (var user in ticket!.AssignedUsers)
        {
            await this.notificationService.CreateNotificationAsync(
                NotificationType.NewProjectCreated,
                user.Id,
                incident.CreatedBy!,
                projectId: incident.ProjectId);
        }

        return incident;
    }

    public async Task<Data.Incident> UpdateIncidentAsync(Data.Incident incident)
    {
        throw new System.NotImplementedException();
    }

    public async Task<Data.Incident> DeleteIncidentAsync(long incidentId)
    {
        throw new System.NotImplementedException();
    }

    public async Task<Data.Incident?> GetIncidentByIdAsync(long ticketId)
    {
        throw new System.NotImplementedException();
    }

    public async Task<PageResult<Data.Incident>> GetPagedIncidentsAsync(PaginationModel paginationParams)
    {
        var query = this.dbContext.Incidents
            .Include(p => p.AssignedUsers)
            .Include(p => p.Tickets)
            .ThenInclude(t => t.Comments)
            .OrderByDescending(p => p.OccurredOn);

        return await this.paginationService.GetPagedAsync(query, paginationParams);
    }
}