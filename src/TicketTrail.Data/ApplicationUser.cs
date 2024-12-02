// <copyright file="ApplicationUser.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace TicketTrail.Data;

using System;
using Microsoft.AspNetCore.Identity;

public abstract class ApplicationUser : IdentityUser<Guid>
{
}