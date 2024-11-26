using System.Threading.Tasks;
using TicketTrail.Services.Common.Models;
using Essentials.Results;

namespace TicketTrail.Services.Common.Contracts;

public interface IEmailService
{
    Task<StandardResult> SendEmailAsync(EmailModel model);
}