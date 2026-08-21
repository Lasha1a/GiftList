using GiftList.Persistence.DataBases.BaseConfigurations;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GiftList.Persistence.DataBases.Context.Configurations;

public class GroupConfiguration : AuditableEntityTypeConfiguration<Group>
{
    public override void Configure(EntityTypeBuilder<Group> builder)
    {
        base.Configure(builder);
        builder.ToTable("Group");

        builder.Property(g => g.OwnerId).IsRequired();
        builder.Property(g => g.Name).IsRequired().HasMaxLength(150);
        builder.Property(g => g.JoinCode).IsRequired().HasMaxLength(20);
        builder.Property(g => g.IsJoinCodeActive).IsRequired();

        builder.HasIndex(g => g.JoinCode).IsUnique();
        builder.HasIndex(g => g.OwnerId);
    }
}