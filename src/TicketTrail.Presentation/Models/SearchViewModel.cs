using System.Collections.Generic;
using Microsoft.CodeAnalysis;

namespace TicketTrail.Presentation.Models;

public class SearchViewModel
{
    public string? Query { get; set; }
    public ICollection<ProjectsViewModel> Projects { get; set; } = new HashSet<ProjectsViewModel>();
    public ICollection<IncidentViewModel> Incidents { get; set; } = new HashSet<IncidentViewModel>();
    public ICollection<TicketViewModel> Tickets { get; set; } = new HashSet<TicketViewModel>();
}