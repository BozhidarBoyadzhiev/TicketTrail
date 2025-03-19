using System;

namespace TicketTrail.Services.Common.Models.Filtering;

public class BasicFilterSortModel
{
    public DateTime? CreatedAfter { get; set; }
    public string? SortBy { get; set; }
    public bool Ascending { get; set; }
}