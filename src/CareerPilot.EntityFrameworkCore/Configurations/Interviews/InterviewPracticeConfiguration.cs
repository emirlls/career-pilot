using CareerPilot.Constants;
using CareerPilot.Entities.Interviews;
using CareerPilot.Entities.Jobs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace CareerPilot.Configurations.Interviews;

public class InterviewPracticeConfiguration : IEntityTypeConfiguration<InterviewPractice>
{
    public void Configure(EntityTypeBuilder<InterviewPractice> builder)
    {
        builder.ToTable(CareerPilotDbProperties.DbTablePrefix + DatabaseConstants.Tables.InterviewPractices, CareerPilotDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(p => p.TargetRole).IsRequired().HasMaxLength(InterviewPracticeConstants.TargetRoleMaxLength);
        builder.Property(p => p.RequirementsJson).IsRequired().HasColumnType(DatabaseConstants.TextColumnType)
            .HasDefaultValue(InterviewPracticeConstants.EmptyRequirementsJson);
        builder.Property(p => p.Language).HasConversion<string>().HasMaxLength(InterviewPracticeConstants.LanguageMaxLength).IsRequired();
        builder.Property(p => p.Status).HasConversion<string>().HasMaxLength(InterviewPracticeConstants.StatusMaxLength).IsRequired();
        builder.Property(p => p.FailureCode).HasMaxLength(InterviewPracticeConstants.FailureCodeMaxLength);

        builder.HasMany(p => p.Questions).WithOne().HasForeignKey(q => q.InterviewPracticeId).IsRequired().OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<Job>().WithMany().HasForeignKey(p => p.JobId).OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(p => new { p.UserId, p.CreationTime });
        builder.HasIndex(p => p.QuestionsTaskId).IsUnique();
        builder.HasIndex(p => p.JobId);
    }
}
