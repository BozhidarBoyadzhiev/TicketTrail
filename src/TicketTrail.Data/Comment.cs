using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TicketTrail.Data;

public class Comment : AuditableEntity
{
    public string? Content { get; set; }
    public string? UserEmail { get; set; }
    public long TicketId { get; set; }
    public Ticket? Ticket { get; set; }

    internal class Configuration : IEntityTypeConfiguration<Comment>
    {
        public void Configure(EntityTypeBuilder<Comment> builder)
        {
            builder.Property(x => x.Content)
                .IsRequired()
                .HasMaxLength(1000);

            builder.Property(x => x.UserEmail)
                .IsRequired()
                .HasMaxLength(200);

            builder.HasOne(x => x.Ticket)
                .WithMany(x => x.Comments)
                .HasForeignKey(x => x.TicketId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}