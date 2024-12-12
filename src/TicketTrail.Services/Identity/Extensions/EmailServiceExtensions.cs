using System;
using System.IO;
using System.Threading.Tasks;
using Essentials.Results;
using RazorLight;
using TicketTrail.Common;
using TicketTrail.Services.Common.Contracts;
using TicketTrail.Services.Common.Models;

namespace TicketTrail.Services.Identity.Extensions;

public static class EmailServiceExtensions
{
    public static async Task<StandardResult> SendResetPasswordEmailAsync(
        this IEmailService emailService,
        string email,
        string token)
    {
        var engine = new RazorLightEngineBuilder()
            .UseFileSystemProject(Path.Combine(Directory.GetCurrentDirectory(), "Templates"))
            .UseMemoryCachingProvider()
            .Build();

        var resetLink = string.Format(TicketTrail.Common.Emails.ResetPasswordLink, token);

        var body = await engine.CompileRenderAsync("EmailTemplate", resetLink);

        return await emailService.SendEmailAsync(
            new EmailModel
            {
                Email = email,
                Subject = @T.ResetPasswordTitle,
                Body = body,
            });
    }
}