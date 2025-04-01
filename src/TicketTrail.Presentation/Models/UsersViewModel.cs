using System.Collections.Generic;
using TicketTrail.Services.Profile.Contracts.Models;

namespace TicketTrail.Presentation.Models;

public class UsersViewModel : PaginationViewModel
{
    public IList<UserDto>? Users { get; set; }
}