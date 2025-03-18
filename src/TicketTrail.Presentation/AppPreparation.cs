using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TicketTrail.Data;
using TicketTrail.Services.Identity.Constants;

namespace TicketTrail.Presentation;

public static class AppPreparation
{
    private static readonly Dictionary<string, (string Email, string Password)> DefaultCredentials = new()
    {
        [DefaultRoles.Admin] = (InitialAdminCredentials.AdminEmail, InitialAdminCredentials.AdminPassword),
        [DefaultRoles.ProjectManager] = (InitialProjectManagerCredentials.ProjectManagerEmail, InitialProjectManagerCredentials.ProjectManagerPassword),
        [DefaultRoles.QaTester] = (InitialQaTesterCredentials.QaTesterEmail, InitialQaTesterCredentials.QaTesterPassword),
    };

    public static async Task PrepareAsync(this IApplicationBuilder app)
    {
        try
        {
            using var scope = app.ApplicationServices.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<EntityContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();

            await dbContext.Database.MigrateAsync();

            foreach (var role in DefaultRoles.List)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new ApplicationRole
                    {
                        Name = role,
                    });
                }
            }

            foreach (var (role, (email, password)) in DefaultCredentials)
            {
                if (!await dbContext.Users.AnyAsync(u => u.Email == email))
                {
                    var user = new ApplicationUser
                    {
                        UserName = email,
                        Email = email,
                        EmailConfirmed = true,
                        CreatedOn = DateTime.Now,
                    };

                    var result = await userManager.CreateAsync(user, password);

                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(user, role);
                    }
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
    }
}