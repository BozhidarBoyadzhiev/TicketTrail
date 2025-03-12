using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Moq;
using TicketTrail.Data;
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

        var userManagerMock = MockUserManager<ApplicationUser>();

        var sub = new ProjectService(
            dbContext,
            Mock.Of<IPaginationService<Data.Project>>(),
            Mock.Of<INotificationService>(),
            userManagerMock.Object);
    
        // Act
        var projectModel = await sub.GetProjectByIdAsync(1);
    
        // Assert
        projectModel.Should().NotBeNull();
        projectModel!.Id.Should().Be(1);
        projectModel.Name.Should().Be(project.Name);
        projectModel.Description.Should().Be(project.Description);
    }
    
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