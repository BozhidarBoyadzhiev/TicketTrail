using System;
using System.Linq;
using TicketTrail.Data;
using TicketTrail.Services.Common.Models.Filtering;

namespace TicketTrail.Services.Common.Extensions;

public static class QueryExtensions
{
    public static IQueryable<T> ApplyBaseFilters<T>(this IQueryable<T> query, FilterSortModel filter)
        where T : AuditableEntity
    {
        if (filter == null)
        {
            return query;
        }

        if (filter.CreatedAfter.HasValue)
        {
            query = query.Where(e => e.CreatedOn >= filter.CreatedAfter);
        }

        if (filter.CreatedBefore.HasValue)
        {
            query = query.Where(e => e.CreatedOn <= filter.CreatedBefore);
        }

        if (filter.UpdatedAfter.HasValue)
        {
            query = query.Where(e => e.UpdatedOn >= filter.UpdatedAfter);
        }

        if (filter.UpdatedBefore.HasValue)
        {
            query = query.Where(e => e.UpdatedOn <= filter.UpdatedBefore);
        }

        if (!string.IsNullOrEmpty(filter.CreatedBy))
        {
            query = query.Where(e => e.CreatedBy != null && e.CreatedBy.Contains(filter.CreatedBy));
        }

        if (!string.IsNullOrEmpty(filter.UpdatedBy))
        {
            query = query.Where(e => e.UpdatedBy != null && e.UpdatedBy.Contains(filter.UpdatedBy));
        }

        return query;
    }

    public static IQueryable<T> ApplyBaseSort<T>(this IQueryable<T> query, FilterSortModel filter)
        where T : AuditableEntity
    {
        if (filter == null || string.IsNullOrEmpty(filter.SortBy))
        {
            return query.OrderByDescending(e => e.CreatedOn);
        }

        return filter.SortBy.ToLower() switch
        {
            "createdon" => filter.Ascending
                ? query.OrderBy(e => e.CreatedOn)
                : query.OrderByDescending(e => e.CreatedOn),
            "updatedon" => filter.Ascending
                ? query.OrderBy(e => e.UpdatedOn)
                : query.OrderByDescending(e => e.UpdatedOn),
            "createdby" => filter.Ascending
                ? query.OrderBy(e => e.CreatedBy)
                : query.OrderByDescending(e => e.CreatedBy),
            "updatedby" => filter.Ascending
                ? query.OrderBy(e => e.UpdatedBy)
                : query.OrderByDescending(e => e.UpdatedBy),
            _ => query.OrderByDescending(e => e.CreatedOn),
        };
    }

    public static IQueryable<Data.Incident> ApplyFilters(this IQueryable<Data.Incident> query, IncidentFilterModel filter)
    {
        if (filter == null)
        {
            return query;
        }

        query = query.ApplyBaseFilters(filter);

        if (!string.IsNullOrEmpty(filter.Status))
        {
            query = query.Where(i => i.Status == filter.Status);
        }

        if (!string.IsNullOrEmpty(filter.Severity))
        {
            query = query.Where(i => i.Severity == filter.Severity);
        }

        if (filter.ResolvedAfter.HasValue)
        {
            query = query.Where(i => i.ResolvedOn >= filter.ResolvedAfter);
        }

        if (filter.ResolvedBefore.HasValue)
        {
            query = query.Where(i => i.ResolvedOn <= filter.ResolvedBefore);
        }

        return query;
    }

    public static IQueryable<Data.Incident> ApplySort(this IQueryable<Data.Incident> query, IncidentFilterModel filter)
    {
        if (filter == null || string.IsNullOrEmpty(filter.SortBy))
        {
            return query.OrderByDescending(i => i.CreatedOn);
        }

        return filter.SortBy.ToLower() switch
        {
            "title" => filter.Ascending
                ? query.OrderBy(i => i.Title)
                : query.OrderByDescending(i => i.Title),
            "status" => filter.Ascending
                ? query.OrderBy(i => i.Status)
                : query.OrderByDescending(i => i.Status),
            "severity" => query.OrderBySeverity(filter.Ascending),
            "ticketscount" => filter.Ascending
                ? query.OrderBy(t => t.Tickets.Count)
                : query.OrderByDescending(t => t.Tickets.Count),
            "resolvedon" => filter.Ascending
                ? query.OrderBy(i => i.ResolvedOn)
                : query.OrderByDescending(i => i.ResolvedOn),
            _ => query.ApplyBaseSort(filter),
        };
    }

