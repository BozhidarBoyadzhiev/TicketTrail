using System;

namespace TicketTrail.Data;

public class AuditLog : Entity
{
    public long TicketId { get; set; }
    public Ticket? Ticket { get; set; }
    public string? Action { get; set; } // Created, Updated, Deleted
    public string? Details { get; set; }
    public DateTime ActionDate { get; set; } = DateTime.UtcNow;
    public string? PerformedBy { get; set; }
}