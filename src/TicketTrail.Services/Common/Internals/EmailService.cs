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
    public EmailService(IOptions<EmailOptions> optionsAccessor)
    {
        this.optionsAccessor = optionsAccessor;
    }

    public async Task<StandardResult> SendEmailAsync(EmailModel model)
    {
        try
        {
            var options = this.optionsAccessor.Value;
            using var client = new SmtpClient(options.SmtpHost, options.SmtpPort);
            client.Credentials = new NetworkCredential(options.SenderEmail, options.SenderPassword);
            client.EnableSsl = options.EnableSsl;

            var mailMessage = new MailMessage
            {
                From = new MailAddress(options.SenderEmail),
                Subject = model.Subject,
                Body = model.Body,
                IsBodyHtml = true,
            };
            mailMessage.To.Add(model.Email);

            if (options.Enabled)
            {
                await client.SendMailAsync(mailMessage);
            }

            return StandardResult.SuccessfulResult();
        }
        catch (Exception)
        {
            var message = "An error occured while sending email";
            return StandardResult.UnsuccessfulResult(message);
        }
    }
}