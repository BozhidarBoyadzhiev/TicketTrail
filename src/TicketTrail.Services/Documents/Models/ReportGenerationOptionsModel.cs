using System;

namespace TicketTrail.Services.Documents.Models;

public class ReportGenerationOptionsModel
{
    public string? ReportName { get; set; }
    public DateTime DateRangeAfter { get; set; }
    public DateTime DateRangeBefore { get; set; }

    public bool IncludeProjectSummary { get; set; }
    public bool IncludeMonthlyTrends { get; set; }
    public bool IncludeUserAssignments { get; set; }
    public bool IncludeAnalyzeIncidents { get; set; }
    public bool IncludePriorityDistribution { get; set; }
    public bool IncludeDeadlineCompliance { get; set; }
}