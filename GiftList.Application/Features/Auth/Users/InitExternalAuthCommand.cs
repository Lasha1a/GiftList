using FluentValidation;
using GiftList.Application.Common.Abstractions.Mediators;
using GiftList.Application.Common.Abstractions.Services.Auth;
using GiftList.Domain.Common.Models;
using GiftList.Domain.Entities.ContextDb.Users.Enums;

namespace GiftList.Application.Features.Auth.Users;

public sealed record InitExternalAuthCommand(
    ExternalAuthProvider Provider,
    string ReturnUrl) : IRequest<InitExternalAuthResponse>;

public sealed record InitExternalAuthResponse(string RedirectUrl);

public sealed class InitExternalAuthCommandValidator : AbstractValidator<InitExternalAuthCommand>
{
    public InitExternalAuthCommandValidator()
    {
        RuleFor(x => x.Provider).IsInEnum().NotEqual(ExternalAuthProvider.None);
        RuleFor(x => x.ReturnUrl).NotEmpty();
    }
}

public sealed class InitExternalAuthCommandHandler(
    IGoogleAuthService googleAuthService,
    IExternalAuthStateProtector stateProtector)
    : IRequestHandler<InitExternalAuthCommand, InitExternalAuthResponse>
{
    public ValueTask<Result<InitExternalAuthResponse>> Handle(
        InitExternalAuthCommand command,
        CancellationToken cancellationToken)
    {
        var state = stateProtector.Protect(new ExternalAuthState(command.Provider, command.ReturnUrl));

        var redirectUrl = command.Provider switch
        {
            ExternalAuthProvider.Google => googleAuthService.BuildAuthorizationUrl(state),
            _ => null
        };

        if (redirectUrl is null)
            return ValueTask.FromResult(
                Result.Failure<InitExternalAuthResponse>("Unsupported provider.", "PreconditionFailed"));

        return ValueTask.FromResult(Result.Success(new InitExternalAuthResponse(redirectUrl)));
    }
}