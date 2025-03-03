using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using TicketTrail.Services.Common.Contracts;
using TicketTrail.Services.Common.Models;

namespace TicketTrail.Presentation.Tests;

public class EmailsIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory webApplicationFactory;

    public EmailsIntegrationTests(CustomWebApplicationFactory webApplicationFactory)
    {
        this.webApplicationFactory = webApplicationFactory;
    }

    [Fact]
    public async Task SendEmailAsync_OnCorrectModelAndStrategy_ShouldExecuteTheFlow()
    {
        using var scope = this.webApplicationFactory.Services.CreateScope();
        var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();
        var testEmailService = emailService as TestEmailService;
        
        var model = new EmailModel
        {
            Email = "test@test.com",
            Subject = "Test Subject",
            Body = "Test Message"
        };
        
        var result = await emailService.SendEmailAsync(model);

        result.Succeeded.Should().BeTrue();
        testEmailService.ReceivedEmails.Should().HaveCount(1);
        
        var receivedEmailModel = testEmailService.ReceivedEmails.First();
        receivedEmailModel.Should().BeEquivalentTo(model);
    }
}