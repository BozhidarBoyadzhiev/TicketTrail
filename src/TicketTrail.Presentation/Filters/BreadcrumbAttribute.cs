using System;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using TicketTrail.Services.Common.Contracts;

namespace TicketTrail.Presentation.Filters;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class BreadcrumbAttribute : ActionFilterAttribute
{
    private readonly string displayText;
    public BreadcrumbAttribute(string displayText)
    {
        this.displayText = displayText;
    }

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var breadcrumbService = context.HttpContext.RequestServices.GetRequiredService<IBreadcrumbService>();

        var url = context.HttpContext.Request.Path.Value ?? "/";
        var queryString = context.HttpContext.Request.QueryString.ToString();
        var fullUrl = $"{url}{queryString}";

        breadcrumbService.AddBreadcrumb(fullUrl, this.displayText);

        base.OnActionExecuting(context);
    }
}