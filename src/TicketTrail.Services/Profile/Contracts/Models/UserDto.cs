using System;
using System.Collections.Generic;

namespace TicketTrail.Services.Profile.Contracts.Models;

public class UserDto
{
    public Guid Id { get; set; }
    public string? Email { get; set; }
    public string? Role { get; set; }
    public string? CreatedOn { get; set; }
    public string? LastLogin { get; set; }
}