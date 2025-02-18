using System;
using System.Collections.Generic;

namespace TicketTrail.Services.Profile.Contracts.Models;

public class UserDto
{
    public Guid Id { get; set; }
    public string? Email { get; set; }
    public IList<string>? Role { get; set; }
    public DateTime? CreatedOn { get; set; }
    public DateTime? LastLogin { get; set; }
}