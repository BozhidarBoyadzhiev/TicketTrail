using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TicketTrail.Data;

public class Project : AuditableEntity
{
    public required string? Name { get; set; }
    public string? Description { get; set; }
    public ICollection<ApplicationUser> AssignedProjMaster { get; set; } = new HashSet<ApplicationUser>();
    public ICollection<Incident> Incidents { get; set; } = new HashSet<Incident>();
    public ICollection<Ticket> Tickets { get; set; } = new HashSet<Ticket>();
    internal class Configuration : IEntityTypeConfiguration<Project>
    {
        public void Configure(EntityTypeBuilder<Project> builder)
        {
            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.Description)
                .HasMaxLength(500);

            builder.HasMany(x => x.Incidents)
                .WithOne(x => x.Project)
                .HasForeignKey(x => x.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.Tickets)
                .WithOne(x => x.Project)
                .HasForeignKey(x => x.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.AssignedProjMaster)
                .WithMany(x => x.Projects)
                .UsingEntity(j => j.ToTable("ProjectUsers"));
        }
    }
}