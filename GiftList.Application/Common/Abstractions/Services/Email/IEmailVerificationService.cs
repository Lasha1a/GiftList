namespace GiftList.Application.Common.Abstractions.Services.Email;

public interface IEmailVerificationService
{
    Task<string> GenerateTokenAsync(Guid vendorId, CancellationToken cancellationToken = default);
    Task<Guid?> ConsumeTokenAsync(string token, CancellationToken cancellationToken = default);
}