using System;

namespace TicketTrail.Services.Documents.Helpers.Models;

public class UserStatModel
{
    public Guid UserId { get; set; }
    public string? Email { get; set; }
    public int ProjectsCount { get; set; }
    public int IncidentsCount { get; set; }
    public int TicketsCount { get; set; }
}