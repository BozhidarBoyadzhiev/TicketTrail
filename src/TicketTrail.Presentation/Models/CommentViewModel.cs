using System;

namespace TicketTrail.Presentation.Models;

public class CommentViewModel
{
    public long Id { get; set; }

    public string? Content { get; set; }

    public string? UserEmail { get; set; }

    public DateTime? CreatedOn { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public string? UpdatedBy { get; set; }
    public string? TicketId { get; set; }
    public int ProjectId { get; set; }
}