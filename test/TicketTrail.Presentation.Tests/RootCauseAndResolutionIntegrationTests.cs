using System.Net;
using System.Threading.Tasks;
using FluentAssertions;

namespace TicketTrail.Presentation.Tests;

public class RootCauseAndResolutionIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory webApplicationFactory;

    public RootCauseAndResolutionIntegrationTests(CustomWebApplicationFactory webApplicationFactory)
    {
        this.webApplicationFactory = webApplicationFactory;
    }

    [Fact]
    public async Task RootCause_OnProperInput_ShouldCreateSuccessfully()
    {
        // Arrange
        var client = await TestHelpers.CreateAuthenticatedClientAsync(webApplicationFactory);
        var incidentToken = await TestHelpers.GetAntiForgeryTokenAsync(client, "/login");

        var incidentData = TestHelpers.CreateIncidentFormData(incidentToken);

        // Act
        var result = await client.PostAsync("projects/1/incidents/create?projectId=1", incidentData);

        // Assert
        result.EnsureSuccessStatusCode();
        result.Should().NotBeNull();
        result.StatusCode.Should().Be(HttpStatusCode.OK);
        result.RequestMessage.RequestUri.ToString().Should().Contain("projects/1/incidents");
    }

    [Fact]
    public async Task Resolution_OnProperUpdate_ShouldUpdateSuccessfully()
    {
        // Arrange
        var client = await TestHelpers.CreateAuthenticatedClientAsync(webApplicationFactory);
        var incidentToken = await TestHelpers.GetAntiForgeryTokenAsync(client, "/login");
        var incidentId = await TestHelpers.GetExistingIncidentIdAsync(webApplicationFactory);

        var existingIncident = await TestHelpers.GetIncidentAsync(webApplicationFactory, incidentId);
        existingIncident.Resolution = "Test resolution";

        // Act
        var result = await TestHelpers.UpdateIncidentAsync(client, existingIncident, incidentToken);

        // Assert
        result.EnsureSuccessStatusCode();
        result.Should().NotBeNull();
        result.StatusCode.Should().Be(HttpStatusCode.OK);

        var updatedIncident = await TestHelpers.GetIncidentAsync(webApplicationFactory, incidentId);
        updatedIncident.Should().NotBeNull();
        updatedIncident.Resolution.Should().Be(existingIncident.Resolution);
    }

    [Fact]
    public async Task Status_OnResolvedIncident_ShouldUpdateToClosed()
    {
        // Arrange
        var client = await TestHelpers.CreateAuthenticatedClientAsync(webApplicationFactory);
        var incidentToken = await TestHelpers.GetAntiForgeryTokenAsync(client, "/login");
        var incidentId = await TestHelpers.GetExistingIncidentIdAsync(webApplicationFactory);

        var existingIncident = await TestHelpers.GetIncidentAsync(webApplicationFactory, incidentId);
        existingIncident.Status = Common.Incident.InProgressText;
        existingIncident.Resolution = "Test status resolution";

        // Act
        var result = await TestHelpers.UpdateIncidentAsync(client, existingIncident, incidentToken);

        // Assert
        result.EnsureSuccessStatusCode();
        result.Should().NotBeNull();
        result.StatusCode.Should().Be(HttpStatusCode.OK);

        var updatedIncident = await TestHelpers.GetIncidentAsync(webApplicationFactory, incidentId);
        updatedIncident.Should().NotBeNull();
        updatedIncident.Status.Should().Be(Common.Incident.ClosedText);
    }
}