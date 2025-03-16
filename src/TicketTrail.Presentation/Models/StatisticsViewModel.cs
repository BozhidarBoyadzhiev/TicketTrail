using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace TicketTrail.Presentation.Models;

public class StatisticsViewModel
{
    public int TotalProjects { get; set; }
    public int ActiveProjects { get; set; }
    public int CompletedProjects { get; set; }
    public int OnHoldProjects { get; set; }

    public int TotalIncidents { get; set; }
    public int ResolvedIncidents { get; set; }
    public int CriticalIncidents { get; set; }
    public int HighIncidents { get; set; }
    public int MediumIncidents { get; set; }
    public int LowIncidents { get; set; }

    public int TotalTickets { get; set; }
    public int OpenTickets { get; set; }
    public int ClosedTickets { get; set; }
    public int OverdueTickets { get; set; }

    public List<string> TicketTimeLabels { get; set; } = new List<string>();
    public List<int> TicketCreationData { get; set; } = new List<int>();

    public List<ReportItem> ProjectReports { get; set; } = new List<ReportItem>();
    public List<ReportItem> IncidentReports { get; set; } = new List<ReportItem>();
    public List<ReportItem> TicketReports { get; set; } = new List<ReportItem>();

    public class ReportItem
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DateTime Date { get; set; }

        [JsonIgnore]
        public string? Url { get; set; }
    }
}