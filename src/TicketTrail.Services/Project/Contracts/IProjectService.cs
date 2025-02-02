using System.Collections.Generic;
using System.Threading.Tasks;

namespace TicketTrail.Services.Project.Contracts;

public interface IProjectService
{
    Task<Data.Project> CreateProjectAsync(Data.Project project);
    public Task<Data.Project> UpdateProjectAsync(Data.Project project);
    Task<Data.Project> DeleteProjectAsync(long projectId);
    Task<IEnumerable<Data.Project>> GetAllProjectsAsync();
    Task<Data.Project?> GetProjectByIdAsync(long ticketId);
}