using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace TicketTrail.Data;

public static class DependencyInjection
{
    public static IServiceCollection AddData(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("No connection string found");
        
        services.AddDbContext<EntityContext>(options =>
            options.UseSqlServer(connectionString));
        
        services.AddDatabaseDeveloperPageExceptionFilter();
        
        return services;
    }
}