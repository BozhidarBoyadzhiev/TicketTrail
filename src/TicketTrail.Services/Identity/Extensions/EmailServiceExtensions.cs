using System.Threading.Tasks;
using Essentials.Results;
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
        return await emailService.SendEmailAsync(
            new EmailModel
            {
                Email = email,
                Subject = TicketTrail.Common.T.ResetPasswordTitle,
                Body = string.Format(TicketTrail.Common.Emails.ResetPassword, token),
            });
    }
}