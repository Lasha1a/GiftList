using GiftList.Domain.Common.Entities;

namespace GiftList.Domain.Entities.ContextDb.Groups;

public class Group : AuditableEntity
{
    public Guid GiftListId { get; private set; }        // the list this group is attached to
    public string JoinCode { get; private set; } = string.Empty;
    public bool IsJoinCodeActive { get; private set; } = true;

    public Group() { }

    public Group(Guid giftListId, string joinCode)
    {
        GiftListId = giftListId;
        JoinCode = joinCode;
    }

    public void RegenerateJoinCode(string joinCode, string modifiedBy, string? ipAddress)
    {
        JoinCode = joinCode;
        IsJoinCodeActive = true;
        SetModificationTracking(modifiedBy, ipAddress);
    }

    public void DisableJoinCode(string modifiedBy, string? ipAddress)
    {
        IsJoinCodeActive = false;
        SetModificationTracking(modifiedBy, ipAddress);
    }
}