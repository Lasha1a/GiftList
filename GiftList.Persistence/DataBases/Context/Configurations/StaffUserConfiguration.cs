using GiftList.Persistence.DataBases.BaseConfigurations;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GiftList.Persistence.DataBases.Context.Configurations;

public class StaffUserConfiguration : AuditableEntityTypeConfiguration<StaffUser>
{
    public override void Configure(EntityTypeBuilder<StaffUser> builder)
    {
        base.Configure(builder);
        builder.ToTable(nameof(StaffUser));

        builder.Property(s => s.FirstName).IsRequired().HasMaxLength(50);
        builder.Property(s => s.LastName).IsRequired().HasMaxLength(50);
        builder.Property(s => s.Email).IsRequired().HasMaxLength(256);
        builder.Property(s => s.Username).IsRequired().HasMaxLength(256);
        builder.Property(s => s.MobileNumber).HasMaxLength(30);
        builder.Property(s => s.PasswordHash).IsRequired();
        builder.Property(s => s.PasswordSalt).IsRequired();
        builder.Property(s => s.Role).HasConversion<string>().HasMaxLength(20);

        builder.HasIndex(s => s.Email).IsUnique();
        builder.HasIndex(s => s.Username).IsUnique();
    }
}