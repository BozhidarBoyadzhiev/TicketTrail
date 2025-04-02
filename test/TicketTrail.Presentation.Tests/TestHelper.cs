using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TicketTrail.Data;
using TicketTrail.Services.Incident.Contracts;

namespace TicketTrail.Presentation.Tests;

public static class TestHelpers
{
        public static class TestHelper
    {
        public static async Task<HttpClient> CreateAuthenticatedClientAsync(CustomWebApplicationFactory factory)
        {
            await factory.EnsureDatabaseInitializedAsync();
            
            var client = factory.CreateClient();
            var loginToken = await GetAntiForgeryTokenAsync(client, "/login");
            await PerformLoginAsync(client, loginToken);
            return client;
        }

        public static async Task<string> GetAntiForgeryTokenAsync(HttpClient client, string url)
        {
            var response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var htmlContent = await response.Content.ReadAsStringAsync();
            var tokenMatch = Regex.Match(htmlContent, @"<input\s+name=""__RequestVerificationToken""\s+type=""hidden""\s+value=""([^""]+)""\s*/>");
            return tokenMatch.Success ? tokenMatch.Groups[1].Value : string.Empty;
        }

        public static async Task PerformLoginAsync(HttpClient client, string token)
        {
            var login = new Dictionary<string, string>
            {
                { "Email", "admin@admin.com" },
                { "Password", "Admin123!" },
                { "RememberMe", "true" },
                { "__RequestVerificationToken", token }
            };

            var loginData = new FormUrlEncodedContent(login);
            var loginResponse = await client.PostAsync("/login", loginData);
            loginResponse.EnsureSuccessStatusCode();
        }

        public static FormUrlEncodedContent CreateIncidentFormData(string token)
        {
            var incident = new Dictionary<string, string>
            {
                { "Title", "Test Incident" },
                { "Description", "Comprehensive incident description" },
                { "Status", "Отворен" },
                { "Severity", "Критичен" },
                { "RootCause", "Infrastructure cloud service disruption" },
                { "__RequestVerificationToken", token }
            };

            return new FormUrlEncodedContent(incident);
        }

        public static async Task<Data.Incident> GetIncidentAsync(CustomWebApplicationFactory factory, long incidentId)
        {
            var incidentService = factory.Services.GetRequiredService<IIncidentService>();
            return await incidentService.GetIncidentByIdAsync(incidentId);
        }

        public static async Task<HttpResponseMessage> UpdateIncidentAsync(HttpClient client, Incident existingIncident, string token)
        {
            var resolutionUpdateData = ExistingIncident(existingIncident, token);
            return await client.PostAsync($"projects/1/incidents/{existingIncident.Id}/update", resolutionUpdateData);
        }

        public static FormUrlEncodedContent ExistingIncident(Data.Incident existingIncident, string token)
        {
            var incident = new Dictionary<string, string>
            {
                { "Id", existingIncident.Id.ToString() },
                { "ProjectId", existingIncident.ProjectId.ToString() },
                { "Title", existingIncident.Title },
                { "Description", existingIncident.Description! },
                { "Status", existingIncident.Status! },
                { "Severity", existingIncident.Severity! },
                { "RootCause", existingIncident.RootCause! },
                { "Resolution", existingIncident.Resolution! },
                { "__RequestVerificationToken", token }
            };

            return new FormUrlEncodedContent(incident);
        }
        
        public static async Task<long> GetExistingIncidentIdAsync(CustomWebApplicationFactory factory)
        {
            using var scope = factory.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<EntityContext>();

            var existingIncidentId = await dbContext.Incidents
                .Select(i => i.Id)
                .FirstOrDefaultAsync();

            if (existingIncidentId == 0)
            {
                throw new InvalidOperationException("No existing incidents found in the database.");
            }

            return existingIncidentId;
        }
    }
}