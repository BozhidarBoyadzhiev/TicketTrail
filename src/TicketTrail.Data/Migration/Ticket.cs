using System;
using System.Collections.Generic;

namespace TicketTrail.Data.Migration;

public partial class Ticket
{
    public int TicketId { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string Priority { get; set; } = null!;

    public string Status { get; set; } = null!;

    public string Category { get; set; } = null!;

    public DateTime DateCreated { get; set; }

    public DateTime? DateResolved { get; set; }

    public bool Deleted { get; set; }

    public int UserId { get; set; }

    public int? AssignedTo { get; set; }

    public virtual Staff? AssignedToNavigation { get; set; }

    public virtual User User { get; set; } = null!;

    public virtual ICollection<UserTicket> UserTickets { get; set; } = new List<UserTicket>();
}
