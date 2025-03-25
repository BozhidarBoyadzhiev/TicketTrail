using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TicketTrail.Common;
using TicketTrail.Data;
using TicketTrail.Services.Common.Contracts;
using TicketTrail.Services.Common.Extensions;
using TicketTrail.Services.Common.Models.Filtering;
using TicketTrail.Services.Common.Models.Pagination;
using TicketTrail.Services.Identity.Constants;
using TicketTrail.Services.Notification.Contracts;
using TicketTrail.Services.Project.Contracts;

namespace TicketTrail.Services.Project.Internals;

internal class ProjectService : IProjectService
{
    private readonly EntityContext dbContext;
    private readonly IPaginationService<Data.Project> paginationService;
    private readonly INotificationService notificationService;
    private readonly UserManager<ApplicationUser> userManager;

    public ProjectService(
        EntityContext dbContext,
        IPaginationService<Data.Project> paginationService,
        INotificationService notificationService,
        UserManager<ApplicationUser> userManager)
    {
        this.dbContext = dbContext;
        this.paginationService = paginationService;
        this.notificationService = notificationService;
        this.userManager = userManager;
    }

    public async Task<Data.Project> CreateProjectAsync(Data.Project project)
    {
        project.CreatedOn = DateTime.Now;

        this.dbContext.Projects.Add(project);
        await this.dbContext.SaveChangesAsync();

        await this.notificationService.CreateNotificationAsync(
                NotificationType.NewProjectCreated,
                (Guid)project.AssignedProjMaster.FirstOrDefault()?.Id!,
                project.CreatedBy!,
                projectId: project.Id);

        return project;
    }

    public async Task<Data.Project> UpdateProjectAsync(Data.Project project)
    {
        var existingProject = await this.dbContext.Projects.AsSplitQuery()
            .Include(p => p.AssignedProjMaster)
            .Include(p => p.Incidents).ThenInclude(incident => incident.AssignedUsers)
            .Include(p => p.Tickets)
            .ThenInclude(t => t.AssignedUsers)
            .FirstOrDefaultAsync(p => p.Id == project.Id);

        if (existingProject == null)
        {
            throw new Exception();
        }

        var existingProjMaster = existingProject.AssignedProjMaster?.FirstOrDefault()?.Id;
        var newProjMaster = project.AssignedProjMaster?.FirstOrDefault()?.Id;

        bool projectMasterChanged = existingProjMaster != newProjMaster;

        if (projectMasterChanged && newProjMaster.HasValue)
        {
            await this.notificationService.CreateNotificationAsync(
                type: NotificationType.RoleAssignmentChanged,
                userId: newProjMaster.Value,
                createdBy: project.UpdatedBy!,
                projectId: project.Id);
        }

        bool significantUpdate = existingProject.Name != project.Name ||
                                 existingProject.Description != project.Description;

        if (significantUpdate)
        {
            var assignedUsers = existingProject.Incidents
                .SelectMany(i => i.AssignedUsers)
                .DistinctBy(u => u.Id);

            foreach (var user in assignedUsers)
            {
                await this.notificationService.CreateNotificationAsync(
                    type: NotificationType.ProjectUpdated,
                    userId: user.Id,
                    createdBy: project.UpdatedBy!,
                    projectId: project.Id);
            }
        }

        existingProject.Name = project.Name;
        existingProject.Description = project.Description;
        existingProject.UpdatedBy = project.UpdatedBy;
        existingProject.UpdatedOn = project.UpdatedOn;
        existingProject.AssignedProjMaster = project.AssignedProjMaster!;

        await this.dbContext.SaveChangesAsync();
        return existingProject;
    }

    public async Task<Data.Project> DeleteProjectAsync(long projectId)
    {
        var project = await this.dbContext.Projects.AsSplitQuery()
            .Include(p => p.AssignedProjMaster)
            .Include(p => p.Tickets)
            .ThenInclude(t => t.AssignedUsers)
            .Include(project => project.Incidents)
            .ThenInclude(incident => incident.AssignedUsers)
            .Include(project => project.Tickets)
            .ThenInclude(ticket => ticket.Comments)
            .FirstOrDefaultAsync(p => p.Id == projectId);

        if (project != null)
        {
            var allUsers = new HashSet<ApplicationUser>();

            if (project.AssignedProjMaster?.Any() == true)
            {
                foreach (var master in project.AssignedProjMaster)
                {
                    allUsers.Add(master);
                }
            }

            foreach (var ticket in project.Tickets)
            {
                foreach (var user in ticket.AssignedUsers)
                {
                    allUsers.Add(user);
                }
            }

            foreach (var user in allUsers)
            {
                await this.notificationService.CreateNotificationAsync(
                    NotificationType.ProjectUpdated,
                    user.Id,
                    project.UpdatedBy ?? project.CreatedBy!,
                    projectId: projectId);
            }
        }

        foreach (var ticket in project!.Tickets.ToList())
        {
            await this.notificationService.DeleteNotificationsForEntityAsync(
                NotificationType.TicketAssigned, ticket.Id);

            this.dbContext.Comments.RemoveRange(ticket.Comments);
            this.dbContext.Tickets.Remove(ticket);
        }

        await this.notificationService.DeleteNotificationsForEntityAsync(
            NotificationType.NewProjectCreated, projectId);
        await this.notificationService.DeleteNotificationsForEntityAsync(
            NotificationType.ProjectUpdated, projectId);

        this.dbContext.Projects.Remove(project);
        await this.dbContext.SaveChangesAsync();
        return project;
    }

    public async Task<Data.Project?> GetProjectByIdAsync(long ticketId)
    {
        return await this.dbContext.Projects.AsNoTracking().AsSplitQuery()
            .Include(p => p.AssignedProjMaster)
            .Include(p => p.Incidents)
            .Include(p => p.Tickets)
            .ThenInclude(t => t.Comments)
            .FirstOrDefaultAsync(p => p.Id == ticketId);
    }

    public async Task<PageResult<Data.Project>> GetFilteredPagedProjectsAsync(PaginationModel paginationParams, ApplicationUser user, ProjectFilterModel filterModel)
    {
        var roles = await this.userManager.GetRolesAsync(user);

        IQueryable<Data.Project> query = this.dbContext.Projects;

        query = query
            .Include(p => p.AssignedProjMaster)
            .Include(p => p.Incidents)
            .Include(p => p.Tickets)
            .ThenInclude(t => t.Comments);

        if (roles.Contains(DefaultRoles.ProjectManager))
        {
            query = query.Where(p => p.AssignedProjMaster.Any(pm => pm.Email == user.Email));
        }

        query = query.ApplyFilters(filterModel);

        query = query.ApplySort(filterModel);

        return await this.paginationService.GetPagedAsync(query, paginationParams);
    }
}