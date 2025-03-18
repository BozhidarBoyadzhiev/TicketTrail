using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace TicketTrail.Presentation.Models;

public class IncidentViewModel
{
    public long Id { get; set; }

    [Required(
        ErrorMessageResourceType = typeof(Common.Incident),
        ErrorMessageResourceName = "TitleRequiredErrorMessage")]
    [StringLength(
        100,
        ErrorMessageResourceType = typeof(Common.Incident),
        ErrorMessageResourceName = "TitleStringLengthErrorMessage",
        MinimumLength = 3)]
    public string? Title { get; set; }

    [Required(
        ErrorMessageResourceType = typeof(Common.Project),
        ErrorMessageResourceName = "DescriptionRequiredErrorMessage")]
    [StringLength(
        500,
        ErrorMessageResourceType = typeof(Common.Project),
        ErrorMessageResourceName = "DescriptionStringLengthErrorMessage")]
    public string? Description { get; set; }
    public string? Data { get; set; }
    public DateTime? ResolvedOn { get; set; }
    public string? Status { get; set; }
    public string? Severity { get; set; }
    [Required(
        ErrorMessageResourceType = typeof(Common.Incident),
        ErrorMessageResourceName = "RootCauseRequiredErrorMessage")]
    public string? RootCause { get; set; }
    public string? Resolution { get; set; }
    public long ProjectId { get; set; }
    public DateTime? CreatedOn { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public string? UpdatedBy { get; set; }
    public int UnFinishedTicketCount { get; set; }
    public int TicketCount { get; set; }
    public string? ProjectName { get; set; }
    public PaginationViewModel? Pagination { get; set; }
    public List<string>? AssignedUserEmails { get; set; }
    public List<SelectListItem> AvailableUsers { get; set; } = new();
    public ICollection<TicketViewModel> Tickets { get; set; } = new HashSet<TicketViewModel>();
    public ICollection<ProjectUpdateInfoViewModel> Updates { get; set; } = new HashSet<ProjectUpdateInfoViewModel>();
}