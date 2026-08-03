using GiftList.Persistence.DataBases.BaseConfigurations;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GiftList.Persistence.DataBases.Context.Configurations;

public class ProductCategoryConfiguration : AuditableEntityTypeConfiguration<ProductCategory>
{
    public override void Configure(EntityTypeBuilder<ProductCategory> builder)
    {
        base.Configure(builder);
        builder.ToTable(nameof(ProductCategory));

        builder.Property(pc => pc.ProductId).IsRequired();
        builder.Property(pc => pc.CategoryId).IsRequired();

        builder.HasIndex(pc => new { pc.ProductId, pc.CategoryId }).IsUnique();
    }
}