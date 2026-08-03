namespace GiftList.Application.Common.Abstractions.Services.Auth;

public interface IPasswordService
{
    string HashPassword(string password, out byte[] salt);
    bool VerifyPassword(string password, string hash, byte[] salt);
    string GenerateStrongPassword(int length = 12);
}