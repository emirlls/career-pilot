using CareerPilot.Constants;
using CareerPilot.Entities.Applications;
using CareerPilot.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace CareerPilot.Configurations.Applications;

public sealed class JobApplicationConfiguration : IEntityTypeConfiguration<JobApplication>
{
    public void Configure(EntityTypeBuilder<JobApplication> builder)
    {
        builder.ToTable(DatabaseConstants.Tables.JobApplications, CareerPilotDbProperties.DbSchema);
        builder.ConfigureByConvention();
        builder.Property(application => application.Position).IsRequired().HasMaxLength(ApplicationConstants.MaxPositionLength);
        builder.Property(application => application.CompanyName).IsRequired().HasMaxLength(ApplicationConstants.MaxCompanyLength);
        builder.Property(application => application.Source).HasMaxLength(ApplicationConstants.MaxSourceLength);
        builder.Property(application => application.JobUrl).HasMaxLength(ApplicationConstants.MaxUrlLength);
        builder.Property(application => application.Notes).HasMaxLength(ApplicationConstants.MaxNotesLength);
        builder.Property(application => application.Stage).HasConversion<string>().HasMaxLength(20);
        builder.HasIndex(application => new { application.TenantId, application.UserId, application.Stage });
        builder.Navigation(application => application.StageHistory).UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.HasMany(application => application.StageHistory).WithOne()
            .HasForeignKey(history => history.ApplicationId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class ApplicationStageHistoryConfiguration : IEntityTypeConfiguration<ApplicationStageHistory>
{
    public void Configure(EntityTypeBuilder<ApplicationStageHistory> builder)
    {
        builder.ToTable(DatabaseConstants.Tables.ApplicationStageHistories, CareerPilotDbProperties.DbSchema);
        builder.ConfigureByConvention();
        builder.Property(history => history.Stage).HasConversion<string>().HasMaxLength(20);
        builder.Property(history => history.Note).HasMaxLength(ApplicationConstants.MaxNotesLength);
        builder.HasIndex(history => new { history.ApplicationId, history.ChangedAt });
    }
}
