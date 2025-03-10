using System.Collections.Generic;
using System.Linq;

namespace TicketTrail.Presentation.Models;

public enum InboxItemType
{
    Ticket,
    Incident,
}

public class InboxViewModel : PaginationViewModel
{
    public InboxItemType ItemType { get; set; }

    public bool ShowTickets => this.ItemType == InboxItemType.Ticket;
    public bool ShowIncidents => this.ItemType == InboxItemType.Incident;

    public bool CanToggleView { get; set; }
    public List<TicketViewModel>? PrimaryTickets { get; set; }
    public List<TicketViewModel>? AllTickets { get; set; }

    public List<IncidentViewModel>? PrimaryIncidents { get; set; }
    public List<IncidentViewModel>? AllIncidents { get; set; }
}