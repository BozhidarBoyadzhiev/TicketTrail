using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TicketTrail.Services.Common.Models.Pagination;

namespace TicketTrail.Services.Common.Contracts;

public interface IPaginationService<T>
    where T : class
{
    Task<PageResult<T>> GetPagedAsync(
        IQueryable<T> query,
        PaginationModel paginationParams,
        CancellationToken cancellationToken = default);
}