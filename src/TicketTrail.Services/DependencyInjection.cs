using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TicketTrail.Services.Common;
using TicketTrail.Services.Identity;
using TicketTrail.Services.Profile;
using TicketTrail.Services.Profile.Contract;

namespace TicketTrail.Services;
public static class DependencyInjection
{
    public static IServiceCollection AddServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddCommonServices(configuration);
        services.AddIdentityServices();

        services.AddScoped<IProfileService, ProfileService>();

        return services;
    }
}