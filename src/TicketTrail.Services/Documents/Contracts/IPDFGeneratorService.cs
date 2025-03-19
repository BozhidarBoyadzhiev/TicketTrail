using System;
using System.Threading.Tasks;
using TicketTrail.Services.Documents.Models;

namespace TicketTrail.Services.Documents.Contracts;

public interface IPDFGeneratorService
{
    Task<PDFModel> GenerateReport(ReportGenerationOptionsModel model, Guid userId);
    Task<PDFModel> GenerateProjectPdf();
    Task<PDFModel> GenerateIncidentsPdf();
    Task<PDFModel> GenerateTicketsPdf();
    Task<PDFModel> GenerateTicketsByStatusPdf();
    Task<PDFModel> GenerateIncidentsBySeverityPdf();
    Task<PDFModel> GenerateMonthlyTrendsPdf();
}