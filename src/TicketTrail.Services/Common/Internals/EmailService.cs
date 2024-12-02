// <copyright file="EmailService.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace TicketTrail.Services.Common.Internals;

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

internal class EmailService(
    IOptions<EmailOptions> optionsAccessor,
    ILogger<EmailService> logger)
    : IEmailService
{
    /// <inheritdoc/>
    public async Task<StandardResult> SendEmailAsync(EmailModel model)
    {
        try
        {
            var options = optionsAccessor.Value;
            using var client = new SmtpClient(options.SmtpHost, options.SmtpPort);
            client.Credentials = new NetworkCredential(options.SenderEmail, options.SenderPassword);
            client.EnableSsl = options.EnableSsl;

            var mailMessage = new MailMessage
            {
                From = new MailAddress(options.SenderEmail),
                Subject = model.Subject,
                Body = model.Body,
                IsBodyHtml = false,
            };
            mailMessage.To.Add(model.Email);
            await client.SendMailAsync(mailMessage);
            return StandardResult.SuccessfulResult();
        }
        catch (Exception e)
        {
            var message = "An error occured while sending email";
            logger.LogError(e, message);
            return StandardResult.UnsuccessfulResult(message);
        }
    }
}