using System;

namespace TicketTrail.Presentation.Models;

public class ProjectUpdateInfoViewModel
{
    public DateTime UpdatedOn { get; set; }
    public string? UpdatedBy { get; set; }
    public object? Changes { get; set; }
}