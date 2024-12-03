using System;
using Microsoft.AspNetCore.Identity;

namespace TicketTrail.Data;

public abstract class ApplicationUser : IdentityUser<Guid>
{
}