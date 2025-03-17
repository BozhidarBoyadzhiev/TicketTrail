using System;

namespace TicketTrail.Services.Documents.Models;

public class ReportGenerationOptionsModel
{
    public string? ReportName { get; set; }
    public DateTime DateRangeAfter { get; set; }
    public DateTime DateRangeBefore { get; set; }

    public bool IncludeProjectSummary { get; set; }
    public bool IncludeIncidentAnalytics { get; set; }
    public bool IncludeTicketMetrics { get; set; }
    public bool IncludeMonthlyTrends { get; set; }
    public bool IncludeUserAssignments { get; set; }
    public bool IncludeResolutionTimes { get; set; }
    public bool IncludePriorityDistribution { get; set; }
    public bool IncludeDeadlineCompliance { get; set; }
    public bool IncludeRootCauseAnalysis { get; set; }
    public bool IncludeDetailedDataTables { get; set; }
}