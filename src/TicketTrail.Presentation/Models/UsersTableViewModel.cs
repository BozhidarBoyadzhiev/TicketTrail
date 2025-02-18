using System;
using System.Collections.Generic;

namespace TicketTrail.Presentation.Models;

public class UsersTableViewModel : PaginationViewModel
{
    public Guid Id { get; set; }
    public string? Email { get; set; }
    public string? Role { get; set; }
    public string? CreatedOn { get; set; }
    public string? LastLogin { get; set; }
    public bool IsActive { get; set; }
}