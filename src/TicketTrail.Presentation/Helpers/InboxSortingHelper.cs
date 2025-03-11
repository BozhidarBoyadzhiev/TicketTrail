using System;
using System.Collections.Generic;
using System.Linq;
using TicketTrail.Common;
using TicketTrail.Presentation.Algorithm;
using TicketTrail.Presentation.Models;

namespace TicketTrail.Presentation.Helpers;

public static class InboxSortingHelper
{
    private static readonly Dictionary<string, int> SeverityOrder = new()
    {
        { Incident.CriticalText, 1 },
        { Incident.MediumText, 2 },
        { Incident.LowText, 3 },
    };

    private static readonly Dictionary<string, int> PriorityOrder = new()
    {
        { Ticket.HighText, 1 },
        { Ticket.MediumText, 2 },
        { Ticket.LowText, 3 },
    };

    private static readonly Dictionary<string, int> StatusOrder = new()
    {
        { Incident.InProgressText, 1 },
        { Incident.OpenText, 2 },
        { Incident.ClosedText, 3 },
    };

    public static List<IncidentViewModel> GetPriorityIncidents(IList<Data.Incident> incidents)
    {
        return GetPriorityItems(
            incidents,
            incident => incident.Status != Incident.ClosedText,
            MapIncidentsToViewModel,
            CompareIncidents);
    }

    public static List<TicketViewModel> GetPriorityTickets(IList<Data.Ticket> tickets, bool excludeMarkedForReview = false)
    {
        return GetPriorityItems(
            tickets,
            ticket => ticket.Status != Incident.ClosedText && (!excludeMarkedForReview || !ticket.MarkForReview),
            MapTicketsToViewModel,
            CompareTickets);
    }

    public static List<IncidentViewModel> MapIncidentsToViewModels(IEnumerable<Data.Incident> incidents)
    {
        return incidents.Select(MapIncidentsToViewModel).ToList();
    }

    public static List<TicketViewModel> MapTicketsToViewModel(IEnumerable<Data.Ticket> tickets)
    {
        return tickets.Select(MapTicketsToViewModel).ToList();
    }

    private static List<TViewModel> GetPriorityItems<TData, TViewModel>(
        IList<TData> items,
        Func<TData, bool> isNotClosed,
        Func<TData, TViewModel> mapper,
        Comparison<TViewModel> comparer,
        int maxItems = 5)
    {
        PriorityQueue<TViewModel> priorityQueue = new(comparer);

        foreach (var item in items)
        {
            if (!isNotClosed(item))
            {
                continue;
            }

            priorityQueue.Enqueue(mapper(item));
        }

        List<TViewModel> result = new();
        while (priorityQueue.Count > 0 && result.Count < maxItems)
        {
            result.Add(priorityQueue.Dequeue());
        }

        return result;
    }

    private static int CompareIncidents(IncidentViewModel x, IncidentViewModel y)
    {
        return CompareItems(
            x.Severity!,
            y.Severity!,
            SeverityOrder,
            x.Status!,
            y.Status!,
            x.CreatedOn,
            y.CreatedOn);
    }

    private static int CompareTickets(TicketViewModel x, TicketViewModel y)
    {
        if (x.MarkedForReview && !y.MarkedForReview)
        {
            return 1;
        }

        if (!x.MarkedForReview && y.MarkedForReview)
        {
            return -1;
        }

        return CompareItems(
            x.Priority!,
            y.Priority!,
            PriorityOrder,
            x.Status!,
            y.Status!,
            x.CreatedOn,
            y.CreatedOn);
    }

    private static int CompareItems(
        string xSeverityOrPriority,
        string ySeverityOrPriority,
        Dictionary<string, int> orderDictionary,
        string xStatus,
        string yStatus,
        DateTime? xCreatedOn,
        DateTime? yCreatedOn)
    {
        int severityComparison = orderDictionary.GetValueOrDefault(xSeverityOrPriority, int.MaxValue)
            .CompareTo(orderDictionary.GetValueOrDefault(ySeverityOrPriority, int.MaxValue));

        if (severityComparison != 0)
        {
            return severityComparison;
        }

        int statusComparison = StatusOrder.GetValueOrDefault(xStatus, int.MaxValue)
            .CompareTo(StatusOrder.GetValueOrDefault(yStatus, int.MaxValue));

        if (statusComparison != 0)
        {
            return statusComparison;
        }

        return (yCreatedOn ?? DateTime.MinValue).CompareTo(xCreatedOn ?? DateTime.MinValue);
    }

    private static IncidentViewModel MapIncidentsToViewModel(Data.Incident incident)
    {
        return new IncidentViewModel()
        {
            Id = incident.Id,
            Title = incident.Title,
            ProjectName = incident.Project!.Name,
            Severity = incident.Severity,
            Status = incident.Status,
            CreatedOn = incident.CreatedOn,
            UpdatedOn = incident.UpdatedOn,
        };
    }

    private static TicketViewModel MapTicketsToViewModel(Data.Ticket ticket)
    {
        return new TicketViewModel()
        {
            Id = ticket.Id,
            Title = ticket.Title,
            ProjectName = ticket.Project!.Name,
            IncidentName = ticket.Incident!.Title,
            Priority = ticket.Priority,
            Status = ticket.Status,
            MarkedForReview = ticket.MarkForReview,
            CreatedOn = ticket.CreatedOn,
            UpdatedOn = ticket.UpdatedOn,
        };
    }
}