using GiftList.Domain.Common.Entities;

namespace GiftList.Domain.Entities.ContextDb.Groups;

public class Group : AuditableEntity
{
    public Guid OwnerId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string JoinCode { get; private set; } = string.Empty;
    public bool IsJoinCodeActive { get; private set; } = true;

    public Group() { }

    public Group(Guid ownerId, string name, string joinCode)
    {
        OwnerId = ownerId;
        Name = name;
        JoinCode = joinCode;
    }

    public void UpdateName(string name, string modifiedBy, string? ipAddress)
    {
        Name = name;
        SetModificationTracking(modifiedBy, ipAddress);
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