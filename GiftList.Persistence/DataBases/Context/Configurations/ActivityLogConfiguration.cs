using GiftList.Persistence.DataBases.BaseConfigurations;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GiftList.Persistence.DataBases.Context.Configurations;

public class ActivityLogConfiguration : AuditableEntityTypeConfiguration<ActivityLog>
{
    public override void Configure(EntityTypeBuilder<ActivityLog> builder)
    {
        base.Configure(builder);
        builder.ToTable(nameof(ActivityLog));

        builder.Property(a => a.UserId);
        builder.Property(a => a.GuestId);
        builder.Property(a => a.StaffUserId);
        builder.Property(a => a.EntityType).IsRequired();
        builder.Property(a => a.EntityId).IsRequired();
        builder.Property(a => a.Action).IsRequired().HasMaxLength(100);
        builder.Property(a => a.Payload).HasColumnType("jsonb");

        builder.HasIndex(a => new { a.Action, a.CreatedAt });
    }
}