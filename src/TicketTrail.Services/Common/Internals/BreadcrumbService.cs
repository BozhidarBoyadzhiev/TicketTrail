using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using TicketTrail.Common;
using TicketTrail.Services.Common.Contracts;
using TicketTrail.Services.Common.Models;
using TicketTrail.Services.Common.Options;

namespace TicketTrail.Services.Common.Internals;

public class BreadcrumbService : IBreadcrumbService
{
    private readonly IHttpContextAccessor httpContextAccessor;
    private readonly BreadcrumbOption sessionKey;

    public BreadcrumbService(IHttpContextAccessor httpContextAccessor, IOptions<BreadcrumbOption> optionsAccessor)
    {
        this.httpContextAccessor = httpContextAccessor;
        this.sessionKey = optionsAccessor.Value;
    }

    public void AddBreadcrumb(string url, string displayText)
    {
        var session = this.httpContextAccessor.HttpContext?.Session;
        if (session == null)
        {
            return;
        }

        var breadcrumbsJson = session.GetString(this.sessionKey.SessionKey!) ?? "[]";
        var breadcrumbs = JsonConvert.DeserializeObject<List<BreadcrumbModel>>(breadcrumbsJson) ?? new List<BreadcrumbModel>();

        var existingIndex = breadcrumbs.FindIndex(b => b.Url == url);

        if (existingIndex >= 0)
        {
            breadcrumbs = breadcrumbs.Take(existingIndex + 1).ToList();
        }
        else
        {
            var displayTextLocalized = Breadcrumb.ResourceManager.GetString(displayText) ?? displayText;
            breadcrumbs.Add(new BreadcrumbModel { Url = url, DisplayText = displayTextLocalized });

            if (breadcrumbs.Count > 10)
            {
                breadcrumbs.RemoveAt(1);
            }
        }

        session.SetString(this.sessionKey.SessionKey!, JsonConvert.SerializeObject(breadcrumbs));
    }

    public void ClearBreadcrumbs()
    {
        this.httpContextAccessor.HttpContext?.Session.Remove(this.sessionKey.SessionKey!);
    }

    public List<BreadcrumbModel> GetBreadcrumbs()
    {
        var session = this.httpContextAccessor.HttpContext?.Session;
        if (session == null)
        {
            return new List<BreadcrumbModel>();
        }

        var breadcrumbsJson = session.GetString(this.sessionKey.SessionKey!) ?? "[]";
        return JsonConvert.DeserializeObject<List<BreadcrumbModel>>(breadcrumbsJson)
               ?? new List<BreadcrumbModel>();
    }
}