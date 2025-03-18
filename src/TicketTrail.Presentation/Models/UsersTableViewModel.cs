using System;
using System.Collections.Generic;
using TicketTrail.Presentation.Helpers;

namespace TicketTrail.Presentation.Models;

public class UsersTableViewModel : PaginationViewModel
{
    public Guid Id { get; set; }
    public string? Email { get; set; }
    public string? Role { get; set; }
    public string? CreatedOn { get; set; }
    public string? LastLogin { get; set; }
    public bool IsActive { get; set; }
    public string TranslatedRole => RoleTranslator.TranslateRole(this.Role!);
}