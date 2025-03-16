using System;
using System.Collections.Generic;

namespace TicketTrail.Services.Documents.Models;

public class SystemStatisticsModel
{
    public int TotalProjects { get; set; }
    public int ProjectsChange { get; set; }
    public int TotalIncidents { get; set; }
    public int IncidentsChange { get; set; }
    public int TotalTickets { get; set; }
    public int TicketsChange { get; set; }

    public int ResolvedIncidents { get; set; }
    public int CriticalIncidents { get; set; }
    public int MediumIncidents { get; set; }
    public int LowIncidents { get; set; }
    public int OpenTickets { get; set; }
    public int ClosedTickets { get; set; }
    public int OverdueTickets { get; set; }
}