namespace TicketTrail.Services.Common.Options;

public class EmailOptions
{
    public required bool Enabled { get; set; }
    public required string SmtpHost { get; set; }

    public required int SmtpPort { get; set; }

    public required bool EnableSsl { get; set; }

    public required string SenderEmail { get; set; }

    public required string SenderPassword { get; set; }
}