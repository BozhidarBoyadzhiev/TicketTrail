using System;

namespace TicketTrail.Services.Documents.Models;

public class ReportsDataModel
{
    public long Id { get; set; }
    public string? ReportName { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime DateRangeAfter { get; set; }
    public DateTime DateRangeBefore { get; set; }
    public string? FilePath { get; set; }
}