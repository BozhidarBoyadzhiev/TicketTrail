using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TicketTrail.Data;
using TicketTrail.Services.Common.Contracts;
using TicketTrail.Services.Common.Extensions;
using TicketTrail.Services.Common.Models.Filtering;
using TicketTrail.Services.Common.Models.Pagination;
using TicketTrail.Services.Documents.Contracts;
using TicketTrail.Services.Documents.Models;

namespace TicketTrail.Services.Documents.Internals;

public class DocumentsService : IDocumentsService
{
    private readonly EntityContext dbContext;
    private readonly IPaginationService<GenerateReport> paginationService;

    public DocumentsService(EntityContext dbContext, IPaginationService<GenerateReport> paginationService)
    {
        this.dbContext = dbContext;
        this.paginationService = paginationService;
    }

    public async Task<SystemStatisticsModel> GetSystemStatistics(PaginationModel paginationModel, ReportFilterModel reportFilterModel, GeneratedReportsFilterModel generatedReportsFilterModel)
    {
        var projects = await this.SystemStatistics(reportFilterModel);
        int totalProjects = projects.Count;

        IQueryable<Data.Incident> incidentsQuery = this.dbContext.Incidents
            .Include(i => i.AssignedUsers)
            .Include(i => i.Tickets);

        if (!string.IsNullOrEmpty(reportFilterModel.Status))
        {
            incidentsQuery = incidentsQuery.Where(i => i.Status == reportFilterModel.Status);
        }

        if (reportFilterModel.CreatedAfter.HasValue && reportFilterModel.CreatedBefore.HasValue)
        {
            incidentsQuery = incidentsQuery.Where(i => i.CreatedOn >= reportFilterModel.CreatedAfter.Value &&
                                                      i.CreatedOn <= reportFilterModel.CreatedBefore.Value);
        }

        var allIncidents = await incidentsQuery.ToListAsync();

        int totalIncidents = allIncidents.Count;
        int resolvedIncidents = allIncidents.Count(i => i.Status == TicketTrail.Common.Incident.ClosedText);
        int criticalIncidents = allIncidents.Count(i => i.Severity == TicketTrail.Common.Incident.CriticalText);
        int mediumIncidents = allIncidents.Count(i => i.Severity == TicketTrail.Common.Incident.MediumText);
        int lowIncidents = allIncidents.Count(i => i.Severity == TicketTrail.Common.Incident.LowText);

        IQueryable<Data.Ticket> ticketsQuery = this.dbContext.Tickets
            .Include(t => t.AssignedUsers);

        if (!string.IsNullOrEmpty(reportFilterModel.Status))
        {
            ticketsQuery = ticketsQuery.Where(t => t.Status == reportFilterModel.Status);
        }

        if (reportFilterModel.CreatedAfter.HasValue && reportFilterModel.CreatedBefore.HasValue)
        {
            ticketsQuery = ticketsQuery.Where(t => t.CreatedOn >= reportFilterModel.CreatedAfter.Value &&
                                                   t.CreatedOn <= reportFilterModel.CreatedBefore.Value);
        }

        var allTickets = await ticketsQuery.ToListAsync();

        int totalTickets = allTickets.Count;
        int openTickets = allTickets.Count(t => t.Status == TicketTrail.Common.Ticket.OpenText || t.Status == TicketTrail.Common.Ticket.InProgressText);
        int closedTickets = allTickets.Count(t => t.Status == TicketTrail.Common.Ticket.ClosedText);
        int overdueTickets = allTickets.Count(t => t.DueTo < DateTime.Now && t.Status != TicketTrail.Common.Ticket.ClosedText);

        var model = new SystemStatisticsModel()
        {
            TotalProjects = totalProjects,
            TotalIncidents = totalIncidents,
            ResolvedIncidents = resolvedIncidents,
            CriticalIncidents = criticalIncidents,
            MediumIncidents = mediumIncidents,
            LowIncidents = lowIncidents,
            TotalTickets = totalTickets,
            OpenTickets = openTickets,
            ClosedTickets = closedTickets,
            OverdueTickets = overdueTickets,
        };

        model.MonthlyTrends = await this.GetMonthlyTrends(reportFilterModel);
        model.ReportData = await this.GetReportsData(paginationModel, generatedReportsFilterModel);

        return model;
    }

