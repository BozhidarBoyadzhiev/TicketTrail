using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TicketTrail.Data;

public enum NotificationType
{
    NewTicketCreated,
    TicketAssigned,
    TicketStatusChanged,
    NewCommentAdded,
    TicketPriorityUpdated,
    TicketDeadlineApproaching,
    TicketCompleted,
    TicketReopened,
    UpdateTicket,
    NewProjectCreated,
    ProjectUpdated,
    RoleAssignmentChanged,
    TicketReassigned,
    TicketCommentMentioned,
    TicketDeleted,
    NewIncidentCreated,
    IncidentUpdated,
    MarkedForReview,
}

public class Notification : AuditableEntity
{
    public Guid UserId { get; set; }
    public ApplicationUser? User { get; set; }
    public string? Title { get; set; }
    public string? Message { get; set; }
    public NotificationType Type { get; set; }
    public bool IsRead { get; set; }
    public DateTime? ReadOn { get; set; }
    public long? TicketId { get; set; }
    public Ticket? Ticket { get; set; }
    public long? ProjectId { get; set; }
    public Project? Project { get; set; }
    public long? IncidentId { get; set; }
    public Incident? Incident { get; set; }
    public long? CommentId { get; set; }
    public Comment? Comment { get; set; }

    internal class Configuration : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {
            builder.Property(x => x.Title)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Message)
                .IsRequired()
                .HasMaxLength(1000);

            builder.Property(x => x.Type)
                .IsRequired()
                .HasMaxLength(50)
                .HasConversion<string>();

            builder.Property(x => x.IsRead)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(x => x.ReadOn)
                .IsRequired(false);

            builder.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.Ticket)
                .WithMany()
                .HasForeignKey(x => x.TicketId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.Incident)
                .WithMany()
                .HasForeignKey(x => x.IncidentId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.Project)
                .WithMany()
                .HasForeignKey(x => x.ProjectId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.Comment)
                .WithMany()
                .HasForeignKey(x => x.CommentId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(x => new { x.UserId, x.IsRead, x.CreatedOn });
        }
    }
}