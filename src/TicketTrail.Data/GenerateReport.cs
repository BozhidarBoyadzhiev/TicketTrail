using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TicketTrail.Data;

public class GenerateReport : Entity
{
    public string? ReportName { get; set; }

    public DateTime DateRangeAfter { get; set; }
    public DateTime DateRangeBefore { get; set; }

    public bool IncludeProjectSummary { get; set; }
    public bool IncludeIncidentAnalytics { get; set; }
    public bool IncludeTicketMetrics { get; set; }
    public bool IncludeMonthlyTrends { get; set; }
    public bool IncludeUserAssignments { get; set; }
    public bool IncludeResolutionTimes { get; set; }
    public bool IncludePriorityDistribution { get; set; }
    public bool IncludeDeadlineCompliance { get; set; }
    public bool IncludeRootCauseAnalysis { get; set; }
    public bool IncludeDetailedDataTables { get; set; }
    public string? FilePath { get; set; }
    public Guid GeneratedBy { get; set; }
    public ApplicationUser? User { get; set; }
    public DateTime CreatedOn { get; set; }

    internal class Configuration : IEntityTypeConfiguration<GenerateReport>
    {
        public void Configure(EntityTypeBuilder<GenerateReport> builder)
        {
            builder.Property(x => x.ReportName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.DateRangeAfter)
                .IsRequired();

            builder.Property(x => x.DateRangeBefore)
                .IsRequired();

            builder.Property(x => x.IncludeProjectSummary)
                .HasDefaultValue(false);

            builder.Property(x => x.IncludeIncidentAnalytics)
                .HasDefaultValue(false);

            builder.Property(x => x.IncludeTicketMetrics)
                .HasDefaultValue(false);

            builder.Property(x => x.IncludeMonthlyTrends)
                .HasDefaultValue(false);

            builder.Property(x => x.IncludeUserAssignments)
                .HasDefaultValue(false);

            builder.Property(x => x.IncludeResolutionTimes)
                .HasDefaultValue(false);

            builder.Property(x => x.IncludePriorityDistribution)
                .HasDefaultValue(false);

            builder.Property(x => x.IncludeDeadlineCompliance)
                .HasDefaultValue(false);

            builder.Property(x => x.IncludeRootCauseAnalysis)
                .HasDefaultValue(false);

            builder.Property(x => x.IncludeDetailedDataTables)
                .HasDefaultValue(false);

            builder.Property(x => x.FilePath)
                .IsRequired()
                .HasMaxLength(500);

            builder.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.GeneratedBy)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(x => new { x.GeneratedBy, x.CreatedOn });
            builder.HasIndex(x => x.ReportName);
        }
    }
}