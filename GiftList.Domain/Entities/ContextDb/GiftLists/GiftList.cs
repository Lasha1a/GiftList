using GiftList.Domain.Common.Entities;
using GiftList.Domain.Entities.ContextDb.GiftLists.Enums;

namespace GiftList.Domain.Entities.ContextDb.GiftLists;

public class GiftList : AuditableEntity
{
    public Guid OwnerId { get; private set; }          // the User who owns this list
    public Guid? GroupId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public EventType EventType { get; private set; }
    public ListType ListType { get; private set; }
    public DateOnly? EventDate { get; private set; }
    public GiftListStatus Status { get; private set; } = GiftListStatus.Active;

    public GiftList() { }

    public GiftList(
        Guid ownerId,
        string title,
        EventType eventType,
        ListType listType,
        DateOnly? eventDate)
    {
        OwnerId = ownerId;
        Title = title;
        EventType = eventType;
        ListType = listType;
        EventDate = eventDate;
    }

    public void UpdateDetails(
        string? title,
        EventType? eventType,
        DateOnly? eventDate,
        string modifiedBy,
        string? ipAddress)
    {
        Title = title ?? Title;
        EventType = eventType ?? EventType;
        EventDate = eventDate ?? EventDate;

        SetModificationTracking(modifiedBy, ipAddress);
    }

    // "an individual can convert their list into a group at any time"
    public void ConvertToGroup(string modifiedBy, string? ipAddress)
    {
        if (ListType == ListType.Group) return;

        ListType = ListType.Group;
        SetModificationTracking(modifiedBy, ipAddress);
    }

    public void Archive(string modifiedBy, string? ipAddress)
    {
        Status = GiftListStatus.Archived;
        SetModificationTracking(modifiedBy, ipAddress);
    }

    public void Reactivate(string modifiedBy, string? ipAddress)
    {
        Status = GiftListStatus.Active;
        SetModificationTracking(modifiedBy, ipAddress);
    }
    
    public void ShareToGroup(Guid groupId, string modifiedBy, string? ipAddress)
    {
        GroupId = groupId;
        SetModificationTracking(modifiedBy, ipAddress);
    }

    public void RemoveFromGroup(string modifiedBy, string? ipAddress)
    {
        GroupId = null;
        SetModificationTracking(modifiedBy, ipAddress);
    }
}