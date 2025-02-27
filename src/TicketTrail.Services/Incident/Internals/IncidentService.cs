using System.Collections.Generic;
using System.Threading.Tasks;
using TicketTrail.Services.Common.Models.Pagination;
using TicketTrail.Services.Incident.Contracts;

namespace TicketTrail.Services.Incident.Internals;

internal class IncidentService : IIncidentService
{
    public Task<Data.Incident> CreateIncidentAsync(Data.Incident incident)
    {
        throw new System.NotImplementedException();
    }

    public Task<Data.Incident> UpdateIncidentAsync(Data.Incident incident)
    {
        throw new System.NotImplementedException();
    }

    public Task<Data.Incident> DeleteIncidentAsync(long incidentId)
    {
        throw new System.NotImplementedException();
    }

    public Task<IEnumerable<Data.Incident>> GetAllIncidentsAsync()
    {
        throw new System.NotImplementedException();
    }

    public Task<Data.Incident?> GetIncidentByIdAsync(long ticketId)
    {
        throw new System.NotImplementedException();
    }

    public Task<PageResult<Data.Incident>> GetPagedIncidentsAsync(PaginationModel paginationParams)
    {
        throw new System.NotImplementedException();
    }
}