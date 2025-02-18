using System.Collections.Generic;

namespace TicketTrail.Presentation.Models;

public class InboxViewModel : PaginationViewModel
{
    public List<TicketViewModel>? PrimaryTasks { get; set; }
    public List<TicketViewModel>? AllTickets { get; set; }
}