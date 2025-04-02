using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TicketTrail.Data;
using TicketTrail.Presentation.Models;
using TicketTrail.Services.Common.Contracts;

namespace TicketTrail.Presentation.Controllers;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public class SearchController : Controller
{
    private readonly ISearchbarService searchbarService;
    private readonly UserManager<ApplicationUser> userManager;

    public SearchController(ISearchbarService searchbarService, UserManager<ApplicationUser> userManager)
    {
        this.searchbarService = searchbarService;
        this.userManager = userManager;
    }

    [HttpGet("/search")]
    public async Task<IActionResult> Search(string query, int page = 1, int pageSize = 10, string type = "all")
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return this.View(new SearchViewModel { Query = string.Empty });
        }

        query = System.Net.WebUtility.UrlDecode(query);

        int skip = (page - 1) * pageSize;

        var user = await this.userManager.GetUserAsync(this.User);
        var search = await this.searchbarService.SearchAsync(user!, query, pageSize, skip);

        var model = new SearchViewModel
        {
            Query = query,
        };

        if (type == "all" || type == "projects")
        {
            model.Projects = search.Projects.Select(p => new ProjectsViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = StripHTML(p.Description!),
            }).ToList();
        }

        if (type == "all" || type == "incidents")
        {
            model.Incidents = search.Incidents.Select(i => new IncidentViewModel
            {
                Id = i.Id,
                Title = i.Title,
                Description = StripHTML(i.Description!),
                ProjectId = i.ProjectId,
                ProjectName = i.Project!.Name,
            }).ToList();
        }

        if (type == "all" || type == "tickets")
        {
            model.Tickets = search.Tickets.Select(t => new TicketViewModel
            {
                Id = t.Id,
                Title = t.Title,
                Description = StripHTML(t.Description!),
                ProjectId = t.ProjectId,
                IncidentId = t.IncidentId,
                ProjectName = t.Project!.Name,
                IncidentName = t.Incident!.Title,
            }).ToList();
        }

        if (this.HttpContext.Request.Headers["X-Requested-With"] == "XMLHttpRequest")
        {
            return this.PartialView("_SearchResultsPartial", model);
        }

        return this.View(model);
    }

    [HttpGet("/suggestions")]
    public async Task<IActionResult> GetSuggestions([FromQuery] string query)
    {
        if (string.IsNullOrWhiteSpace(query) || query.Length < 2)
        {
            return this.Ok(new List<object>());
        }

        var user = await this.userManager.GetUserAsync(this.User);
        var search = await this.searchbarService.GetSuggestionsAsync(user!, query, 8);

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
                projectid = incident.ProjectId,
            });
        }

        foreach (var ticket in search.Tickets)
        {
            suggestions.Add(new
            {
                type = "Ticket",
                value = ticket.Title,
                id = ticket.Id,
                projectid = ticket.ProjectId,
                incidentid = ticket.IncidentId,
            });
        }

        return this.Ok(suggestions.Take(8));
    }

    private static string StripHTML(string input)
    {
        return Regex.Replace(input, "<.*?>", string.Empty);
    }
}