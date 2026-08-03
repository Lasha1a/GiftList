using GiftList.Application.Common.Abstractions.Users.Enums;

namespace GiftList.Application.Common.Abstractions.Users;

public interface IUserContext
{
    Guid Id { get; }
    IdentityType Type { get; }
    string? UserName { get; }
    string? Email { get; }
    bool IsAuthenticated { get; }
    string Role { get; }
    string? IpAddress { get; }
}