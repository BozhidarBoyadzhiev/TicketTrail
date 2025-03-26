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
    public bool IncludeMonthlyTrends { get; set; }
    public bool IncludeUserAssignments { get; set; }
    public bool IncludeAnalyzeIncidents { get; set; }
    public bool IncludePriorityDistribution { get; set; }
    public bool IncludeDeadlineCompliance { get; set; }
}