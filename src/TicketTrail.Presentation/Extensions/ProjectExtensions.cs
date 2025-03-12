using System;
using System.Collections.Generic;
using System.Linq;
using TicketTrail.Data;
using TicketTrail.Presentation.Models;
using Incident = TicketTrail.Common.Incident;

namespace TicketTrail.Presentation.Extensions;

public static class ProjectExtensions
{
    public static ProjectsViewModel ToViewModel(this Project? project, ICollection<Data.Incident> incidents = null!, ICollection<Data.Ticket> tickets = null!, PaginationViewModel pagination = null!)
    {
        if (project is null)
        {
            return new ProjectsViewModel();
        }

        return new ProjectsViewModel
        {
            Id = (int)project.Id,
            Name = project.Name,
            Description = project.Description,
            CreatedAt = project.CreatedOn,
            CreatedBy = project.CreatedBy,
            UpdatedOn = project.UpdatedOn,
            UpdatedBy = project.UpdatedBy,
            IncidentCount = incidents?.Count() ?? 0,
            Incidents = incidents?.Select(t => new IncidentViewModel()
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status,
                Severity = t.Severity,
                ResolvedOn = t.ResolvedOn,
                CreatedOn = t.CreatedOn,
                CreatedBy = t.CreatedBy,
                UpdatedOn = t.UpdatedOn,
                UpdatedBy = t.UpdatedBy,
            }).ToList() ?? new List<IncidentViewModel>(),
            TicketCount = tickets?.Count() ?? 0,
            Tickets = tickets?.Select(t => new TicketViewModel
            {
                Id = (int)t.Id,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status,
                Priority = t.Priority,
                DueTo = t.DueTo,
                MarkedForReview = t.MarkForReview,
                IncidentName = t.Incident!.Title,
                IncidentId = t.Incident.Id,
                CreatedOn = t.CreatedOn,
                CreatedBy = t.CreatedBy,
                UpdatedOn = t.UpdatedOn,
                UpdatedBy = t.UpdatedBy,
            }).ToList() ?? new List<TicketViewModel>(),
            Pagination = pagination,
        };
    }
}