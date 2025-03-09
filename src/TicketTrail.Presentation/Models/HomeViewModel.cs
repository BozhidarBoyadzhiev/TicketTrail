using System.Collections.Generic;

namespace TicketTrail.Presentation.Models;

public class HomeViewModel
{
    public CardsViewModel? Cards { get; set; }
    public List<TicketViewModel>? RecentTickets { get; set; }
    public List<IncidentViewModel>? RecentIncidents { get; set; }
    public List<TicketTrail.Services.Home.Models.ImportantDateModel>? ImportantDateModel { get; set; }
}