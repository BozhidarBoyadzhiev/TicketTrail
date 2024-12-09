using System.Threading.Tasks;
using Essentials.Results;
using TicketTrail.Services.Common.Models;

namespace TicketTrail.Services.Common.Contracts;

public interface IEmailService
{
    Task<StandardResult> SendEmailAsync(EmailModel model);
}