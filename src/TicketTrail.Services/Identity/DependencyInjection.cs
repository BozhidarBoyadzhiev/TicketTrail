using Microsoft.Extensions.DependencyInjection;
using TicketTrail.Data;

namespace TicketTrail.Services.Identity;

internal static class DependencyInjection
{
    public static void AddIdentityServices(this IServiceCollection services)
    {
        services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
            {
                options.SignIn.RequireConfirmedAccount = true;
            })
            .AddEntityFrameworkStores<EntityContext>();
    }
}