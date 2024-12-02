// <copyright file="EntityContext.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace TicketTrail.Data;

using System;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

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