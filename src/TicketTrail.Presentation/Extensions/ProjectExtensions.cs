using System;
using System.Collections.Generic;
using System.Linq;
using TicketTrail.Data;
using TicketTrail.Presentation.Models;

namespace TicketTrail.Presentation.Extensions;

public static class ProjectExtensions
{
    public static ProjectsViewModel ToViewModel(this Project project, IEnumerable<Ticket> tickets, PaginationViewModel pagination = null!)
    {
        if (project == null)
        {
            throw new ArgumentNullException(nameof(project));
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
            TicketCount = tickets?.Count() ?? 0,
            Tickets = tickets?.Select(t => new TicketViewModel
            {
                Id = (int)t.Id,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status,
                Priority = t.Priority,
                DueTo = t.DueTo,
                CreatedOn = t.CreatedOn,
                CreatedBy = t.CreatedBy,
                UpdatedOn = t.UpdatedOn,
                UpdatedBy = t.UpdatedBy,
            }).ToList() ?? new List<TicketViewModel>(),
            Pagination = pagination,
        };
    }
}