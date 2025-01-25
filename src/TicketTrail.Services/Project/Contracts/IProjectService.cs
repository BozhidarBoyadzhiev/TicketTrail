using System.Collections.Generic;
using System.Threading.Tasks;

namespace TicketTrail.Services.Project.Contracts;

public interface IProjectService
{
    Task<Data.Project> CreateProjectAsync(Data.Project project);
    Task<IEnumerable<Data.Project>> GetAllProjectsAsync();
    Task<Data.Project?> GetProjectByIdAsync(int id);
}