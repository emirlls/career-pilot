using CareerPilot.Constants;
using CareerPilot.Entities.JobApplications;
using CareerPilot.Entities.Jobs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace CareerPilot.Configurations.JobApplications;

public class JobApplicationConfiguration : IEntityTypeConfiguration<JobApplication>
{
    public void Configure(EntityTypeBuilder<JobApplication> builder)
    {
        builder.ToTable(CareerPilotDbProperties.DbTablePrefix + DatabaseConstants.Tables.JobApplications, CareerPilotDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(a => a.Position).IsRequired().HasMaxLength(JobApplicationConstants.PositionMaxLength);
        builder.Property(a => a.CompanyName).IsRequired().HasMaxLength(JobApplicationConstants.CompanyNameMaxLength);
        builder.Property(a => a.Source).HasMaxLength(JobApplicationConstants.SourceMaxLength);
        builder.Property(a => a.JobUrl).HasMaxLength(JobApplicationConstants.JobUrlMaxLength);
        builder.Property(a => a.Notes).HasMaxLength(JobApplicationConstants.NotesMaxLength);
        builder.Property(a => a.Stage).HasConversion<string>().HasMaxLength(JobApplicationConstants.StageMaxLength).IsRequired();

        builder.HasMany(a => a.StageHistory).WithOne().HasForeignKey(h => h.JobApplicationId).IsRequired().OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<Job>().WithMany().HasForeignKey(a => a.JobId).OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(a => new { a.UserId, a.CreationTime });
    }
}
