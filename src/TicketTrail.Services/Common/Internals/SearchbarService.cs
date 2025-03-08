using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TicketTrail.Data;
using TicketTrail.Services.Common.Contracts;
using TicketTrail.Services.Common.Models;
using TicketTrail.Services.Identity.Constants;

namespace TicketTrail.Services.Common.Internals;

public class SearchbarService : ISearchbarService
{
    private readonly EntityContext dbContext;
    private readonly UserManager<ApplicationUser> userManager;

    public SearchbarService(EntityContext dbContext, UserManager<ApplicationUser> userManager)
    {
        this.dbContext = dbContext;
        this.userManager = userManager;
    }

    public async Task<SearchModel> SearchAsync(ApplicationUser user, string query, int? take = null, int? skip = null)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return new SearchModel();
        }

        var skipValue = skip ?? 0;
        var takeValue = take ?? 10;

        var permissions = await this.GetUserSearchPermissionsModelAsync(user);

        var projects = await this.GetFilteredProjectsAsync(
            query,
            permissions.CanViewAllProjects,
            permissions.CanViewAssignedProjects,
            user.Id,
            skipValue,
            takeValue);

        var incidents = await this.GetFilteredIncidentsAsync(
            query,
            permissions.CanViewAllIncidents,
            permissions.CanViewAssignedIncidents,
            user.Id,
            skipValue,
            takeValue);

        var tickets = await this.GetFilteredTicketsAsync(
            query,
            permissions.CanViewAllTickets,
            permissions.CanViewAssignedTickets,
            user.Id,
            skipValue,
            takeValue);

        return new SearchModel
        {
            Query = query,
            Projects = projects,
            Incidents = incidents,
            Tickets = tickets,
        };
    }

    public async Task<SearchModel> GetSuggestionsAsync(ApplicationUser user, string query, int maxResults = 8)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return new SearchModel();
        }

        var maxPerType = maxResults / 3;

        var permissions = await this.GetUserSearchPermissionsModelAsync(user);

        var projects = await this.GetFilteredProjectSuggestionsAsync(
            query,
            permissions.CanViewAllProjects,
            permissions.CanViewAssignedProjects,
            user.Id,
            maxPerType);

        var incidents = await this.GetFilteredIncidentSuggestionsAsync(
            query,
            permissions.CanViewAllIncidents,
            permissions.CanViewAssignedIncidents,
            user.Id,
            maxPerType);

        var tickets = await this.GetFilteredTicketSuggestionsAsync(
            query,
            permissions.CanViewAllTickets,
            permissions.CanViewAssignedTickets,
            user.Id,
            maxPerType);

        return new SearchModel
        {
            Query = query,
            Projects = projects,
            Incidents = incidents,
            Tickets = tickets,
        };
    }

    private async Task<SearchPermissionsModel> GetUserSearchPermissionsModelAsync(ApplicationUser user)
    {
        bool isAdmin = await this.userManager.IsInRoleAsync(user, DefaultRoles.Admin);
        bool isProjectManager = await this.userManager.IsInRoleAsync(user, DefaultRoles.ProjectManager);
        bool isQATester = await this.userManager.IsInRoleAsync(user, DefaultRoles.QaTester);

        return new SearchPermissionsModel
        {
            CanViewAllProjects = isAdmin,

            CanViewAssignedProjects = isAdmin || isProjectManager,

            CanViewAllIncidents = isAdmin,
            CanViewAssignedIncidents = true,

            CanViewAllTickets = isAdmin || isProjectManager || isQATester,
            CanViewAssignedTickets = true,
        };
    }

    // Projects filtering
    private async Task<List<Data.Project>> GetFilteredProjectsAsync(
        string query,
        bool canViewAll,
        bool canViewAssigned,
        Guid userId,
        int skip,
        int take)
    {
        if (!canViewAll && !canViewAssigned)
        {
            return new List<Data.Project>();
        }

        IQueryable<Data.Project> projectsQuery = this.dbContext.Projects
            .Where(p => p.Name!.Contains(query) || p.Description!.Contains(query));

        if (!canViewAll && canViewAssigned)
        {
            projectsQuery = projectsQuery.Where(p => p.AssignedProjMaster.Any(u => u.Id == userId));
        }

        return await projectsQuery.Skip(skip).Take(take).ToListAsync();
    }

    // Projects suggestions
    private async Task<List<Data.Project>> GetFilteredProjectSuggestionsAsync(
        string query,
        bool canViewAll,
        bool canViewAssigned,
        Guid userId,
        int maxResults)
    {
        if (!canViewAll && !canViewAssigned)
        {
            return new List<Data.Project>();
        }

        IQueryable<Data.Project> projectsQuery = this.dbContext.Projects
            .Where(p => p.Name!.Contains(query));

        if (!canViewAll && canViewAssigned)
        {
            projectsQuery = projectsQuery.Where(p => p.AssignedProjMaster.Any(u => u.Id == userId));
        }

        return await projectsQuery
            .OrderBy(p => p.Name!.StartsWith(query) ? 0 : 1)
            .ThenBy(p => p.Name)
            .Take(maxResults)
            .ToListAsync();
    }

    private async Task<List<Data.Incident>> GetFilteredIncidentsAsync(
        string query,
        bool canViewAll,
        bool canViewAssigned,
        Guid userId,
        int skip,
        int take)
    {
        IQueryable<Data.Incident> incidentsQuery = this.dbContext.Incidents
            .Where(i => i.Title.Contains(query) || i.Description!.Contains(query))
            .Include(i => i.Project);

        if (!canViewAll && canViewAssigned)
        {
            incidentsQuery = incidentsQuery.Where(i => i.AssignedUsers.Any(u => u.Id == userId));
        }

        return await incidentsQuery.Skip(skip).Take(take).ToListAsync();
    }

    private async Task<List<Data.Incident>> GetFilteredIncidentSuggestionsAsync(
        string query,
        bool canViewAll,
        bool canViewAssigned,
        Guid userId,
        int maxResults)
    {
        IQueryable<Data.Incident> incidentsQuery = this.dbContext.Incidents
            .Where(i => i.Title.Contains(query))
            .Include(i => i.Project);

        if (!canViewAll && canViewAssigned)
        {
            incidentsQuery = incidentsQuery.Where(i => i.AssignedUsers.Any(u => u.Id == userId));
        }

        return await incidentsQuery
            .OrderBy(i => i.Title.StartsWith(query) ? 0 : 1)
            .ThenBy(i => i.Title)
            .Take(maxResults)
            .ToListAsync();
    }

    private async Task<List<Data.Ticket>> GetFilteredTicketsAsync(
        string query,
        bool canViewAll,
        bool canViewAssigned,
        Guid userId,
        int skip,
        int take)
    {
        IQueryable<Data.Ticket> ticketsQuery = this.dbContext.Tickets
            .Where(t => t.Title!.Contains(query) || t.Description!.Contains(query))
            .Include(t => t.Project)
            .Include(t => t.Incident);

        if (!canViewAll && canViewAssigned)
        {
            ticketsQuery = ticketsQuery.Where(t => t.AssignedUsers.Any(u => u.Id == userId));
        }

        return await ticketsQuery.Skip(skip).Take(take).ToListAsync();
    }

    private async Task<List<Data.Ticket>> GetFilteredTicketSuggestionsAsync(
        string query,
        bool canViewAll,
        bool canViewAssigned,
        Guid userId,
        int maxResults)
    {
        IQueryable<Data.Ticket> ticketsQuery = this.dbContext.Tickets
            .Where(t => t.Title!.Contains(query))
            .Include(t => t.Project)
            .Include(t => t.Incident);

        if (!canViewAll && canViewAssigned)
        {
            ticketsQuery = ticketsQuery.Where(t => t.AssignedUsers.Any(u => u.Id == userId));
        }

        return await ticketsQuery
            .OrderBy(t => t.Title!.StartsWith(query) ? 0 : 1)
            .ThenBy(t => t.Title)
            .Take(maxResults)
            .ToListAsync();
    }
}