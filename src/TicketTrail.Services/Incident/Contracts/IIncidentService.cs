using System.Collections.Generic;
using System.Threading.Tasks;
using TicketTrail.Data;
using TicketTrail.Services.Common.Models.Pagination;

namespace TicketTrail.Services.Incident.Contracts;

public interface IIncidentService
{
    Task<Data.Incident> CreateIncidentAsync(Data.Incident incident);
    Task<Data.Incident> UpdateIncidentAsync(Data.Incident incident);
    Task<Data.Incident> DeleteIncidentAsync(long incidentId);
    Task<Data.Incident?> GetIncidentByIdAsync(long incidentId);
    Task<PageResult<Data.Incident>> GetPagedIncidentsAsync(long projectId, PaginationModel paginationParams);
    Task<PageResult<Data.Incident>> GetPagedIncidentsByAssignedUserAsync(PaginationModel paginationParams, string email);
    Task<List<Data.Incident>> GetFirstTenRecentIncidents(ApplicationUser user);
}