using TicketTrail.Services.Documents.Models;

namespace TicketTrail.Services.Documents.Contracts;

public interface IDocumentsService
{
    SystemStatisticsModel GetSystemStatistics();
}