using System;

namespace TicketTrail.Services.Common.Models.Filtering;

public class ReportFilterModel : FilterSortModel
{
    public string? EntityType { get; set; }

    public string? Status { get; set; }
}