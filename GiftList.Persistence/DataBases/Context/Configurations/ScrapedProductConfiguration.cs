using GiftList.Domain.Entities.ContextDb.AICatalog;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GiftList.Persistence.DataBases.Context.Configurations;

public class ScrapedProductConfiguration : IEntityTypeConfiguration<ScrapedProduct>
{
    public void Configure(EntityTypeBuilder<ScrapedProduct> builder)
    {
        builder.ToTable("products", t => t.ExcludeFromMigrations());

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("id");
        builder.Property(p => p.StoreName).HasColumnName("store_name");
        builder.Property(p => p.ExternalId).HasColumnName("external_id");
        builder.Property(p => p.Name).HasColumnName("name");
        builder.Property(p => p.Description).HasColumnName("description");
        builder.Property(p => p.Category).HasColumnName("category");
        builder.Property(p => p.Price).HasColumnName("price");
        builder.Property(p => p.ImageUrl).HasColumnName("image_url");
        builder.Property(p => p.SourceUrl).HasColumnName("source_url");
        builder.Property(p => p.InStock).HasColumnName("in_stock");
        builder.Property(p => p.StoreId).HasColumnName("store_id");
        builder.Property(p => p.VendorId).HasColumnName("vendor_id");

        builder.Ignore("embedding");   // never touch the vector column
    }
}