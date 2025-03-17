using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using QuestPDF.Infrastructure;
using TicketTrail.Services.AuditLog.Contracts;
using TicketTrail.Services.AuditLog.Internals;
using TicketTrail.Services.Common;
using TicketTrail.Services.Common.Contracts;
using TicketTrail.Services.Common.Internals;
using TicketTrail.Services.Documents.Contracts;
using TicketTrail.Services.Documents.Internals;
using TicketTrail.Services.Home.Contracts;
using TicketTrail.Services.Home.Internals;
using TicketTrail.Services.Identity;
using TicketTrail.Services.Incident.Contracts;
using TicketTrail.Services.Incident.Internals;
using TicketTrail.Services.Notification.Contracts;
using TicketTrail.Services.Notification.Internals;
using TicketTrail.Services.Profile.Contracts;
using TicketTrail.Services.Profile.Internals;
using TicketTrail.Services.Project.Contracts;
using TicketTrail.Services.Project.Internals;
using TicketTrail.Services.Ticket.Contracts;
using TicketTrail.Services.TIcket.Internals;

namespace TicketTrail.Services;
public static class DependencyInjection
{
    public static IServiceCollection AddServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddCommonServices(configuration);
        services.AddIdentityServices();

        QuestPDF.Settings.License = LicenseType.Community;

        services.AddScoped<IPDFGeneratorService, PDFGeneratorService>();
        services.AddScoped<IDocumentsService, DocumentsService>();
        services.AddScoped<ICardsService, CardsService>();
        services.AddScoped<ICalendarService, CalendarService>();
        services.AddScoped<IProfileService, ProfileService>();
        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<IIncidentService, IncidentService>();
        services.AddScoped<ITicketService, TicketService>();
        services.AddScoped<IAuditLogService, AuditLogService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped(typeof(IPaginationService<>), typeof(PaginationService<>));
        return services;
    }
}