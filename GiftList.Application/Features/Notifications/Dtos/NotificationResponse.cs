namespace GiftList.Application.Features.Notifications.Dtos;

public sealed record NotificationResponse(
    Guid Id,
    string Type,
    string Title,
    string Message,
    Guid? ReferenceId,
    bool IsRead,
    DateTimeOffset CreatedAt);