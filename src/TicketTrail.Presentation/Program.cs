using System;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TicketTrail.Data;
using TicketTrail.Presentation;
using TicketTrail.Presentation.Middleware;
using TicketTrail.Services;
using TicketTrail.Services.Identity.Constants;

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
builder.Services.AddScoped(x =>
{
    var actionContext = x.GetRequiredService<IActionContextAccessor>().ActionContext;
    var factory = x.GetRequiredService<IUrlHelperFactory>();
    return factory.GetUrlHelper(actionContext!);
});

builder.Services.AddData(builder.Configuration);
builder.Services.AddServices(builder.Configuration);

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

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
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseStaticFiles();

app.UseSession();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.UseMiddleware<NotFoundMiddleware>();

app.MapControllers();

app.Run();

#pragma warning disable SA1502
#pragma warning disable SA1012
#pragma warning disable SA1013
public partial class Program {}
#pragma warning restore SA1013
#pragma warning restore SA1012
#pragma warning restore SA1502
