using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using Essentials.Results;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TicketTrail.Services.Common.Contracts;
using TicketTrail.Services.Common.Models;
using TicketTrail.Services.Common.Options;

namespace TicketTrail.Services.Common.Internals;

internal class EmailService : IEmailService
{
    private readonly IOptions<EmailOptions> optionsAccessor;
    private readonly ILogger<EmailService> logger;

    public EmailService(
        IOptions<EmailOptions> optionsAccessor,
        ILogger<EmailService> logger)
    {
        this.optionsAccessor = optionsAccessor;
        this.logger = logger;
    }
    
    public async Task<StandardResult> SendEmailAsync(EmailModel model)
    {
        try
        {
            var options = this.optionsAccessor.Value;
            using var client = new SmtpClient(options.SmtpHost, options.SmtpPort);
            client.Credentials = new NetworkCredential(options.senderEmail, options.senderPassword);
            client.EnableSsl = options.EnableSSL;

            var mailMessage = new MailMessage
            {
                From = new MailAddress(options.senderEmail),
                Subject = model.Subject,
                Body = model.Body,
                IsBodyHtml = false
            };
        
            mailMessage.To.Add(model.Email);
        
            await client.SendMailAsync(mailMessage);
        
            return StandardResult.SuccessfulResult();
        }
        catch (Exception e)
        {
            var message = "An error occured while sending email";
            
            this.logger.LogError(e, message);
            return StandardResult.UnsuccessfulResult(message);
        }
    }
}