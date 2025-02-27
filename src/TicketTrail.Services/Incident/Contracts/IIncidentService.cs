using System.Collections.Generic;
using System.Threading.Tasks;
using TicketTrail.Services.Common.Models.Pagination;

namespace TicketTrail.Services.Incident.Contracts;

public interface IIncidentService
{
    Task<Data.Incident> CreateIncidentAsync(Data.Incident incident);
    public Task<Data.Incident> UpdateIncidentAsync(Data.Incident incident);
    Task<Data.Incident> DeleteIncidentAsync(long incidentId);
    Task<IEnumerable<Data.Incident>> GetAllIncidentsAsync();
    Task<Data.Incident?> GetIncidentByIdAsync(long ticketId);
    Task<PageResult<Data.Incident>> GetPagedIncidentsAsync(PaginationModel paginationParams);
}