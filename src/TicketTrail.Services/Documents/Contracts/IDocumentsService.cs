using System.Threading.Tasks;
using TicketTrail.Services.Common.Models.Filtering;
using TicketTrail.Services.Common.Models.Pagination;
using TicketTrail.Services.Documents.Models;

namespace TicketTrail.Services.Documents.Contracts;

public interface IDocumentsService
{
    Task<SystemStatisticsModel> GetSystemStatistics(PaginationModel paginationModel, ReportFilterModel reportFilterModel, GeneratedReportsFilterModel generatedReportsFilterModel);
    Task<Data.GenerateReport?> GetReportById(long reportId);
    Task DeleteReportAsync(long ticketId);
    Task<MonthlyTrendModel> GetMonthlyTrends();
}