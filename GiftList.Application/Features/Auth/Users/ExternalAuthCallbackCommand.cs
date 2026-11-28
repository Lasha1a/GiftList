using GiftList.Application.Common.Abstractions.Services.Auth;
using GiftList.Application.Common.Managers;
using GiftList.Domain.Entities.ContextDb.Users;
using GiftList.Domain.Entities.ContextDb.Users.Enums;

namespace GiftList.Application.Features.Auth.Users;

public sealed record ExternalAuthCallbackCommand(string Code, string State)
    : IRequest<ExternalAuthCallbackResponse>;

public sealed record ExternalAuthCallbackResponse(
    string AccessToken,
    string RefreshToken,
    DateTimeOffset RefreshTokenValidTill);

public sealed class ExternalAuthCallbackCommandValidator : AbstractValidator<ExternalAuthCallbackCommand>
{
    public ExternalAuthCallbackCommandValidator()
    {
        RuleFor(x => x.Code).NotEmpty();
        RuleFor(x => x.State).NotEmpty();
    }
}

public sealed class ExternalAuthCallbackCommandHandler(
    IUnitOfWork unitOfWork,
    IGoogleAuthService googleAuthService,
    IExternalAuthStateProtector stateProtector,
    IJwtTokenService jwtTokenService,
    IRedisManager redisManager)
    : IRequestHandler<ExternalAuthCallbackCommand, ExternalAuthCallbackResponse>
{
    public async ValueTask<Result<ExternalAuthCallbackResponse>> Handle(
        ExternalAuthCallbackCommand command,
        CancellationToken cancellationToken)
    {
        var authState = stateProtector.Unprotect(command.State);
        if (authState is null)
            return Result.Failure<ExternalAuthCallbackResponse>("Invalid or expired state.", "Unauthorized");

        ExternalUserInfo? userInfo = authState.Provider switch
        {
            ExternalAuthProvider.Google => await googleAuthService.ExchangeCodeAsync(command.Code, cancellationToken),
            _ => null
        };

        if (userInfo is null)
            return Result.Failure<ExternalAuthCallbackResponse>("Failed to retrieve user info from provider.", "Unauthorized");

        // We match and link accounts by email, so the provider must vouch for it
        if (!userInfo.EmailVerified)
            return Result.Failure<ExternalAuthCallbackResponse>("Your Google account email is not verified.", "Forbidden");

        var user = await unitOfWork.Repository<User>()
            .GetQueryable()
            .FirstOrDefaultAsync(u =>
                (u.ExternalProvider == authState.Provider && u.ExternalProviderId == userInfo.ProviderId)
                || u.Email == userInfo.Email,
                cancellationToken);

        if (user is null)
        {
            user = User.CreateExternal(
                authState.Provider,
                userInfo.ProviderId,
                userInfo.Email,
                userInfo.FirstName,
                userInfo.LastName,
                UserRole.Registered);

            user.SetCreationTracking("oauth", null);
            await unitOfWork.Repository<User>().AddAsync(user, cancellationToken);
        }
        else
        {
            // existing account — block if suspended
            if (user.IsSuspended)
                return Result.Failure<ExternalAuthCallbackResponse>("Your account has been suspended.", "Forbidden");

            if (user.ExternalProviderId != userInfo.ProviderId)
            {
                // Pre-account takeover guard: a password account with an unverified email may have been
                // registered by someone else using this email. Google just proved who owns it, so drop
                // that password. Their refresh token is replaced below (one per user), and access tokens
                // expire within minutes.
                if (!user.IsEmailConfirmed && !string.IsNullOrEmpty(user.PasswordHash))
                    user.RemovePassword("oauth", null);

                user.LinkExternalProvider(authState.Provider, userInfo.ProviderId, "oauth", null);
            }

            await unitOfWork.Repository<User>().UpdateAsync(user, cancellationToken);
        }

        user.RecordLogin();
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var accessToken = jwtTokenService.GenerateToken(user.Id, user.Email, user.Role.ToString(), IdentityType.User);
        var refreshToken = jwtTokenService.GenerateRefreshToken();

        await redisManager.SetRefreshTokenAsync(user.Id, refreshToken.Token, "user", refreshToken.ValidTill, cancellationToken);

        return Result.Success(new ExternalAuthCallbackResponse(
            accessToken, refreshToken.Token, refreshToken.ValidTill));
    }
}