using System.Collections.Generic;
using System.Threading.Tasks;
using TicketTrail.Data;
using TicketTrail.Services.Common.Models.Filtering;
using TicketTrail.Services.Common.Models.Pagination;

namespace TicketTrail.Services.Incident.Contracts;

public interface IIncidentService
{
    Task<Data.Incident> CreateIncidentAsync(Data.Incident incident);
    Task<Data.Incident> UpdateIncidentAsync(Data.Incident incident);
    Task<Data.Incident> DeleteIncidentAsync(long incidentId);
    Task<Data.Incident?> GetIncidentByIdAsync(long incidentId);
    Task<PageResult<Data.Incident>> GetFilteredPagedIncidentsAsync(long projectId, PaginationModel paginationParams, IncidentFilterModel filterModel);
    Task<PageResult<Data.Incident>> GetFilteredIncidentsByAssignedUserAsync(PaginationModel paginationParams, string email, IncidentFilterModel? filterModel = null);
    Task<List<Data.Incident>> GetFirstTenRecentIncidents(ApplicationUser user);
}