using System.Collections.Generic;

namespace TicketTrail.Services.Common.Models.Pagination;

public class PageResult<T>
{
    public IList<T>? Items { get; set; }
    public int TotalItems { get; set; }
    public int TotalPages { get; set; }
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
    public bool HasPreviousPage => this.CurrentPage > 1;
    public bool HasNextPage => this.CurrentPage < this.TotalPages;
}