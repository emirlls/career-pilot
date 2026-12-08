using CareerPilot.Constants;
using CareerPilot.Entities.Interviews;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace CareerPilot.Configurations.Interviews;

public class InterviewQuestionConfiguration : IEntityTypeConfiguration<InterviewQuestion>
{
    public void Configure(EntityTypeBuilder<InterviewQuestion> builder)
    {
        builder.ToTable(CareerPilotDbProperties.DbTablePrefix + DatabaseConstants.Tables.InterviewQuestions, CareerPilotDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(q => q.Text).IsRequired().HasMaxLength(InterviewPracticeConstants.QuestionMaxLength);
        builder.Property(q => q.Category).HasConversion<string>().HasMaxLength(InterviewPracticeConstants.CategoryMaxLength).IsRequired();
        builder.Property(q => q.Answer).HasMaxLength(InterviewPracticeConstants.AnswerMaxLength);
        builder.Property(q => q.FeedbackStatus).HasConversion<string>().HasMaxLength(InterviewPracticeConstants.StatusMaxLength).IsRequired();
        builder.Property(q => q.FeedbackJson).HasMaxLength(InterviewPracticeConstants.FeedbackJsonMaxLength);
        builder.Property(q => q.FeedbackFailureCode).HasMaxLength(InterviewPracticeConstants.FailureCodeMaxLength);

        builder.HasIndex(q => new { q.InterviewPracticeId, q.Order }).IsUnique();
        builder.HasIndex(q => q.FeedbackTaskId);
    }
}
