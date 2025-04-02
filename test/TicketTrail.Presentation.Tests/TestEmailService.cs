using System.Collections.Generic;
using System.Threading.Tasks;
using Karagogov.DevToolkit.Results;
using TicketTrail.Services.Common.Contracts;
using TicketTrail.Services.Common.Models;

namespace TicketTrail.Presentation.Tests;

public class TestEmailService : IEmailService
{
    public List<EmailModel> ReceivedEmails { get; set; } = new();
    
    public Task<StandardResult> SendEmailAsync(EmailModel model)
    {
        this.ReceivedEmails.Add(model);
        return Task.FromResult(StandardResult.SuccessfulResult());
    }
}