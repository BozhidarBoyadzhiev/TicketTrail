using System.ComponentModel.DataAnnotations;

namespace TicketTrail.Presentation.Models;

public class ProjectsViewModel
{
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
}