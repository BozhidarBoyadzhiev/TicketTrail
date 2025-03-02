    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc.Rendering;

    namespace TicketTrail.Presentation.Models
    {
        public class TicketViewModel
        {
            public long Id { get; set; }
            public long ProjectId { get; set; }
            public long IncidentId { get; set; }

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

            public DateTime? DueTo { get; set; }
            public DateTime? CreatedOn { get; set; }
            public string? CreatedBy { get; set; }
            public DateTime? UpdatedOn { get; set; }
            public string? UpdatedBy { get; set; }
            public string? ProjectName { get; set; }
            public string? IncidentName { get; set; }
            public string? TicketName { get; set; }
            public List<string>? AssignedUserEmails { get; set; }
            public List<SelectListItem> AvailableUsers { get; set; } = new();
            public List<IFormFile>? Attachments { get; set; }
            public List<TicketAttachmentViewModel>? ExistingAttachments { get; set; }
            public List<string>? AttachmentsToDelete { get; set; }
            public string? Content { get; set; }
            public long? TicketId { get; set; }
            public string? Page { get; set; }
            public ICollection<CommentViewModel> Comments { get; set; } = new HashSet<CommentViewModel>();
        }
    }