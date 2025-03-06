using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using TicketTrail.Services.Common.Models;

namespace TicketTrail.Services.Common.Contracts;

public interface IBreadcrumbService
{
    void AddBreadcrumb(string url, string displayText);
    void ClearBreadcrumbs();
    List<BreadcrumbModel> GetBreadcrumbs();
}