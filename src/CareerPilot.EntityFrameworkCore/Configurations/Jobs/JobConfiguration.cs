using CareerPilot.Constants;
using CareerPilot.Entities.Jobs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace CareerPilot.Configurations.Jobs;

public class JobConfiguration : IEntityTypeConfiguration<Job>
{
    public void Configure(EntityTypeBuilder<Job> builder)
    {
        builder.ToTable(CareerPilotDbProperties.DbTablePrefix + DatabaseConstants.Tables.Jobs, CareerPilotDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.Ignore(j => j.IsPersonal);
        builder.Property(j => j.Title).IsRequired().HasMaxLength(JobConstants.TitleMaxLength);
        builder.Property(j => j.CompanyName).IsRequired().HasMaxLength(JobConstants.CompanyNameMaxLength);
        builder.Property(j => j.Description).IsRequired().HasColumnType(DatabaseConstants.TextColumnType);
        builder.Property(j => j.RequiredSkillsJson).IsRequired().HasColumnType(DatabaseConstants.TextColumnType);
        builder.Property(j => j.PreferredSkillsJson).IsRequired().HasColumnType(DatabaseConstants.TextColumnType);
        builder.Property(j => j.LanguageRequirementsJson).IsRequired().HasColumnType(DatabaseConstants.TextColumnType);
        builder.Property(j => j.Location).HasMaxLength(JobConstants.LocationMaxLength);
        builder.Property(j => j.SourceUrl).HasMaxLength(JobConstants.SourceUrlMaxLength);
        builder.Property(j => j.Status).HasConversion<string>().HasMaxLength(JobConstants.EnumMaxLength).IsRequired();
        builder.Property(j => j.WorkMode).HasConversion<string>().HasMaxLength(JobConstants.EnumMaxLength).IsRequired();
        builder.Property(j => j.EmploymentType).HasConversion<string>().HasMaxLength(JobConstants.EnumMaxLength).IsRequired();

        builder.HasIndex(j => new { j.TenantId, j.Status, j.CreationTime });
        builder.HasIndex(j => new { j.OwnerUserId, j.CreationTime });
    }
}
