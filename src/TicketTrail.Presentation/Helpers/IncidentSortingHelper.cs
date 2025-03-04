using System;
using System.Collections.Generic;
using System.Linq;
using TicketTrail.Common;
using TicketTrail.Presentation.Algorithm;
using TicketTrail.Presentation.Models;

namespace TicketTrail.Presentation.Helpers;

public static class IncidentSortingHelper
{
    private static readonly Dictionary<string, int> SeverityOrder = new()
    {
        { Incident.CriticalText, 1 },
        { Incident.MediumText, 2 },
        { Incident.LowText, 3 },
    };

    private static readonly Dictionary<string, int> StatusOrder = new()
    {
        { Incident.InProgressText, 1 },
        { Incident.OpenText, 2 },
        { Incident.ClosedText, 3 },
    };

    public static List<IncidentViewModel> GetPriorityIncidents(IList<Data.Incident> incidents)
    {
        PriorityQueue<IncidentViewModel> priorityQueue = new(CompareIncidents);

        foreach (var incident in incidents)
        {
            if (incident.Status == Incident.ClosedText)
            {
                continue;
            }

            priorityQueue.Enqueue(MapToViewModel(incident));
        }

        List<IncidentViewModel> result = new();
        while (priorityQueue.Count > 0 && result.Count < 5)
        {
            result.Add(priorityQueue.Dequeue());
        }

        return result;
    }

    public static List<IncidentViewModel> MapIncidentsToViewModels(IEnumerable<Data.Incident> incidents)
    {
        return incidents.Select(MapToViewModel).ToList();
    }

    private static int CompareIncidents(IncidentViewModel x, IncidentViewModel y)
    {
        int severityComparison = SeverityOrder!.GetValueOrDefault(x.Severity, int.MaxValue)
            .CompareTo(SeverityOrder!.GetValueOrDefault(y.Severity, int.MaxValue));

        if (severityComparison != 0)
        {
            return severityComparison;
        }

        int statusComparison = StatusOrder!.GetValueOrDefault(x.Status, int.MaxValue)
            .CompareTo(StatusOrder!.GetValueOrDefault(y.Status, int.MaxValue));

        if (statusComparison != 0)
        {
            return statusComparison;
        }

        return (y.CreatedOn ?? DateTime.MinValue).CompareTo(x.CreatedOn ?? DateTime.MinValue);
    }

    private static IncidentViewModel MapToViewModel(Data.Incident incident)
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
}