using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TicketTrail.Data;

public class AuditLog : Entity
{
    public string? UserEmail { get; set; }
    public string? ActionType { get; set; }
    public string? EntityName { get; set; }
    public string? EntityId { get; set; }
    public DateTime Timestamp { get; set; }
    public string? Changes { get; set; }

    internal class Configuration : IEntityTypeConfiguration<AuditLog>
    {
        public void Configure(EntityTypeBuilder<AuditLog> builder)
        {
            builder.Property(x => x.UserEmail)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.ActionType)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.EntityName)
                .HasMaxLength(100);

            builder.Property(x => x.EntityId)
                .HasMaxLength(450);

            builder.Property(x => x.Timestamp)
                .IsRequired();

            builder.Property(x => x.Changes)
                .HasMaxLength(4000);
        }
    }
}