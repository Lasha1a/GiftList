using GiftList.Persistence.DataBases.BaseConfigurations;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GiftList.Persistence.DataBases.Context.Configurations;

public class GroupMemberConfiguration : AuditableEntityTypeConfiguration<GroupMember>
{
    public override void Configure(EntityTypeBuilder<GroupMember> builder)
    {
        base.Configure(builder);
        builder.ToTable(nameof(GroupMember));

        builder.Property(m => m.GroupId).IsRequired();
        builder.Property(m => m.UserId).IsRequired();
        builder.Property(m => m.Role).HasConversion<string>().HasMaxLength(20);
        builder.Property(m => m.IsPrimary).IsRequired();

        builder.HasIndex(m => new { m.GroupId, m.UserId }).IsUnique();
    }
}