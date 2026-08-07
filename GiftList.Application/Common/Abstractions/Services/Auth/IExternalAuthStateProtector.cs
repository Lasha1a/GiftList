namespace GiftList.Application.Common.Abstractions.Services.Auth;

public interface IExternalAuthStateProtector
{
    string Protect(ExternalAuthState state);
    ExternalAuthState? Unprotect(string protectedState);
}