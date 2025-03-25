using System;

namespace TicketTrail.Services.Documents.Helpers.Models;

public class UserStatModel
{
    public string? Email { get; set; }
    public string? Role { get; set; }
    public int ProjectsCount { get; set; }
    public int IncidentsCount { get; set; }
    public int TicketsCount { get; set; }
    public int AllTasksCount { get; set; }
}