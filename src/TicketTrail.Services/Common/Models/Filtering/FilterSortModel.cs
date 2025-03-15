using System;

namespace TicketTrail.Services.Common.Models.Filtering;

public class FilterSortModel
{
    public string? SortBy { get; set; }
    public bool Ascending { get; set; } = false;
    public DateTime? CreatedAfter { get; set; }
    public DateTime? CreatedBefore { get; set; }
    public DateTime? UpdatedAfter { get; set; }
    public DateTime? UpdatedBefore { get; set; }
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }
}
