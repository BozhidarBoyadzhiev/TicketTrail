using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicketTrail.Presentation.Models;
using TicketTrail.Services.AuditLog.Contracts;

namespace TicketTrail.Presentation.Controllers;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public class AuditLogController : Controller
{
    private const int PageSize = 10;
    private readonly IAuditLogService auditLogService;

    public AuditLogController(IAuditLogService auditLogService)
    {
        this.auditLogService = auditLogService;
    }

    [HttpGet("/audit-log")]
    public async Task<IActionResult> Read(int page = 1)
    {
        var pagedResult = await this.auditLogService.GetPagedLogsAsync(page, PageSize);
        var viewModel = new AuditLogViewModel
        {
            Logs = pagedResult.Items,
            CurrentPage = page,
            TotalPages = pagedResult.TotalPages,
            TotalItems = pagedResult.TotalItems,
        };

        return this.View(viewModel);
    }
}