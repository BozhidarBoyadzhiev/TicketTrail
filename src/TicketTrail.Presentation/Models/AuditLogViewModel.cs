using System.Collections.Generic;
using TicketTrail.Data;

namespace TicketTrail.Presentation.Models;

public class AuditLogViewModel
{
    public IEnumerable<AuditLog>? Logs { get; set; }
    public int CurrentPage { get; set; }
    public int TotalPages { get; set; }
    public int TotalItems { get; set; }
}