    public static IQueryable<Data.Ticket> ApplyFilters(this IQueryable<Data.Ticket> query, TicketFilterModel filter)
    {
        if (filter == null)
        {
            return query;
        }

        query = query.ApplyBaseFilters(filter);

        if (!string.IsNullOrEmpty(filter.Status))
        {
            query = query.Where(t => t.Status == filter.Status);
        }

        if (!string.IsNullOrEmpty(filter.Priority))
        {
            query = query.Where(t => t.Priority == filter.Priority);
        }

        if (filter.DueAfter.HasValue)
        {
            query = query.Where(t => t.DueTo >= filter.DueAfter);
        }

        if (filter.DueBefore.HasValue)
        {
            query = query.Where(t => t.DueTo <= filter.DueBefore);
        }

        return query;
    }

    public static IQueryable<Data.Ticket> ApplySort(this IQueryable<Data.Ticket> query, TicketFilterModel filter)
    {
        if (filter == null || string.IsNullOrEmpty(filter.SortBy))
        {
            return query.OrderByDescending(t => t.CreatedOn);
        }

        return filter.SortBy.ToLower() switch
        {
            "title" => filter.Ascending
                ? query.OrderBy(t => t.Title)
                : query.OrderByDescending(t => t.Title),
            "status" => query.OrderByStatus(filter.Ascending),
            "priority" => query.OrderByPriority(filter.Ascending),
            "markedforreview" => filter.Ascending
                ? query.OrderBy(t => t.MarkForReview)
                : query.OrderByDescending(t => t.MarkForReview),
            "dueto" => filter.Ascending
                ? query.OrderBy(t => t.DueTo)
                : query.OrderByDescending(t => t.DueTo),
            _ => query.ApplyBaseSort(filter),
        };
    }

    public static IQueryable<Data.Project> ApplyFilters(this IQueryable<Data.Project> query, ProjectFilterModel filter)
    {
        if (filter == null)
        {
            return query;
        }

        return query.ApplyBaseFilters(filter);
    }

