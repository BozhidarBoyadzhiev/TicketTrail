using System;
using System.Collections.Generic;

namespace TicketTrail.Data.Migration;

public partial class UserTicket
{
    public int UserId { get; set; }

    public int TicketId { get; set; }

    public string TypeOfInteraction { get; set; } = null!;

    public virtual Ticket Ticket { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
