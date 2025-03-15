using System;

namespace TicketTrail.Services.Common.Models.Filtering;

public class TicketFilterModel : FilterSortModel
{
    public string? Status { get; set; }
    public string? Priority { get; set; }
    public DateTime? DueAfter { get; set; }
    public DateTime? DueBefore { get; set; }
    public bool? MarkForReview { get; set; }
}