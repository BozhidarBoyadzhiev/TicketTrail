namespace TicketTrail.Presentation.Models;

public class TicketAttachmentViewModel
{
    public long Id { get; set; }
    public string FileName { get; set; } = null!;
    public string FilePath { get; set; } = null!;
    public string ContentType { get; set; } = null!;
}