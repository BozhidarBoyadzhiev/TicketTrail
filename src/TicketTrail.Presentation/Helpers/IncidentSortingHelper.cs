using System;
using System.Collections.Generic;
using System.Linq;
using TicketTrail.Common;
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
        return incidents
            .Select(MapToViewModel)
            .Where(t => t.Status != Incident.ClosedText)
            .OrderBy(t => SeverityOrder!.GetValueOrDefault(t.Severity, int.MaxValue))
            .ThenBy(t => StatusOrder!.GetValueOrDefault(t.Status, int.MaxValue))
            .ThenByDescending(t => t.CreatedOn)
            .Take(5)
            .ToList();
    }

    public static List<IncidentViewModel> MapIncidentsToViewModels(IEnumerable<Data.Incident> incidents)
    {
        return incidents.Select(MapToViewModel).ToList();
    }

    private static IncidentViewModel MapToViewModel(Data.Incident incidents)
    {
        return new IncidentViewModel()
        {
            Id = incidents.Id,
            Title = incidents.Title,
            ProjectName = incidents.Project!.Name,
            Severity = incidents.Severity,
            Status = incidents.Status,
            CreatedOn = incidents.CreatedOn,
            UpdatedOn = incidents.UpdatedOn,
        };
    }
}