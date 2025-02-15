using System.Collections.Generic;

namespace TicketTrail.Presentation.Models;

public class InboxViewModel
{
    public List<TicketViewModel>? PrimaryTasks { get; set; }
    public List<TicketViewModel>? AllTickets { get; set; }
}