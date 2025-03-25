using System;
using System.Collections.Generic;
using System.Globalization;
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
using TicketTrail.Services.Documents.Helpers;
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

        incidentsQuery = incidentsQuery.ApplyDateRangeFilter(
            reportFilterModel.CreatedAfter,
            reportFilterModel.CreatedBefore,
            i => i.CreatedOn);

        var allIncidents = await incidentsQuery.AsNoTracking().ToListAsync();

        int totalIncidents = allIncidents.Count;
        int resolvedIncidents = allIncidents.Count(i => i.Resolution != null);
        int criticalIncidents = allIncidents.Count(i => i.Severity == TicketTrail.Common.Incident.CriticalText && i.Resolution == null);
        int mediumIncidents = allIncidents.Count(i => i.Severity == TicketTrail.Common.Incident.MediumText && i.Resolution == null);
        int lowIncidents = allIncidents.Count(i => i.Severity == TicketTrail.Common.Incident.LowText && i.Resolution == null);

        IQueryable<Data.Ticket> ticketsQuery = this.dbContext.Tickets
            .Include(t => t.AssignedUsers);

        if (!string.IsNullOrEmpty(reportFilterModel.Status))
        {
            ticketsQuery = ticketsQuery.Where(t => t.Status == reportFilterModel.Status);
        }

        ticketsQuery = ticketsQuery.ApplyDateRangeFilter(
            reportFilterModel.CreatedAfter,
            reportFilterModel.CreatedBefore,
            t => t.CreatedOn);

        var allTickets = await ticketsQuery.AsNoTracking().Include(t => t.Incident).ToListAsync();

        int totalTickets = allTickets.Count;
        int finishedTickets = allTickets.Count(t => t.Status == TicketTrail.Common.Ticket.ClosedText);
        int inProgressTickets = allTickets.Count(t => t.Status == TicketTrail.Common.Ticket.InProgressText && t.DueTo > DateTime.Now);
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
            FinishedTickets = finishedTickets,
            InProgressTickets = inProgressTickets,
            OverdueTickets = overdueTickets,
        };

        model.MonthlyTrends = await this.GetMonthlyTrends();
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

    public async Task<MonthlyTrendModel> GetMonthlyTrends()
    {
        var today = DateTime.Now;
        var endDate = today.AddDays(1);
        var startDate = new DateTime(today.Year, today.Month, 1).AddMonths(-5);

        var monthlyTrends = new MonthlyTrendModel
        {
            Months = new List<string>(),
            NewProjects = new List<int>(),
            NewIncidents = new List<int>(),
            NewTickets = new List<int>(),
        };

        var allProjects = await this.dbContext.Projects
            .Include(p => p.Incidents)
            .Include(p => p.Tickets)
            .Where(p => p.CreatedOn >= startDate && p.CreatedOn < endDate)
            .AsNoTracking()
            .ToListAsync();

        var allIncidents = await this.dbContext.Incidents
            .Where(i => i.CreatedOn >= startDate && i.CreatedOn < endDate)
            .AsNoTracking()
            .ToListAsync();

        var allTickets = await this.dbContext.Tickets
            .Where(t => t.CreatedOn >= startDate && t.CreatedOn < endDate)
            .AsNoTracking()
            .ToListAsync();

        for (int i = 0; i < 6; i++)
        {
            var monthDate = startDate.AddMonths(i);
            var monthStart = new DateTime(monthDate.Year, monthDate.Month, 1);
            var monthEnd = i < 5
                ? monthStart.AddMonths(1)
                : endDate;

            string monthName = monthDate.ToString("MMM", new CultureInfo("bg-BG"));
            monthlyTrends.Months.Add(monthName);

            monthlyTrends.NewProjects.Add(allProjects.Count(p => p.CreatedOn >= monthStart && p.CreatedOn < monthEnd));
            monthlyTrends.NewIncidents.Add(allIncidents.Count(i => i.CreatedOn >= monthStart && i.CreatedOn < monthEnd));
            monthlyTrends.NewTickets.Add(allTickets.Count(t => t.CreatedOn >= monthStart && t.CreatedOn < monthEnd));
        }

        return monthlyTrends;
    }

    private async Task<List<Data.Project>> SystemStatistics(ReportFilterModel reportFilterModel)
    {
        IQueryable<Data.Project> query = this.dbContext.Projects.AsNoTracking().AsSplitQuery()
            .Include(p => p.AssignedProjMaster)
            .Include(p => p.Incidents)
            .ThenInclude(i => i.AssignedUsers)
            .Include(p => p.Tickets).ThenInclude(t => t.Comments)
            .Include(p => p.Tickets).ThenInclude(t => t.AssignedUsers);

        query = query.ApplyFilters(reportFilterModel);

        query = query.ApplySort(reportFilterModel);

        return await query.ToListAsync();
    }

    private async Task<PageResult<ReportsDataModel>> GetReportsData(
        PaginationModel paginationModel,
        GeneratedReportsFilterModel generatedReportsFilterModel)
    {
        IQueryable<GenerateReport> query = this.dbContext.GenerateReports.AsNoTracking()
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
}