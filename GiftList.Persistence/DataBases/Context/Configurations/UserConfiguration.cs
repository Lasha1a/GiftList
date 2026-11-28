using GiftList.Persistence.DataBases.BaseConfigurations;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GiftList.Persistence.DataBases.Context.Configurations;

public class UserConfiguration : AuditableEntityTypeConfiguration<User>
{
    public override void Configure(EntityTypeBuilder<User> builder)
    {
        base.Configure(builder);
        builder.ToTable(nameof(User));

        builder.Property(u => u.FirstName).IsRequired().HasMaxLength(50);
        builder.Property(u => u.LastName).IsRequired().HasMaxLength(50);
        builder.Property(u => u.Email).IsRequired().HasMaxLength(256);
        builder.Property(u => u.Username).IsRequired().HasMaxLength(256);
        builder.Property(u => u.MobileNumber).HasMaxLength(30);
        builder.Property(u => u.PasswordHash).IsRequired();
        builder.Property(u => u.PasswordSalt).IsRequired();
        builder.Property(u => u.Role).HasConversion<string>().HasMaxLength(20);
        builder.Property(u => u.ExternalProvider).HasConversion<string>().HasMaxLength(20);
        builder.Property(u => u.ExternalProviderId).HasMaxLength(256);
        builder.Property(u => u.IsSuspended).IsRequired();
        builder.Property(u => u.SuspendedAt);

        builder.HasIndex(u => u.Email).IsUnique();
        builder.HasIndex(u => u.Username).IsUnique();
        builder.HasIndex(u => new { u.ExternalProvider, u.ExternalProviderId })
            .HasFilter("\"ExternalProvider\" != 'None'");
    }
}