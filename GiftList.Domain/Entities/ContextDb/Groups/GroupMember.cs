using GiftList.Domain.Common.Entities;
using GiftList.Domain.Entities.ContextDb.Groups.Enums;

namespace GiftList.Domain.Entities.ContextDb.Groups;

public class GroupMember : AuditableEntity
{
    public Guid GroupId { get; private set; }
    public Guid UserId { get; private set; }
    public GroupMemberRole Role { get; private set; }
    public bool IsPrimary { get; private set; }

    public GroupMember() { }

    public GroupMember(Guid groupId, Guid userId, GroupMemberRole role, bool isPrimary = false)
    {
        GroupId = groupId;
        UserId = userId;
        Role = role;
        IsPrimary = isPrimary;
    }

    public void SetRole(GroupMemberRole role, string modifiedBy, string? ipAddress)
    {
        Role = role;
        SetModificationTracking(modifiedBy, ipAddress);
    }

    public void SetPrimary(bool isPrimary, string modifiedBy, string? ipAddress)
    {
        IsPrimary = isPrimary;
        SetModificationTracking(modifiedBy, ipAddress);
    }
}