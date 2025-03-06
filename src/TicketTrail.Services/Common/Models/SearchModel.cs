using System.Collections.Generic;

namespace TicketTrail.Services.Common.Models;

public class SearchModel
{
    public string? Query { get; set; }
    public List<Data.Project> Projects { get; set; } = new List<Data.Project>();
    public List<Data.Incident> Incidents { get; set; } = new List<Data.Incident>();
    public List<Data.Ticket> Tickets { get; set; } = new List<Data.Ticket>();
}