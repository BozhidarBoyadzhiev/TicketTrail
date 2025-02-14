using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TicketTrail.Data;
using TicketTrail.Presentation;
using TicketTrail.Services;
using TicketTrail.Services.Identity.Constants;
using TicketTrail.Services.Profile;
using TicketTrail.Services.Profile.Contract;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(
        CookieAuthenticationDefaults.AuthenticationScheme,
        options =>
        {
            options.LoginPath = "/login";
            options.LogoutPath = "/logout";
            options.AccessDeniedPath = "/access-denied";
        });

builder.Services.AddAuthorization(
    options =>
    {
        options.DefaultPolicy = new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .AddAuthenticationSchemes(CookieAuthenticationDefaults.AuthenticationScheme)
            .Build();

        options.AddPolicy(DefaultPolicies.AdminPolicy, policyBuilder =>
        {
            policyBuilder.RequireRole(DefaultRoles.Admin);
        });

        options.AddPolicy(DefaultPolicies.ProjectManagerPolicy, policyBuilder =>
        {
            policyBuilder.RequireRole(DefaultRoles.ProjectManager);
        });

        options.AddPolicy(DefaultPolicies.QaTesterPolicy, policyBuilder =>
        {
            policyBuilder.RequireRole(DefaultRoles.QaTester);
        });

        options.AddPolicy(DefaultPolicies.UserPolicy, policyBuilder =>
        {
            policyBuilder.RequireRole(DefaultRoles.User);
        });
    });

builder.Services.AddHttpContextAccessor();

builder.Services.AddData(builder.Configuration);
builder.Services.AddServices(builder.Configuration);

builder.Services.AddMvc();

var app = builder.Build();

await app.PrepareAsync();

if (app.Environment.IsDevelopment())
{
    // do nothing
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();