using System.Collections.Generic;

namespace TicketTrail.Presentation.Models;

public class InboxViewModel<T> : PaginationViewModel
{
    public List<T>? PrimaryTasks { get; set; }
    public List<T>? AllTasks { get; set; }
}