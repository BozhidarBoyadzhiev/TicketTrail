using System;
using System.Collections.Generic;

namespace TicketTrail.Data.Migration;

public partial class User
{
    public int UserId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public bool Deleted { get; set; }

    public virtual Staff? Staff { get; set; }

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();

    public virtual ICollection<UserTicket> UserTickets { get; set; } = new List<UserTicket>();
}
