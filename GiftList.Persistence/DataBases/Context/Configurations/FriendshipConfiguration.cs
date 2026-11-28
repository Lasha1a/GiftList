using GiftList.Domain.Entities.ContextDb.Friendships;
using GiftList.Persistence.DataBases.BaseConfigurations;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GiftList.Persistence.DataBases.Context.Configurations;

public class FriendshipConfiguration : AuditableEntityTypeConfiguration<Friendship>
{
    public override void Configure(EntityTypeBuilder<Friendship> builder)
    {
        base.Configure(builder);
        builder.ToTable("Friendship");

        builder.Property(f => f.RequesterId).IsRequired();
        builder.Property(f => f.AddresseeId).IsRequired();
        builder.Property(f => f.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(f => f.RespondedAt);

        builder.HasIndex(f => f.RequesterId);
        builder.HasIndex(f => f.AddresseeId);
        // prevent duplicate requests between the same pair
        builder.HasIndex(f => new { f.RequesterId, f.AddresseeId }).IsUnique();
    }
}