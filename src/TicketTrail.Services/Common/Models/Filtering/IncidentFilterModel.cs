using System;

namespace TicketTrail.Services.Common.Models.Filtering;

public class IncidentFilterModel : FilterSortModel
{
    public string? Status { get; set; }
    public string? Severity { get; set; }
    public int TicketsCount { get; set; }
    public DateTime? ResolvedAfter { get; set; }
    public DateTime? ResolvedBefore { get; set; }
}