using System.Threading.Tasks;
using Essentials.Results;
using TicketTrail.Services.Common.Models;

namespace TicketTrail.Services.Common.Contracts;

public interface IEmailService
{
    /// <summary>
    ///
    /// </summary>
    /// <param name="model"></param>
    /// <returns>A <see cref="Task{TResult}"/> representing the result of the asynchronous operation.</returns>
    Task<StandardResult> SendEmailAsync(EmailModel model);
}