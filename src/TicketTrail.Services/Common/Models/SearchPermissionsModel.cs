namespace TicketTrail.Services.Common.Models;

public class SearchPermissionsModel
{
    public bool CanViewAllProjects { get; set; }
    public bool CanViewAssignedProjects { get; set; }
    public bool CanViewAllIncidents { get; set; }
    public bool CanViewAssignedIncidents { get; set; }
    public bool CanViewAllTickets { get; set; }
    public bool CanViewAssignedTickets { get; set; }
}