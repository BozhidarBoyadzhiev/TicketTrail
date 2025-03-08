using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicketTrail.Presentation.Filters;
using TicketTrail.Presentation.Models;
using TicketTrail.Services.AuditLog.Contracts;
using TicketTrail.Services.Common.Models.Pagination;

namespace TicketTrail.Presentation.Controllers;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public class AuditLogController : Controller
{
    private readonly IAuditLogService auditLogService;

    public AuditLogController(IAuditLogService auditLogService)
    {
        this.auditLogService = auditLogService;
    }

    [Breadcrumb("AuditLog")]
    [HttpGet("/audit-log")]
    public async Task<IActionResult> Read([FromQuery] PaginationModel paginationParams)
    {
        var pagedResult = await this.auditLogService.GetPagedLogsAsync(paginationParams);
        if (pagedResult.Items == null)
        {
            return this.NotFound();
        }

        var viewModel = new AuditLogViewModel
        {
            Logs = pagedResult.Items,
            CurrentPage = pagedResult.CurrentPage,
            TotalPages = pagedResult.TotalPages,
            ActionName = this.ControllerContext.RouteData.Values["action"]!.ToString(),
        };

        return this.View(viewModel);
    }
}