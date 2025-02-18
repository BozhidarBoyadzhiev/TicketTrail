using System.Collections.Generic;
using TicketTrail.Data;
using TicketTrail.Services.Common.Models.Pagination;

namespace TicketTrail.Presentation.Models;

public class AuditLogViewModel : PaginationViewModel
{
    public IList<AuditLog>? Logs { get; set; }
}