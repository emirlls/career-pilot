using CareerPilot.Constants;
using CareerPilot.Entities.AiTasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace CareerPilot.Configurations.AiTasks;

public class AiTaskConfiguration : IEntityTypeConfiguration<AiTask>
{
    public void Configure(EntityTypeBuilder<AiTask> builder)
    {
        builder.ToTable(CareerPilotDbProperties.DbTablePrefix + DatabaseConstants.Tables.AiTasks, CareerPilotDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(t => t.Status).HasConversion<string>().HasMaxLength(AiTaskConstants.StatusMaxLength).IsRequired();
        builder.Property(t => t.Kind).HasConversion<string>().HasMaxLength(AiTaskConstants.KindMaxLength).IsRequired();
        builder.Property(t => t.InputJson).HasColumnType(DatabaseConstants.TextColumnType).IsRequired();
        builder.Property(t => t.Result).HasColumnType(DatabaseConstants.TextColumnType);
        builder.Property(t => t.ModelName).HasMaxLength(AiTaskConstants.ModelNameMaxLength);
        builder.Property(t => t.FailureCode).HasMaxLength(AiTaskConstants.FailureCodeMaxLength);

        builder.HasIndex(t => new { t.UserId, t.CreationTime });
        builder.HasIndex(t => new { t.Status, t.NextAttemptAt });
        builder.HasIndex(t => t.JobId);
    }
}
