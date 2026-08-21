using GiftList.Persistence.DataBases.BaseConfigurations;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GiftList.Persistence.DataBases.Context.Configurations;

public class GiftlistConfiguration : AuditableEntityTypeConfiguration<GiftListEntity>
{
    public override void Configure(EntityTypeBuilder<GiftListEntity> builder)
    {
        base.Configure(builder);
        builder.ToTable("GiftList");

        builder.Property(w => w.OwnerId).IsRequired();
        builder.Property(w => w.GroupId);
        builder.Property(w => w.Title).IsRequired().HasMaxLength(200);
        builder.Property(w => w.EventType).HasConversion<string>().HasMaxLength(30);
        builder.Property(w => w.ListType).HasConversion<string>().HasMaxLength(20);
        builder.Property(w => w.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(w => w.EventDate);

        builder.HasIndex(w => w.OwnerId);
        builder.HasIndex(w => w.GroupId);
    }
}