using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TicketTrail.Data;
using TicketTrail.Services.Common.Contracts;
using TicketTrail.Services.Common.Models;

namespace TicketTrail.Services.Common.Internals;

public class SearchbarService : ISearchbarService
{
    private readonly EntityContext dbContext;

    public SearchbarService(EntityContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<SearchModel> SearchAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return new SearchModel();
        }

        var projects = await this.dbContext.Projects
            .Where(p => p.Name!.Contains(query) || p.Description!.Contains(query))
            .ToListAsync();

        var incidents = await this.dbContext.Incidents
            .Where(i => i.Title.Contains(query) || i.Description!.Contains(query))
            .Include(i => i.Project)
            .ToListAsync();

        var tickets = await this.dbContext.Tickets
            .Where(t => t.Title!.Contains(query) || t.Description!.Contains(query))
            .Include(t => t.Project)
            .Include(t => t.Incident)
            .ToListAsync();

        var model = new SearchModel
        {
            Query = query,
            Projects = projects,
            Incidents = incidents,
            Tickets = tickets,
        };

        return model;
    }

    public async Task<SearchModel> GetSuggestionsAsync(string query, int maxResults = 8)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return new SearchModel();
        }

        var maxPerType = maxResults / 3;

        var projects = await this.dbContext.Projects
            .Where(p => p.Name!.Contains(query))
            .OrderBy(p => p.Name!.StartsWith(query) ? 0 : 1)
            .ThenBy(p => p.Name)
            .Take(maxPerType)
            .ToListAsync();

        var incidents = await this.dbContext.Incidents
            .Where(i => i.Title.Contains(query))
            .Include(i => i.Project)
            .OrderBy(i => i.Title.StartsWith(query) ? 0 : 1)
            .ThenBy(i => i.Title)
            .Take(maxPerType)
            .ToListAsync();

        var tickets = await this.dbContext.Tickets
            .Where(t => t.Title!.Contains(query))
            .Include(t => t.Project)
            .Include(t => t.Incident)
            .OrderBy(t => t.Title!.StartsWith(query) ? 0 : 1)
            .ThenBy(t => t.Title)
            .Take(maxPerType)
            .ToListAsync();

        var model = new SearchModel
        {
            Query = query,
            Projects = projects,
            Incidents = incidents,
            Tickets = tickets,
        };

        return model;
    }
}