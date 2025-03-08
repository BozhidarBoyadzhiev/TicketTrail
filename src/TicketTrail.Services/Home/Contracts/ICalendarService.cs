using System.Collections.Generic;
using System.Threading.Tasks;
using TicketTrail.Data;
using TicketTrail.Services.Home.Models;

namespace TicketTrail.Services.Home.Contracts;

public interface ICalendarService
{
    Task<List<ImportantDateModel>> GetImportantDatesAsync(ApplicationUser user);
}