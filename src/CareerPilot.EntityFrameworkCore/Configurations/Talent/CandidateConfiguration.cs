using CareerPilot.Constants;
using CareerPilot.Entities.Talent;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace CareerPilot.Configurations.Talent;

public class CandidateConfiguration : IEntityTypeConfiguration<Candidate>
{
    public void Configure(EntityTypeBuilder<Candidate> builder)
    {
        builder.ToTable(CareerPilotDbProperties.DbTablePrefix + DatabaseConstants.Tables.Candidates, CareerPilotDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(c => c.FullName).IsRequired().HasMaxLength(TalentConstants.FullNameMaxLength);
        builder.Property(c => c.Email).HasMaxLength(TalentConstants.EmailMaxLength);
        builder.Property(c => c.Phone).HasMaxLength(TalentConstants.PhoneMaxLength);
        builder.Property(c => c.Location).HasMaxLength(TalentConstants.LocationMaxLength);
        builder.Property(c => c.Headline).HasMaxLength(TalentConstants.HeadlineMaxLength);
        builder.Property(c => c.Source).HasConversion<string>().HasMaxLength(TalentConstants.StatusMaxLength).IsRequired();
        builder.Property(c => c.SourceDetail).HasMaxLength(TalentConstants.SourceDetailMaxLength);
        builder.Property(c => c.TagsJson).IsRequired().HasMaxLength(TalentConstants.TagsJsonMaxLength);
        builder.Property(c => c.Status).HasConversion<string>().HasMaxLength(TalentConstants.StatusMaxLength).IsRequired();

        builder.HasIndex(c => new { c.TenantId, c.Status, c.LastModificationTime });
        builder.HasIndex(c => new { c.TenantId, c.Email });
        builder.HasIndex(c => new { c.TenantId, c.ApplicantUserId });
    }
}
