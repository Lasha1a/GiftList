namespace GiftList.Application.Features.GiftLists.Dtos;

public sealed record GiftListResponse(
    Guid Id,
    Guid OwnerId,
    string Title,
    string EventType,
    string ListType,
    DateOnly? EventDate,
    string Status);