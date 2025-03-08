using System;

namespace TicketTrail.Services.Home.Models;

public class ImportantDateModel
{
    public long Id { get; set; }
    public DateTime? CreatedOn { get; set; }
    public DateTime? DueTo { get; set; }
    public string? Type { get; set; }
    public string? Title { get; set; }
    public string? Severity { get; set; }
    public string? Priority { get; set; }
    public string? Status { get; set; }
    public string? ProjectName { get; set; }
    public string? IncidentName { get; set; }
}