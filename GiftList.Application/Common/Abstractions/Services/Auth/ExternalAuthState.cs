using GiftList.Domain.Entities.ContextDb.Users.Enums;

namespace GiftList.Application.Common.Abstractions.Services.Auth;

public sealed record ExternalAuthState(
    ExternalAuthProvider Provider,
    string ReturnUrl);