using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ScottPlot;
using TicketTrail.Data;
using TicketTrail.Services.Common.Contracts;
using TicketTrail.Services.Common.Extensions;
using TicketTrail.Services.Common.Models.Filtering;
using TicketTrail.Services.Common.Models.Pagination;
using TicketTrail.Services.Identity.Constants;
using TicketTrail.Services.Incident.Contracts;
using TicketTrail.Services.Notification.Contracts;

namespace TicketTrail.Services.Incident.Internals;

internal class IncidentService : IIncidentService
{
    private readonly EntityContext dbContext;
    private readonly IPaginationService<Data.Incident> paginationService;
    private readonly INotificationService notificationService;
    private readonly UserManager<ApplicationUser> userManager;

    public IncidentService(
        EntityContext dbContext,
        IPaginationService<Data.Incident> paginationService,
        INotificationService notificationService,
        UserManager<ApplicationUser> userManager)
    {
        this.dbContext = dbContext;
        this.paginationService = paginationService;
        this.notificationService = notificationService;
        this.userManager = userManager;
    }

    public async Task<Data.Incident> CreateIncidentAsync(Data.Incident incident)
    {
        incident.CreatedOn = DateTime.Now;

        this.dbContext.Incidents.Add(incident);
        await this.dbContext.SaveChangesAsync();

        var ticket = await this.dbContext.Incidents
            .Include(i => i.AssignedUsers)
            .FirstOrDefaultAsync(i => i.Id == incident.Id);

        foreach (var user in ticket!.AssignedUsers)
        {
            await this.notificationService.CreateNotificationAsync(
                NotificationType.NewIncidentCreated,
                user.Id,
                incident.CreatedBy!,
                projectId: incident.ProjectId,
                incidentId: incident.Id);
        }

        return incident;
    }

    public async Task<Data.Incident> UpdateIncidentAsync(Data.Incident incident)
    {
        var existingIncident = await this.dbContext.Incidents
            .Include(p => p.AssignedUsers)
            .Include(p => p.Tickets)
            .ThenInclude(t => t.AssignedUsers)
            .FirstOrDefaultAsync(p => p.Id == incident.Id);

        if (existingIncident == null)
        {
            throw new Exception();
        }

        var existingAssignedUsers = existingIncident.AssignedUsers?.FirstOrDefault()?.Id;
        var newUserAssigned = incident.AssignedUsers?.FirstOrDefault()?.Id;

        bool assignedUserChanged = existingAssignedUsers != newUserAssigned;

        if (assignedUserChanged && newUserAssigned.HasValue)
        {
            await this.notificationService.CreateNotificationAsync(
                type: NotificationType.RoleAssignmentChanged,
                userId: newUserAssigned.Value,
                createdBy: existingIncident.CreatedBy!,
                projectId: existingIncident.ProjectId,
                incidentId: incident.Id);
        }

        bool significantUpdate = existingIncident.Title != incident.Title ||
                                 existingIncident.Description != incident.Description;

        if (significantUpdate)
        {
            var assignedUsers = existingIncident.AssignedUsers;

            foreach (var user in assignedUsers!)
            {
                await this.notificationService.CreateNotificationAsync(
                    type: NotificationType.IncidentUpdated,
                    userId: user.Id,
                    createdBy: existingIncident.UpdatedBy!,
                    projectId: existingIncident.ProjectId,
                    incidentId: incident.Id);
            }
        }

        existingIncident.Title = incident.Title;
        existingIncident.Description = incident.Description;
        existingIncident.Data = incident.Data;
        existingIncident.Status = incident.Status;
        existingIncident.Severity = incident.Severity;
        existingIncident.RootCause = incident.RootCause;
        existingIncident.Resolution = incident.Resolution;

        foreach (var ticket in existingIncident.Tickets)
        {
            ticket.Status = TicketTrail.Common.Ticket.ClosedText;
        }

        if (incident.Resolution != null)
        {
            existingIncident.ResolvedOn = incident.ResolvedOn;
        }

        existingIncident.UpdatedBy = incident.UpdatedBy;
        existingIncident.UpdatedOn = incident.UpdatedOn;
        existingIncident.AssignedUsers = incident.AssignedUsers!;

        await this.dbContext.SaveChangesAsync();
        return existingIncident;
    }

