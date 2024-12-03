using System;
using System.Collections.Generic;

namespace TicketTrail.Data.Migration;

public partial class Staff
{
    public int UserId { get; set; }

    public string UserLevel { get; set; } = null!;

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();

    public virtual User User { get; set; } = null!;
}
