using System.Collections.Generic;

namespace TicketTrail.Services.Documents.Models;

public class MonthlyTrendModel
{
    public List<string>? Months { get; set; }
    public List<int>? NewProjects { get; set; }
    public List<int>? NewIncidents { get; set; }
    public List<int>? NewTickets { get; set; }
}