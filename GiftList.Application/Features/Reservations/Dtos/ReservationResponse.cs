namespace GiftList.Application.Features.Reservations.Dtos;

public sealed record ReservationResponse(
    Guid Id,
    Guid GiftItemId,
    Guid? UserId,
    Guid? GuestId,
    int Quantity,
    string Status,
    DateTimeOffset CreatedAt);