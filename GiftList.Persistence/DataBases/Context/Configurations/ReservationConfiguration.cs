using GiftList.Persistence.DataBases.BaseConfigurations;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GiftList.Persistence.DataBases.Context.Configurations;

public class ReservationConfiguration : AuditableEntityTypeConfiguration<Reservation>
{
    public override void Configure(EntityTypeBuilder<Reservation> builder)
    {
        base.Configure(builder);
        builder.ToTable(nameof(Reservation), t =>
            t.HasCheckConstraint(
                "CK_Reservation_OneActor",
                "(\"UserId\" IS NOT NULL AND \"GuestId\" IS NULL) OR (\"UserId\" IS NULL AND \"GuestId\" IS NOT NULL)"));

        builder.Property(r => r.GiftItemId).IsRequired();
        builder.Property(r => r.UserId);
        builder.Property(r => r.GuestId);
        builder.Property(r => r.Quantity).IsRequired();
        builder.Property(r => r.Status).HasConversion<string>().HasMaxLength(20);

        builder.Property(r => r.RowVersion).IsRowVersion();

        builder.HasIndex(r => r.GiftItemId);
        builder.HasIndex(r => r.UserId);
        builder.HasIndex(r => r.GuestId);
    }
}