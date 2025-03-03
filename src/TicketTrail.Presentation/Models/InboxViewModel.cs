using System.Collections.Generic;

namespace TicketTrail.Presentation.Models;

public class InboxViewModel : PaginationViewModel
{
    public List<IncidentViewModel>? PrimaryIncidents { get; set; }
    public List<IncidentViewModel>? AllIncidents { get; set; }
}