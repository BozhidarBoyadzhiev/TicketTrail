using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;

namespace TicketTrail.Data;

public class ApplicationUser : IdentityUser<Guid>
{
    public ICollection<Ticket> Tickets { get; set; } = new HashSet<Ticket>();
}