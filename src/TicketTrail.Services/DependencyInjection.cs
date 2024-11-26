using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TicketTrail.Services.Common;
using TicketTrail.Services.Identity;

namespace TicketTrail.Services;

public static class DependencyInjection
{
    public static IServiceCollection AddServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddCommonServices(configuration);
        services.AddIdentityServices();
        
        return services;
    }
}