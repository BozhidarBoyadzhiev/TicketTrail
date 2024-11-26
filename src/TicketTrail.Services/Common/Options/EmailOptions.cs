namespace TicketTrail.Services.Common.Options;

public class EmailOptions
{
    public required string SmtpHost { get; set; }
    public required int SmtpPort { get; set; }
    public required bool EnableSSL { get; set; }
    public required string senderEmail { get; set; }
    public required string senderPassword { get; set; }
}