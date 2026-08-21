using GiftList.Domain.Entities.ContextDb.Notifications;
using GiftList.Persistence.DataBases.BaseConfigurations;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GiftList.Persistence.DataBases.Context.Configurations;

public class NotificationConfiguration : AuditableEntityTypeConfiguration<Notification>
{
    public override void Configure(EntityTypeBuilder<Notification> builder)
    {
        base.Configure(builder);
        builder.ToTable("Notification");

        builder.Property(n => n.RecipientUserId).IsRequired();
        builder.Property(n => n.Type).HasConversion<string>().HasMaxLength(30);
        builder.Property(n => n.Title).IsRequired().HasMaxLength(200);
        builder.Property(n => n.Message).IsRequired().HasMaxLength(1000);
        builder.Property(n => n.ReferenceId);
        builder.Property(n => n.IsRead).IsRequired();
        builder.Property(n => n.ReadAt);

        builder.HasIndex(n => new { n.RecipientUserId, n.IsRead });
    }
}