using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Moq;
using TicketTrail.Data;
using TicketTrail.Services.Common.Contracts;
using TicketTrail.Services.Incident.Internals;
using TicketTrail.Services.Notification.Contracts;
using TicketTrail.Services.Project.Internals;
using Xunit;

namespace TicketTrail.Services.Tests.Incident;

public class IncidentServiceTests
{
    [Fact]
    public async Task CreateIncidentAsync_ShouldReturnIncident()
    {
        // Arrange
        var dbContext = TestHelpers.CreateDbContext();

        var project = new Data.Project
        {
            Id = 1,
            Name = "Test Project",
            Description = "Test",
        };
        dbContext.Projects.Add(project);

        // Act
        var incident = new Data.Incident()
        {
            ProjectId = 1,
            Project = project,
            Description = "Test Project",
            Severity = "Критичен",
            Status = "Среден",
            Title = "Test Project",
            CreatedBy = "admin@admin.com",
            CreatedOn = DateTime.Now,
            ResolvedOn = DateTime.Now.AddDays(2),
            Resolution = "test",
            RootCause = "test",
            Data = "Sample data",
        };
        await dbContext.SaveChangesAsync();

        var userManagerMock = MockUserManager<ApplicationUser>();
        var paginationServiceMock = Mock.Of<IPaginationService<Data.Incident>>();
        var notificationServiceMock = Mock.Of<INotificationService>();

        var sub = new IncidentService(
            dbContext,
            paginationServiceMock,
            notificationServiceMock,
            userManagerMock.Object);

        var retrievedIncident = await sub.CreateIncidentAsync(incident);

        // Assert
        Assert.NotNull(retrievedIncident);
        Assert.Equal(1, retrievedIncident.Id);
        Assert.Equal(incident.Title, retrievedIncident.Title);
        Assert.Equal(incident.Description, retrievedIncident.Description);
        Assert.Equal(incident.Severity, retrievedIncident.Severity);
        Assert.Equal(incident.Status, retrievedIncident.Status);
        Assert.Equal(incident.CreatedBy, retrievedIncident.CreatedBy);
        Assert.Equal(incident.CreatedOn, retrievedIncident.CreatedOn);
        Assert.Equal(incident.ResolvedOn, retrievedIncident.ResolvedOn);
        Assert.Equal(incident.Resolution, retrievedIncident.Resolution);
        Assert.Equal(incident.RootCause, retrievedIncident.RootCause);
        Assert.Equal(incident.Data, retrievedIncident.Data);
        Assert.Equal(incident.ProjectId, retrievedIncident.ProjectId);
    }
    
    [Fact]
    public async Task UpdateIncidentAsync_OnExistingIncident_ShouldUpdateAndReturnIncident()
    {
        // Arrange
        var dbContext = TestHelpers.CreateDbContext();

        var project = new Data.Project
        {
            Id = 1,
            Name = "Test Project",
            Description = "Test",
        };
        dbContext.Projects.Add(project);

        var incident = new Data.Incident()
        {
            ProjectId = 1,
            Project = project,
            Title = "Initial Title",
            Description = "Initial Description",
            Severity = "Low",
            Status = "Open",
            CreatedBy = "admin@admin.com",
            CreatedOn = DateTime.Now,
            ResolvedOn = DateTime.Now.AddDays(2),
            Resolution = "Initial Resolution",
            RootCause = "Initial Root Cause",
            Data = "Initial Data",
        };

        dbContext.Incidents.Add(incident);
        await dbContext.SaveChangesAsync();

        var userManagerMock = MockUserManager<ApplicationUser>();
        var paginationServiceMock = Mock.Of<IPaginationService<Data.Incident>>();
        var notificationServiceMock = Mock.Of<INotificationService>();

        var sub = new IncidentService(
            dbContext,
            paginationServiceMock,
            notificationServiceMock,
            userManagerMock.Object);

        // Act
        var updatedIncident = new Data.Incident()
        {
            Id = incident.Id,
            ProjectId = 1,
            Title = "Updated Title",
            Description = "Updated Description",
            Severity = "Critical",
            Status = "Closed",
            Resolution = "Updated Resolution",
            RootCause = "Updated Root Cause",
            Data = "Updated Data",
            UpdatedBy = "editor@admin.com",
            UpdatedOn = DateTime.Now,
            ResolvedOn = DateTime.Now.AddDays(3),
        };

        var result = await sub.UpdateIncidentAsync(updatedIncident);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(updatedIncident.Id, result.Id);
        Assert.Equal(updatedIncident.Title, result.Title);
        Assert.Equal(updatedIncident.Description, result.Description);
        Assert.Equal(updatedIncident.Severity, result.Severity);
        Assert.Equal(updatedIncident.Status, result.Status);
        Assert.Equal(updatedIncident.Resolution, result.Resolution);
        Assert.Equal(updatedIncident.RootCause, result.RootCause);
        Assert.Equal(updatedIncident.Data, result.Data);
        Assert.Equal(updatedIncident.UpdatedBy, result.UpdatedBy);
        Assert.Equal(updatedIncident.UpdatedOn, result.UpdatedOn);
        Assert.Equal(updatedIncident.ResolvedOn, result.ResolvedOn);
    }

    /*[Fact]
    public async Task GetIncidentByIdAsync_OnExistingProject_ShouldReturnIncident()
    {
        var dbContext = TestHelpers.CreateDbContext();

        var project = new Data.Project
        {
            Id = 1,
            Name = "Test Project",
            Description = "Test",
        };
        dbContext.Projects.Add(project);

        var incident = new Data.Incident()
        {
            Id = 1,
            ProjectId = 1,
            Description = "Test Project",
            Severity = "Критичен",
            Status = "Среден",
            Title = "Test Project",
            CreatedBy = "admin@admin.com",
            CreatedOn = DateTime.Now,
            ResolvedOn = DateTime.Now.AddDays(2),
            Resolution = "test",
            RootCause = "test",
            Data = "Sample data",
            Project = project,
            AssignedUsers = new HashSet<ApplicationUser>(),
            Tickets = new HashSet<Data.Ticket>(),
        };

        dbContext.Incidents.Add(incident);
        await dbContext.SaveChangesAsync();

        var userManagerMock = MockUserManager<ApplicationUser>();
        var paginationServiceMock = Mock.Of<IPaginationService<Data.Incident>>();
        var notificationServiceMock = Mock.Of<INotificationService>();

        var sub = new IncidentService(
            dbContext,
            paginationServiceMock,
            notificationServiceMock,
            userManagerMock.Object);

        var retrievedIncident = await sub.GetIncidentByIdAsync(1);

        Assert.NotNull(retrievedIncident);
        Assert.Equal(1, retrievedIncident.Id);
        Assert.Equal(incident.Title, retrievedIncident.Title);
        Assert.Equal(incident.Description, retrievedIncident.Description);
    }*/
    
    private Mock<UserManager<TUser>> MockUserManager<TUser>() where TUser : class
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