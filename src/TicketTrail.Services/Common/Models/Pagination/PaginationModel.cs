using System;

namespace TicketTrail.Services.Common.Models.Pagination;

public class PaginationModel
{
    private const int MaxPageSize = 50;
    private int pageSize = 10;

    public int Page { get; set; } = 1;

    public int PageSize
    {
        get => this.pageSize;
        set => this.pageSize = Math.Min(value, MaxPageSize);
    }
}