using CareerPilot.Constants;
using CareerPilot.Entities.AiTasks;
using CareerPilot.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace CareerPilot.Configurations.AiTasks;

public sealed class AiTaskConfiguration : IEntityTypeConfiguration<AiTask>
{
    public void Configure(EntityTypeBuilder<AiTask> builder)
    {
        builder.ToTable(DatabaseConstants.Tables.AiTasks, CareerPilotDbProperties.DbSchema);
        builder.ConfigureByConvention();
        builder.Property(task => task.UserId).IsRequired();
        builder.Property(task => task.Status).HasConversion<string>().HasMaxLength(24).IsRequired();
        builder.Property(task => task.InputJson).HasColumnType("text").IsRequired();
        builder.Property(task => task.Result).HasColumnType("text");
        builder.Property(task => task.ModelName).HasMaxLength(128);
        builder.Property(task => task.FailureCode).HasMaxLength(128);
        builder.HasIndex(task => new { task.UserId, task.CreationTime });
    }
}
