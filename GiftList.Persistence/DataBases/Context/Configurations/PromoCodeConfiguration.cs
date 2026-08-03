using GiftList.Persistence.DataBases.BaseConfigurations;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GiftList.Persistence.DataBases.Context.Configurations;

public class PromoCodeConfiguration : AuditableEntityTypeConfiguration<PromoCode>
{
    public override void Configure(EntityTypeBuilder<PromoCode> builder)
    {
        base.Configure(builder);
        builder.ToTable(nameof(PromoCode));

        builder.Property(p => p.VendorId).IsRequired();
        builder.Property(p => p.Code).IsRequired().HasMaxLength(50);
        builder.Property(p => p.DiscountType).HasConversion<string>().HasMaxLength(20);
        builder.Property(p => p.DiscountValue).HasColumnType("numeric(18,2)").IsRequired();
        builder.Property(p => p.StartsAt);
        builder.Property(p => p.EndsAt);
        builder.Property(p => p.MaxUses);
        builder.Property(p => p.TimesUsed).IsRequired();
        builder.Property(p => p.IsActive).IsRequired();

        builder.HasIndex(p => new { p.VendorId, p.Code }).IsUnique();
    }
}