    public async Task<Data.GenerateReport?> GetReportById(long reportId)
    {
        return await this.dbContext.GenerateReports.FirstOrDefaultAsync(r => r.Id == reportId);
    }

    public async Task DeleteReportAsync(long ticketId)
    {
        var attachments = this.dbContext.GenerateReports.Where(r => r.Id == ticketId).ToList();
        foreach (var attachment in attachments)
        {
            if (File.Exists(attachment.FilePath))
            {
                File.Delete(attachment.FilePath);
            }
        }

        this.dbContext.GenerateReports.RemoveRange(attachments);
        await this.dbContext.SaveChangesAsync();
    }

    private async Task<List<Data.Project>> SystemStatistics(ReportFilterModel reportFilterModel)
    {
        IQueryable<Data.Project> query = this.dbContext.Projects
            .Include(p => p.AssignedProjMaster)
            .Include(p => p.Incidents)
            .ThenInclude(i => i.AssignedUsers)
            .Include(p => p.Tickets).ThenInclude(t => t.Comments)
            .Include(p => p.Tickets).ThenInclude(t => t.AssignedUsers);

        query = query.ApplyFilters(reportFilterModel);

        query = query.ApplySort(reportFilterModel);

        return await query.ToListAsync();
    }

    private async Task<PageResult<ReportsDataModel>> GetReportsData(PaginationModel paginationModel, GeneratedReportsFilterModel generatedReportsFilterModel)
    {
        IQueryable<GenerateReport> query = this.dbContext.GenerateReports
            .ApplyBasicFilters(generatedReportsFilterModel)
            .ApplySort(generatedReportsFilterModel);

        var pagedResult = await this.paginationService.GetPagedAsync(query, paginationModel);

        var mappedItems = pagedResult.Items!.Select(r => new ReportsDataModel
        {
            Id = r.Id,
            ReportName = r.ReportName,
            CreatedOn = r.CreatedOn,
            DateRangeAfter = r.DateRangeAfter,
            DateRangeBefore = r.DateRangeBefore,
            FilePath = r.FilePath,
        }).ToList();

        return new PageResult<ReportsDataModel>
        {
            Items = mappedItems,
            TotalItems = pagedResult.TotalItems,
            TotalPages = pagedResult.TotalPages,
            CurrentPage = pagedResult.CurrentPage,
            PageSize = pagedResult.PageSize,
        };
    }

    private double CalculatePercentageChange(int oldValue, int newValue)
    {
        if (oldValue == 0)
        {
            return newValue > 0 ? 100 : 0;
        }

        return Math.Round(((double)(newValue - oldValue) / oldValue) * 100, 1);
    }

    private async Task<MonthlyTrendModel> GetMonthlyTrends(ReportFilterModel reportFilterModel)
    {
        var endDate = reportFilterModel.CreatedBefore ?? DateTime.Now;
        var startDate = endDate.AddMonths(-5);

        var monthlyTrends = new MonthlyTrendModel();
        monthlyTrends.Months = new List<string>();
        monthlyTrends.NewProjects = new List<int>();
        monthlyTrends.NewIncidents = new List<int>();
        monthlyTrends.NewTickets = new List<int>();

        for (var date = startDate; date <= endDate; date = date.AddMonths(1))
        {
            var monthStart = new DateTime(date.Year, date.Month, 1);
            var monthEnd = monthStart.AddMonths(1).AddDays(-1);

            var monthFilter = new ReportFilterModel
            {
                CreatedAfter = monthStart,
                CreatedBefore = monthEnd,
            };

            var monthData = await this.SystemStatistics(monthFilter);

            monthlyTrends.Months.Add(date.ToString("MMM"));

            monthlyTrends.NewProjects.Add(monthData.Count(p => p.CreatedOn >= monthStart && p.CreatedOn <= monthEnd));
            monthlyTrends.NewIncidents.Add(monthData.SelectMany(p => p.Incidents).Count(i => i.CreatedOn >= monthStart && i.CreatedOn <= monthEnd));
            monthlyTrends.NewTickets.Add(monthData.SelectMany(p => p.Tickets).Count(t => t.CreatedOn >= monthStart && t.CreatedOn <= monthEnd));
        }

        return monthlyTrends;
    }
}