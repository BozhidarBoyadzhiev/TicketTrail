using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Moq;
using TicketTrail.Data;

namespace TicketTrail.Services.Tests;

public static class TestHelpers
{
    public static EntityContext CreateDbContext()
    {
        var dbContextOptions = new DbContextOptionsBuilder<EntityContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .EnableSensitiveDataLogging();
        
        return new EntityContext(dbContextOptions.Options);
    }
    
    public static Data.Incident TestIncidentModel()
    {
        return new Data.Incident
        {
            ProjectId = 1,
            Title = "Initial Title",
            Description = "Initial Description",
            Severity = "Критичен",
            Status = "Отворен",
            CreatedBy = "admin@admin.com",
            CreatedOn = DateTime.Now,
            RootCause = "Initial Root Cause",
            Data = "Initial Data",
        };
    }

    public static Data.Incident TestNonExistentIncidentModel()
    {
        return new Data.Incident
        {
            Id = 999,
            Title = "Test",
            Severity = "Test Severity",
            Status = "Test Status",
        };
    }
    
    public static Data.Incident TestIncidentModelWithTickets()
    {
        return new Data.Incident
        {
            Id = 999,
            Title = "Test Title",
            Severity = "Test Severity",
            Status = "Test Status",
            Tickets = new List<Data.Ticket>()
            {
                new Data.Ticket()
                {
                    Title = "Test Ticket Title1",
                    Priority = "Test Ticket Priority1",
                    Status = "Test Ticket Status1",
                },
                new Data.Ticket()
                {
                    Title = "Test Ticket Title2",
                    Priority = "Test Ticket Priority2",
                    Status = "Test Ticket Status2",
                },
            }
        };
    }
    
    public static Mock<UserManager<TUser>> MockUserManager<TUser>() where TUser : class
    {
        var store = new Mock<IUserStore<TUser>>();
        var userManager = new Mock<UserManager<TUser>>(
            store.Object,
            null!,
            null!,
            null!,
            null!,
            null!,
            null!,
            null!,
            null!);

        userManager.Setup(x => x.DeleteAsync(It.IsAny<TUser>()))
            .ReturnsAsync(IdentityResult.Success);

        return userManager;
    }
}