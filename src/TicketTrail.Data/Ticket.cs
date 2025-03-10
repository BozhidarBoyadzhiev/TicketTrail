using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TicketTrail.Data;

public class Ticket : AuditableEntity
{
    public required string? Title { get; set; }
    public string? Description { get; set; }
    public string? Status { get; set; }
    public string? Priority { get; set; }
    public ICollection<ApplicationUser> AssignedUsers { get; set; } = new HashSet<ApplicationUser>();
    public ICollection<TicketAttachment> Attachments { get; set; } = new HashSet<TicketAttachment>();
    public DateTime DueTo { get; set; }
    public long ProjectId { get; set; }
    public bool MarkForReview { get; set; }
    public string? MarkedForReviewBy { get; set; }
    public bool NotifiedAboutDeadline { get; set; }
    public Project? Project { get; set; }
    public long? IncidentId { get; set; }
    public Incident? Incident { get; set; }
    public ICollection<Comment> Comments { get; set; } = new HashSet<Comment>();
    internal class Configuration : IEntityTypeConfiguration<Ticket>
    {
        public void Configure(EntityTypeBuilder<Ticket> builder)
        {
            builder.Property(x => x.Title)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Description)
                .HasMaxLength(2000);

            builder.Property(x => x.Status)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.Priority)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.MarkedForReviewBy)
                .HasMaxLength(100);

            builder.HasOne(x => x.Project)
                .WithMany(x => x.Tickets)
                .HasForeignKey(x => x.ProjectId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Incident)
                .WithMany(x => x.Tickets)
                .HasForeignKey(x => x.IncidentId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasMany(x => x.AssignedUsers)
                .WithMany(x => x.Tickets)
                .UsingEntity(j => j.ToTable("TicketUsers"));
        }
    }
}