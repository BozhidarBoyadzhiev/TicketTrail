using System;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace TicketTrail.Data;

public class EntityContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="EntityContext"/> class.
    /// </summary>
    /// <param name="options"></param>
    public EntityContext(DbContextOptions<EntityContext> options)
        : base(options)
    {
    }
}