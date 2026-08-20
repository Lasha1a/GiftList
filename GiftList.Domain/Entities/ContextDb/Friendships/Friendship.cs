using GiftList.Domain.Common.Entities;
using GiftList.Domain.Entities.ContextDb.Friendships.Enums;

namespace GiftList.Domain.Entities.ContextDb.Friendships;

public class Friendship : AuditableEntity
{
    public Guid RequesterId { get; private set; }   // who sent the request
    public Guid AddresseeId { get; private set; }   // who receives it
    public FriendshipStatus Status { get; private set; } = FriendshipStatus.Pending;
    public DateTimeOffset? RespondedAt { get; private set; }

    public Friendship() { }

    public Friendship(Guid requesterId, Guid addresseeId)
    {
        RequesterId = requesterId;
        AddresseeId = addresseeId;
    }

    public void Accept(string modifiedBy, string? ipAddress)
    {
        Status = FriendshipStatus.Accepted;
        RespondedAt = DateTimeOffset.UtcNow;
        SetModificationTracking(modifiedBy, ipAddress);
    }

    public void Reject(string modifiedBy, string? ipAddress)
    {
        Status = FriendshipStatus.Rejected;
        RespondedAt = DateTimeOffset.UtcNow;
        SetModificationTracking(modifiedBy, ipAddress);
    }
}