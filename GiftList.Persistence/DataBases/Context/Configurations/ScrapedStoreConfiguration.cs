using GiftList.Domain.Entities.ContextDb.AICatalog;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GiftList.Persistence.DataBases.Context.Configurations;

public class ScrapedStoreConfiguration : IEntityTypeConfiguration<ScrapedStore>
{
    public void Configure(EntityTypeBuilder<ScrapedStore> builder)
    {
        builder.ToTable("stores", t => t.ExcludeFromMigrations());   // ← EF reads, never manages

        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).HasColumnName("id");
        builder.Property(s => s.StoreName).HasColumnName("store_name");
        builder.Property(s => s.DisplayName).HasColumnName("display_name");
        builder.Property(s => s.LogoUrl).HasColumnName("logo_url");
        builder.Property(s => s.WebsiteUrl).HasColumnName("website_url");
        builder.Property(s => s.Currency).HasColumnName("currency");
        builder.Property(s => s.IsActive).HasColumnName("is_active");
    }
}