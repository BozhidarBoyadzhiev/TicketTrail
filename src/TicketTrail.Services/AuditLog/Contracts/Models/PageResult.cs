using System.Collections.Generic;

namespace TicketTrail.Services.AuditLog.Contracts.Models;

public class PageResult<T>
{
    public IEnumerable<T>? Items { get; set; }
    public int TotalItems { get; set; }
    public int TotalPages { get; set; }
}