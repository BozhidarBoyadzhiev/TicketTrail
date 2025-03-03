using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using FluentAssertions;

namespace TicketTrail.Presentation.Tests;

public class AuthenticationIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory webApplicationFactory;

    public AuthenticationIntegrationTests(CustomWebApplicationFactory webApplicationFactory)
    {
        this.webApplicationFactory = webApplicationFactory;
    }
    
    [Fact]
    public async Task Login_OnGet_ShouldReturnHomePage()
    {
        var client = webApplicationFactory.CreateClient();
        
        var response = await client.GetAsync("/login");
        response.EnsureSuccessStatusCode();
        
        var htmlContent = await response.Content.ReadAsStringAsync();
        
        var tokenMatch = Regex.Match(htmlContent, @"<input\s+name=""__RequestVerificationToken""\s+type=""hidden""\s+value=""([^""]+)""\s*/>");
        var token = tokenMatch.Groups[1].Value;
        
        var loginData = new Dictionary<string, string>
        {
            { "Email", "admin@admin.com" },
            { "Password", "Admin123!" },
            { "RememberMe", "true" },
            { "__RequestVerificationToken", token }
        };

        var content = new FormUrlEncodedContent(loginData);

        var postResponse = await client.PostAsync("/login", content);

        postResponse.EnsureSuccessStatusCode();
        postResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        postResponse.RequestMessage.RequestUri.ToString().Should().Contain("/");
    }    
    
    [Fact]
    public async Task Login_InvalidCredentials_ShouldReturnLoginPage()
    {
        var client = webApplicationFactory.CreateClient();
        
        var response = await client.GetAsync("/login");
        response.EnsureSuccessStatusCode();
        
        var htmlContent = await response.Content.ReadAsStringAsync();
        
        var tokenMatch = Regex.Match(htmlContent, @"<input\s+name=""__RequestVerificationToken""\s+type=""hidden""\s+value=""([^""]+)""\s*/>");
        var token = tokenMatch.Groups[1].Value;
        
        var loginData = new Dictionary<string, string>
        {
            { "Email", "test@test.com" },
            { "Password", "Test123!" },
            { "RememberMe", "true" },
            { "__RequestVerificationToken", token }
        };

        var content = new FormUrlEncodedContent(loginData);

        var postResponse = await client.PostAsync("/login", content);

        postResponse.EnsureSuccessStatusCode();
        postResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        postResponse.RequestMessage.RequestUri.ToString().Should().Contain("/login");
    }
}