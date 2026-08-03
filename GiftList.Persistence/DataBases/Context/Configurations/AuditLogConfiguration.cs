using GiftList.Persistence.DataBases.BaseConfigurations;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GiftList.Persistence.DataBases.Context.Configurations;

public class AuditLogConfiguration : AuditableEntityTypeConfiguration<AuditLog>
{
    public override void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        base.Configure(builder);
        builder.ToTable(nameof(AuditLog));

        builder.Property(a => a.StaffUserId).IsRequired();
        builder.Property(a => a.EntityType).IsRequired();
        builder.Property(a => a.EntityId).IsRequired();
        builder.Property(a => a.Action).IsRequired().HasMaxLength(100);
        builder.Property(a => a.Payload).HasColumnType("jsonb");

        builder.HasIndex(a => new { a.Action, a.CreatedAt });
    }
}