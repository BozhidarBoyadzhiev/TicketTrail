using System;
using System.Threading.Tasks;
using TicketTrail.Services.Common.Models.Filtering;
using TicketTrail.Services.Documents.Models;

namespace TicketTrail.Services.Documents.Contracts;

public interface IPDFGeneratorService
{
    Task<PDFModel> GenerateReport(ReportGenerationOptionsModel model, Guid userId);
    Task<PDFModel> GenerateProjectPdf(ReportFilterModel filter = null!);
    Task<PDFModel> GenerateIncidentsPdf(ReportFilterModel filter = null!);
    Task<PDFModel> GenerateTicketsPdf(ReportFilterModel filter = null!);
    Task<PDFModel> GenerateTicketsByStatusPdf(ReportFilterModel filter = null!);
    Task<PDFModel> GenerateIncidentsBySeverityPdf(ReportFilterModel filter = null!);
    Task<PDFModel> GenerateMonthlyTrendsPdf(ReportFilterModel filter = null!);
}