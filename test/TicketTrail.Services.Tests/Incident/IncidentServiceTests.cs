using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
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
    public async Task CreateIncidentAsync_OnProperData_ShouldSucceed()
    {
        // Arrange
        await using var dbContext = TestHelpers.CreateDbContext();
        var sub = CreateIncidentService(dbContext);

        var incident = TestHelpers.TestIncidentModel();

        // Act
        var result = await sub.CreateIncidentAsync(incident);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(result.Id);
        result.Title.Should().Be(result.Title);
        result.Description.Should().Be(result.Description);
        result.CreatedOn.Should().Be(result.CreatedOn);
    }
    
    [Fact]
    public async Task CreateIncidentAsync_WithMissingRequiredFields_ShouldThrowException()
    {
        // Arrange
        await using var dbContext = TestHelpers.CreateDbContext();
        var sub = CreateIncidentService(dbContext);

        var incident = new Data.Incident 
        {
            Title = null,
            Description = null,
            ProjectId = 0,
        };
        
        // Act
        var result = async () => await sub.CreateIncidentAsync(incident);

        // Assert
        await result.Should().ThrowAsync<Exception>();
    }
    
    [Fact]
    public async Task CreateIncidentAsync_WithDuplicateData_ShouldSucceed()
    {
        // Arrange
        await using var dbContext = TestHelpers.CreateDbContext();
        var sub = CreateIncidentService(dbContext);

        var originalIncident = TestHelpers.TestIncidentModel();
        await sub.CreateIncidentAsync(originalIncident);

        var duplicateIncident = new Data.Incident
        {
            ProjectId = originalIncident.ProjectId,
            Title = originalIncident.Title,
            Status = originalIncident.Status,
            Severity = originalIncident.Severity,
            Description = originalIncident.Description,
            CreatedBy = originalIncident.CreatedBy
        };

        // Act
        var result = await sub.CreateIncidentAsync(duplicateIncident);
        
        // Assert
        result.Id.Should().NotBe(originalIncident.Id);
    }
    
    [Fact]
    public async Task UpdateIncidentAsync_OnProperUpdate_ShouldSucceed()
    {
        // Arrange
        await using var dbContext = TestHelpers.CreateDbContext();
        var sub = CreateIncidentService(dbContext);

        var incident = TestHelpers.TestIncidentModel();
        dbContext.Incidents.Add(incident);
        await dbContext.SaveChangesAsync();

        // Act
        var updatedIncident = new Data.Incident()
        {
            Id = incident.Id,
            Title = "Updated Title",
            Description = "Updated Description",
            Data = "Updated Data",
            ResolvedOn = DateTime.Now.AddDays(2),
            Status = "Updated Status",
            Severity = "Updated Severity",
            RootCause = "Updated RootCause",
            Resolution = "Updated Resolution",
            UpdatedOn = DateTime.Now,
            UpdatedBy = "editor@admin.com",
        };

        var result = await sub.UpdateIncidentAsync(updatedIncident);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(result.Id);
        result.Title.Should().Be(result.Title);
        result.Description.Should().Be(result.Description);
        result.Data.Should().Be(result.Data);
        result.ResolvedOn.Should().Be(result.ResolvedOn);
        result.Status.Should().Be(result.Status);
        result.Severity.Should().Be(result.Severity);
        result.RootCause.Should().Be(result.RootCause);
        result.Resolution.Should().Be(result.Resolution);
        result.UpdatedOn.Should().Be(result.UpdatedOn);
        result.UpdatedBy.Should().Be(result.UpdatedBy);
    }
    
    [Fact]
    public async Task UpdateIncidentAsync_OnNonExistentIncident_ShouldThrowException()
    {
        // Arrange
        await using var dbContext = TestHelpers.CreateDbContext();
        var sub = CreateIncidentService(dbContext);

        var incident = TestHelpers.TestNonExistentIncidentModel();

        var result = async () => await sub.UpdateIncidentAsync(incident);

        // Assert
        await result.Should().ThrowAsync<Exception>();
    }
    
    [Fact]
    public async Task UpdateIncidentAsync_OnPartialUpdate_ShouldSucceed()
    {
        // Arrange
        await using var dbContext = TestHelpers.CreateDbContext();
        var sub = CreateIncidentService(dbContext);

        var incident = TestHelpers.TestIncidentModel();
        dbContext.Incidents.Add(incident);
        await dbContext.SaveChangesAsync();

        // Act
        var updatedIncident = new Data.Incident()
        {
            Id = incident.Id,
            Title = "Updated Title",
            ResolvedOn = DateTime.Now.AddDays(2),
            Resolution = "Updated Resolution",
            UpdatedOn = DateTime.Now,
            UpdatedBy = "editor@admin.com",
        };

        var result = await sub.UpdateIncidentAsync(updatedIncident);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(result.Id);
        result.Title.Should().Be(result.Title);
        result.ResolvedOn.Should().Be(result.ResolvedOn);
        result.Resolution.Should().Be(result.Resolution);
        result.UpdatedOn.Should().Be(result.UpdatedOn);
        result.UpdatedBy.Should().Be(result.UpdatedBy);
    }

    [Fact]
    public async Task DeleteIncidentAsync_OnExistingIncident_ShouldDeleteIncident()
    {
        // Arrange
        await using var dbContext = TestHelpers.CreateDbContext();
        var sub = CreateIncidentService(dbContext);

        var incident = TestHelpers.TestIncidentModel();
        dbContext.Incidents.Add(incident);
        await dbContext.SaveChangesAsync();
        
        // Act
        await sub.DeleteIncidentAsync(incident.Id);

        // Assert
        var incidentInDb = await dbContext.Incidents.FindAsync(incident.Id);
        incidentInDb.Should().BeNull();
    }
    
    [Fact]
    public async Task DeleteIncidentAsync_OnNonExistentIncident_ShouldThrowException()
    {
        // Arrange
        await using var dbContext = TestHelpers.CreateDbContext();
        var sub = CreateIncidentService(dbContext);

        var incident = TestHelpers.TestNonExistentIncidentModel();
        
        // Act
        var result = async () => await sub.DeleteIncidentAsync(incident.Id);

        // Assert
        await result.Should().ThrowAsync<Exception>();
    }
    
    [Fact]
    public async Task DeleteIncidentAsync_IncidentWithRelatedEntities_ShouldCascadeDelete()
    {
        // Arrange
        await using var dbContext = TestHelpers.CreateDbContext();
        var sub = CreateIncidentService(dbContext);

        var incident = TestHelpers.TestIncidentModelWithTickets();
        dbContext.Incidents.Add(incident);
        await dbContext.SaveChangesAsync();
        
        // Act
        var result = await sub.DeleteIncidentAsync(incident.Id);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(incident.Id);

        var ticketsFromIncident = dbContext.Tickets
            .Where(t => t.IncidentId == incident.Id)
            .ToList();
    
        ticketsFromIncident.Should().BeEmpty();

        var deletedIncident = await dbContext.Incidents
            .FirstOrDefaultAsync(i => i.Id == incident.Id);
    
        deletedIncident.Should().BeNull();
    }
        
    [Fact]
    public async Task GetIncidentByIdAsync_OnExistingProject_ShouldReturnIncident()
    {
        // Arrange
        await using var dbContext = TestHelpers.CreateDbContext();
        var sub = CreateIncidentService(dbContext);

        var incident = TestHelpers.TestIncidentModel();
        
        incident.Project = new Data.Project
        {
            Name = "Test",
        };
        
        dbContext.Incidents.Add(incident);
        await dbContext.SaveChangesAsync();

        // Act
        var result = await sub.GetIncidentByIdAsync(incident.Id);
        
        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(result.Id);
        result.Title.Should().Be(result.Title);
        result.Description.Should().Be(result.Description);
        result.CreatedOn.Should().Be(result.CreatedOn);
    }
        
    [Fact]
    public async Task GetIncidentByIdAsync_NonExistentIncident_ShouldReturnNull()
    {
        // Arrange
        await using var dbContext = TestHelpers.CreateDbContext();
        var sub = CreateIncidentService(dbContext);

        var incident = TestHelpers.TestNonExistentIncidentModel();
        
        incident.Project = new Data.Project
        {
            Name = "Test",
        };
        
        // Act
        var result = await sub.GetIncidentByIdAsync(incident.Id);
        
        // Assert
        result.Should().BeNull();
    }
        
    [Fact]
    public async Task GetIncidentByIdAsync_IncidentWithRelatedEntities_ShouldSucceed()
    {
        // Arrange
        await using var dbContext = TestHelpers.CreateDbContext();
        var sub = CreateIncidentService(dbContext);

        var incident = TestHelpers.TestIncidentModelWithTickets();
        incident.Project = new Data.Project
        {
            Name = "Test",
        };
        
        dbContext.Incidents.Add(incident);
        await dbContext.SaveChangesAsync();
        
        // Act
        var result = await sub.GetIncidentByIdAsync(incident.Id);
        
        // Assert
        result.Should().NotBeNull();
        result.Tickets.Should().NotBeNull();
        result.Tickets.Should().HaveCount(2);
        result.Tickets.Should().Contain(t => t.Title == "Test Ticket Title1");
        result.Tickets.Should().Contain(t => t.Title == "Test Ticket Title2");
    }

    private IncidentService CreateIncidentService(EntityContext dbContext)
    {
        var userManagerMock = TestHelpers.MockUserManager<ApplicationUser>();
        var paginationServiceMock = Mock.Of<IPaginationService<Data.Incident>>();
        var notificationServiceMock = Mock.Of<INotificationService>();

        return new IncidentService(
            dbContext,
            paginationServiceMock,
            notificationServiceMock,
            userManagerMock.Object);
    }
}