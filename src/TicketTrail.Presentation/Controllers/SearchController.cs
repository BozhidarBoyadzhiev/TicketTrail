using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicketTrail.Presentation.Extensions;
using TicketTrail.Presentation.Filters;
using TicketTrail.Presentation.Models;
using TicketTrail.Services.Common.Contracts;

namespace TicketTrail.Presentation.Controllers;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public class SearchController : Controller
{
    private readonly ISearchbarService searchbarService;

    public SearchController(ISearchbarService searchbarService)
    {
        this.searchbarService = searchbarService;
    }

    [HttpGet("/search")]
    public async Task<IActionResult> Search(string query)
    {
        var search = await this.searchbarService.SearchAsync(query);

        var model = new SearchViewModel()
        {
            Query = query,
            Projects = search.Projects.Select(p => new ProjectsViewModel
            {
                Id = p.Id,
                Name = p.Name,
            }).ToList(),

            Incidents = search.Incidents.Select(i => new IncidentViewModel
            {
                Id = i.Id,
                Title = i.Title,
                Description = i.Description,
                ProjectName = i.Project!.Name,
            }).ToList(),

            Tickets = search.Tickets.Select(t => new TicketViewModel
            {
                Id = t.Id,
                Title = t.Title,
                ProjectName = t.Project!.Name,
                IncidentName = t.Incident!.Title,
            }).ToList(),
        };

        return this.View(model);
    }

    [HttpGet("/suggestions")]
    public async Task<IActionResult> GetSuggestions([FromQuery] string query)
    {
        if (string.IsNullOrWhiteSpace(query) || query.Length < 2)
        {
            return this.Ok(new List<object>());
        }

        var search = await this.searchbarService.GetSuggestionsAsync(query, 8);

        var suggestions = new List<object>();

        foreach (var project in search.Projects)
        {
            suggestions.Add(new
            {
                type = "Project",
                value = project.Name,
                id = project.Id,
            });
        }

        foreach (var incident in search.Incidents)
        {
            suggestions.Add(new
            {
                type = "Incident",
                value = incident.Title,
                id = incident.Id,
                projectname = incident.Project!.Name,
            });
        }

        foreach (var ticket in search.Tickets)
        {
            suggestions.Add(new
            {
                type = "Ticket",
                value = ticket.Title,
                id = ticket.Id,
                projectname = ticket.Project!.Name,
                incidentname = ticket.Incident!.Title,
            });
        }

        return this.Ok(suggestions.Take(8));
    }
}