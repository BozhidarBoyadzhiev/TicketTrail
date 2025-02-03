using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TicketTrail.Data;

namespace TicketTrail.Presentation.Models;

public class TicketViewModel
{
    public long Id { get; set; }
    public int ProjectId { get; set; }

    [Required(
        ErrorMessageResourceType = typeof(Common.Ticket),
        ErrorMessageResourceName = "TicketTitleRequiredErrorMessage")]
    [StringLength(
        100,
        ErrorMessageResourceType = typeof(Common.Ticket),
        ErrorMessageResourceName = "TicketTitleStringLengthErrorMessage",
        MinimumLength = 3)]
    public string? Title { get; set; }

    [Required(
        ErrorMessageResourceType = typeof(Common.Ticket),
        ErrorMessageResourceName = "DescriptionRequiredErrorMessage")]
    [StringLength(
        500,
        ErrorMessageResourceType = typeof(Common.Ticket),
        ErrorMessageResourceName = "DescriptionStringLengthErrorMessage")]
    public string? Description { get; set; }

    [Required(
        ErrorMessageResourceType = typeof(Common.Ticket),
        ErrorMessageResourceName = "StatusRequiredErrorMessage")]
    public string? Status { get; set; }

    [Required(
        ErrorMessageResourceType = typeof(Common.Ticket),
        ErrorMessageResourceName = "PriorityRequiredErrorMessage")]
    public string? Priority { get; set; }

    [Required(
        ErrorMessageResourceType = typeof(Common.Ticket),
        ErrorMessageResourceName = "DueToRequiredErrorMessage")]
    public DateTime? DueTo { get; set; }
    public DateTime? CreatedOn { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public string? UpdatedBy { get; set; }
    public string? ProjectName { get; set; }

    public string? Content { get; set; }
    public long? TicketId { get; set; }
    public ICollection<CommentViewModel> Comments { get; set; } = new HashSet<CommentViewModel>();

    public int CommentsPageNumber { get; set; }
    public int CommentsPageSize { get; set; }
    public int CommentsTotalCount { get; set; }
    public int CommentsTotalPages { get; set; }
}