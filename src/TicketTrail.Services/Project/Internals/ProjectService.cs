using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TicketTrail.Data;
using TicketTrail.Services.Common.Contracts;
using TicketTrail.Services.Common.Models.Pagination;
using TicketTrail.Services.Project.Contracts;

namespace TicketTrail.Services.Project.Internals;

internal class ProjectService : IProjectService
{
    private readonly EntityContext dbContext;
    private readonly IPaginationService<Data.Project> paginationService;

    public ProjectService(
        EntityContext dbContext,
        IPaginationService<Data.Project> paginationService)
    {
        this.dbContext = dbContext;
        this.paginationService = paginationService;
    }

    public async Task<IEnumerable<Data.Project>> GetAllProjectsAsync()
    {
        return await this.dbContext.Projects
            .Include(p => p.AssignedProjMaster)
            .Include(p => p.Tickets)
            .ThenInclude(t => t.Comments)
            .ToListAsync();
    }

    public async Task<Data.Project> CreateProjectAsync(Data.Project project)
    {
        project.CreatedOn = DateTime.UtcNow;

        this.dbContext.Projects.Add(project);
        await this.dbContext.SaveChangesAsync();
        return project;
    }

    public async Task<Data.Project> UpdateProjectAsync(Data.Project project)
    {
        var existingProject = await this.dbContext.Projects
            .FindAsync(project.Id);

        if (existingProject == null)
        {
            throw new Exception();
        }

        existingProject.Name = project.Name;
        existingProject.Description = project.Description;
        existingProject.UpdatedBy = project.UpdatedBy;
        existingProject.UpdatedOn = project.UpdatedOn;
        existingProject.AssignedProjMaster = project.AssignedProjMaster;

        await this.dbContext.SaveChangesAsync();
        return existingProject;
    }

    public async Task<Data.Project> DeleteProjectAsync(long projectId)
    {
        var project = await this.dbContext.Projects
            .Include(p => p.AssignedProjMaster)
            .Include(p => p.Tickets)
            .ThenInclude(t => t.Comments)
            .FirstOrDefaultAsync(p => p.Id == projectId);

        foreach (var ticket in project!.Tickets.ToList())
        {
            this.dbContext.Comments.RemoveRange(ticket.Comments);
            this.dbContext.Tickets.Remove(ticket);
        }

        this.dbContext.Projects.Remove(project);
        await this.dbContext.SaveChangesAsync();
        return project;
    }

    public async Task<Data.Project?> GetProjectByIdAsync(long ticketId)
    {
        return await this.dbContext.Projects
            .Include(p => p.AssignedProjMaster)
            .Include(p => p.Tickets)
            .ThenInclude(t => t.Comments)
            .FirstOrDefaultAsync(p => p.Id == ticketId);
    }

    public async Task<PageResult<Data.Project>> GetPagedProjectsAsync(PaginationModel paginationParams)
    {
        var query = this.dbContext.Projects
            .Include(p => p.AssignedProjMaster)
            .Include(p => p.Tickets)
            .ThenInclude(t => t.Comments)
            .OrderByDescending(p => p.CreatedOn);

        return await this.paginationService.GetPagedAsync(query, paginationParams);
    }
}