using Microsoft.Extensions.DependencyInjection;
using TicketTrail.Data;

namespace TicketTrail.Services.Identity;

internal static class DependencyInjection
{
    public static IServiceCollection AddIdentityServices(this IServiceCollection services)
    {
        services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
            {
                options.SignIn.RequireConfirmedAccount = true;
                options.SignIn.RequireConfirmedEmail = true;
                options.Password.RequireDigit = true;
            })
            .AddEntityFrameworkStores<EntityContext>();

        return services;
    }
}