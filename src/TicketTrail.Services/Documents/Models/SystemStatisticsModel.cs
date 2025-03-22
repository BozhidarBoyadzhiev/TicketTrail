using System;
using System.Collections.Generic;
using TicketTrail.Data;
using TicketTrail.Services.Common.Models.Pagination;

namespace TicketTrail.Services.Documents.Models;

public class SystemStatisticsModel : PaginationModel
{
    public int TotalProjects { get; set; }
    public int TotalIncidents { get; set; }
    public int ResolvedIncidents { get; set; }
    public int CriticalIncidents { get; set; }
    public int MediumIncidents { get; set; }
    public int LowIncidents { get; set; }
    public int TotalTickets { get; set; }
    public int FinishedTickets { get; set; }
    public int InProgressTickets { get; set; }
    public int OverdueTickets { get; set; }

    public MonthlyTrendModel? MonthlyTrends { get; set; }
    public PageResult<ReportsDataModel> ReportData { get; set; } = null!;
}