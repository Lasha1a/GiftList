using GiftList.Persistence.DataBases.BaseConfigurations;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GiftList.Persistence.DataBases.Context.Configurations;

public class GuestConfiguration : AuditableEntityTypeConfiguration<Guest>
{
    public override void Configure(EntityTypeBuilder<Guest> builder)
    {
        base.Configure(builder);
        builder.ToTable(nameof(Guest));

        builder.Property(g => g.FirstName).IsRequired().HasMaxLength(50);
        builder.Property(g => g.LastName).IsRequired().HasMaxLength(50);
        builder.Property(g => g.Phone).IsRequired().HasMaxLength(30);
        builder.Property(g => g.UserId);

        builder.HasIndex(g => g.Phone);
        builder.HasIndex(g => g.UserId);
    }
}