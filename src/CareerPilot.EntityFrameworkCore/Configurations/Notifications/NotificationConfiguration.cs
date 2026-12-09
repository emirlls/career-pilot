using CareerPilot.Constants;
using CareerPilot.Entities.Notifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace CareerPilot.Configurations.Notifications;

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable(CareerPilotDbProperties.DbTablePrefix + DatabaseConstants.Tables.Notifications, CareerPilotDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(n => n.Kind).HasConversion<string>().HasMaxLength(NotificationConstants.KindMaxLength).IsRequired();
        builder.Property(n => n.Subject).HasMaxLength(NotificationConstants.SubjectMaxLength);
        builder.Property(n => n.FailureCode).HasMaxLength(NotificationConstants.FailureCodeMaxLength);
        builder.Ignore(n => n.IsRead);

        builder.HasIndex(n => new { n.UserId, n.CreationTime });
        builder.HasIndex(n => n.CreationTime);
    }
}
