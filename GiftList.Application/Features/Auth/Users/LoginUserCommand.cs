using FluentValidation;
using GiftList.Application.Common.Abstractions.Mediators;
using GiftList.Application.Common.Abstractions.Repositories;
using GiftList.Application.Common.Abstractions.Services.Auth;
using GiftList.Application.Common.Abstractions.Users.Enums;
using GiftList.Application.Common.Managers;
using GiftList.Application.Features.Auth.Enums;
using GiftList.Domain.Common.Models;
using GiftList.Domain.Entities.ContextDb.Users;
using Microsoft.EntityFrameworkCore;

namespace GiftList.Application.Features.Auth.Users;

public sealed record LoginUserCommand(string Email, string Password)
    : IRequest<LoginUserResponse>;

public sealed class LoginUserCommandValidator : AbstractValidator<LoginUserCommand>
{
    public LoginUserCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}

public sealed class LoginUserCommandHandler(
    IUnitOfWork unitOfWork,
    IPasswordService passwordService,
    IJwtTokenService jwtTokenService,
    IRedisManager redisManager)
    : IRequestHandler<LoginUserCommand, LoginUserResponse>
{
    public async ValueTask<Result<LoginUserResponse>> Handle(
        LoginUserCommand command,
        CancellationToken cancellationToken)
    {
        var user = await unitOfWork.Repository<User>()
            .GetQueryable()
            .FirstOrDefaultAsync(u => u.Email == command.Email, cancellationToken);

        // Google-only accounts (or ones whose password was removed on Google link) have no password
        if (user is null || string.IsNullOrEmpty(user.PasswordHash))
            return Result.Failure<LoginUserResponse>("Invalid email or password.", "Unauthorized");

        if (!passwordService.VerifyPassword(command.Password, user.PasswordHash, Convert.FromHexString(user.PasswordSalt)))
            return Result.Failure<LoginUserResponse>("Invalid email or password.", "Unauthorized");
        
        if (user.IsSuspended)
            return Result.Failure<LoginUserResponse>("Your account has been suspended.", "Forbidden");

        // email-verification gate — uncomment when email verification is built:
        // if (!user.IsEmailConfirmed)
        //     return Result.Failure<LoginUserResponse>("Please verify your email before logging in.", "Forbidden");

        var accessToken = jwtTokenService.GenerateToken(
            user.Id, user.Email, user.Role.ToString(), IdentityType.User);

        var refreshToken = jwtTokenService.GenerateRefreshToken();

        await redisManager.SetRefreshTokenAsync(
            user.Id, refreshToken.Token, "user", refreshToken.ValidTill, cancellationToken);

        user.RecordLogin();
        await unitOfWork.Repository<User>().UpdateAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(new LoginUserResponse(
            accessToken, refreshToken.Token, refreshToken.ValidTill));
    }
}