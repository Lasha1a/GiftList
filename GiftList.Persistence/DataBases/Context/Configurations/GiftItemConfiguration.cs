using GiftList.Persistence.DataBases.BaseConfigurations;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GiftList.Persistence.DataBases.Context.Configurations;

public class GiftItemConfiguration : AuditableEntityTypeConfiguration<GiftItem>
{
    public override void Configure(EntityTypeBuilder<GiftItem> builder)
    {
        base.Configure(builder);
        builder.ToTable(nameof(GiftItem));
        
        builder.Property<uint>("xmin")
            .HasColumnName("xmin")
            .HasColumnType("xid")
            .ValueGeneratedOnAddOrUpdate()
            .IsConcurrencyToken();

        builder.Property(g => g.GiftListId).IsRequired();
        builder.Property(g => g.ProductId);
        builder.Property(g => g.Name).IsRequired().HasMaxLength(200);
        builder.Property(g => g.ImageUrl).HasMaxLength(500);
        builder.Property(g => g.Price).HasColumnType("numeric(18,2)");
        builder.Property(g => g.VendorName).HasMaxLength(150);
        builder.Property(g => g.Quantity).IsRequired();
        builder.Property(g => g.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(g => g.ProductUrl).HasMaxLength(1000);
        builder.Property(g => g.IsMostWanted).IsRequired();

        builder.HasIndex(g => g.GiftListId);
        builder.HasIndex(g => g.ProductId);
    }
}