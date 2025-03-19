using System;
using System.ComponentModel.DataAnnotations;

namespace TicketTrail.Presentation.Models;

public class GeneratePDFViewModel
{
    [Required]
    [StringLength(200)]
    public string? ReportName { get; set; }

    [DataType(DataType.Date)]
    public DateTime DateRangeAfter { get; set; } = DateTime.Now.AddMonths(-1);

    [DataType(DataType.Date)]
    public DateTime DateRangeBefore { get; set; } = DateTime.Now;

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