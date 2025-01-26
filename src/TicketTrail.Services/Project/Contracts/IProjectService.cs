using System.Collections.Generic;
using System.Threading.Tasks;

namespace TicketTrail.Services.Project.Contracts;

public interface IProjectService
{
    Task<Data.Project> CreateProjectAsync(Data.Project project);
    Task<Data.Project> EditProjectAsync(int projectId);
    Task<Data.Project> DeleteProjectAsync(int projectId);
    Task<IEnumerable<Data.Project>> GetAllProjectsAsync();
    Task<Data.Project?> GetProjectByIdAsync(int id);
}