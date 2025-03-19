using System;

namespace TicketTrail.Services.Common.Models.Filtering;

public class GeneratedReportsFilterModel : BasicFilterSortModel
{
    public DateTime? DateRangeStart { get; set; }
    public DateTime? DateRangeEnd { get; set; }
}