    public static IQueryable<Data.Project> ApplyFilters(this IQueryable<Data.Project> query, ReportFilterModel filter)
    {
        if (filter == null)
        {
            return query;
        }

        query = query.ApplyBaseFilters(filter);

        if (!string.IsNullOrEmpty(filter.EntityType))
        {
            if (filter.EntityType.Equals(TicketTrail.Common.Filtering.Incidents, StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(p => p.Incidents.Any());
            }
            else if (filter.EntityType.Equals(TicketTrail.Common.Filtering.Tickets, StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(p => p.Tickets.Any());
            }
        }

        if (!string.IsNullOrEmpty(filter.Status))
        {
            query = query.Where(p =>
                p.Tickets.Any(t => t.Status == filter.Status) ||
                p.Incidents.Any(i => i.Status == filter.Status));
        }

        return query.ApplyBaseFilters(filter);
    }

    public static IQueryable<Data.Project> ApplySort(this IQueryable<Data.Project> query, ProjectFilterModel filter)
    {
        if (filter == null || string.IsNullOrEmpty(filter.SortBy))
        {
            return query.OrderByDescending(p => p.CreatedOn);
        }

        return filter.SortBy.ToLower() switch
        {
            "title" => filter.Ascending
                ? query.OrderBy(p => p.Name)
                : query.OrderByDescending(p => p.Name),
            "incidentscount" => filter.Ascending
                ? query.OrderBy(t => t.Incidents.Count)
                : query.OrderByDescending(t => t.Incidents.Count),
            _ => query.ApplyBaseSort(filter),
        };
    }

    public static IQueryable<Data.Project> ApplySort(this IQueryable<Data.Project> query, ReportFilterModel filter)
    {
        if (filter == null || string.IsNullOrEmpty(filter.SortBy))
        {
            return query.OrderByDescending(p => p.CreatedOn);
        }

        return filter.SortBy.ToLower() switch
        {
            "status" => SortByStatus(query, filter.Ascending, filter.EntityType),

            "type" => SortByEntityType(query, filter.Ascending),

            _ => query.ApplyBaseSort(filter),
        };
    }

    private static IQueryable<Data.Project> SortByStatus(
    IQueryable<Data.Project> query,
    bool ascending,
    string? entityType)
    {
        bool checkTickets = string.IsNullOrEmpty(entityType) ||
                           entityType.Equals(TicketTrail.Common.Filtering.Tickets, StringComparison.OrdinalIgnoreCase);

        bool checkIncidents = string.IsNullOrEmpty(entityType) ||
                             entityType.Equals(TicketTrail.Common.Filtering.Incidents, StringComparison.OrdinalIgnoreCase);

        if (checkTickets && !checkIncidents)
        {
            return ascending
                ? query.OrderBy(p => p.Tickets.Any() ?
                    (p.Tickets.FirstOrDefault()!.Status!.ToLower() == TicketTrail.Common.Ticket.OpenText ? 3 :
                     (p.Tickets.FirstOrDefault()!.Status!.ToLower() == TicketTrail.Common.Ticket.InProgressText ? 2 : 1)) : 0)
                : query.OrderByDescending(p => p.Tickets.Any() ?
                    (p.Tickets.FirstOrDefault()!.Status!.ToLower() == TicketTrail.Common.Ticket.OpenText ? 3 :
                     (p.Tickets.FirstOrDefault()!.Status!.ToLower() == TicketTrail.Common.Ticket.InProgressText ? 2 : 1)) : 0);
        }

        if (checkIncidents && !checkTickets)
        {
            return ascending
                ? query.OrderBy(p => p.Incidents.Any() ?
                    (p.Incidents.FirstOrDefault()!.Status!.ToLower() == TicketTrail.Common.Ticket.OpenText ? 3 :
                     (p.Incidents.FirstOrDefault()!.Status!.ToLower() == TicketTrail.Common.Ticket.InProgressText ? 2 : 1)) : 0)
                : query.OrderByDescending(p => p.Incidents.Any() ?
                    (p.Incidents.FirstOrDefault()!.Status!.ToLower() == TicketTrail.Common.Ticket.OpenText ? 3 :
                     (p.Incidents.FirstOrDefault()!.Status!.ToLower() == TicketTrail.Common.Ticket.InProgressText ? 2 : 1)) : 0);
        }

        return ascending
            ? query.OrderBy(p =>
                p.Incidents.Any() ?
                    (p.Incidents.FirstOrDefault()!.Status!.ToLower() == TicketTrail.Common.Ticket.OpenText ? 3 :
                     (p.Incidents.FirstOrDefault()!.Status!.ToLower() == TicketTrail.Common.Ticket.InProgressText ? 2 : 1)) :
                    (p.Tickets.Any() ?
                        (p.Tickets.FirstOrDefault()!.Status!.ToLower() == TicketTrail.Common.Ticket.OpenText ? 3 :
                         (p.Tickets.FirstOrDefault()!.Status!.ToLower() == TicketTrail.Common.Ticket.InProgressText ? 2 : 1)) : 0))
            : query.OrderByDescending(p =>
                p.Incidents.Any() ?
                    (p.Incidents.FirstOrDefault()!.Status!.ToLower() == TicketTrail.Common.Ticket.OpenText ? 3 :
                     (p.Incidents.FirstOrDefault()!.Status!.ToLower() == TicketTrail.Common.Ticket.InProgressText ? 2 : 1)) :
                    (p.Tickets.Any() ?
                        (p.Tickets.FirstOrDefault()!.Status!.ToLower() == TicketTrail.Common.Ticket.OpenText ? 3 :
                         (p.Tickets.FirstOrDefault()!.Status!.ToLower() == TicketTrail.Common.Ticket.InProgressText ? 2 : 1)) : 0));
    }

    private static IQueryable<Data.Project> SortByEntityType(
        IQueryable<Data.Project> query,
        bool ascending)
    {
        if (ascending)
        {
            return query.OrderBy(p =>
                (p.Incidents.Any() && p.Tickets.Any()) ? 3 :
                (p.Incidents.Any() ? 2 :
                (p.Tickets.Any() ? 1 : 0)));
        }

        return query.OrderByDescending(p =>
            (p.Incidents.Any() && p.Tickets.Any()) ? 3 :
            (p.Incidents.Any() ? 2 :
            (p.Tickets.Any() ? 1 : 0)));
    }

    private static IQueryable<Data.Incident> OrderBySeverity(this IQueryable<Data.Incident> query, bool ascending)
    {
        if (ascending)
        {
            return query.OrderBy(i => i.Severity == TicketTrail.Common.Incident.CriticalText ? 3 : (i.Severity == TicketTrail.Common.Incident.MediumText ? 2 : 1));
        }

        return query.OrderByDescending(i => i.Severity == TicketTrail.Common.Incident.CriticalText ? 3 : (i.Severity == TicketTrail.Common.Incident.MediumText ? 2 : 1));
    }

    private static IQueryable<Data.Ticket> OrderByStatus(this IQueryable<Data.Ticket> query, bool ascending)
    {
        if (ascending)
        {
            return query.OrderBy(t => t.Status == TicketTrail.Common.Ticket.OpenText ? 3 : (t.Status == TicketTrail.Common.Ticket.InProgressText ? 2 : 1));
        }

        return query.OrderByDescending(t => t.Status == TicketTrail.Common.Ticket.OpenText ? 3 : (t.Status == TicketTrail.Common.Ticket.InProgressText ? 2 : 1));
    }

    private static IQueryable<Data.Ticket> OrderByPriority(this IQueryable<Data.Ticket> query, bool ascending)
    {
        if (ascending)
        {
            return query.OrderBy(t => t.Priority == TicketTrail.Common.Ticket.HighText ? 3 : (t.Priority == TicketTrail.Common.Ticket.MediumText ? 2 : 1));
        }

        return query.OrderByDescending(t => t.Priority == TicketTrail.Common.Ticket.HighText ? 3 : (t.Priority == TicketTrail.Common.Ticket.MediumText ? 2 : 1));
    }
}