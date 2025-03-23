using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TicketTrail.Services.Common.Models.Pagination;
using TicketTrail.Services.Documents.Models;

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
    public int FinishedTickets { get; set; }
    public int InProgressTickets { get; set; }
    public int OverdueTickets { get; set; }
    public MonthlyTrendModel? MonthlyTrends { get; set; }
    public PageResult<ReportsDataModel>? Reports { get; set; }
}