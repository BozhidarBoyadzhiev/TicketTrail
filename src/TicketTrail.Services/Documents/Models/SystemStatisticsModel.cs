using System;
using System.Collections.Generic;
using TicketTrail.Data;
using TicketTrail.Services.Common.Models.Pagination;

namespace TicketTrail.Services.Documents.Models;

public class SystemStatisticsModel : PaginationModel
{
    public int TotalProjects { get; set; }
    public double ProjectsChange { get; set; }
    public int TotalIncidents { get; set; }
    public double IncidentsChange { get; set; }
    public int ResolvedIncidents { get; set; }
    public int CriticalIncidents { get; set; }
    public int MediumIncidents { get; set; }
    public int LowIncidents { get; set; }
    public int TotalTickets { get; set; }
    public double TicketsChange { get; set; }
    public int OpenTickets { get; set; }
    public int ClosedTickets { get; set; }
    public int OverdueTickets { get; set; }

    public MonthlyTrendModel? MonthlyTrends { get; set; }
    public PageResult<ReportsDataModel> ReportData { get; set; } = null!;
}