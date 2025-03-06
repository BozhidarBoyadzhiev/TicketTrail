using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TicketTrail.Services.Common.Contracts;
using TicketTrail.Services.Common.Internals;
using TicketTrail.Services.Common.Options;

namespace TicketTrail.Services.Common;

public static class DependencyInjection
{
    public static IServiceCollection AddCommonServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<EmailOptions>(configuration.GetSection("Email"));
        services.Configure<BreadcrumbOption>(configuration.GetSection("Breadcrumb"));
        services.AddScoped<ISearchbarService, SearchbarService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<IBreadcrumbService, BreadcrumbService>();
        return services;
    }
}