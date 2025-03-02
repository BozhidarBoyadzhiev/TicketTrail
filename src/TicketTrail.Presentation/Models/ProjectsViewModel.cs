using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace TicketTrail.Presentation.Models;

public class ProjectsViewModel : PaginationViewModel
{
    public long Id { get; set; }

    [Required(
        ErrorMessageResourceType = typeof(Common.Project),
        ErrorMessageResourceName = "NameRequiredErrorMessage")]
    [StringLength(
        100,
        ErrorMessageResourceType = typeof(Common.Project),
        ErrorMessageResourceName = "NameStringLengthErrorMessage",
        MinimumLength = 3)]
    public string? Name { get; set; }

    [Required(
        ErrorMessageResourceType = typeof(Common.Project),
        ErrorMessageResourceName = "DescriptionRequiredErrorMessage")]
    [StringLength(
        500,
        ErrorMessageResourceType = typeof(Common.Project),
        ErrorMessageResourceName = "DescriptionStringLengthErrorMessage")]
    public string? Description { get; set; }

    public int ProjectId { get; set; }
    public DateTime? CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public string? UpdatedBy { get; set; }
    public int TicketCount { get; set; }
    public int IncidentCount { get; set; }
    public long IncidentId { get; set; }
    public PaginationViewModel? Pagination { get; set; }
    public List<string>? AssignedUserEmails { get; set; }
    public List<SelectListItem> AvailableUsers { get; set; } = new();
    public ICollection<TicketViewModel> Tickets { get; set; } = new HashSet<TicketViewModel>();
    public ICollection<IncidentViewModel> Incidents { get; set; } = new HashSet<IncidentViewModel>();
    public ICollection<ProjectUpdateInfoViewModel> Updates { get; set; } = new HashSet<ProjectUpdateInfoViewModel>();
}