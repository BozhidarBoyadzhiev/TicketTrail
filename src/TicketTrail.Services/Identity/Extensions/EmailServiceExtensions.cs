using System;
using System.IO;
using System.Threading.Tasks;
using Karagogov.DevToolkit.Results;
using RazorLight;
using TicketTrail.Common;
using TicketTrail.Services.Common.Contracts;
using TicketTrail.Services.Common.Models;
using TicketTrail.Services.Identity.Extensions.RazorTemplate;

namespace TicketTrail.Services.Identity.Extensions;

public static class EmailServiceExtensions
{
    public static async Task<StandardResult> SendEmailAsync(
        this IEmailService emailService,
        string email,
        string password)
    {
        var razorEngine = new RazorTemplateEngine();

        var body = await razorEngine.RenderTemplateAsync("CreatedAccountEmailTemplate", password);

        return await emailService.SendEmailAsync(
            new EmailModel
            {
                Email = email,
                Subject = @T.CreatedAccountSubject,
                Body = body,
            });
    }

    public static async Task<StandardResult> SendResetPasswordEmailAsync(
        this IEmailService emailService,
        string email,
        string token)
    {
        var razorEngine = new RazorTemplateEngine();

        var resetLink = string.Format(TicketTrail.Common.Emails.ResetPasswordLink, token);

        var body = await razorEngine.RenderTemplateAsync("PasswordResetEmailTemplate", resetLink);

        return await emailService.SendEmailAsync(
            new EmailModel
            {
                Email = email,
                Subject = @T.ResetPasswordTitle,
                Body = body,
            });
    }
}