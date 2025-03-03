using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TicketTrail.Services.Common.Contracts;
using TicketTrail.Services.Notification.Contracts;
using TicketTrail.Services.Project.Internals;
using Xunit;

namespace TicketTrail.Services.Tests.Project;

public class ProjectServiceTests
{
    [Fact]
    public async Task GetProjectByIdAsync_OnExistingProject_ShouldReturnProjectModel()
    {
        var dbContext = TestHelpers.CreateDbContext();

        var project = new Data.Project()
        {
            Id = 1,
            Name = "Test Project",
            Description = "Test Project",
        };

        dbContext.Projects.Add(project);
        
        await dbContext.SaveChangesAsync();

        var sub = new ProjectService(
            dbContext,
            Mock.Of<IPaginationService<Data.Project>>(),
            Mock.Of<INotificationService>());
        
        var projectModel = await sub.GetProjectByIdAsync(1);
        projectModel.Should().NotBeNull();
        projectModel!.Id.Should().Be(1);
        projectModel.Name.Should().Be(project.Name);
        projectModel.Description.Should().Be(project.Description);
    }
}