    public async Task<Data.Incident> DeleteIncidentAsync(long incidentId)
    {
        var incident = await this.dbContext.Incidents.AsNoTracking().AsSplitQuery()
            .Include(i => i.AssignedUsers)
            .Include(i => i.Tickets)
            .ThenInclude(t => t.AssignedUsers)
            .Include(i => i.Tickets)
            .ThenInclude(t => t.Comments)
            .FirstOrDefaultAsync(p => p.Id == incidentId);

        if (incident != null)
        {
            var allUsers = new HashSet<ApplicationUser>();

            if (incident.AssignedUsers?.Any() == true)
            {
                foreach (var master in incident.AssignedUsers)
                {
                    allUsers.Add(master);
                }
            }

            foreach (var ticket in incident.Tickets)
            {
                foreach (var user in ticket.AssignedUsers)
                {
                    allUsers.Add(user);
                }
            }

            foreach (var user in allUsers)
            {
                await this.notificationService.CreateNotificationAsync(
                    NotificationType.IncidentUpdated,
                    user.Id,
                    incident.CreatedBy!,
                    incidentId: incidentId);
            }

            foreach (var ticket in incident!.Tickets.ToList())
            {
                await this.notificationService.DeleteNotificationsForEntityAsync(
                    NotificationType.TicketAssigned, ticket.Id);

                this.dbContext.Comments.RemoveRange(ticket.Comments);
                this.dbContext.Tickets.Remove(ticket);
            }
        }

        await this.notificationService.DeleteNotificationsForEntityAsync(
                NotificationType.NewIncidentCreated, incidentId);
        await this.notificationService.DeleteNotificationsForEntityAsync(
            NotificationType.IncidentUpdated, incidentId);

        this.dbContext.Incidents.Remove(incident!);
        await this.dbContext.SaveChangesAsync();
        return incident!;
    }

    public async Task<Data.Incident?> GetIncidentByIdAsync(long incidentId)
    {
        return await this.dbContext.Incidents.AsNoTracking().AsSplitQuery()
            .Include(i => i.Project)
            .ThenInclude(p => p!.AssignedProjMaster)
            .Include(i => i.AssignedUsers)
            .Include(i => i.Tickets)
            .ThenInclude(t => t.Comments)
            .FirstOrDefaultAsync(p => p.Id == incidentId);
    }

    public async Task<PageResult<Data.Incident>> GetFilteredPagedIncidentsAsync(long projectId, PaginationModel paginationParams, IncidentFilterModel filterModel)
    {
        var query = this.dbContext.Incidents
            .Include(p => p.AssignedUsers)
            .Include(p => p.Tickets)
            .ThenInclude(t => t.Comments)
            .Where(i => i.ProjectId == projectId);

        query = query.ApplyFilters(filterModel);

        query = query.ApplySort(filterModel);

        return await this.paginationService.GetPagedAsync(query, paginationParams);
    }

    public async Task<PageResult<Data.Incident>> GetFilteredIncidentsByAssignedUserAsync(PaginationModel paginationParams, string email, IncidentFilterModel? filterModel = null)
    {
        var query = this.dbContext.Incidents
            .Include(i => i.AssignedUsers)
            .Include(i => i.Project)
            .Where(i => i.AssignedUsers.Any(u => u.Email == email));

        query = query.ApplyFilters(filterModel!);

        query = query.ApplySort(filterModel!);

        return await this.paginationService.GetPagedAsync(query, paginationParams);
    }

    public async Task<List<Data.Incident>> GetFirstTenRecentIncidents(ApplicationUser user)
    {
        var isAdmin = await this.userManager.IsInRoleAsync(user, DefaultRoles.Admin);
        var incidents = this.dbContext.Incidents
            .Include(i => i.Project)
            .Include(i => i.Tickets)
            .Include(i => i.AssignedUsers)
            .OrderByDescending(i => i.CreatedOn)
            .Take(8);

        if (!isAdmin)
        {
            return incidents.Where(i => i.AssignedUsers.Any(u => u.Email == user.Email)).ToList();
        }

        return incidents.ToList();
    }
}