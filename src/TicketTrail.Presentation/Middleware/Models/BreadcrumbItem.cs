namespace TicketTrail.Presentation.Middleware.Models;

public class BreadcrumbItem
{
    public string Url { get; set; } = string.Empty;
    public string DisplayText { get; set; } = string.Empty;
}