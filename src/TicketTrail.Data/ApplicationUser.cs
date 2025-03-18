using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;

namespace TicketTrail.Data;

public class ApplicationUser : IdentityUser<Guid>
{
    public DateTime CreatedOn { get; set; }
    public ICollection<Ticket> Tickets { get; set; } = new HashSet<Ticket>();
    public ICollection<Project> Projects { get; set; } = new HashSet<Project>();

    public ICollection<Incident> Incidents { get; set; } = new HashSet<Incident>();
}