using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TicketTrail.Services.Common.Contracts;

namespace TicketTrail.Presentation.Tests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private bool databaseInitialized = false;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Test");
        base.ConfigureWebHost(builder);

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IEmailService>();
            services.AddScoped<IEmailService, TestEmailService>();
        });
    }

    public async Task EnsureDatabaseInitializedAsync()
    {
        if (!this.databaseInitialized)
        {
            await TestDatabaseInitializer.InitializeAsync(Services);
            this.databaseInitialized = true;
        }
    }
}