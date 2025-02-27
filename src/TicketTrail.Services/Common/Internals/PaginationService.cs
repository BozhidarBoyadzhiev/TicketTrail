using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TicketTrail.Services.Common.Contracts;
using TicketTrail.Services.Common.Models.Pagination;

namespace TicketTrail.Services.Common.Internals;

internal class PaginationService<T> : IPaginationService<T>
    where T : class
{
    public async Task<PageResult<T>> GetPagedAsync(
        IQueryable<T> query,
        PaginationModel paginationParams,
        CancellationToken cancellationToken = default)
    {
        var totalItems = await query.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling(totalItems / (double)paginationParams.PageSize);

        paginationParams.Page = Math.Max(1, Math.Min(paginationParams.Page, totalPages));

        var items = await query
            .Skip((paginationParams.Page - 1) * paginationParams.PageSize)
            .Take(paginationParams.PageSize)
            .ToListAsync(cancellationToken);

        return new PageResult<T>
        {
            Items = items,
            TotalItems = totalItems,
            TotalPages = totalPages,
            CurrentPage = paginationParams.Page,
            PageSize = paginationParams.PageSize,
        };
    }
}