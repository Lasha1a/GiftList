using GiftList.Persistence.DataBases.BaseConfigurations;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GiftList.Persistence.DataBases.Context.Configurations;

public class VendorConfiguration : AuditableEntityTypeConfiguration<Vendor>
{
    public override void Configure(EntityTypeBuilder<Vendor> builder)
    {
        base.Configure(builder);
        builder.ToTable(nameof(Vendor));

        builder.Property(v => v.DisplayName).IsRequired().HasMaxLength(150);
        builder.Property(v => v.Email).IsRequired().HasMaxLength(256);
        builder.Property(v => v.Username).IsRequired().HasMaxLength(256);
        builder.Property(v => v.Phone).HasMaxLength(30);
        builder.Property(v => v.PasswordHash).IsRequired();
        builder.Property(v => v.PasswordSalt).IsRequired();
        builder.Property(v => v.VendorType).HasConversion<string>().HasMaxLength(20);
        builder.Property(v => v.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(v => v.LogoUrl).HasMaxLength(500);

        builder.HasIndex(v => v.Email).IsUnique();
        builder.HasIndex(v => v.Username).IsUnique();
    }
}