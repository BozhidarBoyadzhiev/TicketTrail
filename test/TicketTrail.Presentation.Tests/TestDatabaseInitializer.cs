using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TicketTrail.Data;

namespace TicketTrail.Presentation.Tests;

public static class TestDatabaseInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<EntityContext>();

        await dbContext.Database.MigrateAsync();

        await EnsureTestProjectExistsAsync(dbContext);
    }

    private static async Task EnsureTestProjectExistsAsync(EntityContext dbContext)
    {
        var testProject = await dbContext.Projects.FirstOrDefaultAsync(p => p.Id == 1);
        
        if (testProject == null)
        {
            testProject = new Project
            {
                Name = "Test",
                Description = "Test project for integration tests",
                CreatedOn = DateTime.Now,
                CreatedBy = "admin@admin.com",
            };

            dbContext.Projects.Add(testProject);
            await dbContext.SaveChangesAsync();
        }
    }
}