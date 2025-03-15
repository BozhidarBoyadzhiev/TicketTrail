using System.Collections.Generic;

namespace TicketTrail.Presentation.Models;

public class PaginationViewModel
{
    public int CurrentPage { get; set; }
    public int TotalPages { get; set; }
    public bool HasPreviousPage => this.CurrentPage > 1;
    public bool HasNextPage => this.CurrentPage < this.TotalPages;
    public string? ActionName { get; set; }
    public Dictionary<string, string> RouteValues { get; set; } = new Dictionary<string, string>();
}