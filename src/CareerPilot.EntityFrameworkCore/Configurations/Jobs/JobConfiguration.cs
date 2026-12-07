using CareerPilot.Constants;
using CareerPilot.Entities.Jobs;
using CareerPilot.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace CareerPilot.Configurations.Jobs;

public sealed class JobConfiguration : IEntityTypeConfiguration<Job>
{
    public void Configure(EntityTypeBuilder<Job> builder)
    {
        builder.ToTable(DatabaseConstants.Tables.Jobs, CareerPilotDbProperties.DbSchema);
        builder.ConfigureByConvention();
        builder.Property(job => job.Title).IsRequired().HasMaxLength(JobConstants.MaxTitleLength);
        builder.Property(job => job.CompanyName).IsRequired().HasMaxLength(JobConstants.MaxCompanyNameLength);
        builder.Property(job => job.Description).IsRequired().HasMaxLength(JobConstants.MaxDescriptionLength);
        builder.Property(job => job.RequiredSkillsJson).IsRequired().HasColumnType("text");
        builder.Property(job => job.PreferredSkillsJson).IsRequired().HasColumnType("text");
        builder.Property(job => job.LanguageRequirementsJson).IsRequired().HasColumnType("text");
        builder.Property(job => job.Location).HasMaxLength(JobConstants.MaxLocationLength);
        builder.Property(job => job.SourceUrl).HasMaxLength(JobConstants.MaxSourceUrlLength);
        builder.Property(job => job.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(job => job.WorkMode).HasConversion<string>().HasMaxLength(20);
        builder.Property(job => job.EmploymentType).HasConversion<string>().HasMaxLength(20);
        builder.HasIndex(job => new { job.TenantId, job.Status, job.CreationTime });
        builder.HasIndex(job => new { job.TenantId, job.OwnerUserId, job.CreationTime });
    }
}
