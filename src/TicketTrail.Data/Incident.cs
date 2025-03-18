using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TicketTrail.Data;

public class Incident : AuditableEntity
{
    public required string Title { get; set; }
    public string? Description { get; set; }
    public string? Data { get; set; }
    public DateTime? ResolvedOn { get; set; }
    public string? Status { get; set; }
    public string? Severity { get; set; }
    public string? RootCause { get; set; }
    public string? Resolution { get; set; }
    public long ProjectId { get; set; }
    public Project? Project { get; set; }
    public ICollection<Ticket> Tickets { get; set; } = new HashSet<Ticket>();
    public ICollection<ApplicationUser> AssignedUsers { get; set; } = new HashSet<ApplicationUser>();

    internal class Configuration : IEntityTypeConfiguration<Incident>
    {
        public void Configure(EntityTypeBuilder<Incident> builder)
        {
            builder.Property(x => x.Title)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Description)
                .HasMaxLength(2000);

            builder.Property(i => i.Data)
                .HasColumnType("text");

            builder.Property(x => x.Status)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.Severity)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.RootCause)
                .HasMaxLength(500);

            builder.Property(x => x.Resolution)
                .HasMaxLength(1000);

            builder.HasOne(x => x.Project)
                .WithMany(x => x.Incidents)
                .HasForeignKey(x => x.ProjectId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.Tickets)
                .WithOne(x => x.Incident)
                .HasForeignKey(x => x.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.AssignedUsers)
                .WithMany(x => x.Incidents)
                .UsingEntity(j => j.ToTable("IncidentUsers"));
        }
    }
}