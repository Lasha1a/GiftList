using GiftList.Domain.Common.Entities;
using GiftList.Domain.Entities.ContextDb.Reservations.Enums;

namespace GiftList.Domain.Entities.ContextDb.Reservations;

public class Reservation : AuditableEntity
{
    public Guid GiftItemId { get; private set; }
    
    public Guid? UserId { get; private set; }           // registered reserver
    public Guid? GuestId { get; private set; }          // guest reserver

    public int Quantity { get; private set; } = 1;
    public ReservationStatus Status { get; private set; } = ReservationStatus.Reserved;

    // optimistic concurrency guard against double-reservation races
    public uint RowVersion { get; private set; }

    public Reservation() { }

    private Reservation(Guid giftItemId, Guid? userId, Guid? guestId, int quantity)
    {
        GiftItemId = giftItemId;
        UserId = userId;
        GuestId = guestId;
        Quantity = quantity;
    }

    public static Reservation ByUser(Guid giftItemId, Guid userId, int quantity = 1)
        => new(giftItemId, userId, null, quantity);

    public static Reservation ByGuest(Guid giftItemId, Guid guestId, int quantity = 1)
        => new(giftItemId, null, guestId, quantity);

    public void MarkPurchased(string modifiedBy, string? ipAddress)
    {
        Status = ReservationStatus.Purchased;
        SetModificationTracking(modifiedBy, ipAddress);
    }

    public void Cancel(string modifiedBy, string? ipAddress)
    {
        Status = ReservationStatus.Cancelled;
        SetModificationTracking(modifiedBy, ipAddress);
    }

    // used when a guest reservation is merged into a newly-registered account 
    public void ReassignToUser(Guid userId, string modifiedBy, string? ipAddress)
    {
        UserId = userId;
        GuestId = null;
        SetModificationTracking(modifiedBy, ipAddress);
    }
}