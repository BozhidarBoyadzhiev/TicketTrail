// <copyright file="EmailModel.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace TicketTrail.Services.Common.Models;

public class EmailModel
{
    public required string Email { get; set; }

    public required string Subject { get; set; }

    public required string Body { get; set; }
}