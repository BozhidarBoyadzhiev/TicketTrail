using System;

namespace TicketTrail.Presentation.Models;

public class ProjectUpdateInfoViewModel
{
    public DateTime UpdatedOn { get; set; }
    public string UpdatedBy { get; set; } = string.Empty;
    public string Changes { get; set; } = string.Empty;
    public string? ActionType { get; set; }
    public string? Url { get; set; }
}