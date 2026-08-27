using GiftList.Domain.Entities.ContextDb.StoredFiles;
using GiftList.Persistence.DataBases.BaseConfigurations;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GiftList.Persistence.DataBases.Context.Configurations;

public class StoredFileConfiguration : AuditableEntityTypeConfiguration<StoredFile>
{
    public override void Configure(EntityTypeBuilder<StoredFile> builder)
    {
        base.Configure(builder);
        builder.ToTable("StoredFile");

        builder.Property(f => f.FileName).IsRequired().HasMaxLength(255);
        builder.Property(f => f.FileSizeBytes).IsRequired();
        builder.Property(f => f.MimeType).IsRequired().HasMaxLength(100);
        builder.Property(f => f.Source).HasConversion<string>().HasMaxLength(30);
        builder.Property(f => f.StorageKey).IsRequired().HasMaxLength(500);
        builder.Property(f => f.UploadedByUserId).IsRequired();

        builder.HasIndex(f => f.UploadedByUserId);
    }
}