using System;

namespace TicketTrail.Presentation.Models;

public class CommentViewModel
{
    public string? Content { get; set; }
    public long? TicketId { get; set; }
    public DateTime? CreatedOn { get; set; }
    public string? CreatedBy { get; set; }
}